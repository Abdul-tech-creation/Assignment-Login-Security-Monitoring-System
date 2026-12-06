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
    /// Base class for security log's entry with date and time, ip address
    /// </summary>
    public class SecurityLog
    {
        /// <summary>
        /// gets or sets date of the login attempt
        /// </summary>
        public string Date { get; set; }
        /// <summary>
        /// gets or sets time of the login attempt
        /// </summary>
        public string Time { get; set; }
        /// <summary>
        /// gets or sets ip address of the login attempt
        /// </summary>
        public string IPAddress { get; set; }
        /// <summary>
        /// Returns the details for date, time and ipaddress in a formatted string
        /// </summary>
        /// <returns></returns>
        public virtual string GetDetails()
        {
            return ($"Date: {Date}, Time: {Time}, IP Address: {IPAddress}");
        }

    }
    /// <summary>
    /// Shows an individual user login attempts with date, time, username and boolean. by having security log as base class and inheriting from it, with alphebetical comparison by username
    /// </summary>
    public class LoginAttempts : SecurityLog, IComparable<LoginAttempts>
    {
        /// <summary>
        /// gets or sets username of the login attempt
        /// </summary>
        public string Username { get; set; }
        /// <summary>
        /// gets or sets status of the login attempt
        /// </summary>
        public bool Status { get; set; }
        /// <summary>
        /// returns the details after overriding the initial getdetails method from the base class adds username and status to the string
        /// </summary>
        /// <returns></returns>
        public override string GetDetails()
        {
            return ($"Date: {Date}, Time: {Time}, IP Address: {IPAddress}, Username: {Username}, Status: {Status}");
        }
        /// <summary>
        /// Compares this login attempt to another by username for aphabetical sorting while ignoring case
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
    /// Ignores inputted case and gives console search across the loaded data
    /// </summary>
    public class SearchLoginIPaddressUsername
    {
        /// <summary>
        /// filters login attempts by matching username or ip address, ignoring the case and returning count of matching records. Logging using singleton logger class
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
        /// Asks the user for either username or ip address or both to narrow down a search in the data/match and display the data searched for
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


