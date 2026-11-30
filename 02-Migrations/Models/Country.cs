using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace _02_Migrations.Models
{
    internal class Country
    {
        [Key, ForeignKey("Capital")]
        public int Id { get; set; }
        public string Name { get; set; } = "Noname";
        public City? Capital { get; set; }
    }
}
