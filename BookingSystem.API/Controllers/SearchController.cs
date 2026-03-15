using BookingSystem.API.Helpers;
using BookingSystem.Application.DTOs;
using BookingSystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : ControllerBase
    {
        private readonly ISearchService _searchService;

        public SearchController(ISearchService searchService)
        {
            _searchService = searchService;
        }

        [HttpPost]
        public async Task<ActionResult<SearchResponse>> Search([FromBody] SearchRequest request)
        {
            try
            {
                SearchRequestValidator.Validate(request);

                var options = await _searchService.SearchAsync(request);
                return Ok(options);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }
    }
}
