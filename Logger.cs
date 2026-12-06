using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Login_Security_Monitoring_System
{

    /// <summary>
    /// implements single design pattern to log messages to a file named log.txt and to the console, with timestamp
    /// </summary>
    public class Logger
        {
            private static Logger instance;
            private static string logFile = "logs.txt";
            private Logger() { }
        /// <summary>
        /// returns the single active instance of logger class
        /// </summary>
        /// <returns></returns>
            public static Logger GetInstance()
            {
                if (instance == null)
                    instance = new Logger();
                return instance;
            }
        /// <summary>
        /// formats the log message with time stamp and appends it to log.txt and console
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
