using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EF_Core_P51.Models
{
    // клас моделі, який описує сутність (Entity) - таблицю в базі даних
    //[Table("Autos")] // атрибут, який вказує, що ця сутність буде збережена в таблиці з назвою "Autos"
                     // (якщо не вказати, EF Core створить таблицю з назвою класу)
    public class Car // по замовчуванню, EF Core створить таблицю з назвою
    {
        // Id - буде як первинний ключ, EF Core сам розпізнає (неявно)
        // Назва властивості, яку хочемо зробити первинним ключем  повинна бути Id або CarId (ClassNameId)
        
        public int Id { get; set; }
        //public int CarId { get; set; }
        
        //[Key] // атрибут, який явно  вказує, що ця властивість є первинним ключем
        //public int Number { get; set; }
        
        [MaxLength(40)] // атрибут, який обмежує довжину рядка до 40 символів, працює не тільки для рядків
        public string Brand { get; set; } = "Nobrand";
        public int Year { get; set; }

        [StringLength(20)] // атрибут, який обмежує довжину рядка до 20 символів
        //[Required]
        public string? Color { get; set; }

    }
}
