using PageRankCalculator.Helper;
using PageRankCalculator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PageRankCalculator.Services
{
    public class DocumentProcessingService
    {
        public void CalculateTextSimilarity(List<Document> documents, string query)
        {
            foreach (var doc in documents)
            {
                doc.TextSimilarity = TextSimilarityCalculator.CalculateSimilarity(query, doc.Content);
                Console.WriteLine($"Document {doc.Id}: TextSimilarity = {doc.TextSimilarity:F5}");
            }
        }

        public void CalculateCombinedSimilarity1(List<Document> documents)
        {
            foreach (var doc in documents)
            {
                doc.CombinedScore1 = doc.TextSimilarity + 0.5 * doc.PageRank;
            }
        }

        public void CalculateCombinedSimilarity2(List<Document> documents)
        {
            foreach (var doc in documents)
            {
                doc.CombinedScore2 = doc.TextSimilarity + 0.5 * doc.PageRank;
            }
        }

        public void RelinkDocuments(List<Document> documents)
        {
            var docDict = documents.ToDictionary(d => d.Id);

            var bottomDocs = documents
                .OrderBy(d => d.CombinedScore1)
                .Take(2)
                .Select(d => d.Id)
                .ToList();

            Console.WriteLine($"Bottom two documents: {string.Join(", ", bottomDocs)}");

            if (bottomDocs.Contains("E"))
                docDict["C"].OutgoingLinks = new List<string> { "A", "B", "E" };

            if (bottomDocs.Contains("C"))
                docDict["B"].OutgoingLinks = new List<string> { "D", "A", "C" };

            Console.WriteLine("New links after relinking:");
            foreach (var doc in documents)
            {
                Console.WriteLine($"Document {doc.Id} -> {string.Join(", ", doc.OutgoingLinks)}");
            }
        }

        public void PrintResults(List<Document> documents)
        {
            Console.WriteLine("\nBy Text Similarity:");
            foreach (var doc in documents.OrderByDescending(d => d.TextSimilarity))
            {
                Console.WriteLine($"{doc.Id}: {doc.TextSimilarity:F5}");
            }

            Console.WriteLine("\nBy PageRank:");
            foreach (var doc in documents.OrderByDescending(d => d.PageRank))
            {
                Console.WriteLine($"{doc.Id}: {doc.PageRank:F5}");
            }

            Console.WriteLine("\nBy Combined SIM1:");
            foreach (var doc in documents.OrderByDescending(d => d.CombinedScore1))
            {
                Console.WriteLine($"{doc.Id}: {doc.CombinedScore1:F5} (sim: {doc.TextSimilarity:F5}, PR: {doc.PageRank:F5})");
            }

            Console.WriteLine("\nBy Combined SIM2:");
            foreach (var doc in documents.OrderByDescending(d => d.CombinedScore2))
            {
                Console.WriteLine($"{doc.Id}: {doc.CombinedScore2:F5} (sim: {doc.TextSimilarity:F5}, PR: {doc.PageRank:F5})");
            }
        }

        public void GenerateReportTable(List<dynamic> initialResults, List<Document> finalDocs, string query, double externalPR)
        {
            Console.WriteLine("\n" + new string('=', 80));
            Console.WriteLine("=== FINAL REPORT TABLE ===");
            Console.WriteLine(new string('=', 80));

            Console.WriteLine($"Selected Query: {query}");
            Console.WriteLine($"External PageRank: {externalPR:F4} (from birthday 16.09)");
            Console.WriteLine($"Text Similarity Formula: sim(q,d) = (q·d) / (||q|| * ||d||)");
            Console.WriteLine($"Combined Formula: SIM(q,d) = sim(q,d) + 0.5 * PR(d)");

            var initialPR = initialResults.OrderByDescending(d => d.PageRank).ToList();
            var byTextSim = initialResults.OrderByDescending(d => d.TextSimilarity).ToList();
            var bySIM1 = initialResults.OrderByDescending(d => d.CombinedScore1).ToList();

            var finalPR = finalDocs.OrderByDescending(d => d.PageRank).ToList();
            var bySIM2 = finalDocs.OrderByDescending(d => d.CombinedScore2).ToList();

            Console.WriteLine("\n| Placement | Initial Page Rank | Text Similarity | SIM1(q,d) | New Page Rank | SIM2(q,d) |");
            Console.WriteLine("|-----------|-------------------|-----------------|-----------|---------------|-----------|");

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"| {i + 1} | {initialPR[i].Id} ({initialPR[i].PageRank:F5}) | " +
                                $"{byTextSim[i].Id} ({byTextSim[i].TextSimilarity:F5}) | " +
                                $"{bySIM1[i].Id} ({bySIM1[i].CombinedScore1:F5}) | " +
                                $"{finalPR[i].Id} ({finalPR[i].PageRank:F5}) | " +
                                $"{bySIM2[i].Id} ({bySIM2[i].CombinedScore2:F5}) |");
            }
        }

        public void VerifyPageRankWithoutExternal()
        {
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("VERIFICATION: PageRank without external page");
            Console.WriteLine(new string('=', 50));

            var testEngine = new SearchEngine(0.0);

            var documents = testEngine.Documents;
            double damping = 0.85;

            foreach (var doc in documents)
            {
                doc.PageRank = 0;
            }

            for (int i = 0; i < 100; i++)
            {
                double a = documents.First(d => d.Id == "A").PageRank;
                double b = documents.First(d => d.Id == "B").PageRank;
                double c = documents.First(d => d.Id == "C").PageRank;
                double d_val = documents.First(d => d.Id == "D").PageRank;
                double e = documents.First(d => d.Id == "E").PageRank;

                double a_new = (1 - damping) / 5 + damping * (c / 2 + d_val / 4);
                double b_new = (1 - damping) / 5 + damping * (a / 3 + c / 2 + d_val / 4);
                double c_new = (1 - damping) / 5 + damping * (a / 3 + d_val / 4);
                double d_new = (1 - damping) / 5 + damping * (a / 3 + b / 2 + c / 2);
                double e_new = (1 - damping) / 5 + damping * (d_val / 4);

                documents.First(d => d.Id == "A").PageRank = a_new;
                documents.First(d => d.Id == "B").PageRank = b_new;
                documents.First(d => d.Id == "C").PageRank = c_new;
                documents.First(d => d.Id == "D").PageRank = d_new;
                documents.First(d => d.Id == "E").PageRank = e_new;
            }

            double averagePR = documents.Average(d => d.PageRank);
            Console.WriteLine($"Average PageRank: {averagePR:F5}");
            Console.WriteLine($"Expected: 0.65301");
            Console.WriteLine($"Match: {Math.Abs(averagePR - 0.65301) < 0.00001}");

            foreach (var doc in documents.OrderBy(d => d.Id))
            {
                Console.WriteLine($"Document {doc.Id}: {doc.PageRank:F5}");
            }
        }

    }
}
