using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Login_Security_Monitoring_System
{
    /// <summary>
    /// 
    /// </summary>
    public interface ISecurityCommand
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="loginAttempts"></param>
        /// <returns></returns>
        List<string> Evaluate(List<LoginAttempts> loginAttempts);
    }
    /// <summary>
    /// 
    /// </summary>
    public class AnalyseLoginActivity
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="loginAttempts"></param>
        /// <returns></returns>
        public List<string> ExecuteAnalysis(List<LoginAttempts> loginAttempts)
        {
            if (loginAttempts == null || loginAttempts.Count == 0)
            {
                Console.WriteLine("No login data available for analysis. Please first load the data.");
                return new List<String>();
            }
            else
            {
                List<string> findings = AnalyseData(loginAttempts);
                Console.WriteLine();
                if (findings.Count == 0)
                {
                    Console.WriteLine("Analysis complete. Found " + findings.Count + " suspicious activities." );
                }
                else
                {
                    Console.WriteLine("Analysis complete. Found " + findings.Count + " suspicious activities. Select Option 5 to view reports.");
                }
                return findings;
            }
        }
        private List<ISecurityCommand> securityCommands;
        /// <summary>
        /// 
        /// </summary>
        public AnalyseLoginActivity()
        {
            securityCommands = new List<ISecurityCommand>
            {
                new CommonIpAttemptsCommandfromDifferentUsernames(),
                new FailedLoginAttemptsCommand(),
                new SuccessfulAfterFailedAttemptCommand(),
                new MultipleIPAddressesFromSameUsernameCommand(),
                new HighFailedAttemptsCommand()
            };
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="loginAttempts"></param>
        /// <returns></returns>
        public List<string> AnalyseData(List<LoginAttempts> loginAttempts)
        {
            List<string> results = new List<string>();
            foreach (var command in securityCommands)
            {
                var commandResults = command.Evaluate(loginAttempts);
                results.AddRange(commandResults);
                Logger.GetInstance().Log($"Executed {command.GetType().Name} and found {commandResults.Count} issues.");
            }
            return results;
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class CommonIpAttemptsCommandfromDifferentUsernames : ISecurityCommand
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="loginAttempts"></param>
        /// <returns></returns>
        public List<string> Evaluate(List<LoginAttempts> loginAttempts)
        {
            List<string> findings = new List<string>();
            Dictionary<string,HashSet<string>> IPaddress = new Dictionary<string, HashSet<string>>();
            foreach (var attempts in loginAttempts)
            {
                if (!IPaddress.ContainsKey(attempts.IPAddress))
                    IPaddress[attempts.IPAddress] = new HashSet<string>();
                IPaddress[attempts.IPAddress].Add(attempts.Username);
            }
            foreach (var entry in IPaddress)
            {
                if (entry.Value.Count >= 3)
                    findings.Add($"IP address {entry.Key} has been used by {entry.Value.Count} different users (3 or more users, this is suspicious).");
            }
            return findings;
        }
    }

    /// <summary>
    /// 
    /// </summary>
public class HighFailedAttemptsCommand : ISecurityCommand
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="loginAttempts"></param>
        /// <returns></returns>
        public List<string> Evaluate(List<LoginAttempts> loginAttempts)
        {
            List<string> findings = new List<string>();
            Dictionary<string, int> ipAttemptsCount = new Dictionary<string, int>();
            foreach (var attempt in loginAttempts)
                {
                    if (string.IsNullOrWhiteSpace(attempt.IPAddress))
                        continue;
                    if (ipAttemptsCount.ContainsKey(attempt.IPAddress))
                        ipAttemptsCount[attempt.IPAddress]++;
                    else
                        ipAttemptsCount[attempt.IPAddress] = 1;
                }
            foreach (var entry in ipAttemptsCount)
                if (entry.Value > 10)
                    findings.Add($"IP address {entry.Key} has {entry.Value} login attempts. (exceeds threshold of 10)");
            return findings;
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class FailedLoginAttemptsCommand : ISecurityCommand
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="loginAttempts"></param>
        /// <returns></returns>
        public List<string> Evaluate(List<LoginAttempts> loginAttempts)
        {
            List<string> attempts = new List<string>();
            Dictionary<string, int> failedAttemptsCount = new Dictionary<string, int>();
            foreach (var attempt in loginAttempts)
                if (!attempt.Status)
                {
                    if (failedAttemptsCount.ContainsKey(attempt.Username))
                        failedAttemptsCount[attempt.Username]++;
                    else
                        failedAttemptsCount[attempt.Username] = 1;
                }
            foreach (var entry in failedAttemptsCount)
                if (entry.Value >= 3)
                    attempts.Add($"User {entry.Key} has {entry.Value} failed login attempts.");
            return attempts;
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class SuccessfulAfterFailedAttemptCommand : ISecurityCommand
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="loginAttempts"></param>
        /// <returns></returns>
        public List<string> Evaluate(List<LoginAttempts> loginAttempts)
        {
            List<string> findings = new List<string>();
            Dictionary<string, int> consecutiveFails = new Dictionary<string, int>();
            foreach (var attempt in loginAttempts)
            {
                if (!attempt.Status)
                {
                    if (consecutiveFails.ContainsKey(attempt.Username))
                        consecutiveFails[attempt.Username]++;
                    else
                        consecutiveFails[attempt.Username] = 1;
                }
                else
                {
                    if (consecutiveFails.ContainsKey(attempt.Username) && consecutiveFails[attempt.Username] >= 3)
                    {
                        findings.Add($"User {attempt.Username} had {consecutiveFails[attempt.Username]} failed attempts followed by a successful login.");
                    }
                    consecutiveFails[attempt.Username] = 0;
                }
            }
            return findings;
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class MultipleIPAddressesFromSameUsernameCommand : ISecurityCommand
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="loginAttempts"></param>
        /// <returns></returns>
        public List<string> Evaluate(List<LoginAttempts> loginAttempts)
        {
            List<string> findings = new List<string>();
            Dictionary<string, HashSet<string>> userIPs = new Dictionary<string, HashSet<string>>();
            foreach (var attempt in loginAttempts)
            {
                if (!userIPs.ContainsKey(attempt.Username))
                    userIPs[attempt.Username] = new HashSet<string>();
                userIPs[attempt.Username].Add(attempt.IPAddress);
            }
            foreach (var entry in userIPs)
            {
                if (entry.Value.Count > 1)
                    findings.Add($"User {entry.Key} has logged in from multiple IP addresses: {string.Join(", ", entry.Value)}");
            }
            return findings;
        }
    }
}
