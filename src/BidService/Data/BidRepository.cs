using Dapper;
using Npgsql;

namespace BidService;

public class BidRepository(NpgsqlDataSource dataSource) : IBidRepository
{
    private const string Columns = "id, auction_id, bidder, bid_time, amount, bid_status";

    public async Task<Bid> GetHighestBid(Guid auctionId)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        return await connection.QueryFirstOrDefaultAsync<Bid>(
            $"SELECT {Columns} FROM bids WHERE auction_id = @auctionId ORDER BY amount DESC LIMIT 1",
            new { auctionId });
    }

    public async Task<Bid> GetWinningBid(Guid auctionId)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        return await connection.QueryFirstOrDefaultAsync<Bid>(
            $"SELECT {Columns} FROM bids WHERE auction_id = @auctionId AND bid_status = @status ORDER BY amount DESC LIMIT 1",
            new { auctionId, status = nameof(BidStatus.Accepted) });
    }

    public async Task<List<Bid>> GetBidsForAuction(Guid auctionId)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        var bids = await connection.QueryAsync<Bid>(
            $"SELECT {Columns} FROM bids WHERE auction_id = @auctionId ORDER BY bid_time DESC",
            new { auctionId });
        return bids.ToList();
    }

    public async Task InsertBid(Bid bid)
    {
        await using var connection = await dataSource.OpenConnectionAsync();
        await connection.ExecuteAsync(
            """
            INSERT INTO bids (id, auction_id, bidder, bid_time, amount, bid_status)
            VALUES (@Id, @AuctionId, @Bidder, @BidTime, @Amount, @BidStatus)
            """,
            new { bid.Id, bid.AuctionId, bid.Bidder, BidTime = bid.BidTime.ToUniversalTime(), bid.Amount, BidStatus = bid.BidStatus.ToString() });
    }
}
