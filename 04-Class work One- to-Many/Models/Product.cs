using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

using System.Text;

namespace _04_Class_work_One__to_Many.Models
{
    internal class Product
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        [ForeignKey("Category")]
        public int CategoryId { get; set; } // обов'язково будемо задавати категорію для товару (not null)

        public Category ? Category { get; set; }  // навігаційна властивість
    }
}
