namespace SearchService;

// Creates the index and, when it is empty, rebuilds it from AuctionService (the source of truth).
public class SearchIndexInitializer : BackgroundService
{
    private readonly ISearchIndexService _index;
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<SearchIndexInitializer> _logger;

    public SearchIndexInitializer(
        ISearchIndexService index, IServiceScopeFactory scopes, ILogger<SearchIndexInitializer> logger)
    {
        _index = index;
        _scopes = scopes;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                await _index.EnsureIndexAsync(ct);
                if (await _index.IsEmptyAsync(ct)) await BackfillAsync(ct);
                return;
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                _logger.LogWarning(e, "Search index initialization failed, retrying in 5s");
                await Task.Delay(TimeSpan.FromSeconds(5), ct);
            }
        }
    }

    private async Task BackfillAsync(CancellationToken ct)
    {
        _logger.LogInformation("Search index is empty, backfilling from AuctionService");
        using var scope = _scopes.CreateScope();
        var client = scope.ServiceProvider.GetRequiredService<AuctionServiceHttpClient>();
        var items = await client.GetAllAuctions(ct);
        _logger.LogInformation("Found {Count} auctions from AuctionService", items.Count);
        await _index.UpsertAsync(items, ct);
    }
}
