using Dapper;
using Npgsql;

namespace BidService;

public class AuctionRepository(NpgsqlDataSource dataSource) : IAuctionRepository
{
    public async Task<Auction> GetAuction(Guid id)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        return await connection.QuerySingleOrDefaultAsync<Auction>(
            "SELECT id, auction_end, seller, reserve_price, finished FROM auctions WHERE id = @id", new { id });
    }

    public async Task CreateAuction(Auction auction)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        await connection.ExecuteAsync(
            """
            INSERT INTO auctions (id, auction_end, seller, reserve_price, finished)
            VALUES (@Id, @AuctionEnd, @Seller, @ReservePrice, @Finished)
            ON CONFLICT (id) DO NOTHING
            """,
            new { auction.Id, AuctionEnd = auction.AuctionEnd.ToUniversalTime(), auction.Seller, auction.ReservePrice, auction.Finished });
    }

    public async Task<bool> MarkAuctionFinished(Guid id)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        var rows = await connection.ExecuteAsync(
            "UPDATE auctions SET finished = true WHERE id = @id AND finished = false", new { id });
        return rows > 0;
    }
}
