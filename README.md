# Quiz Management System

SWE5301 Advanced Programming, Assessment 2 (Implementation Solution), University of Greater Manchester.

A Windows Forms desktop application (C#, .NET Framework 4.8) where teachers create quizzes and questions and students take quizzes, see results and track progress. Data is stored in SQL Server LocalDB (database `QuizManagementDB`).

## Requirements
- Windows 10/11
- Visual Studio 2022 Community with the ".NET desktop development" workload
- SQL Server LocalDB (installed with that workload)

## Open and run
1. Clone the repository and open `QuizManagementSystem.slnx` in Visual Studio.
2. Visual Studio restores the NuGet packages automatically (Build > Restore NuGet Packages if it does not).
3. Create the database `QuizManagementDB` on `(localdb)\MSSQLLocalDB` and create the tables (see `database/`).
4. Press F5.

The connection string is in `QuizManagementSystem/App.config`. The Teacher Registration Code is the `TeacherRegistrationCode` setting in the same file.

## Tests
`SWE5301_A2_TestCases.xlsx` holds the manual test cases and recorded results.
