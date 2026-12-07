using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Assignment_Login_Security_Monitoring_System
{
    /// <summary>
    /// handles reading, validating and deserializing login data from the file
    /// </summary>
    public class LoadLoginData
    {
        /// <summary>
        /// gets or sets the file path for the login data
        /// </summary>
        public string filePath { get; set; }
        /// <summary>
        /// asks user for file path to load login data, validates file extension or json format, asks user to confirm loaded data, logs errors or confirmation using logger class
        /// </summary>
        /// <returns></returns>
        public List<LoginAttempts> LoadingLoginData()

        {
            try
            {

                Console.Write("Enter the file path for the login data (i.e. D:\\Documents\\Assignment\\loginData.txt ): ");
                filePath = Console.ReadLine();
                filePath = filePath?.Trim().Trim('"');
                if (string.IsNullOrWhiteSpace(filePath))
                {
                    throw new ArgumentException("File path can't be empty.");
                }
                string extension = Path.GetExtension(filePath);
                if (!extension.Equals(".json", StringComparison.OrdinalIgnoreCase) && !extension.Equals(".txt", StringComparison.OrdinalIgnoreCase))
                {
                    throw new FormatException("Invalid file format. Please provide a .json or .txt file.");
                }
                Console.WriteLine();
                JsonSerializerOptions options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                List<LoginAttempts> parsedData = JsonSerializer.Deserialize<List<LoginAttempts>>(File.ReadAllText(filePath), options);
                if (parsedData == null || parsedData.Count == 0)
                {
                    Logger.GetInstance().Log("No login data found in the file.");
                    Console.WriteLine("No login data found in file. Check the file and try again.");
                    Console.WriteLine();
                    return new List<LoginAttempts>();
                }
                List<LoginAttempts> validData = new List<LoginAttempts>();
                int skippedCount = 0;
                foreach (var item in parsedData)
                {
                    if (item == null || string.IsNullOrWhiteSpace(item.Date) || string.IsNullOrWhiteSpace(item.Username) || string.IsNullOrWhiteSpace(item.IPAddress) || string.IsNullOrWhiteSpace(item.Time)|| !DateTime.TryParse(item.Date, out _) || !DateTime.TryParse(item.Time, out _))
                    {
                        
                        skippedCount++;
                        continue;
                    }
                    validData.Add(item);
                }

                if (skippedCount > 0)
                {
                    Logger.GetInstance().Log($"Skipped {skippedCount} invalid login attempts because of missing or invalid fields.");
                    Console.WriteLine($"Skipped {skippedCount} invalid login attempts because of missing or invalid fields.");
                }
                if (validData.Count == 0)
                {
                    Logger.GetInstance().Log("No valid login data found in the file.");
                    Console.WriteLine("No valid login data found in file. Check the file and try again.");
                    Console.WriteLine();
                    return new List<LoginAttempts>();
                }

                foreach (var item in validData)
                {
                    Console.WriteLine(item.GetDetails());
                }
                Console.WriteLine();
                Console.WriteLine("\nIs this the correct login data? (y/n)\n");
                if (Console.ReadLine()?.Trim().ToLower() == "y")
                {
                    Logger.GetInstance().Log("Login data confirmed.");
                    Console.WriteLine();
                    return validData;

                }
                else
                {
                    Logger.GetInstance().Log("Login data invalid. Check the file path and try again.");
                }

                return new List<LoginAttempts>();
            }
            catch (FileNotFoundException)
            {
                Logger.GetInstance().Log("Exception detected, File not found.");
                Console.WriteLine("Check the file path and try again.");
                Console.WriteLine();
                return new List<LoginAttempts>();

            }
            catch (FormatException)
            {
                Logger.GetInstance().Log("Exception detected, wrong format type");
                Console.WriteLine("Invalid file format. Please check the file and try again.");
                Console.WriteLine();
                return new List<LoginAttempts>();

            }
            catch (ArgumentException)
            {
                Logger.GetInstance().Log("Exception detected, You haven't entered anything");
                Console.WriteLine("Check the file path and try again.");
                Console.WriteLine();
                return new List<LoginAttempts>();
            }
            catch (JsonException)
            {
                Logger.GetInstance().Log("Exception detected, Json file is not formatted correctly.");
                Console.WriteLine("Check the file path and try again.");
                Console.WriteLine();
                return new List<LoginAttempts>();
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Log($"Exception detected: {ex.Message}");
                Console.WriteLine("An unexpected error occurred. Please check the file path and try again.");
                Console.WriteLine();
                return new List<LoginAttempts>();
            }
        }
    }

}
