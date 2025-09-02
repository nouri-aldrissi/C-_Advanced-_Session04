using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal class Employee : IComparable<Employee>
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Salary { get; set; }
        public Employee(int id, string? name, decimal salary)
        {
            Id = id;
            Name = name;
            Salary = salary;
        }
        public override string ToString()
        {
            return $"Id = {Id}, Name = {Name}, Salary = {Salary:c}";
        }

        public override bool Equals(object? obj)
        {
            Employee employee = obj as Employee;
            if (employee == null) return false;
            return this.Id == employee.Id  && this.Name == employee.Name && this.Salary == employee.Salary;

        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Salary);
        }

       

        public int CompareTo(Employee? other)
        {
            if (other == null) return 1;
            return this.Id.CompareTo(other.Id);

        }
    }
}
