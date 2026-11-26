using System;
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
    public class searchLoginAttempts : SecurityLog
    {
        public string Username { get; set; }
        public bool Status { get; set; }
        public override string GetDetails()
        {
            return ($"Date: {Date}, Time: {Time}, IP Address: {IPAddress},Username: {Username}, Status: {Status}");
        }
    }

}

