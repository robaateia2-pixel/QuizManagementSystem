CREATE TABLE StudentAnswers
(
    StudentAnswerID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT NOT NULL,
    QuestionID INT NOT NULL,
    SelectedAnswer NVARCHAR(1) NOT NULL,
    IsCorrect BIT NOT NULL,

    FOREIGN KEY (StudentID) REFERENCES Users(UserID),
    FOREIGN KEY (QuestionID) REFERENCES Questions(QuestionID)
);