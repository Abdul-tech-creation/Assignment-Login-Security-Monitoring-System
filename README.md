Login Security Monitoring System:
 This is a c# application which loads login data, analyzes for suspicious activity, enables to search inside the login data for specific usernames or ip addresses, sort the data in various methods, view a suspicious activity report and save it.
 
 The login data is in the format: Date, Time, IPAddress, Username, Status. 
 
For example: 
```json
[
{"Date": "2026-12-04",
  "Time": "09:01:00",
  "IPAddress": "192.168.1.10",
  "Username": "Daryl Dixon",
  "Status": false
}
]
```
Steps to download the file and run it:
1. Download code by going to https://github.com/Abdul-tech-creation/Assignment-Login-Security-Monitoring-System ,then press green button that says <>Code and in the drop down menu it would show download zip.
2. Download the zip and extract contents into short path like c:\, avoid nested folders due to window path length limit which interferes with NuGet packages.
3. Go into that Assignment-Login-Security-Monitoring-System-master folder
4. Run the file named Assignment Login Security Monitoring System.slnx

Steps to use the program:
1. Open Assignment Login Security Monitoring System.slnx
2. Press Ctrl + F5 to start program without debugging or Press F5 to start program with debugging enabled.
3. Option 1 in the program is Load Login Data. This prompts you to enter the full file path for a file containing login data.
4. Option 2 in the program is to Analyze Login Activity. This runs 5 command rules to analyze the login data and show suspicious activities triggered by the rules.
5. Option 3 in the program is to Search Login Attempts. This prompts you into entering a username and/or an IP address.
6. Option 4 in the program is Sort Data. This prompts you to another menu in which you can select how you want your data to be sorted.
7. Option 5 in the program is view suspicious activities report. This shows you the security issues and the corresponding either IP address or username. Then gives you the option to save this report to a JSON file named SecurityReport.json . The file path to this file will also be provided.
8. Option 6 exits the program

Extra Information:
1. For option 1, the name of the file does not have to be logindata and the options for file extensions is limited to .json and .txt (The file is selected once after you choose it until either you select option 1 again or you select option 6 to exit)
2. For option 3, the inputted username and/or ip address is then used by the program to go through the login data file and find activity you have searched for.
3. For option 4, the data can be sorted by username in ascending order (A-Z), date and time in chronological order (Oldest to newest), IP address in lexicographical order (lowest to highest) or failed attempts in descending order (highest failed attempts to lowest failed attempts).
4. For the main login data the status is if the person has failed their login attempt or passed, it would be true for passed the login attempt and successfully logged in and false for failing the login attempt.
5. A file named logs.txt will be generated in which all the logs of the app are written this can be found in the same folder as the SecurityReport.json which is the debug folder for the application.
6. If needed a file named loginData.json is included in the repo as a working test example.
