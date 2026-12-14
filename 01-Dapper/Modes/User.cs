using System;
using System.Collections.Generic;
using System.Text;

namespace _01_Dapper.Modes
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = String.Empty;
        public string Email { get; set; } = String.Empty;
        public string Password { get; set; } = String.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int Rate { get; set; } = 0;
    }
}
