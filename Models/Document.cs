using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PageRankCalculator.Models
{
    public class Document
    {
        public string Id { get; set; }
        public string Content { get; set; }
        public List<string> OutgoingLinks { get; set; }
        public double PageRank { get; set; }
        public double TextSimilarity { get; set; }
        public double CombinedScore1 { get; set; }
        public double CombinedScore2 { get; set; }
    }
}
