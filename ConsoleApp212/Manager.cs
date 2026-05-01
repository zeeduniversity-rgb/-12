using System;
using res_user;

namespace ConsoleApp212
{
    class Manager : User // هون كلاس المدير ولكن لديه شروط لكتابة 
    {
        private Employee[] employees;
        private Report[] report;
        private int employeeCount;

        public Manager(string username, string password) : base(username,  password)
        {
            employees = new Employee[3];
            report = new Report[3];
            employeeCount = 0;
        }

        public override string GetRole()   // هون لا يرحب باسم اذا كان امدير
        {
            return "Manager";
        }

        public override void ShowMenu()  // / هون خيرات المديرد 
        {
            while (true)
            {
                Console.WriteLine("\n--- Manager Menu ---");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. Add Report");
                Console.WriteLine("3. Logout");
                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    AddEmployee();
                }
                else if (choice == "2")
                {
                    AddReport();
                }
                else if (choice == "3")
                {
                    Console.WriteLine("Logging out...");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid choice, please try again.");
                }
            }
        }
        private void AddReport()
        {
            if (employeeCount >= report  .Length)
            {
                Console.WriteLine("Cannot add more report. The system is full.");
                return;
            }
            Console.Write("Enter new report username: ");
            string username = Console.ReadLine();
            Console.Write("Enter new report password: ");
            string password = Console.ReadLine();

            if (Findreport(username) != null)
            {
                Console.WriteLine("An report with this username already exists.");
                return;
            }
            report[employeeCount] = new Report(username, password);
            employeeCount++;
            Console.WriteLine("Employee added successfully.");



        }

        private void AddEmployee()   // هون اضافة الموظف 
        {
            if (employeeCount >= employees.Length)
            {
                Console.WriteLine("Cannot add more employees. The system is full.");
                return;
            }

            Console.Write("Enter new employee username: ");
            string username = Console.ReadLine();
            Console.Write("Enter new employee password: ");
            string password = Console.ReadLine();

            if (FindEmployee(username) != null)
            {
                Console.WriteLine("An employee with this username already exists.");
                return;
            }

            employees[employeeCount] = new Employee(username, password);
            employeeCount++;
            Console.WriteLine("Employee added successfully.");
        }

        public Employee FindEmployee(string username)
        {
            for (int i = 0; i < employeeCount; i++)
            {
                if (employees[i].Username == username)
                {
                    return employees[i];
                }
            }
            return null;
        }
        public Report Findreport(string username)
        {
            for (int i = 0; i < employeeCount; i++)
            {
                if (report[i].Username == username)
                {
                    return report[i];
                }
            }
            return null;
        }
        public Report Findreport(string username, string password)
        {
            var emp = Findreport(username);

            if (emp != null && emp.Password == password)
            {
                return emp;
            }
            return null;
        }


        public Employee FindEmployee(string username, string password)
        {
            var emp = FindEmployee(username);

            if (emp != null && emp.Password == password)
            {
                return emp;
            }
            return null;
        }
    }
}
