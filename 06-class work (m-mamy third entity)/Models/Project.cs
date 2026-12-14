using System;
using System.Collections.Generic;
using System.Text;

namespace _06_class_work__m_mamy_third_entity_.Models
{
    internal class Project
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; } // string? - EF буде розуміти, що колонку потрібно зробити НЕ обов'язковою ( null)

        public List<EmployeeProject> EmployeeProjects { get; set; } = new List<EmployeeProject>();
    }
}
