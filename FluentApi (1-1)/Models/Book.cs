using System;
using System.Collections.Generic;
using System.Text;

namespace FluentApi__1_1_.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = "Some title";
        public string Author { get; set; } = "Noauthor";

        public BookDetails? BookDetails { get; set; }

    }
}
