using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;

namespace Assignment_Login_Security_Monitoring_System
{
    /// <summary>
    /// Displays suspicious activities and handles exporting login data to json file
    /// </summary>
    public class ViewSecurityReports
    {
        /// <summary>
        /// prints all security findings, logs the report view, exports the data to json file if user wants to 
        /// </summary>
        /// <param name="findings"></param>
        public void DisplayReport(List<string> findings)
        {
            if (findings.Count == 0)
            {
                Console.WriteLine("No Security findings available. Load login data first using Option 1 and then run analysis Option 2.");
                return;
            }
            else
            {
                Console.WriteLine("\nSuspicious Activities Report:\n");
                foreach (var finding in findings)
                {
                    Console.WriteLine(finding);
                }
                Console.WriteLine();
                Logger.GetInstance().Log("Displayed security report with " + findings.Count + " findings.");
                Console.Write("\n Do you want to export the report to JSON (y/n)?");
                string exportChoice = Console.ReadLine()?.Trim();
                if (exportChoice?.ToLower() == "y")
                {
                    try
                    {
                        string jsonReport = JsonSerializer.Serialize(findings, new JsonSerializerOptions { WriteIndented = true });
                        string filePath = Path.GetFullPath("SecurityReport.json");
                        File.WriteAllText("SecurityReport.json", jsonReport);
                        Console.WriteLine($"\nReport exported to SecurityReport.json at: {filePath}\n");
                        Logger.GetInstance().Log("Exported security report to SecurityReport.json");

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error exporting report: " + ex.Message);
                        Logger.GetInstance().Log("Error exporting security report: " + ex.Message);
                    }
                }
            }
        }
    }
}