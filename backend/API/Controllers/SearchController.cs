using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : ControllerBase
    {
        private readonly LuceneIndexService _lucene;
        public SearchController(LuceneIndexService lucene) => _lucene = lucene;

        // Full-text search (Name/Description/Specs)
        [HttpGet]
        public ActionResult<IReadOnlyList<SearchResult>> Get(string q, int page = 1, int size = 12)
        {
            if (string.IsNullOrWhiteSpace(q)) return BadRequest("Query is required.");
            return Ok(_lucene.Search(q, page, size));
        }

        // Specs-only lookup (returns just IDs)
        [HttpGet("spec-ids")]
        public ActionResult<IReadOnlyList<int>> SpecIds(string spec, int page = 1, int size = 12)
        {
            if (string.IsNullOrWhiteSpace(spec)) return BadRequest("Spec text required.");
            return Ok(_lucene.SearchProductIdsBySpec(spec, page, size));
        }
    }
}
