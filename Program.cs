namespace Smart_Task___Employee_Management_System
{
    internal class Program
    {

        static void Main(string[] args)
        {
            DataStore.Load();


            while (true)
            {

                AutoLateCheck();
                Console.WriteLine("Smart Task & Employee Management System");
                Console.WriteLine("1. Employee Management");
                Console.WriteLine("2. Task Management");
                Console.WriteLine("3. Reports");
                Console.WriteLine("0. Exit");

                switch (Console.ReadLine())
                {
                    case "1": EmployeeMenu(); break;
                    case "2": TaskMenu(); break;
                    case "3": ReportsMenu(); break;
                    case "0": DataStore.Save(); return;
                }
            }

        }
        static void EmployeeMenu()
        {
            Console.WriteLine("Employee Management Menu");
            Console.WriteLine("1. Add Employee");
            Console.WriteLine("2. Update Employee");
            Console.WriteLine("3. Deactivate Employee");
            Console.WriteLine("4. Show All");
            Console.WriteLine("5.  Active Employees");
            Console.WriteLine("6 Inactive Employees");
            string choice = Console.ReadLine();
            if (choice == "1")
            {
                Employee emp = new Employee
                {
                    Id = DataStore.Employees.Count + 1
                };
                Console.Write("Full Name: ");
                emp.FullName = Console.ReadLine();
                Console.Write("Position (Manager/Developer/Tester/HR): ");
                emp.Position = Enum.Parse<Position>(Console.ReadLine());
                Console.Write("Salary: ");
                emp.Salary = int.Parse(Console.ReadLine());
                emp.HireDate = DateTime.Now;
                DataStore.Employees.Add(emp);
                Console.WriteLine("Employee added successfully.");
            }
            if (choice == "2")
            {
                Console.WriteLine("=== List of al employees ===");
                ShowAllEmployees();
                Console.Write("Employee Id: ");
                int id = int.Parse(Console.ReadLine());

                var emp = DataStore.Employees.FirstOrDefault(e => e.Id == id);
                if (emp == null)
                {
                    Console.WriteLine("Employee not found");
                    return;
                }
                Console.Write("New salary: ");
                emp.Salary = (int)double.Parse(Console.ReadLine());

                Console.WriteLine("Employee updated");
            }
            if (choice == "3")
            {
                Console.WriteLine("=== List of all employees ===");
                ShowAllEmployees();
                Console.Write("Employee Id: ");
                int id = int.Parse(Console.ReadLine());
                DataStore.Employees.First(x => x.Id == id).IsActive = false;
            }
            if (choice == "4")
            {
                foreach (var emp in DataStore.Employees)
                {
                    Console.WriteLine($"{emp.Id}. {emp.FullName} - {emp.Position} - {emp.Salary} - {(emp.IsActive ? "Active" : "Inactive")}");
                }
            }
            if (choice == "5")
            {
                var active = DataStore.Employees.Where(e => e.IsActive);
                foreach (var e in active)
                    Console.WriteLine($"{e.Id} {e.FullName}");
            }
            if (choice == "6")
            {
                var inactive = DataStore.Employees.Where(e => !e.IsActive);
                foreach (var e in inactive)
                    Console.WriteLine($"{e.Id} {e.FullName}");
            }
            else
            {
                return;
            }
        }
        static void TaskMenu()
        {
            Console.WriteLine("Task Management Menu");
            Console.WriteLine("1. Create Task");
            Console.WriteLine("2. Update Task Status");
            string choice = Console.ReadLine();
            if (choice == "1")
            {
                TaskOperations task = new TaskOperations
                {
                    Id = DataStore.Tasks.Count + 1
                };
                Console.Write("Title: ");
                task.Title = Console.ReadLine();
                Console.Write("Description: ");
                task.Description = Console.ReadLine();
                Console.Write("Assigned Employee Id: ");
                Console.WriteLine("=== List of all employees ===");
                ShowAllEmployees();
                task.AssignedEmployeeId = int.Parse(Console.ReadLine());
                Console.Write("Deadline (yyyy-MM-dd): ");
                task.Deadline = DateTime.Parse(Console.ReadLine());
                task.Status = TaskStatus.New;
                DataStore.Tasks.Add(task);
                Console.WriteLine("Task created successfully.");
            }
            if (choice == "2")
            {
                Console.WriteLine("=== List of all tasks ===");
                ActiveTasks();
                Console.Write("Task Id: ");
                int id = int.Parse(Console.ReadLine());
                var task = DataStore.Tasks.FirstOrDefault(t => t.Id == id);
                if (task == null)
                {
                    Console.WriteLine("Task not found");
                    return;
                }
                Console.Write("New Status (New/InProgress/Done/Late): ");
                task.Status = Enum.Parse<TaskStatus>(Console.ReadLine());
                Console.WriteLine("Task status updated.");
            }
        }
        static void ReportsMenu()
        {
            Console.WriteLine("1. Tasks done by each employee");
            Console.WriteLine("2. Overdue tasks");
            Console.WriteLine("3. Employee with most tasks");
            Console.WriteLine("4. Active tasks");


            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": TasksDoneByEmployee(); break;
                case "2": OverdueTasks(); break;
                case "3": EmployeeWithMostTasks(); break;
                case "4": ActiveTasks(); break;
            }

        }
        static void TasksDoneByEmployee()
        {
            foreach (var emp in DataStore.Employees)
            {
                int count = DataStore.Tasks
                    .Count(t => t.AssignedEmployeeId == emp.Id && t.Status == TaskStatus.Done);

                Console.WriteLine($"{emp.FullName}: {count} tasks done");
            }
        }
        static void OverdueTasks()
        {
            var lateTasks = DataStore.Tasks
                .Where(t => t.Status == TaskStatus.Late);

            if (!lateTasks.Any())
            {
                Console.WriteLine("No overdue tasks");
                return;
            }

            foreach (var t in lateTasks)
                Console.WriteLine($"{t.Title} | Deadline: {t.Deadline}");
        }
        static void EmployeeWithMostTasks()
        {
            var result = DataStore.Employees
                .Select(e => new
                {
                    Employee = e,
                    TaskCount = DataStore.Tasks.Count(t => t.AssignedEmployeeId == e.Id)
                })
                .OrderByDescending(x => x.TaskCount)
                .FirstOrDefault();

            if (result == null || result.TaskCount == 0)
            {
                Console.WriteLine("No tasks assigned");
                return;
            }

            Console.WriteLine($"Top employee: {result.Employee.FullName}");
            Console.WriteLine($"Tasks count: {result.TaskCount}");
        }

        static void ActiveTasks()
        {
            var activeTasks = DataStore.Tasks
                .Where(t => t.Status == TaskStatus.New || t.Status == TaskStatus.InProgress);

            if (!activeTasks.Any())
            {
                Console.WriteLine("No active tasks");
                return;
            }

            foreach (var t in activeTasks)
                Console.WriteLine($"{t.Title} | Status: {t.Status} | Deadline: {t.Deadline}");

        }
        static void AutoLateCheck()
        {
            foreach (var t in DataStore.Tasks)
                if (t.Deadline < DateTime.Now && t.Status != TaskStatus.Done)
                    t.Status = TaskStatus.Late;
        }
        static void ShowAllEmployees()
        {
            foreach (var e in DataStore.Employees)
                Console.WriteLine($"{e.Id} - {e.FullName}");
        }

    }
}
    

