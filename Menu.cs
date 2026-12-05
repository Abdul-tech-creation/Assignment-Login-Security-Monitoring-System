 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Login_Security_Monitoring_System
{
    internal class Menu
    {
        public List<string> securityFindings = new List<string>();
        private List<LoginAttempts> loginAttempts = new List<LoginAttempts>();
        public void userInput()
        {
            Console.WriteLine("Enter your choice (1-6):");
            string userChoice = Console.ReadLine();
            try {
                switch (userChoice)
                {
                    case "1":
                        LoadLoginData loadLoginData = new LoadLoginData();
                        loginAttempts = loadLoginData.LoadingLoginData();
                        break;
                    case "2":
                        AnalyseLoginActivity analyseLoginActivity = new AnalyseLoginActivity();
                        securityFindings = analyseLoginActivity.ExecuteAnalysis(loginAttempts);
                        break;
                    case "3":
                        SearchLoginIPaddressUsername searchLoginIPaddressUsername = new SearchLoginIPaddressUsername();
                          searchLoginIPaddressUsername.ExecuteSearch(loginAttempts);
                          break;
                    case "4":
                          SortData sortData = new SortData();
                          sortData.ExecuteSortByUsername(loginAttempts);
                          break;
                    case "5":
                          ViewSecurityReports viewSecurityReports = new ViewSecurityReports();
                          viewSecurityReports.DisplayReport(securityFindings);
                          break;
                    case "6":
                        Console.WriteLine("Exiting the program...");
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
                catch (FormatException)
            {
                Console.Clear();
                Console.WriteLine("Exception detected, wrong format type");
                Console.WriteLine();
                Menu menu = new Menu();
                menu.DisplayFullMenu();
                menu.userInput();
            }
        }

        public void DisplayPartOfMenu()
        {
            Console.WriteLine( "=========================");
            Console.WriteLine("         Main Menu        ");
            Console.WriteLine( "=========================");
        }
        
        public void DisplayFullMenu()
        {
            Console.WriteLine("\n");
            Console.WriteLine("Choose one of the options:");
            Console.WriteLine("\n");
            Console.WriteLine("1. Load Login Data");
            Console.WriteLine("2. Analyse Login activity");
            Console.WriteLine("3. Search Login Attempts");
            Console.WriteLine("4. Sort data");
            Console.WriteLine("5. View Security Reports");
            Console.WriteLine("6. Exit");
            Console.WriteLine("\n");
        }

    }

}