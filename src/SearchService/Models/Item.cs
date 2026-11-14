/*
 *   Copyright (c) 2023 Mark Ambrocio <wowmarkambro@gmail.com>
 *   All rights reserved.
 */
namespace SearchService.Models;

public class Item : IIndexedDocument
{
    public string Id { get; set; }
    public int ReservePrice { get; set; }
    public string Seller { get; set; }
    public string Winner { get; set; }
    public int SoldAmount { get; set; }
    public int CurrentHighBid { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime AuctionEnd { get; set; }
    public string Status { get; set; }
    public string Make { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public string Color { get; set; }
    public int Mileage { get; set; }
    public string ImageUrl { get; set; }

    // Meilisearch compares and sorts numbers, not dates, so these mirror the date fields as unix seconds.
    public long AuctionEndTs => ToUnixSeconds(AuctionEnd);
    public long CreatedAtTs => ToUnixSeconds(CreatedAt);

    private static long ToUnixSeconds(DateTime value) =>
        new DateTimeOffset(DateTime.SpecifyKind(value, DateTimeKind.Utc)).ToUnixTimeSeconds();
}

public interface IIndexedDocument
{
    string Id { get; }
}

public record AuctionDetailsPatch(string Id, string Make, string Model, int Year, string Color, int Mileage)
    : IIndexedDocument;

public record AuctionFinishedPatch(string Id, string Status, string Winner, int? SoldAmount)
    : IIndexedDocument;

public record CurrentHighBidPatch(string Id, int CurrentHighBid) : IIndexedDocument;
