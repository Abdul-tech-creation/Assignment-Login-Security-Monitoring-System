using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;
using System.Security.Cryptography.X509Certificates;
using System.Runtime.InteropServices;
using System.Runtime.ExceptionServices;

namespace Assignment_Login_Security_Monitoring_System
{
    internal class LoadLoginData
    {
        public string filePath { get; set; }
        public List<LoginAttempts> LoadingLoginData()
        
        {
            try
            {
                
                Console.WriteLine("Enter the file path for the login data (i.e. D:\\Documents\\Assignment\\loginData.txt ): ");
                Console.WriteLine();
                filePath = Console.ReadLine();
                Console.WriteLine();
                List<LoginAttempts> parsedData = JsonSerializer.Deserialize<List<LoginAttempts>>(File.ReadAllText(filePath));


                foreach (var item in parsedData)
                {
                    Console.WriteLine(item.GetDetails());
                }
                Console.WriteLine();
                Console.WriteLine("Is this the correct login data? (y/n)");
            if (Console.ReadLine().ToLower() == "y")
            {
                    Console.Clear();
                    Logger.GetInstance().Log("Login data confirmed.");
                    Console.WriteLine();
                    return parsedData;

                }
            else 
            {
                    Logger.GetInstance().Log("Login data invalid. Check the file path and try again.");
            }

            return new List<LoginAttempts>();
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
            catch (ArgumentException)
            {
                Console.Clear();
                Logger.GetInstance().Log("Exception detected, You haven't entered anything");
                Console.WriteLine("Check the file path and try again.");
                Console.WriteLine();
                Menu menu = new Menu();
                menu.DisplayFullMenu();
                menu.userInput();
                return null;
            }
            catch(JsonException)
            {
                Console.Clear();
                Logger.GetInstance().Log("Exception detected, Json file is not formatted correctly.");
                Console.WriteLine("Check the file path and try again.");
                Console.WriteLine();
                Menu menu = new Menu();
                menu.DisplayFullMenu();
                menu.userInput();
                return null;
            }
            catch (Exception ex)
            {
                Console.Clear();
                Logger.GetInstance().Log($"Exception detected: {ex.Message}");
                Console.WriteLine("An unexpected error occurred. Please check the file path and try again.");
                Console.WriteLine();
                Menu menu = new Menu();
                menu.DisplayFullMenu();
                menu.userInput();
                return null;
            }
        }
    }

}
