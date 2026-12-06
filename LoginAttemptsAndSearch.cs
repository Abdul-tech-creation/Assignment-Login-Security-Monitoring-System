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
    /// <summary>
    /// 
    /// </summary>
    public class SecurityLog
    {
        /// <summary>
        /// 
        /// </summary>
        public string Date { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Time { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string IPAddress { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public virtual string GetDetails()
        {
            return ($"Date: {Date}, Time: {Time}, IP Address: {IPAddress}");
        }

    }
    /// <summary>
    /// 
    /// </summary>
    public class LoginAttempts : SecurityLog, IComparable<LoginAttempts>
    {
        /// <summary>
        /// 
        /// </summary>
        public string Username { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public bool Status { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetDetails()
        {
            return ($"Date: {Date}, Time: {Time}, IP Address: {IPAddress}, Username: {Username}, Status: {Status}");
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public int CompareTo(LoginAttempts other)
        {
            if (other == null) return 1;
            return string.Compare(this.Username, other.Username, StringComparison.OrdinalIgnoreCase);
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class SearchLoginIPaddressUsername
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="loginAttempts"></param>
        /// <param name="username"></param>
        /// <param name="ipAddress"></param>
        /// <returns></returns>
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="loginAttempts"></param>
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


