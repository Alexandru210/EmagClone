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
        /// Build a Lucene Document for a product, merging its specs.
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
            };

            if (specs.Any())
            {
                var specsText = string.Join(" | ",
                    specs.Select(s => $"{s.Key}: {s.Value}"));
                doc.Add(new TextField("Specs", specsText, Field.Store.NO));
            }

            return doc;
        }
    }

    public record SearchResult(int Id, string Name, float Score);
}
