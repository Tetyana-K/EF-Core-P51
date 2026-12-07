using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace _05_class_work__many_to_many_.Models
{
    internal class Student
    {
        public int Id { get; set; }
        
        //[Required] - для бази даних, EF Core зробить колонку обов'зковою (NOT NULL)
        public required string Name { get; set; } // required - для C#, компілятор не дозволить створити об'єкт без цього поля
        
        public required string Email { get; set; } // required - для C#, компілятор не дозволить створити об'єкт без цього поля

        public List<Course> Courses { get; set; } = new List<Course>(); // один студент може бути зарахований на багато курсів (many-to-many)
    }
}
