using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace _02_Migrations.Models
{
    internal class City
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } //= "Noname";
        public int? Population { get; set; }
        //public string Country { get; set; } = "Noname";

        public Country? Country { get; set; }
    }
}
