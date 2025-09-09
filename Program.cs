using System.Net;

namespace Assignment_10._2._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new()
            {
                new() {Name="Abe",Salary=1000,Age=50},
                new() {Name="Bob",Salary=3000,Age=40},
                new() {Name="Cat",Salary=5000,Age=30},
                new() {Name="Dug",Salary=7000,Age=20},
                new() {Name="Eve",Salary=9000,Age=10},
            };

            employees.Where(e => e.Salary > 5000 && e.Age < 30)
                .ToList()
                .ForEach(Console.WriteLine);
        }
    }
}
