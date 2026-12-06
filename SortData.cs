using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Login_Security_Monitoring_System
{
    internal class SortData
    {
        
        public List<LoginAttempts> SortByUsername(List<LoginAttempts> loginAttempts)
        {
            if (loginAttempts == null || loginAttempts.Count == 0)
            {
                Console.WriteLine("No login data available. Please first load the data.");
                return new List<LoginAttempts>();
            }
            List<LoginAttempts> sorted = new List<LoginAttempts>(loginAttempts);
            for (int i = 0; i < sorted.Count - 1; i++)
            {
                for (int j = 0; j < sorted.Count - i - 1; j++)
                {
                    if (sorted[j].CompareTo(sorted[j + 1]) > 0)
                    {
                        LoginAttempts temp = sorted[j + 1];
                        sorted[j + 1] = sorted[j];
                        sorted[j] = temp;
                    }
                }
            }
            return sorted;
        }
        public void ExecuteSortByUsername(List<LoginAttempts> loginAttempts)
        {
            if (loginAttempts == null || loginAttempts.Count == 0)
            {
                Console.WriteLine("No login data available. Please first load the data.");
                return;
            }
            List<LoginAttempts> sorted = SortByUsername(loginAttempts);
            Console.WriteLine();
            if (sorted.Count > 0)
            {
                Logger.GetInstance().Log("Sorted by username");
                Console.WriteLine();
                foreach (var attempt in sorted)
                {
                    Console.WriteLine(attempt.GetDetails());
                }
            }
            else
            {
                Console.WriteLine("No login data available.");
            }
        }
    }
}
