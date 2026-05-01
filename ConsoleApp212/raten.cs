using System;
using res_user;
using System.IO;


namespace ConsoleApp212
{
     class Report : User
    {
        public Report(string username, string password) : base(username, password)
        {
        }
        public override string GetRole()
        {
            return "Report";
        }

        public override void ShowMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- Employee Menu ---");
                Console.WriteLine("1. show Bills");
                Console.WriteLine("2. Logout");
                Console.Write("Enter your choice: ");
                string cood = Console.ReadLine();   
                switch (cood)
                {
                    case "1":
                        rsev();
                        break;

                      
                    case "2":
                        Console.WriteLine("Logging out...");
                        return;
                    default:
                        Console.WriteLine("Invalid choice, please try again.");
                        break;
                }

            }
        }
        public void rsev ()
        {
            string file = File.ReadAllText("zzzzz.txt");
            Console.WriteLine(file);
            
        }
    }
}
