/*
 *   Copyright (c) 2023 Mark Ambrocio <wowmarkambro@gmail.com>
 *   All rights reserved.
 */
using System.ComponentModel.DataAnnotations;

namespace AuctionService.Dtos;

public class UpdateAuctionDto
{
    public string Make { get; set; }
    public string Model { get; set; }
    [Range(1, int.MaxValue)]
    public int? Year { get; set; }
    public string Color { get; set; }
    public int? Mileage { get; set; }
}
