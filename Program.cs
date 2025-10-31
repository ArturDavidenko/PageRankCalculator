using PageRankCalculator.Helper;
using PageRankCalculator.Services;

namespace PageRankCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DocumentProcessingService _documentService = new DocumentProcessingService();

            double externalPageRank = 0.1609;
            string selectedQuery = "DSV football";

            var engine = new SearchEngine(externalPageRank);

            Console.WriteLine("=== CALCULATING TEXT SIMILARITY ===");
            _documentService.CalculateTextSimilarity(engine.Documents, selectedQuery);

            Console.WriteLine("=== CALCULATING INITIAL PAGERANK ===");
            PageRanksCalculator.CalculatePageRank(engine);

            Console.WriteLine("=== CALCULATING COMBINED SIMILARITY 1 ===");
            _documentService.CalculateCombinedSimilarity1(engine.Documents);

            Console.WriteLine("\n=== INITIAL RESULTS ===");
            _documentService.PrintResults(engine.Documents);

            var initialResults = engine.Documents.Select(d => new { d.Id, d.PageRank, d.TextSimilarity, d.CombinedScore1 }).ToList<dynamic>();

            Console.WriteLine("\n=== RE-LINKING DOCUMENTS ===");
            _documentService.RelinkDocuments(engine.Documents);

            Console.WriteLine("=== CALCULATING NEW PAGERANK ===");
            PageRanksCalculator.CalculatePageRank(engine);

            Console.WriteLine("=== CALCULATING COMBINED SIMILARITY 2 ===");
            _documentService.CalculateCombinedSimilarity2(engine.Documents);

            Console.WriteLine("\n=== RESULTS AFTER RE-LINKING ===");
            _documentService.PrintResults(engine.Documents);

            _documentService.GenerateReportTable(initialResults, engine.Documents, selectedQuery, externalPageRank);

            _documentService.VerifyPageRankWithoutExternal();
        }
    }
}
