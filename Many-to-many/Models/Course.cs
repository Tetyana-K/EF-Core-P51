using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Many_to_many.Models
{
    [Index("Name", IsUnique = true)]
    internal class Course
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string Description { get; set; } = String.Empty;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
