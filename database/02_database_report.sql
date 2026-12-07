-- Run this in Visual Studio:
--   View > SQL Server Object Explorer > SQL Server > (localdb)\MSSQLLocalDB > Databases
--   > right-click QuizManagementDB > New Query... > paste this file > press the green Execute arrow (Ctrl+Shift+E).
-- It only READS information. It changes nothing.
-- Each SELECT gives one result grid. For each grid: right-click > "Copy with Headers",
-- then paste it into a message to me (or take a screenshot of each grid).

-- 1. All tables (should be 7)
SELECT name AS TableName FROM sys.tables ORDER BY name;

-- 2. Columns of every table
SELECT t.name AS TableName, c.column_id AS Pos, c.name AS ColumnName,
       ty.name AS DataType, c.max_length AS MaxLengthBytes,
       c.is_nullable AS IsNullable, c.is_identity AS IsIdentity
FROM sys.tables t
JOIN sys.columns c ON c.object_id = t.object_id
JOIN sys.types ty ON ty.user_type_id = c.user_type_id
ORDER BY t.name, c.column_id;

-- 3. Primary keys, unique constraints and indexes
SELECT t.name AS TableName, i.name AS IndexName, i.type_desc AS IndexType,
       i.is_primary_key AS IsPrimaryKey, i.is_unique AS IsUnique,
       i.is_unique_constraint AS IsUniqueConstraint,
       STUFF((SELECT ', ' + c.name
              FROM sys.index_columns ic
              JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
              WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id
                AND ic.is_included_column = 0
              ORDER BY ic.key_ordinal
              FOR XML PATH('')), 1, 2, '') AS KeyColumns
FROM sys.tables t
JOIN sys.indexes i ON i.object_id = t.object_id
WHERE i.name IS NOT NULL
ORDER BY t.name, i.name;

-- 4. Foreign keys
SELECT fk.name AS ForeignKeyName, pt.name AS TableName, pc.name AS ColumnName,
       rt.name AS ReferencesTable, rc.name AS ReferencesColumn,
       fk.delete_referential_action_desc AS OnDelete,
       fk.update_referential_action_desc AS OnUpdate
FROM sys.foreign_keys fk
JOIN sys.foreign_key_columns fkc ON fkc.constraint_object_id = fk.object_id
JOIN sys.tables pt ON pt.object_id = fkc.parent_object_id
JOIN sys.columns pc ON pc.object_id = fkc.parent_object_id AND pc.column_id = fkc.parent_column_id
JOIN sys.tables rt ON rt.object_id = fkc.referenced_object_id
JOIN sys.columns rc ON rc.object_id = fkc.referenced_object_id AND rc.column_id = fkc.referenced_column_id
ORDER BY pt.name, fk.name;

-- 5. Default and check constraints
SELECT t.name AS TableName, c.name AS ColumnName, dc.name AS ConstraintName,
       'DEFAULT' AS Kind, dc.definition AS Definition
FROM sys.default_constraints dc
JOIN sys.tables t ON t.object_id = dc.parent_object_id
JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
UNION ALL
SELECT t.name, NULL, cc.name, 'CHECK', cc.definition
FROM sys.check_constraints cc
JOIN sys.tables t ON t.object_id = cc.parent_object_id
ORDER BY 1, 2;

-- 6. Database collation (affects whether e-mails differing only in case are "equal")
SELECT DATABASEPROPERTYEX('QuizManagementDB', 'Collation') AS DatabaseCollation,
       SERVERPROPERTY('Collation') AS ServerCollation;

-- 7. Every user, with the e-mail shown in brackets so hidden spaces are visible (for TC-02)
SELECT UserID, '[' + Email + ']' AS EmailInBrackets, LEN(Email) AS Chars,
       DATALENGTH(Email) AS Bytes, UserRole
FROM Users
ORDER BY UserID;

-- 8. Duplicate e-mails (ignoring case and spaces) (for TC-02)
SELECT LOWER(LTRIM(RTRIM(Email))) AS NormalisedEmail, COUNT(*) AS Accounts
FROM Users
GROUP BY LOWER(LTRIM(RTRIM(Email)))
HAVING COUNT(*) > 1;

-- 9. Row counts
SELECT 'Users' AS TableName, COUNT(*) AS Rows FROM Users
UNION ALL SELECT 'Quizzes', COUNT(*) FROM Quizzes
UNION ALL SELECT 'Questions', COUNT(*) FROM Questions
UNION ALL SELECT 'Results', COUNT(*) FROM Results;
