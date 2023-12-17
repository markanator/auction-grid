/*
 *   Copyright (c) 2023 Mark Ambrocio <wowmarkambro@gmail.com>
 *   All rights reserved.
 */
using Microsoft.AspNetCore.Mvc;
using MongoDB.Entities;
using SearchService.Models;

namespace SearchService;

[ApiController]
[Route("api/search")]
public class SearchController : ControllerBase
{
  [HttpGet]
  public async Task<ActionResult<List<Item>>> Search([FromQuery] SearchParams searchParams)
  {
    // create query
    var query = DB.PagedSearch<Item, Item>();
    query.Sort(x => x.Ascending(a => a.Make));
    // search term
    if (!string.IsNullOrEmpty(searchParams.searchTerm))
    {
      query.Match(MongoDB.Entities.Search.Full, searchParams.searchTerm).SortByTextScore();
    }
    // order by selection
    query = searchParams.OrderBy switch
    {
      "make" => query.Sort(x => x.Ascending(a => a.Make)),
      "new" => query.Sort(x => x.Descending(a => a.CreatedAt)),
      "year" => query.Sort(x => x.Ascending(a => a.Year)),
      // Default, sort by auction end soonest
      _ => query.Sort(x => x.Ascending(a => a.AuctionEnd)),
    };
    // filter by selection
    query = searchParams.FilterBy switch
    {
      "finished" => query.Match(a => a.AuctionEnd < DateTime.UtcNow),
      "endingSoon" => query.Match(a => a.AuctionEnd < DateTime.UtcNow.AddHours(6) &&
        a.AuctionEnd > DateTime.UtcNow),
      _ => query.Match(a => a.AuctionEnd > DateTime.UtcNow),
    };
    // filter by seller
    if (!string.IsNullOrEmpty(searchParams.Seller))
    {
      query.Match(a => a.Seller == searchParams.Seller);
    }
    // filter by winner
    if (!string.IsNullOrEmpty(searchParams.Winner))
    {
      query.Match(a => a.Winner == searchParams.Winner);
    }
    // paginate
    query.PageNumber(searchParams.PageNumber);
    query.PageSize(searchParams.PageSize);

    // execute
    var result = await query.ExecuteAsync();

    return Ok(new
    {
      results = result.Results,
      pageCount = result.PageCount,
      totalCount = result.TotalCount,
    });
  }
}
