using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Login_Security_Monitoring_System
{
    public class SecurityLog
    {
        public string Date { get; set; }
        public string Time { get; set; }
        public string IPAddress { get; set; }
        public virtual string GetDetails()
        {
            return ($"Date: {Date}, Time: {Time}, IP Address: {IPAddress}");
        }

    }
    public class LoginAttempts : SecurityLog, IComparable<LoginAttempts>
    {
        
        public string Username { get; set; }
        public bool Status { get; set; }
        public override string GetDetails()
        {
            return ($"Date: {Date}, Time: {Time}, IP Address: {IPAddress}, Username: {Username}, Status: {Status}");
        }
        public int CompareTo(LoginAttempts other)
        {
            if (other == null) return 1;
            return string.Compare(this.Username, other.Username, StringComparison.OrdinalIgnoreCase);
        }
    }
    public class SearchLoginIPaddressUsername
    {
        public List<LoginAttempts> SearchByUsername(IEnumerable<LoginAttempts> loginAttempts, string username, string ipAddress)

        {

            List<LoginAttempts> results = new List<LoginAttempts>();
            foreach (var attempt in loginAttempts)
            {
                bool matchUsername = string.IsNullOrEmpty(username) || string.Equals(attempt.Username, username, StringComparison.OrdinalIgnoreCase);
                bool matchIPAddress = string.IsNullOrEmpty(ipAddress) || string.Equals(attempt.IPAddress, ipAddress, StringComparison.OrdinalIgnoreCase);
                if ((!string.IsNullOrEmpty(username) || !string.IsNullOrEmpty(ipAddress)) && matchUsername && matchIPAddress)
                {
                    results.Add(attempt);
                }
            }

            if (results.Count > 0)
            {
                Logger.GetInstance().Log($"Search Results for username: {username} and IP address: {ipAddress} found {results.Count} matching records.");
            }
            else
            {
                Logger.GetInstance().Log($"Search Results for username: {username} and IP address: {ipAddress} found no matching records.");
            }

            return results;
        }

        public void ExecuteSearch(IEnumerable<LoginAttempts> loginAttempts)
        {
            if (loginAttempts == null || !loginAttempts.Any())
            {
                Console.WriteLine("No login data available for search. Please first load the data.");
                return;
            }
            Console.Write("Enter Username (Press enter to skip): ");
            string username = Console.ReadLine()?.Trim();
            Console.Write("Enter IP Address (Press enter to skip): ");
            string ipAddress = Console.ReadLine()?.Trim();
            Console.WriteLine();


            List<LoginAttempts> results = SearchByUsername(loginAttempts, username, ipAddress);
            Console.WriteLine();
            if (results.Count > 0)
            {
                foreach (var attempt in results)
                {
                    Console.WriteLine(attempt.GetDetails());
                }
            }
            else
            {
                Console.WriteLine("No matching records found.");
            }
            
        }
    }
}


