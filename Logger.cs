using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Login_Security_Monitoring_System
{

    /// <summary>
    /// 
    /// </summary>
        public class Logger
        {
            private static Logger instance;
            private static string logFile = "logs.txt";
            private Logger() { }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
            public static Logger GetInstance()
            {
                if (instance == null)
                    instance = new Logger();
                return instance;
            }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
            public void Log(string message)
            {
                string entry = "[LOG - " + DateTime.Now.ToString(" HH:mm:ss ") + "] " + message;
            Console.WriteLine();
            Console.WriteLine(entry);
            File.AppendAllText(logFile, entry + "\n");
            }
        }
}
