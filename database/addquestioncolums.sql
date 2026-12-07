USE QuizManagementDB;
GO

IF COL_LENGTH('dbo.Questions', 'Type') IS NULL
BEGIN
    ALTER TABLE dbo.Questions
    ADD [Type] NVARCHAR(30) NOT NULL
        CONSTRAINT DF_Questions_Type
        DEFAULT 'Multiple Choice';
END
GO

IF COL_LENGTH('dbo.Questions', 'Marks') IS NULL
BEGIN
    ALTER TABLE dbo.Questions
    ADD Marks INT NOT NULL
        CONSTRAINT DF_Questions_Marks
        DEFAULT 1;
END
GO