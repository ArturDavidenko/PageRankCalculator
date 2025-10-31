using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PageRankCalculator.Helper
{
    public class TextSimilarityCalculator
    {
        public static double CalculateSimilarity(string query, string document)
        {
            var queryTerms = query.ToLower().Split(new[] { ' ', '.', ',', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
            var docTerms = document.ToLower().Split(new[] { ' ', '.', ',', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);

            double dotProduct = 0;
            double queryNorm = 0;
            double docNorm = 0;

            var queryTF = GetTermFrequencies(queryTerms);
            var docTF = GetTermFrequencies(docTerms);

            foreach (var term in queryTF.Keys)
            {
                double qi = queryTF[term];
                double di = docTF.ContainsKey(term) ? docTF[term] : 0;

                dotProduct += qi * di;
                queryNorm += qi * qi;
            }

            foreach (var term in docTF.Keys)
            {
                double di = docTF[term];
                docNorm += di * di;
            }

            if (queryNorm == 0 || docNorm == 0)
                return 0;

            return dotProduct / (Math.Sqrt(queryNorm) * Math.Sqrt(docNorm));
        }

        private static Dictionary<string, int> GetTermFrequencies(string[] terms)
        {
            var tf = new Dictionary<string, int>();
            foreach (var term in terms)
            {
                if (tf.ContainsKey(term))
                    tf[term]++;
                else
                    tf[term] = 1;
            }
            return tf;
        }

    }
}
