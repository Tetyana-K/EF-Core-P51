using System;
using System.Collections.Generic;
using System.Text;

namespace Many_to_many.Models
{
    internal class Student
    { 
        public int Id { get; set; }
        public  required string Name { get; set; } // required - означає, що властивість Name є обов'язковою для заповнення (не може бути null)
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
