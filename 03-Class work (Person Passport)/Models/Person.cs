using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace _03_Class_work__Person_Passport_.Models
{
    internal class Person
    {
        [Key]
        public int Id { get; set; } // первинний ключ, який унікально ідентифікує кожну особу (Person)
        public string FisrtName { get; set; }
        public string Lastname { get; set; }
        public DateOnly BirthDate { get; set; }

        public Passport? Passport { get; set; } // навігаційна властивість, яка дозволяє отримати доступ до паспорта (Passport) власника (Person)
    }
}
