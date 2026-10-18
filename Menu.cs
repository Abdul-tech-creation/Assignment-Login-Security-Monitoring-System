using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Login_Security_Monitoring_System
{
    internal class Menu
    { 
        public string menuline1 = "=========================";
        public string menuline2 = "       Main Menu         ";
        public string menuline3 = "=========================";
        
        public bool DisplayPartOfMenu()
        {
            Console.WriteLine(menuline1);
            Console.WriteLine(menuline2);
            Console.WriteLine(menuline3);
            return true;
        }
        public bool DisplayFullMenu()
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
            return true;
        }
    }

}