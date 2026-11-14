/*
 *   Copyright (c) 2023 Mark Ambrocio <wowmarkambro@gmail.com>
 *   All rights reserved.
 */
using Microsoft.AspNetCore.Mvc;

namespace SearchService;

[ApiController]
[Route("api/search")]
public class SearchController : ControllerBase
{
    private readonly ISearchIndexService _index;

    public SearchController(ISearchIndexService index)
    {
        _index = index;
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] SearchParams searchParams, CancellationToken ct)
    {
        var result = await _index.SearchAsync(searchParams, ct);

        return Ok(new
        {
            results = result.Results,
            pageCount = result.PageCount,
            totalCount = result.TotalCount
        });
    }
}
