using Assignment_Login_Security_Monitoring_System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.ComTypes;

namespace LoginSecurityMonitoringSystem.Tests
{
    [TestClass]
    public class UnitTest1
    {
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
    [TestClass]
    public class UnitTest2
    {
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

    [TestClass]
    public class UnitTest3
    {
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
    [TestClass]
    public class UnitTest4
    {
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
    [TestClass]
    public class UnitTest5
    {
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
    [TestClass]
    public class UnitTest6
    {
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