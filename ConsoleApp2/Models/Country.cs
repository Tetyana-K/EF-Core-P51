using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConsoleApp2.Models
{
    // сутність "Країна"
    //[Table("Countries")]
    internal class Country
    {
        [Key]
        public int Id { get; set; }  // унікальний ідентифікатор країни, буде генеруватися автоматично, буде первинним ключем у базі даних
        //[Required]
        [MaxLength(40)]
        public string Name { get; set; } = "Noname";  // назва країни, буде обов'язковим полем у базі даних 
        public double? Area { get; set; }  // площа країни, буде необ'язковим полем у базі даних (double ?)

        public string Continent { get; set; } = "Unknown";  // континент, до якого належить країна
        //public int TempColumn { get; set; }  // тимчасовий стовпець, який буде видалено у наступних міграціях
    }
}
