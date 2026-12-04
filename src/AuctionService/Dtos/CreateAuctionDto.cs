/*
 *   Copyright (c) 2023 Mark Ambrocio <wowmarkambro@gmail.com>
 *   All rights reserved.
 */
using System.ComponentModel.DataAnnotations;

namespace AuctionService.Dtos;

public class CreateAuctionDto
{
    [Required]
    public string Make { get; set; }
    [Required]
    public string Model { get; set; }
    [Required]
    public int Year { get; set; }
    [Required]
    public string Color { get; set; }
    [Required]
    public int Mileage { get; set; }
    [Required]
    public string ImageUrl { get; set; }
    [Required]
    public int ReservePrice { get; set; }

    private DateTime? _auctionEnd;

    // Nullable so that [Required] can tell an omitted value from a real one.
    [Required]
    public DateTime? AuctionEnd
    {
        get => _auctionEnd;
        set => _auctionEnd = value?.AsUtc();
    }
}
