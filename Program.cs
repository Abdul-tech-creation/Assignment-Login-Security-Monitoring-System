using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Assignment_Login_Security_Monitoring_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Menu menu = new Menu();
            new List<LoginAttempts>();

            while (true)
            {
                Console.Clear();
                menu.DisplayPartOfMenu();
                menu.DisplayFullMenu();
                menu.userInput();
                Console.WriteLine("\nPress Enter to return to the menu...");
                Console.ReadLine();



            }


        }
    }
}    



