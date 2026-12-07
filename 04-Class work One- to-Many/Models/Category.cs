using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace _04_Class_work_One__to_Many.Models
{
    internal class Category
    {
        public int Id { get; set; }
        
        [Required] // обов'язкове поле (на рівні таблиці) 
        public required string Name { get; set; } // required = для C# означає, що при створенні об'єкта ми повинні задати властивість Name
        public string? Description { get; set; } // string? - не обов'язкове поле у таблиці

        public List<Product> Products { get; set; } = new List<Product>(); // навігаційна властивість, одна категорія має багато товарів
    }
}
