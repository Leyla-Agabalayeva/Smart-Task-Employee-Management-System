using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Task___Employee_Management_System
{
    internal class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public Position Position { get; set; }
        public int Salary { get; set; }
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; } = true;

    }
}
