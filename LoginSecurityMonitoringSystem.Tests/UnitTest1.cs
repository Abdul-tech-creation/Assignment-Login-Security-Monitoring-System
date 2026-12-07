using Assignment_Login_Security_Monitoring_System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.ComTypes;

namespace LoginSecurityMonitoringSystem.Tests
{
    /// <summary>
    /// Verifies searching with username with lowercase input rick grimes matches Rick Grimes cases insensitively and returns 1 result
    /// </summary>
    [TestClass]
    public class UnitTest1
    {
        /// <summary>
        /// verifies searching with username with lowercase input rick grimes matches Rick Grimes cases insensitively and returns 1 result
        /// </summary>
        [TestMethod]
        public void TestMethod1()
        {
            List<LoginAttempts> loginAttempts = new List<LoginAttempts>
            {
                new LoginAttempts { Date = "2026-12-04", Time = "12:30:00", IPAddress = "192.168.1.1", Username = "Rick Grimes", Status = true }
            };
            SearchLoginIPaddressUsername search = new SearchLoginIPaddressUsername();

            List<LoginAttempts> result = search.SearchByUsername(loginAttempts, "rick grimes", "");

            Assert.AreEqual(1, result.Count);
        }
    }
    /// <summary>
    /// Verifies that searching from only ip address with an empty username returns result without throwing exceptions
    /// </summary>
    [TestClass]
    public class UnitTest2
    {
        /// <summary>
        /// Verifies that searching from only ip address with an empty username returns result without throwing exceptions
        /// </summary>
        [TestMethod]
        public void TestMethod2()
        {
            List<LoginAttempts> loginAttempts = new List<LoginAttempts>
            {
                new LoginAttempts { Date = "2026-12-04", Time = "12:30:00", IPAddress = "192.168.1.1", Username = "Rick Grimes", Status = true }
            };
            SearchLoginIPaddressUsername search = new SearchLoginIPaddressUsername();

            List<LoginAttempts> result = search.SearchByUsername(loginAttempts, "", "192.168.1.1");

            Assert.AreEqual(1, result.Count);
        }
    }
    /// <summary>
    /// Verifies that searching for a username not contained in list returns no results
    /// </summary>
    [TestClass]
    public class UnitTest3
    {
        /// <summary>
        /// Verifies that searching for a username not contained in list returns no results
        /// </summary>
        [TestMethod]
        public void TestMethod3()
        {
            List<LoginAttempts> loginAttempts = new List<LoginAttempts>
            {
                new LoginAttempts { Date = "2026-12-04", Time = "12:30:00", IPAddress = "192.168.1.1", Username = "Rick Grimes", Status = true }
            };
            SearchLoginIPaddressUsername search = new SearchLoginIPaddressUsername();

            List<LoginAttempts> result = search.SearchByUsername(loginAttempts, "Daryl Dixon", "");

            Assert.AreEqual(0, result.Count);
        }
    }
    /// <summary>
    /// Verifies that sort by username sorts the data alphabetically
    /// </summary>
    [TestClass]
    public class UnitTest4
    {
        /// <summary>
        /// Verifies that sort by username sorts the data alphabetically
        /// </summary>
        [TestMethod]
        public void TestMethod4()
        {
            List<LoginAttempts> loginAttempts = new List<LoginAttempts>
        {
                new LoginAttempts { Date = "2026-12-04", Time = "12:31:00", IPAddress = "192.168.1.1", Username = "Daryl Dixon", Status = true },
                new LoginAttempts { Date = "2026-12-04", Time = "12:32:00", IPAddress = "192.168.1.1", Username = "Shane Walsh", Status = true },
                new LoginAttempts { Date = "2026-12-04", Time = "12:33:00", IPAddress = "192.168.1.1", Username = "Carl Grimes", Status = true }
        };
            SortData sorter = new SortData();

            List<LoginAttempts> sorted = sorter.SortByUsername(loginAttempts);

            Assert.AreEqual("Carl Grimes", sorted[0].Username);
        }
    }
    /// <summary>
    /// Verifies that sort by failed attempts, sorts data by the amount of failed attempts, high to low
    /// </summary>
    [TestClass]
    public class UnitTest5
    {
        /// <summary>
        /// Verifies that sort by failed attempts, sorts data by the amount of failed attempts, high to low
        /// </summary>
        [TestMethod]
        public void TestMethod5()
        {
            List<LoginAttempts> loginAttempts = new List<LoginAttempts>
        {
                new LoginAttempts { Date = "2026-12-04", Time = "12:30:00", IPAddress = "192.168.1.1", Username = "Rick Grimes", Status = false },
                new LoginAttempts { Date = "2026-12-04", Time = "12:31:00", IPAddress = "192.168.1.1", Username = "Negan Smith", Status = false },
                new LoginAttempts { Date = "2026-12-04", Time = "12:32:00", IPAddress = "192.168.1.1", Username = "Negan Smith", Status = false },
                new LoginAttempts { Date = "2026-12-04", Time = "12:33:00", IPAddress = "192.168.1.1", Username = "Negan Smith", Status = false }
        };
            SortData sorter = new SortData();

            List<LoginAttempts> sorted = sorter.SortbyFailedAttempts(loginAttempts);

            Assert.AreEqual("Negan Smith", sorted[0].Username);
        }
    }
    /// <summary>
    /// Verifies that executeanalysis flags Rick Grimes for 3 or more failed login attempts
    /// </summary>
    [TestClass]
    public class UnitTest6
    {
        /// <summary>
        /// Verifies that executeanalysis flags Rick Grimes for 3 or more failed login attempts
        /// </summary>
        [TestMethod]
        public void TestMethod6()
        {
            List<LoginAttempts> loginAttempts = new List<LoginAttempts>
        {
                new LoginAttempts { Date = "2026-12-04", Time = "12:30:00", IPAddress = "192.168.1.1", Username = "Rick Grimes", Status = false },
                new LoginAttempts { Date = "2026-12-04", Time = "12:30:00", IPAddress = "192.168.1.1", Username = "Rick Grimes", Status = false },
                new LoginAttempts { Date = "2026-12-04", Time = "12:30:00", IPAddress = "192.168.1.1", Username = "Rick Grimes", Status = false }
        };
            AnalyseLoginActivity findings = new AnalyseLoginActivity();

            List<string> finding = findings.ExecuteAnalysis(loginAttempts);

            Assert.IsTrue(finding[0].Contains("Rick Grimes"));
        }
    }
}