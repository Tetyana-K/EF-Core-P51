using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FluentApi__1_1_.Models
{
    public class BookDetails
    {
        //[Key, ForeignKey(nameof(Book))]
        public int BookId { get; set; }
        public int Pages { get; set; }
        public int Year { get; set; }
        public bool IsHardCover { get; set;}

        public Book? Book { get; set; } 
    }
}