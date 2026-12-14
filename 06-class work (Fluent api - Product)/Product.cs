using System;
using System.Collections.Generic;
using System.Text;

namespace _06_class_work__Fluent_api___Product_
{
    internal class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Quantity { get; set; }
        public bool IsOnSale { get; set; } 
    }
}
