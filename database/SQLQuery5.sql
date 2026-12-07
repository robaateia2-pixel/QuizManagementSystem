CREATE TABLE Progress
(
    ProgressID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT NOT NULL,
    TotalQuizzesTaken INT DEFAULT 0,
    AverageScore DECIMAL(5,2) DEFAULT 0,
    LastUpdated DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (StudentID) REFERENCES Users(UserID)
);