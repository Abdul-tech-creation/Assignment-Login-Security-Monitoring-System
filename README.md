# Login Security Monitoring System

A C# console application for loading, searching, sorting, and analysing login security logs to detect suspicious authentication behaviour.

## Features
- **Option 1 – Load Login Data:** Parses and validates CSV login records into `LoginAttempts` objects.
- **Option 2 – Analyse Login Activity:** Evaluates suspicious login patterns using the **Command Pattern** (`ISecurityCommand`), including brute-force failures, multi-user shared IPs, high-volume IPs, multiple IPs per user, and login success after consecutive failures.
- **Option 3 – Search Records:** Filters login attempts by username and/or IP address.
- **Option 4 – Sort Records:** Sorts login logs by username, date/time (`IComparable<LoginAttempts>`), IP address, or failed attempts.
- **Option 5 – View & Export Security Reports:** Displays detected security findings and exports reports to `SecurityReport.json`.
- **Option 6 – View Activity Logs:** Displays runtime audit logs recorded via a thread-safe **Singleton** `Logger`.

## Architecture & Design Patterns
- **Inheritance & Polymorphism:** `LoginAttempts` inherits from `SecurityLog` and overrides `GetDetails()`.
- **Command Pattern:** `ISecurityCommand` decouples each security rule into an independent class executed by `AnalyseLoginActivity`.
- **Singleton Pattern:** `Logger` ensures a single shared logging instance across all modules.
