using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Task___Employee_Management_System
{
    internal class TaskOperations
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int AssignedEmployeeId { get; set; }
        public DateTime Deadline { get; set; }
        public TaskStatus Status { get; set; }
    }
}
