using PageRankCalculator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PageRankCalculator.Services
{
    public class SearchEngine
    {
        private List<Document> documents;
        public Document externalDoc;

        public SearchEngine(double externalPR)
        {
            this.externalDoc = new Document
            {
                Id = "External",
                PageRank = externalPR,
                OutgoingLinks = new List<string> { "B" }
            };
            InitializeDocuments();
        }

        private void InitializeDocuments()
        {
            
            documents = new List<Document>
            {
                new Document {
                    Id = "A",
                    Content = "This is DSV homepage. DSV is a joint department between SU and KTH. We have many good students here.",
                    OutgoingLinks = new List<string> { "B", "C", "D" }
                },
                new Document {
                    Id = "B",
                    Content = "Hi! This is Eriks homepage at DSV, a joint department owned by SU and KTH. I don't play football, but I have a link to Nikos at DSV.",
                    OutgoingLinks = new List<string> { "D", "A" }
                },
                new Document {
                    Id = "C",
                    Content = "This is studentexpedition at DSV. We have nothing about football, sorry. But we have a link to Eriks page instead.",
                    OutgoingLinks = new List<string> { "A", "B" }
                },
                new Document {
                    Id = "D",
                    Content = "Hi! This is Nikos homepage at DSV. I like DSV, but even more I like football. I, Nikos, am a big fan of football, I play football all the time. And I also have a Nikos' link to Eriks page.",
                    OutgoingLinks = new List<string> { "A", "B", "C", "E" }
                },
                new Document {
                    Id = "E",
                    Content = "This is AlK website. We all play football here. We think football rocks. And we have no links to anybody else, we think we are best anyway.",
                    OutgoingLinks = new List<string>()
                }
            };
        }
        public List<Document> Documents => documents;



    }
    
}
