using System;
using System.Collections.Generic;
using System.Text;

namespace _05_class_work__many_to_many_.Models
{
    internal class Course
    {
        public int Id { get; set; }
        public required string Title { get; set; } 
        public string? Description { get; set; } // string?  - відповідне  поле у БД буде допускати NULL значення
        public List<Student> Students { get; set; } = new List<Student>(); // навігаційна властивість для звязку із студентами
    }
}
