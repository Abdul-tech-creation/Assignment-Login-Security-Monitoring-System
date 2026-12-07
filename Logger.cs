using System;
using System.IO;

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
        /// formats the log message with time stamp and appends it to logs.txt and console
        /// </summary>
        /// <param name="message"></param>
        public void Log(string message)
        {
            string entry = "[LOG - " + DateTime.Now.ToString(" HH:mm:ss ") + "] " + message;
            Console.WriteLine();
            Console.WriteLine(entry);
            try
            {
                File.AppendAllText(logFile, entry + "\n");
            }
            catch (IOException)
            {
                Console.WriteLine("An error occurred while writing to the log file.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Access denied to the log file.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while logging: " + ex.Message);
            }
        }
    }
}
