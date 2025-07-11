using Domain.Entities;
using Lucene.Net.Analysis;
using Lucene.Net.Analysis.Standard;
using Lucene.Net.Documents;
using Lucene.Net.Index;
using Lucene.Net.QueryParsers.Classic;
using Lucene.Net.Search;
using Lucene.Net.Store;
using Lucene.Net.Util;

namespace Application.Services
{
    public class LuceneIndexService
    {
        private readonly FSDirectory _directory;
        private readonly Analyzer _analyzer;
        private const LuceneVersion AppLuceneVersion = LuceneVersion.LUCENE_48;

        public LuceneIndexService(string indexPath)
        {
            _directory = FSDirectory.Open(indexPath);
            _analyzer = new StandardAnalyzer(AppLuceneVersion);
        }

        private IndexWriter GetWriter()
        {
            var config = new IndexWriterConfig(AppLuceneVersion, _analyzer);
            return new IndexWriter(_directory, config);
        }

        /// <summary>
        /// Bulk rebuild: index each product with its specifications (no EF navigation required).
        /// </summary>
        public void RebuildIndex(
            IEnumerable<Product> products,
            IEnumerable<ProductSpecification> specifications)
        {
            // Group specs by ProductId
            var specsByProduct = specifications
                .GroupBy(s => s.ProductId)
                .ToDictionary(g => g.Key, g => g.OrderBy(s => s.DisplayOrder));

            using var writer = GetWriter();
            writer.DeleteAll();

            foreach (var product in products)
            {
                specsByProduct.TryGetValue(product.ProductId, out var specs);
                var doc = ToDocument(product, specs ?? Enumerable.Empty<ProductSpecification>());
                writer.AddDocument(doc);
            }

            writer.Flush(triggerMerge: false, applyAllDeletes: true);
        }

        /// <summary>
        /// Incremental update for a single product with its specs.
        /// </summary>
        public void AddOrUpdateDocument(
            Product product,
            IEnumerable<ProductSpecification> specifications)
        {
            using var writer = GetWriter();
            var doc = ToDocument(product, specifications);
            writer.UpdateDocument(
                new Term("Id", product.ProductId.ToString()),
                doc);
            writer.Flush(triggerMerge: false, applyAllDeletes: true);
        }

        /// <summary>
        /// Remove a product from the index by its ProductId.
        /// </summary>
        public void DeleteDocument(int productId)
        {
            using var writer = GetWriter();
            writer.DeleteDocuments(new Term("Id", productId.ToString()));
            writer.Flush(triggerMerge: false, applyAllDeletes: true);
        }

        /// <summary>
        /// Full-text search across Name, Description, and Specs.
        /// </summary>
        public IReadOnlyList<SearchResult> Search(
            string queryText,
            int page,
            int pageSize)
        {
            using var reader = DirectoryReader.Open(_directory);
            var searcher = new IndexSearcher(reader);
            var parser = new MultiFieldQueryParser(
                AppLuceneVersion,
                new[] { "Name", "Description", "Specs" },
                _analyzer);
            var query = parser.Parse(queryText);
            var hits = searcher.Search(query, page * pageSize).ScoreDocs;

            return hits
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(sd =>
                {
                    var doc = searcher.Doc(sd.Doc);
                    return new SearchResult(
                        int.Parse(doc.Get("Id")),
                        doc.Get("Name"),
                        sd.Score);
                })
                .ToList();
        }

        /// <summary>
        /// Search only Specs field and return matching ProductIds.
        /// </summary>
        public IReadOnlyList<int> SearchProductIdsBySpec(
            string specText,
            int page,
            int pageSize)
        {
            using var reader = DirectoryReader.Open(_directory);
            var searcher = new IndexSearcher(reader);
            var parser = new QueryParser(AppLuceneVersion, "Specs", _analyzer);
            var query = parser.Parse(specText);
            var hits = searcher.Search(query, page * pageSize).ScoreDocs;

            return hits
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(sd => int.Parse(searcher.Doc(sd.Doc).Get("Id")))
                .ToList();
        }

        /// <summary>
        /// Get predictive suggestions based on prefix matching.
        /// This method uses multiple strategies to provide relevant suggestions.
        /// </summary>
        public IReadOnlyList<string> GetSuggestions(string prefix, int count = 10)
        {
            if (string.IsNullOrWhiteSpace(prefix))
                return Array.Empty<string>();

            var suggestions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            using var reader = DirectoryReader.Open(_directory);
            var searcher = new IndexSearcher(reader);

            // Strategy 1: Prefix matching on product names
            var prefixSuggestions = GetPrefixSuggestions(searcher, prefix, count);
            foreach (var suggestion in prefixSuggestions)
                suggestions.Add(suggestion);

            // Strategy 2: Wildcard matching for partial words
            if (suggestions.Count < count)
            {
                var wildcardSuggestions = GetWildcardSuggestions(searcher, prefix, count - suggestions.Count);
                foreach (var suggestion in wildcardSuggestions)
                    suggestions.Add(suggestion);
            }

            // Strategy 3: Fuzzy matching for typos
            if (suggestions.Count < count && prefix.Length > 3)
            {
                var fuzzySuggestions = GetFuzzySuggestions(searcher, prefix, count - suggestions.Count);
                foreach (var suggestion in fuzzySuggestions)
                    suggestions.Add(suggestion);
            }

            return suggestions
                .OrderBy(s => s.Length) // Prefer shorter matches
                .ThenBy(s => s)         // Then alphabetically
                .Take(count)
                .ToList();
        }

        /// <summary>
        /// Get suggestions using prefix queries on product names.
        /// </summary>
        private IEnumerable<string> GetPrefixSuggestions(IndexSearcher searcher, string prefix, int maxResults)
        {
            try
            {
                var prefixQuery = new PrefixQuery(new Term("NameSuggest", prefix.ToLowerInvariant()));
                var hits = searcher.Search(prefixQuery, maxResults * 2).ScoreDocs; // Get more than needed for filtering

                return hits
                    .Select(sd => searcher.Doc(sd.Doc).Get("Name"))
                    .Where(name => !string.IsNullOrEmpty(name))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Take(maxResults);
            }
            catch
            {
                return Enumerable.Empty<string>();
            }
        }

        /// <summary>
        /// Get suggestions using wildcard queries.
        /// </summary>
        private IEnumerable<string> GetWildcardSuggestions(IndexSearcher searcher, string prefix, int maxResults)
        {
            try
            {
                var wildcardQuery = new WildcardQuery(new Term("NameSuggest", $"{prefix.ToLowerInvariant()}*"));
                var hits = searcher.Search(wildcardQuery, maxResults * 2).ScoreDocs;

                return hits
                    .Select(sd => searcher.Doc(sd.Doc).Get("Name"))
                    .Where(name => !string.IsNullOrEmpty(name))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Take(maxResults);
            }
            catch
            {
                return Enumerable.Empty<string>();
            }
        }

        /// <summary>
        /// Get suggestions using fuzzy queries for typo tolerance.
        /// </summary>
        private IEnumerable<string> GetFuzzySuggestions(IndexSearcher searcher, string prefix, int maxResults)
        {
            try
            {
                var fuzzyQuery = new FuzzyQuery(new Term("NameSuggest", prefix.ToLowerInvariant()), 1);
                var hits = searcher.Search(fuzzyQuery, maxResults * 2).ScoreDocs;

                return hits
                    .Select(sd => searcher.Doc(sd.Doc).Get("Name"))
                    .Where(name => !string.IsNullOrEmpty(name))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Take(maxResults);
            }
            catch
            {
                return Enumerable.Empty<string>();
            }
        }

        /// <summary>
        /// Enhanced method to get contextual suggestions including spec keys and popular terms.
        /// </summary>
        public IReadOnlyList<SuggestionResult> GetContextualSuggestions(string prefix, int count = 10)
        {
            if (string.IsNullOrWhiteSpace(prefix))
                return Array.Empty<SuggestionResult>();

            var suggestions = new List<SuggestionResult>();

            using var reader = DirectoryReader.Open(_directory);
            var searcher = new IndexSearcher(reader);

            // Get product name suggestions
            var productSuggestions = GetPrefixSuggestions(searcher, prefix, count)
                .Select(name => new SuggestionResult(name, SuggestionType.ProductName))
                .ToList();

            suggestions.AddRange(productSuggestions);

            // Get spec key suggestions if we have room
            if (suggestions.Count < count)
            {
                var specSuggestions = GetSpecKeySuggestions(searcher, prefix, count - suggestions.Count)
                    .Select(spec => new SuggestionResult(spec, SuggestionType.SpecificationKey))
                    .ToList();

                suggestions.AddRange(specSuggestions);
            }

            return suggestions
                .OrderBy(s => s.Type == SuggestionType.ProductName ? 0 : 1) // Prioritize product names
                .ThenBy(s => s.Text.Length)
                .Take(count)
                .ToList();
        }

        /// <summary>
        /// Get suggestions from specification keys.
        /// </summary>
        private IEnumerable<string> GetSpecKeySuggestions(IndexSearcher searcher, string prefix, int maxResults)
        {
            try
            {
                var specKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var query = new MatchAllDocsQuery();
                var hits = searcher.Search(query, int.MaxValue).ScoreDocs;

                foreach (var hit in hits.Take(1000)) // Limit for performance
                {
                    var doc = searcher.Doc(hit.Doc);
                    var specsText = doc.Get("Specs");

                    if (!string.IsNullOrEmpty(specsText))
                    {
                        var specs = specsText.Split('|', StringSplitOptions.RemoveEmptyEntries);
                        foreach (var spec in specs)
                        {
                            var keyValuePair = spec.Split(':', 2);
                            if (keyValuePair.Length == 2)
                            {
                                var key = keyValuePair[0].Trim();
                                if (key.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                                {
                                    specKeys.Add(key);
                                }
                            }
                        }
                    }
                }

                return specKeys.Take(maxResults);
            }
            catch
            {
                return Enumerable.Empty<string>();
            }
        }

        /// <summary>
        /// Build a Lucene Document for a product, merging its specs.
        /// Enhanced with suggestion fields.
        /// </summary>
        private Document ToDocument(
            Product product,
            IEnumerable<ProductSpecification> specs)
        {
            var doc = new Document
            {
                // Store ProductId in "Id" for retrieval
                new StringField("Id",          product.ProductId.ToString(), Field.Store.YES),
                new TextField(  "Name",        product.Name,                  Field.Store.YES),
                new TextField(  "Description", product.Description ?? string.Empty, Field.Store.NO),
                new StringField("Category",    product.CategoryId.ToString(), Field.Store.YES),
                
                // Add suggestion field - lowercase, not analyzed for prefix matching
                new StringField("NameSuggest", product.Name.ToLowerInvariant(), Field.Store.NO),
            };

            if (specs.Any())
            {
                var specsText = string.Join(" | ",
                    specs.Select(s => $"{s.Key}: {s.Value}"));
                doc.Add(new TextField("Specs", specsText, Field.Store.YES)); // Changed to Store.YES for suggestion extraction
            }

            return doc;
        }
    }

    public record SearchResult(int Id, string Name, float Score);

    public record SuggestionResult(string Text, SuggestionType Type);

    public enum SuggestionType
    {
        ProductName,
        SpecificationKey,
        SpecificationValue
    }
}