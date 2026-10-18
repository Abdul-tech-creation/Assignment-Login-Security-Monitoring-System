using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Login_Security_Monitoring_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Menu menu = new Menu();
            menu.DisplayPartOfMenu();
            menu.DisplayFullMenu();

            switch (Console.ReadLine())
            {
                case "1":
                    Console.WriteLine("You selected option 1: Load Login Data");
                    // Call the method to load login data here
                    break;
                case "2":
                    Console.WriteLine("You selected option 2: Analyse Login activity");
                    // Call the method to analyse login activity here
                    break;
                case "3":
                    Console.WriteLine("You selected option 3: Search Login Attempts");
                    // Call the method to search login attempts here
                    break;
                case "4":
                    Console.WriteLine("You selected option 4: Sort data");
                    // Call the method to sort data here
                    break;
                case "5":
                    Console.WriteLine("You selected option 5: View Security Reports");
                    // Call the method to view security reports here
                    break;
                case "6":
                    Console.WriteLine("Exiting the program...");
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }

        }

    }

        
    }
    



