using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace One_To_Many.Models
{
    [Index(nameof(Name), IsUnique = true)] // створюємо унікальний індекс на властивість Name, щоб уникнути дублювання назв категорій на рівні БД
    // якщо спробувати додати категорію з назвою, яка вже існує, то буде згенеровано виняток DbUpdateException

    internal class Category
    {
        public int Id { get; set; }
        [MaxLength(50)]
        public string Name { get; set; } = "Noname";
        public List<Product> Products { get; set; } = new List<Product>(); // навігаційна властивість для зв'язку з продуктами
    }
}
