-- Run in SQL Server Object Explorer (LocalDB) against QuizManagementDB.
-- Purpose: make duplicate e-mail addresses impossible at database level (NFR-05).
-- Step 1 is read-only. Do steps 2 and 3 only after reading the results.

-- 1a. Which collation does the database use? (CI = case-insensitive)
SELECT DATABASEPROPERTYEX('QuizManagementDB', 'Collation') AS DatabaseCollation;

-- 1b. Are there already duplicate e-mails (ignoring case and spaces)?
SELECT LOWER(LTRIM(RTRIM(Email))) AS NormalisedEmail, COUNT(*) AS Accounts
FROM Users
GROUP BY LOWER(LTRIM(RTRIM(Email)))
HAVING COUNT(*) > 1;

-- 1c. Show those accounts so you can decide which one to keep.
SELECT UserID, FullName, Email, UserRole
FROM Users
WHERE LOWER(LTRIM(RTRIM(Email))) IN
(
    SELECT LOWER(LTRIM(RTRIM(Email))) FROM Users
    GROUP BY LOWER(LTRIM(RTRIM(Email))) HAVING COUNT(*) > 1
)
ORDER BY Email, UserID;

-- 2. Delete the unwanted duplicate TEST account(s) by UserID.
--    Only if the account has no Results rows. Replace 0 with the real UserID.
-- DELETE FROM Users WHERE UserID = 0;

-- 3. Add the unique index (only works once there are no duplicates).
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'UX_Users_Email' AND object_id = OBJECT_ID('dbo.Users'))
    CREATE UNIQUE INDEX UX_Users_Email ON dbo.Users (Email);
