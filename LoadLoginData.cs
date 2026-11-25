using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Runtime.InteropServices;

namespace Assignment_Login_Security_Monitoring_System
{
    internal class LoadLoginData
    {
        public string filePath { get; set; }
        public string LoadingLoginData()
        
        {
            try
            {
                
                Console.WriteLine("Enter the file path for the login data (i.e. D:\\Documents\\Assignment\\loginData.txt ): ");
                Console.WriteLine();
                filePath = Console.ReadLine();
                Console.WriteLine();
                string loginData = File.ReadAllText(filePath);
            

            Console.WriteLine(loginData);
                Console.WriteLine();
                Console.WriteLine("Is this the correct login data? (y/n)");
            if (Console.ReadLine() == "y")
            {
                    Console.Clear();
                    Logger.GetInstance().Log("Login data confirmed.");
                    Console.WriteLine();
                    Menu menu = new Menu();
                    menu.DisplayPartOfMenu();
                    menu.DisplayFullMenu();
                    menu.userInput();
                    
                }
            else 
            {
                    Logger.GetInstance().Log("Login data invalid. Check the file path and try again.");
            }

            return LoadingLoginData();
            }
            catch (FileNotFoundException)
            {
                Console.Clear();
                Logger.GetInstance().Log("Exception detected, File not found.");
                Console.WriteLine("Check the file path and try again.");
                Console.WriteLine();
                Menu menu = new Menu();
                menu.DisplayFullMenu();
                menu.userInput();
                return null;

            }
            catch (FormatException)
            {
                Console.Clear();
                Logger.GetInstance().Log("Exception detected, wrong format type");
                Console.WriteLine();
                Menu menu = new Menu();
                menu.DisplayFullMenu();
                menu.userInput();
                return null;

            }

        }
    }

}
