using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace _03_Class_work__Person_Passport_.Models
{
    //[Table("Documents")]
    [Index(nameof(SerialNumber), IsUnique = true)]
    internal class Passport
    {
        
        [MaxLength(20)]
        public string SerialNumber { get; set; }
        public DateOnly IssueDate { get; set; }
        public DateOnly ExpireDate { get; set; }

        [Key, ForeignKey("Person")] // вказуємо, що властивість PersonId є первинним ключем (Key) та зовнішнім ключем (ForeignKey),
                                    // який пов'язує паспорт (Passport) з власником (Person)
        public int PersonId { get; set; } // зовнішній ключ, який вказує на власника паспорта (Person)
        public Person ? Person { get; set; } // навігаційна властивість, яка дозволяє отримати доступ до власника паспорта (Person)
    }
}
