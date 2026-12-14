using System;
using System.Collections.Generic;
using System.Text;

namespace Fluentapi_1_many_
{
    public  class Group
    {
        public required string Code { get; set; }
        public required string Name { get; set; }

        public List<Student> Students { get; set; } = new();
    }
}
