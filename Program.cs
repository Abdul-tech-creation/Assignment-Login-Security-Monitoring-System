using System;

namespace Assignment_Login_Security_Monitoring_System
{
    /// <summary>
    /// starts continuous loop for the menu and user input, shows menu and uses methods from other classes
    /// </summary>
    public class Program
    {
        static void Main(string[] args)
        {
            Menu menu = new Menu();
            

            while (true)
            {
                Console.Clear();
                menu.DisplayPartOfMenu();
                menu.DisplayFullMenu();
                menu.HandleUserInput();
                Console.WriteLine("\nPress Enter to return to the menu...");
                Console.ReadLine();



            }


        }
    }
}    



