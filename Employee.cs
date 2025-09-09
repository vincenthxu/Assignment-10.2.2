using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Assignment_10._2._2
{
    internal class Employee
    {
        public string Name { get; set; }
        public int Salary { get; set; }
        public int Age { get; set; }
        public override string ToString() => JsonSerializer.Serialize(this);
    }
}
