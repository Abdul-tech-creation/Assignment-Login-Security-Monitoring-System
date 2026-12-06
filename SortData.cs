using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Login_Security_Monitoring_System
{
    /// <summary>
    /// Gives bubble sort routines for sorting data by username, date and time, ip address and failed attempts.
    /// </summary>

    public class SortData
    {
        /// <summary>
        /// list of login attempts to be sorted by username, using bubble sort algorithm
        /// </summary>
        /// <param name="loginAttempts"></param>
        /// <returns></returns>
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
        /// <summary>
        /// Tells the user to choose from the list of sorting options then calls the method to sort the data depending on chosen option.
        /// </summary>
        /// <param name="loginAttempts"></param>
        public void ExecuteSortByUsername(List<LoginAttempts> loginAttempts)
        {
            if (loginAttempts == null || loginAttempts.Count == 0)
            {
                Console.WriteLine("No login data available. Please first load the data.");
                return;
            }
            Console.WriteLine("Select sorting option: (1-4)");
            Console.WriteLine("1. Sort by username");
            Console.WriteLine("2. Sort by date and time");
            Console.WriteLine("3. Sort by IP address");
            Console.WriteLine("4. Sort by failed attempts");
            string userChoice = Console.ReadLine()?.Trim();
            List<LoginAttempts> sorted = new List<LoginAttempts>();
            switch (userChoice)
            {
                case "1":
                    sorted = SortByUsername(loginAttempts);
                    Logger.GetInstance().Log("Sorted by username");
                    Console.WriteLine("Data sorted by username.");
                    break;
                case "2":
                    sorted = SortByDateTime(loginAttempts);
                    Logger.GetInstance().Log("Sorted by date and time");
                    Console.WriteLine("Data sorted by date and time.");
                    break;
                case "3":
                    sorted = SortByIPAddress(loginAttempts);
                    Logger.GetInstance().Log("Sorted by IP address");
                    Console.WriteLine("Data sorted by IP address.");
                    break;
                case "4":
                    sorted = SortbyFailedAttempts(loginAttempts);
                    Logger.GetInstance().Log("Sorted by failed attempts");
                    Console.WriteLine("Data sorted by failed attempts.");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please select a valid sorting option.");
                    return;
            }

            Console.WriteLine();
            if (sorted.Count > 0)
            {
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
        /// <summary>
        /// Sorts login attempts by date and time, using bubble sort algorithm.
        /// </summary>
        /// <param name="loginAttempts"></param>
        /// <returns></returns>
        public List<LoginAttempts> SortByDateTime(List<LoginAttempts> loginAttempts)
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
                    DateTime.TryParse($"{sorted[j].Date} {sorted[j].Time}", out DateTime dateTime1);
                    DateTime.TryParse($"{sorted[j + 1].Date} {sorted[j + 1].Time}", out DateTime dateTime2);
                    if (dateTime1 > dateTime2)
                    {
                        LoginAttempts temp = sorted[j + 1];
                        sorted[j + 1] = sorted[j];
                        sorted[j] = temp;
                    }
                }
            }
            return sorted;
        }
        /// <summary>
        /// sorts login attempts by IP address, using bubble sort algorithm.
        /// </summary>
        /// <param name="loginAttempts"></param>
        /// <returns></returns>
        public List<LoginAttempts> SortByIPAddress(List<LoginAttempts> loginAttempts)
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
                    if (string.Compare(sorted[j].IPAddress, sorted[j + 1].IPAddress, StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        LoginAttempts temp = sorted[j + 1];
                        sorted[j + 1] = sorted[j];
                        sorted[j] = temp;
                    }
                }
            }
            return sorted;
        }
        /// <summary>
        /// sorts login attempts by failed attempts, using bubble sort algorithm.
        /// </summary>
        /// <param name="loginAttempts"></param>
        /// <returns></returns>
        public List<LoginAttempts> SortbyFailedAttempts(List<LoginAttempts> loginAttempts)
        {
            if (loginAttempts == null || loginAttempts.Count == 0)
            {
                Console.WriteLine("No login data available. Please first load the data.");
                return new List<LoginAttempts>();
            }

            Dictionary<string, int> ipAttemptsCount = new Dictionary<string, int>();
            foreach (var attempt in loginAttempts)
            {
                if (string.IsNullOrWhiteSpace(attempt.Username))
                    continue;
                if (!attempt.Status)
                {
                    if (ipAttemptsCount.ContainsKey(attempt.Username))
                        ipAttemptsCount[attempt.Username]++;
                    else
                        ipAttemptsCount[attempt.Username] = 1;
                }
            }
            List<LoginAttempts> sorted = new List<LoginAttempts>(loginAttempts);
            for (int i = 0; i < sorted.Count - 1; i++)
            {
                for (int j = 0; j < sorted.Count - i - 1; j++)
                {
                    ipAttemptsCount.TryGetValue(sorted[j].Username ?? "", out int count1);
                    ipAttemptsCount.TryGetValue(sorted[j + 1].Username ?? "", out int count2);
                    if (count1 < count2)

                    {
                        LoginAttempts temp = sorted[j + 1];
                        sorted[j + 1] = sorted[j];
                        sorted[j] = temp;
                    }
                }
            }
            return sorted;
        }
    }
}