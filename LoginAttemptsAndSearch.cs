using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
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
    public class LoginAttempts : SecurityLog
    {
        public string Username { get; set; }
        public bool Status { get; set; }
        public override string GetDetails()
        {
            return ($"Date: {Date}, Time: {Time}, IP Address: {IPAddress},Username: {Username}, Status: {Status}");
        }
    }
    public class SearchLoginAttempts
    {
        public List<LoginAttempts> SearchByUsername(IEnumerable<LoginAttempts> loginAttempts, string username)

        {

            List<LoginAttempts> results = new List<LoginAttempts>();
            foreach (var attempt in loginAttempts)
            {
                if (attempt.Username == username)

                {
                    results.Add(attempt);
                }
            }
            return results;
        }
    }
}


