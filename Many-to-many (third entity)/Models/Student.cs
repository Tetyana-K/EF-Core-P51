using System;
using System.Collections.Generic;
using System.Text;

namespace Many_to_many__third_entity_.Models
{
    
    internal class Student
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Group { get; set; } = "CS";
        public ICollection<StudentProject> StudentProjects { get; set; } = new List<StudentProject>();

    }
}
