using PageRankCalculator.Models;
using PageRankCalculator.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PageRankCalculator.Helper
{
    public class PageRanksCalculator
    {
        public static void CalculatePageRank(SearchEngine engine, double damping = 0.85, int iterations = 100)
        {
            var documents = engine.Documents;
            var externalDoc = engine.externalDoc;

            foreach (var doc in documents)
            {
                doc.PageRank = 1.0 / (documents.Count + 1); // +1 for External
            }

            for (int i = 0; i < iterations; i++)
            {
                
                double a_new, b_new, c_new, d_new, e_new;

                double a = documents.First(d => d.Id == "A").PageRank;
                double b = documents.First(d => d.Id == "B").PageRank;
                double c = documents.First(d => d.Id == "C").PageRank;
                double d_val = documents.First(d => d.Id == "D").PageRank;
                double e = documents.First(d => d.Id == "E").PageRank;
                double external = externalDoc.PageRank;

                var docA = documents.First(d => d.Id == "A");
                var docB = documents.First(d => d.Id == "B");
                var docC = documents.First(d => d.Id == "C");
                var docD = documents.First(d => d.Id == "D");
                var docE = documents.First(d => d.Id == "E");

                // Formulas based on ACTUAL current links
                a_new = (1 - damping) / 6 + damping * (
                    (docC.OutgoingLinks.Contains("A") ? c / docC.OutgoingLinks.Count : 0) +
                    (docD.OutgoingLinks.Contains("A") ? d_val / docD.OutgoingLinks.Count : 0)
                );

                b_new = (1 - damping) / 6 + damping * (
                    (docA.OutgoingLinks.Contains("B") ? a / docA.OutgoingLinks.Count : 0) +
                    (docC.OutgoingLinks.Contains("B") ? c / docC.OutgoingLinks.Count : 0) +
                    (docD.OutgoingLinks.Contains("B") ? d_val / docD.OutgoingLinks.Count : 0) +
                    (externalDoc.OutgoingLinks.Contains("B") ? external / externalDoc.OutgoingLinks.Count : 0)
                );

                c_new = (1 - damping) / 6 + damping * (
                    (docA.OutgoingLinks.Contains("C") ? a / docA.OutgoingLinks.Count : 0) +
                    (docB.OutgoingLinks.Contains("C") ? b / docB.OutgoingLinks.Count : 0) +
                    (docD.OutgoingLinks.Contains("C") ? d_val / docD.OutgoingLinks.Count : 0)
                );

                d_new = (1 - damping) / 6 + damping * (
                    (docA.OutgoingLinks.Contains("D") ? a / docA.OutgoingLinks.Count : 0) +
                    (docB.OutgoingLinks.Contains("D") ? b / docB.OutgoingLinks.Count : 0) +
                    (docC.OutgoingLinks.Contains("D") ? c / docC.OutgoingLinks.Count : 0)
                );

                e_new = (1 - damping) / 6 + damping * (
                    (docC.OutgoingLinks.Contains("E") ? c / docC.OutgoingLinks.Count : 0) +
                    (docD.OutgoingLinks.Contains("E") ? d_val / docD.OutgoingLinks.Count : 0)
                );

                // Update PR
                documents.First(d => d.Id == "A").PageRank = a_new;
                documents.First(d => d.Id == "B").PageRank = b_new;
                documents.First(d => d.Id == "C").PageRank = c_new;
                documents.First(d => d.Id == "D").PageRank = d_new;
                documents.First(d => d.Id == "E").PageRank = e_new;
            }
        }

    }
}
