using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace One_To_Many.Models
{
    internal class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "Noname product";
        public decimal Price { get; set; } = 0m;
        public int Quantity { get; set; } = 0;

        public decimal TotalPrice => Price * Quantity;

        [ForeignKey("Category")] // вказує, що властивість CategoryId є зовнішнім ключем для навігаційної властивості Category
        // можна не вказувати [ForeignKey("Category")], якщо назва властивоств відповідає конвенції (CategoryId для навігаційної властивості Category)
        public int CategoryId { get; set; } // зовнішній ключ для зв'язку з категорією
        //public int? CategoryId { get; set; } // зовнішній ключ для зв'язку з категорією, може бути null, якщо продукт не належить жодній категорії 
        public Category? Category { get; set; } // навігаційна властивість для зв'язку з категорією
    }
}
