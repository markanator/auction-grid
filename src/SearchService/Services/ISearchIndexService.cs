using SearchService.Models;

namespace SearchService;

public record PagedResult<T>(IReadOnlyList<T> Results, int PageCount, int TotalCount);

public interface ISearchIndexService
{
    Task EnsureIndexAsync(CancellationToken ct = default);
    Task<bool> IsEmptyAsync(CancellationToken ct = default);
    Task<Item> GetAsync(string id, CancellationToken ct = default);
    Task UpsertAsync(IReadOnlyCollection<Item> items, CancellationToken ct = default);
    Task UpdateAsync<T>(T patch, CancellationToken ct = default) where T : IIndexedDocument;
    Task DeleteAsync(string id, CancellationToken ct = default);
    Task<PagedResult<Item>> SearchAsync(SearchParams searchParams, CancellationToken ct = default);
}
