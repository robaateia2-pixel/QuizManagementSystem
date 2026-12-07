# Running the unit tests in Visual Studio

1. Put this folder (`QuizManagementSystem.Tests`) next to your application folder, so the layout is:

   ```
   Quiz Management System\            (the application project folder)
   ...
   QuizManagementSystem.Tests\    (this folder)
   ```
2. Open `QuizManagementSystem.sln` in Visual Studio 2022.
3. In Solution Explorer: right-click the solution > Add > Existing Project... > choose
   `QuizManagementSystem.Tests\QuizManagementSystem.Tests.csproj`.
4. Build the solution (Build > Rebuild Solution). Visual Studio restores the MSTest packages from nuget.org (internet needed once).
5. Open Test > Test Explorer (Ctrl+E, T). Click **Run All Tests in View** (the double green arrow).
6. Take a screenshot of Test Explorer showing the green ticks, the total number of tests and the time.

If a test is red, click it: the panel below shows the expected and actual values. Do not change a test just to make it pass; tell me the failure.

Notes
- These tests do not touch the database or any form, so they do not need LocalDB.
- The hash tests are slow on purpose (600,000 iterations each); expect the whole run to take a few seconds.

Note: the .csproj references `..\QuizManagementSystem\QuizManagementSystem.csproj`, so this folder must sit beside the application folder, next to QuizManagementSystem.slnx.
