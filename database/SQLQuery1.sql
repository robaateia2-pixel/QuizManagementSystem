ALTER TABLE dbo.Quizzes
ADD Subject NVARCHAR(100) NULL,
    QuizStatus NVARCHAR(20) NOT NULL
    CONSTRAINT DF_Quizzes_QuizStatus DEFAULT 'Draft';