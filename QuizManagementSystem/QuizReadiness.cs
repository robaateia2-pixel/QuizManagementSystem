using System;
using System.Data.SqlClient;

namespace QuizManagementSystem
{
    // Answers one question: does this quiz have at least one complete
    // question? It uses the same rule as QuizStatus.ValidateForPublish, so
    // the screens and the database check always agree.
    public static class QuizReadiness
    {
        public const string NeedQuestionMessage =
            "Add at least one question before publishing.";

        // Complete = question text, Option A, Option B and a correct
        // answer are all filled in. A True / False question stores
        // "True" in Option A and "False" in Option B, so it counts too.
        public static int ValidQuestionCount(int quizId)
        {
            if (quizId <= 0)
                return 0;

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(
                @"SELECT COUNT(*)
                  FROM Questions q
                  WHERE q.QuizID = @QuizID
                    AND LEN(LTRIM(RTRIM(ISNULL(q.QuestionText, '')))) > 0
                    AND LEN(LTRIM(RTRIM(ISNULL(q.OptionA, '')))) > 0
                    AND LEN(LTRIM(RTRIM(ISNULL(q.OptionB, '')))) > 0
                    AND LEN(LTRIM(RTRIM(ISNULL(q.CorrectAnswer, '')))) > 0",
                connection))
            {
                command.Parameters.AddWithValue("@QuizID", quizId);
                connection.Open();

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }
    }
}