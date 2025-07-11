using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : ControllerBase
    {
        private readonly LuceneIndexService _luceneService;
        public SearchController(LuceneIndexService lucene) => _luceneService = lucene;

        // Full-text search (Name/Description/Specs)
        [HttpGet]
        public ActionResult<IReadOnlyList<SearchResult>> Get(string query, int page = 1, int size = 12)
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest("Query is required.");
            return Ok(_luceneService.Search(query, page, size));
        }

        // Specs-only lookup (returns just IDs)
        [HttpGet("spec-ids")]
        public ActionResult<IReadOnlyList<int>> SpecIds(string spec, int page = 1, int size = 12)
        {
            if (string.IsNullOrWhiteSpace(spec))
                return BadRequest("Spec text required.");
            return Ok(_luceneService.SearchProductIdsBySpec(spec, page, size));
        }

        [HttpGet("suggest")]
        public ActionResult<IReadOnlyList<string>> Suggest(string prefix, int count = 10)
        {
            if (string.IsNullOrWhiteSpace(prefix))
                return BadRequest("Prefix is required.");
            return Ok(_luceneService.GetSuggestions(prefix, count));
        }

        /// Contextual suggestions with types - returns structured suggestions
        [HttpGet("suggest-contextual")]
        public ActionResult<IReadOnlyList<SuggestionResult>> SuggestContextual(string prefix, int count = 10)
        {
            if (string.IsNullOrWhiteSpace(prefix))
                return BadRequest("Prefix is required.");

            return Ok(_luceneService.GetContextualSuggestions(prefix, count));
        }
    }
}
