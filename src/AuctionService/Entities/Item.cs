/*
 *   Copyright (c) 2023 Mark Ambrocio <wowmarkambro@gmail.com>
 *   All rights reserved.
 */
using System.ComponentModel.DataAnnotations.Schema;
using AuctionService.Entities;

namespace AuctionService;

[Table("Items")]
public class Item
{
    public Guid Id { get; set; }
    public string Make { get; set; } = String.Empty;
    public string Model { get; set; } = String.Empty;
    public int Year { get; set; }
    public string Color { get; set; } = String.Empty;
    public int Mileage { get; set; }
    public string ImageUrl { get; set; } = String.Empty;
    // NAV properties
    public Auction Auction { get; set; }
    public Guid AuctionId { get; set; }
}
