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
        public string loadLoginData()
        {
            try
            {
                Console.WriteLine("Enter the file path for the login data: ");
                filePath = Console.ReadLine();
                string loginData = File.ReadAllText(filePath);
            }

            Console.WriteLine(loginData);
            Console.WriteLine("Is this the correct login data? (y/n)");
            if (Console.ReadLine() == "y")
            {
                Console.WriteLine("Login data confirmed.");
                Console.WriteLine(loginData);
            }
            else if (Console.ReadLine() == "n")
            {
                Console.WriteLine("Login data invalid. Check the file path and try again.");
            }
            return null;

        }
    }

}
