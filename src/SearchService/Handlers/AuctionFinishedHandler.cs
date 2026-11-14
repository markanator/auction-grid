using Contracts;
using SearchService.Models;

namespace SearchService;

public class AuctionFinishedHandler
{
    private readonly ISearchIndexService _index;

    public AuctionFinishedHandler(ISearchIndexService index)
    {
        _index = index;
    }

    public async Task Handle(AuctionFinished message)
    {
        var amount = message.ItemSold ? message.Amount : null;
        var winner = message.ItemSold ? message.Winner : null;

        await _index.UpdateAsync(new AuctionFinishedPatch(message.AuctionId, "Finished", winner, amount));
    }
}
