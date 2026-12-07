using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    // Logical quiz statuses. The database stores "Active" for a published
    // quiz; the interface shows it as "Published".
    public static class QuizStatus
    {
        public const string Draft = "Draft";
        public const string Active = "Active";
        public const string Closed = "Closed";
        public const string Archived = "Archived";

        // Use this in every student-side query:
        //   SELECT ... FROM Quizzes WHERE QuizStatus = 'Active'
        public const string StudentVisibleCondition = "QuizStatus = 'Active'";

        public static bool Is(string dbStatus, string status)
        {
            return string.Equals(
                (dbStatus ?? "").Trim(), status,
                StringComparison.OrdinalIgnoreCase);
        }

        // What the teacher sees.
        public static string ToDisplay(string dbStatus)
        {
            if (Is(dbStatus, Active))
                return "Published";

            return (dbStatus ?? "").Trim();
        }

        public static Color GetColor(string dbStatus)
        {
            if (Is(dbStatus, Active))
                return Color.FromArgb(46, 125, 80);

            if (Is(dbStatus, Draft))
                return Color.FromArgb(210, 145, 40);

            if (Is(dbStatus, Closed))
                return Color.FromArgb(178, 64, 64);

            return UIStyler.MutedText; // Archived / unknown
        }

        // Actions offered in Manage Quizzes for each status.
        public static string[] GetActions(string dbStatus)
        {
            if (Is(dbStatus, Draft))
                return new[] { "Edit", "Delete", "Publish" };

            if (Is(dbStatus, Active))
                return new[] { "Edit", "Close", "Archive" };

            if (Is(dbStatus, Closed))
                return new[] { "Edit", "Reopen", "Archive" };

            if (Is(dbStatus, Archived))
                return new[] { "View", "Restore" };

            return new[] { "Edit" };
        }

        // Updates the status of one of the teacher's own quizzes, but only
        // if it is currently in one of the allowed statuses.
        // Returns true if a row was changed.
        public static bool ChangeStatus(
            int quizId, int teacherId,
            string newStatus, params string[] allowedFrom)
        {
            if (allowedFrom == null || allowedFrom.Length == 0)
                return false;

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand())
            {
                command.Connection = connection;

                List<string> names = new List<string>();

                for (int i = 0; i < allowedFrom.Length; i++)
                {
                    string name = "@From" + i;
                    names.Add(name);
                    command.Parameters.AddWithValue(name, allowedFrom[i]);
                }

                command.CommandText =
                    @"UPDATE Quizzes
                      SET QuizStatus = @NewStatus
                      WHERE QuizID = @QuizID
                        AND CreatedBy = @TeacherID
                        AND LTRIM(RTRIM(QuizStatus)) IN (" +
                        string.Join(", ", names) + ")";

                command.Parameters.AddWithValue("@NewStatus", newStatus);
                command.Parameters.AddWithValue("@QuizID", quizId);
                command.Parameters.AddWithValue("@TeacherID", teacherId);

                connection.Open();

                return command.ExecuteNonQuery() > 0;
            }
        }

        // Checks everything required before a quiz can be published.
        public static bool ValidateForPublish(
            int quizId, int teacherId, out string message)
        {
            string title = "";
            string subject = "";
            int duration = 0;
            int validQuestions = 0;
            bool found = false;

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        z.QuizTitle,
                        z.Subject,
                        z.DurationMinutes,
                        (
                            SELECT COUNT(*)
                            FROM Questions q
                            WHERE q.QuizID = z.QuizID
                              AND LEN(LTRIM(RTRIM(ISNULL(q.QuestionText, '')))) > 0
                              AND LEN(LTRIM(RTRIM(ISNULL(q.OptionA, '')))) > 0
                              AND LEN(LTRIM(RTRIM(ISNULL(q.OptionB, '')))) > 0
                              AND LEN(LTRIM(RTRIM(ISNULL(q.CorrectAnswer, '')))) > 0
                        ) AS ValidQuestions
                    FROM Quizzes z
                    WHERE z.QuizID = @QuizID
                      AND z.CreatedBy = @TeacherID";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@QuizID", quizId);
                    command.Parameters.AddWithValue("@TeacherID", teacherId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            found = true;

                            title = reader["QuizTitle"] == DBNull.Value
                                ? "" : reader["QuizTitle"].ToString();

                            subject = reader["Subject"] == DBNull.Value
                                ? "" : reader["Subject"].ToString();

                            duration = reader["DurationMinutes"] == DBNull.Value
                                ? 0 : Convert.ToInt32(reader["DurationMinutes"]);

                            validQuestions =
                                Convert.ToInt32(reader["ValidQuestions"]);
                        }
                    }
                }
            }

            if (!found)
            {
                message = "The quiz could not be found.";
                return false;
            }

            List<string> problems = new List<string>();

            if (string.IsNullOrWhiteSpace(title))
                problems.Add("• The quiz needs a title.");

            if (string.IsNullOrWhiteSpace(subject))
                problems.Add("• The quiz needs a subject.");

            if (duration <= 0)
                problems.Add("• The duration must be at least 1 minute.");

            if (validQuestions < 1)
            {
                problems.Add(
                    "• Add at least one complete question (question text, " +
                    "answer options and correct answer) in Manage Questions.");
            }

            if (problems.Count > 0)
            {
                message = "This quiz can't be published yet:\n\n" +
                    string.Join("\n", problems);
                return false;
            }

            message = "";
            return true;
        }

        // Reads the current status of one of the teacher's own quizzes.
        // Returns null if the quiz does not exist (or is not theirs).
        public static string GetStatus(int quizId, int teacherId)
        {
            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(
                @"SELECT QuizStatus
                  FROM Quizzes
                  WHERE QuizID = @QuizID
                    AND CreatedBy = @TeacherID",
                connection))
            {
                command.Parameters.AddWithValue("@QuizID", quizId);
                command.Parameters.AddWithValue("@TeacherID", teacherId);

                connection.Open();

                object value = command.ExecuteScalar();

                if (value == null)
                    return null;

                return value == DBNull.Value ? "" : value.ToString();
            }
        }

        // Publishes a Draft (or reopens a Closed) quiz on the SAME record.
        //
        // Order of events, so nothing contradicts anything else:
        //   1. Read the current status.
        //      - Already published: report success (nothing to change), so
        //        a repeated click never shows a warning.
        //      - Archived (or unknown): refuse, naming the real status.
        //   2. Validate (title, subject, duration, at least one complete
        //      question). If this fails, NOTHING is written.
        //   3. One UPDATE that only changes Draft / Closed rows AND only
        //      when a complete question still exists, so the status can
        //      never become Published for an empty quiz.
        //   4. If that UPDATE changed nothing, read the status again to
        //      say why.
        public static bool Publish(
            int quizId, int teacherId, out string message)
        {
            string status = GetStatus(quizId, teacherId);

            if (status == null)
            {
                message = "The quiz could not be found.";
                return false;
            }

            if (Is(status, Active))
            {
                message = "This quiz is already published.";
                return true;
            }

            if (!Is(status, Draft) && !Is(status, Closed))
            {
                message =
                    "Only Draft or Closed quizzes can be published. " +
                    "This quiz is " + ToDisplay(status) + ".";
                return false;
            }

            // Validation first: no database change if it fails.
            if (!ValidateForPublish(quizId, teacherId, out message))
                return false;

            int changed;

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(
                @"UPDATE Quizzes
                  SET QuizStatus = @Active
                  WHERE QuizID = @QuizID
                    AND CreatedBy = @TeacherID
                    AND LTRIM(RTRIM(QuizStatus)) IN (@Draft, @Closed)
                    AND EXISTS
                    (
                        SELECT 1
                        FROM Questions q
                        WHERE q.QuizID = Quizzes.QuizID
                          AND LEN(LTRIM(RTRIM(ISNULL(q.QuestionText, '')))) > 0
                          AND LEN(LTRIM(RTRIM(ISNULL(q.OptionA, '')))) > 0
                          AND LEN(LTRIM(RTRIM(ISNULL(q.OptionB, '')))) > 0
                          AND LEN(LTRIM(RTRIM(ISNULL(q.CorrectAnswer, '')))) > 0
                    )",
                connection))
            {
                command.Parameters.AddWithValue("@Active", Active);
                command.Parameters.AddWithValue("@Draft", Draft);
                command.Parameters.AddWithValue("@Closed", Closed);
                command.Parameters.AddWithValue("@QuizID", quizId);
                command.Parameters.AddWithValue("@TeacherID", teacherId);

                connection.Open();

                changed = command.ExecuteNonQuery();
            }

            if (changed > 0)
            {
                message =
                    "The quiz is now published. " +
                    "Students can see and take it.";
                return true;
            }

            // Nothing was updated: find out why before saying anything.
            status = GetStatus(quizId, teacherId);

            if (status != null && Is(status, Active))
            {
                // Published a moment ago (for example by a double click).
                message = "This quiz is already published.";
                return true;
            }

            if (ValidateForPublish(quizId, teacherId, out message))
            {
                message =
                    "The quiz could not be published. " +
                    "Its status in the database is \"" + status + "\". " +
                    "Please try again.";
            }

            return false;
        }

        // Server-side check for student code: true only for Active quizzes.
        public static bool IsAvailableToStudents(int quizId)
        {
            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(
                "SELECT COUNT(*) FROM Quizzes " +
                "WHERE QuizID = @QuizID AND " + StudentVisibleCondition,
                connection))
            {
                command.Parameters.AddWithValue("@QuizID", quizId);

                connection.Open();

                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }
    }

    // One place for the sidebar navigation font used on every teacher form.
    public static class NavigationFont
    {
        public const float Size = 9F;

        public static void Apply(params Label[] items)
        {
            foreach (Label item in items)
            {
                if (item == null)
                    continue;

                item.Font = new Font(
                    "Century Gothic", Size, FontStyle.Bold);
            }
        }
    }
}