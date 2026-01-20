using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace Smart_Task___Employee_Management_System
{
    internal class DataStore
    {
        public static List<Employee> Employees = new List<Employee>();
        public static List<TaskOperations> Tasks = new List<TaskOperations>();
        private static string empFile = "employees.json";
        private static string taskFile = "tasks.json";
        public static void Load()
        {
            if (File.Exists(empFile))
            {
                string empJson = File.ReadAllText(empFile);
                Employees = JsonSerializer.Deserialize<List<Employee>>(empJson);
            }
            if (File.Exists(taskFile))
            {
                string taskJson = File.ReadAllText(taskFile);
                Tasks = JsonSerializer.Deserialize<List<TaskOperations>>(taskJson);
            }
        }
        public static void Save()
        {
            string empJson = JsonSerializer.Serialize(Employees);
            File.WriteAllText(empFile, empJson);
            string taskJson = JsonSerializer.Serialize(Tasks);
            File.WriteAllText(taskFile, taskJson);
        }
    }
}
