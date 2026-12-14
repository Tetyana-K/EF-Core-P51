using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Many_to_many__third_entity_.Models
{
    [Index(nameof(Title), IsUnique = true)]
    internal class Project
    {
        public int Id { get; set; }
        
        [StringLength(40)]
        //[Column(TypeName = "char(40)")]
        public string Title { get; set; }

        public ICollection<StudentProject> StudentProjects { get; set; } = new List<StudentProject>();

    }
}
