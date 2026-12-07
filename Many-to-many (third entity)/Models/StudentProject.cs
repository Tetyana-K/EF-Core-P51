using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Many_to_many__third_entity_.Models
{
    [PrimaryKey(nameof(StudentId), nameof(ProjectId))]
    internal class StudentProject
    {
        public int StudentId { get; set; }
        public int ProjectId { get; set; }
        public int? Grade { get; set; }
        public string? Role { get; set; }

        public Student? Student { get; set; }
        public Project? Project { get; set; }
    }
}
