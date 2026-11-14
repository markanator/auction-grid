using Meilisearch;
using SearchService.Models;

namespace SearchService;

public class AuctionSearchIndex : ISearchIndexService
{
    public const string IndexUid = "auctions";
    private const string PrimaryKey = "id";
    private static readonly TimeSpan EndingSoonWindow = TimeSpan.FromHours(6);

    private readonly MeilisearchClient _client;

    public AuctionSearchIndex(MeilisearchClient client)
    {
        _client = client;
    }

    private Meilisearch.Index Index => _client.Index(IndexUid);

    public async Task EnsureIndexAsync(CancellationToken ct = default)
    {
        var create = await _client.CreateIndexAsync(IndexUid, PrimaryKey, ct);
        await WaitAsync(create, ct, tolerate: "index_already_exists");

        // Idempotent: the same settings are re-applied on every start.
        var settings = new Settings
        {
            SearchableAttributes = ["make", "model", "color"],
            FilterableAttributes = ["seller", "winner", "status", "make", "auctionEndTs"],
            SortableAttributes = ["make", "model", "auctionEndTs", "createdAtTs"],
            Pagination = new Pagination { MaxTotalHits = 10000 },
        };
        await WaitAsync(await Index.UpdateSettingsAsync(settings, ct), ct);
    }

    public async Task<bool> IsEmptyAsync(CancellationToken ct = default)
    {
        var stats = await Index.GetStatsAsync(ct);
        return stats.NumberOfDocuments == 0;
    }

    public async Task<Item> GetAsync(string id, CancellationToken ct = default)
    {
        try
        {
            return await Index.GetDocumentAsync<Item>(id, cancellationToken: ct);
        }
        catch (MeilisearchApiError e) when (e.Code == "document_not_found")
        {
            return null;
        }
    }

    public async Task UpsertAsync(IReadOnlyCollection<Item> items, CancellationToken ct = default)
    {
        if (items.Count == 0) return;
        await WaitAsync(await Index.AddDocumentsAsync(items, PrimaryKey, ct), ct);
    }

    public async Task UpdateAsync<T>(T patch, CancellationToken ct = default) where T : IIndexedDocument
    {
        // UpdateDocuments is an upsert in Meilisearch, so a patch for an auction that is not indexed yet
        // would create a partial document. Failing lets Wolverine retry once the created message lands.
        if (await GetAsync(patch.Id, ct) is null)
            throw new InvalidOperationException($"Auction {patch.Id} is not indexed yet");

        await WaitAsync(await Index.UpdateDocumentsAsync(new[] { patch }, PrimaryKey, ct), ct);
    }

    public async Task DeleteAsync(string id, CancellationToken ct = default)
    {
        await WaitAsync(await Index.DeleteOneDocumentAsync(id, ct), ct);
    }

    public async Task<PagedResult<Item>> SearchAsync(SearchParams p, CancellationToken ct = default)
    {
        var now = DateTimeOffset.UtcNow;
        var nowTs = now.ToUnixTimeSeconds();

        var filters = new List<string>
        {
            p.FilterBy switch
            {
                "finished" => $"auctionEndTs < {nowTs}",
                "endingSoon" => $"auctionEndTs < {now.Add(EndingSoonWindow).ToUnixTimeSeconds()} AND auctionEndTs > {nowTs}",
                _ => $"auctionEndTs > {nowTs}",
            }
        };
        if (!string.IsNullOrEmpty(p.Seller)) filters.Add($"seller = {Quote(p.Seller)}");
        if (!string.IsNullOrEmpty(p.Winner)) filters.Add($"winner = {Quote(p.Winner)}");

        var query = new SearchQuery
        {
            Filter = string.Join(" AND ", filters.Select(f => $"({f})")),
            Sort = p.OrderBy switch
            {
                "make" => ["make:asc", "model:asc"],
                "new" => ["createdAtTs:desc"],
                _ => ["auctionEndTs:asc"],
            },
            Page = Math.Max(p.PageNumber, 1),
            HitsPerPage = Math.Max(p.PageSize, 1),
        };

        var result = (PaginatedSearchResult<Item>)await Index.SearchAsync<Item>(p.searchTerm ?? "", query, ct);
        return new PagedResult<Item>(result.Hits.ToList(), result.TotalPages, result.TotalHits);
    }

    private static string Quote(string value) =>
        "\"" + value.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";

    private async Task<TaskResource> WaitAsync(TaskInfo info, CancellationToken ct, string tolerate = null)
    {
        var task = await _client.WaitForTaskAsync(info.TaskUid, 60_000, 25, ct);
        if (task.Status == TaskInfoStatus.Failed && task.Error?["code"]?.ToString() != tolerate)
            throw new InvalidOperationException($"Meilisearch task {task.Uid} failed: {task.Error}");
        return task;
    }
}
