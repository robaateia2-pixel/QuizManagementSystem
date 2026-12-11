using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    // Implemented by pages that need to confirm before the student leaves.
    public interface IStudentPage
    {
        bool ConfirmLeave();
    }

    public class QuizQuestion
    {
        public int Id;
        public string Text = "";
        public string[] Options = new string[4];
        public string Correct = "";
        public double Marks = 1;

        // 0..3 for A..D, or -1 when the stored answer can't be matched.
        public int CorrectIndex()
        {
            string c = (Correct ?? "").Trim();

            if (c.Length == 0)
                return -1;

            string up = c.ToUpperInvariant();

            if (up.Length == 1 && up[0] >= 'A' && up[0] <= 'D')
                return up[0] - 'A';

            if (up.StartsWith("OPTION") && up.Length >= 7)
            {
                char last = up[up.Length - 1];

                if (last >= 'A' && last <= 'D')
                    return last - 'A';
            }

            for (int k = 0; k < 4; k++)
            {
                if (string.Equals((Options[k] ?? "").Trim(), c,
                    StringComparison.OrdinalIgnoreCase))
                    return k;
            }

            return -1;
        }
    }

    public class ReviewRow
    {
        public string Question = "";
        public string YourAnswer = "";
        public string CorrectAnswer = "";
        public bool IsCorrect;

        // "Correct", "Incorrect" or "Not Answered".
        public string Status = "";
    }

    public class AttemptReview
    {
        public int QuizId;
        public string QuizTitle = "";
        public double Score;
        public double TotalMarks;
        public double Percent;
        public int CorrectCount;

        // Incorrect answers plus unanswered questions.
        public int WrongCount;

        public DateTime TakenAt;
        public List<ReviewRow> Rows = new List<ReviewRow>();
    }

    public class ResultEntry
    {
        public int ResultId;          // 0 when the Results table has no ID column
        public int QuizId;
        public string Title = "";
        public double Score;
        public double Total;
        public double Percent;
        public int QuestionCount;
        public double UniformMarks;   // marks per question, 0 if they differ
        public DateTime? TakenAt;
        public AttemptReview Review;
    }

    public class ResultSummary
    {
        // Newest first.
        public List<ResultEntry> Entries = new List<ResultEntry>();
        public Dictionary<int, double> BestByQuiz =
            new Dictionary<int, double>();
        public double Average;
        public double Highest;

        public int Attempts { get { return Entries.Count; } }
        public int QuizzesTaken { get { return BestByQuiz.Count; } }
    }

    // Thrown when a student tries to save a quiz attempt beyond the
    // allowed number (checked inside the database statement itself).
    public class AttemptLimitException : Exception
    {
        public AttemptLimitException(string message) : base(message)
        {
        }
    }

    public static class StudentSession
    {
        // One original attempt plus one retake.
        public const int MaxAttempts = 2;

        public const string RetakeUsedMessage =
            "You have already used your allowed retake for this quiz.";

        // Set by LoginForm when a student signs in.
        public static int UserId;

        // Quiz chosen on the dashboard (0 = show the quiz picker).
        public static int SelectedQuizId;

        // Every attempt submitted during this login, newest first. Used when
        // an attempt's answers could not be stored in the database.
        public static List<AttemptReview> Reviews = new List<AttemptReview>();

        private static AttemptReview lastAttempt;

        // Setting it (TakeQuizForm does this after saving) also remembers
        // the attempt in Reviews.
        public static AttemptReview LastAttempt
        {
            get { return lastAttempt; }
            set
            {
                lastAttempt = value;

                if (value != null)
                    Reviews.Insert(0, value);
            }
        }

        public static bool IsLoggingOut { get; private set; }

        private static bool navigating;
        private static bool exiting;

        public static void Reset(int userId)
        {
            UserId = userId;
            SelectedQuizId = 0;
            lastAttempt = null;
            Reviews.Clear();
            exiting = false;
        }

        // ------------------------------------------------------------
        // Navigation and logout
        // ------------------------------------------------------------
        private static bool IsStudentForm(Form form)
        {
            return form is DashboardForm ||
                   form is TakeQuizForm ||
                   form is ResultsForm ||
                   form is ProgressForm;
        }

        public static void Open(Form current, Type target)
        {
            if (current == null || target == null ||
                current.GetType() == target)
                return;

            IStudentPage page = current as IStudentPage;

            if (page != null && !page.ConfirmLeave())
                return;

            Form next;

            try
            {
                next = (Form)Activator.CreateInstance(target);
            }
            catch (Exception ex)
            {
                MessageBox.Show(current,
                    "The page could not be opened:\n\n" + ex.Message,
                    "Navigation", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            next.StartPosition = FormStartPosition.Manual;
            next.Location = current.Location;

            navigating = true;

            try
            {
                next.Show();
                current.Close();
            }
            finally
            {
                navigating = false;
            }
        }

        public static void OpenQuiz(Form current, int quizId)
        {
            SelectedQuizId = quizId;
            Open(current, typeof(TakeQuizForm));
        }

        public static void LogOut(Form current)
        {
            DialogResult result = MessageBox.Show(
                current,
                "Are you sure you want to log out?",
                "Log Out",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            LoginForm loginForm = null;

            foreach (Form open in Application.OpenForms)
            {
                if (open is LoginForm)
                {
                    loginForm = (LoginForm)open;
                    break;
                }
            }

            if (loginForm == null)
                loginForm = new LoginForm();

            IsLoggingOut = true;

            try
            {
                loginForm.Show();

                List<Form> studentForms = new List<Form>();

                foreach (Form open in Application.OpenForms)
                {
                    if (IsStudentForm(open))
                        studentForms.Add(open);
                }

                foreach (Form f in studentForms)
                {
                    if (!f.IsDisposed)
                        f.Close();
                }
            }
            finally
            {
                IsLoggingOut = false;
            }

            UserId = 0;
            SelectedQuizId = 0;
            lastAttempt = null;
            Reviews.Clear();

            loginForm.WindowState = FormWindowState.Normal;
            loginForm.BringToFront();
            loginForm.Activate();
        }

        // Every student form calls this when it closes. Clicking X closes
        // the whole application; navigating or logging out does not.
        public static void OnStudentFormClosed()
        {
            if (IsLoggingOut || navigating || exiting)
                return;

            exiting = true;
            Application.Exit();
        }

        // ------------------------------------------------------------
        // Account
        // ------------------------------------------------------------
        public static void GetAccount(
            out string name, out string email, out string initials)
        {
            name = "";
            email = "";

            if (UserId > 0)
                TeacherSession.LoadAccountInfo(UserId, out name, out email);

            name = name ?? "";
            email = email ?? "";
            initials = Initials(name);
        }

        public static string Initials(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return "S";

            string[] parts = fullName.Split(
                new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 1)
                return parts[0].Substring(0, 1).ToUpper();

            return (parts[0].Substring(0, 1) +
                    parts[parts.Length - 1].Substring(0, 1)).ToUpper();
        }

        public static string FirstName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return "";

            return fullName.Trim().Split(' ')[0];
        }

        // ------------------------------------------------------------
        // Scores
        // ------------------------------------------------------------

        // One place for the percent sign shown on the student pages.
        public const string PercentSign = "\uFF05";

        public static string Pct(double value)
        {
            return value.ToString("0") + PercentSign;
        }

        public static double ToPercent(double score, double total)
        {
            double percent = TeacherResultsForm.ScoreIsPercentage
                ? score
                : (total > 0 ? score * 100.0 / total : 0);

            return Math.Max(0, Math.Min(100, percent));
        }

        // What goes into Results.Score (same rule the teacher pages use).
        public static double ScoreToStore(double earned, double percent)
        {
            return TeacherResultsForm.ScoreIsPercentage ? percent : earned;
        }
        private const double ExcellentPercent = 80;
        private const double GoodPercent = 60;
        public static string Band(double percent)
        {
            if (percent >= ExcellentPercent) return "Excellent";
            if (percent >= GoodPercent) return "Good";
            return "Needs Work";
        }

        public static Color BandColor(string band)
        {
            if (band == "Excellent") return Color.FromArgb(46, 125, 80);
            if (band == "Good") return Color.FromArgb(210, 145, 40);
            return Color.FromArgb(190, 65, 65);
        }

        // ------------------------------------------------------------
        // Marking
        // ------------------------------------------------------------

        // Compares each chosen option ("A".."D", or null when skipped) with
        // the question's correct answer and builds the review rows.
        public static AttemptReview BuildReview(
            int quizId, string title, List<QuizQuestion> questions,
            string[] chosenLetters, DateTime takenAt)
        {
            AttemptReview review = new AttemptReview();
            review.QuizId = quizId;
            review.QuizTitle = title;
            review.TakenAt = takenAt;

            const string letters = "ABCD";
            double earned = 0;
            double total = 0;

            for (int i = 0; i < questions.Count; i++)
            {
                QuizQuestion q = questions[i];
                int correct = q.CorrectIndex();

                string letter = (chosenLetters != null &&
                    i < chosenLetters.Length) ? chosenLetters[i] : null;

                int chosen = -1;

                if (!string.IsNullOrEmpty(letter))
                    chosen = letters.IndexOf(char.ToUpperInvariant(letter[0]));

                bool answered = chosen >= 0;
                bool ok = answered && chosen == correct;

                total += q.Marks;

                if (ok)
                {
                    earned += q.Marks;
                    review.CorrectCount++;
                }
                else
                {
                    review.WrongCount++;
                }

                ReviewRow row = new ReviewRow();
                row.Question = q.Text;
                row.IsCorrect = ok;
                row.Status = !answered ? "Not Answered"
                           : ok ? "Correct" : "Incorrect";

                row.YourAnswer = !answered
                    ? "(no answer)"
                    : letters[chosen] + ". " + q.Options[chosen];

                row.CorrectAnswer = correct < 0
                    ? q.Correct
                    : letters[correct] + ". " + q.Options[correct];

                review.Rows.Add(row);
            }

            review.Score = earned;
            review.TotalMarks = total;
            review.Percent = ToPercent(
                TeacherResultsForm.ScoreIsPercentage
                    ? (total > 0 ? earned * 100.0 / total : 0)
                    : earned,
                total);

            return review;
        }

        // Pairs each result row with the answers remembered for this login
        // (same quiz, same score, newest first). Used only when an attempt's
        // answers are not in the database.
        public static void AttachReviews(List<ResultEntry> entries)
        {
            List<AttemptReview> free = new List<AttemptReview>(Reviews);

            foreach (ResultEntry entry in entries)
            {
                entry.Review = null;

                for (int i = 0; i < free.Count; i++)
                {
                    if (free[i].QuizId == entry.QuizId &&
                        Math.Abs(free[i].Percent - entry.Percent) <= 1.0)
                    {
                        entry.Review = free[i];
                        free.RemoveAt(i);
                        break;
                    }
                }
            }
        }

        // Number of correct answers worked out from the stored score. Exact
        // only when every question on the quiz carries the same marks;
        // otherwise -1 (unknown). Used only for attempts with no stored
        // answers.
        public static int DerivedCorrect(ResultEntry entry)
        {
            if (entry.QuestionCount <= 0 || entry.UniformMarks <= 0)
                return -1;

            double correct = TeacherResultsForm.ScoreIsPercentage
                ? entry.Percent * entry.QuestionCount / 100.0
                : entry.Score / entry.UniformMarks;

            return (int)Math.Max(0,
                Math.Min(entry.QuestionCount, Math.Round(correct)));
        }

        // ------------------------------------------------------------
        // Database
        // ------------------------------------------------------------
        private static readonly Dictionary<string, bool> columnCache =
            new Dictionary<string, bool>();

        // Optional columns (subject, date, duration) differ between
        // databases, so they are looked up instead of assumed.
        private static bool HasColumn(string table, string column)
        {
            string key = table + "." + column;
            bool known;

            if (columnCache.TryGetValue(key, out known))
                return known;

            bool has = false;

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(
                    "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS " +
                    "WHERE TABLE_NAME = @T AND COLUMN_NAME = @C",
                    connection))
                {
                    command.Parameters.AddWithValue("@T", table);
                    command.Parameters.AddWithValue("@C", column);

                    connection.Open();
                    has = Convert.ToInt32(command.ExecuteScalar()) > 0;
                }
            }
            catch
            {
            }

            columnCache[key] = has;
            return has;
        }

        private static string FirstColumn(string table, params string[] names)
        {
            foreach (string name in names)
            {
                if (HasColumn(table, name))
                    return name;
            }

            return null;
        }

        // The Results table's key column, whatever it is called: its
        // identity column if it has one, otherwise a column named ResultID
        // or ID. Null if neither exists.
        private static bool resultsIdChecked;
        private static string resultsIdColumn;

        private static string ResultsIdColumn()
        {
            if (resultsIdChecked)
                return resultsIdColumn;

            resultsIdChecked = true;

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(
                    "SELECT TOP 1 name FROM sys.identity_columns " +
                    "WHERE object_id = OBJECT_ID('Results')", connection))
                {
                    connection.Open();

                    object name = command.ExecuteScalar();

                    if (name != null && name != DBNull.Value)
                        resultsIdColumn = Convert.ToString(name);
                }
            }
            catch
            {
            }

            if (resultsIdColumn == null)
                resultsIdColumn = FirstColumn("Results", "ResultID", "ID");

            return resultsIdColumn;
        }

        private static readonly string[] DateColumns =
        {
            "DateTaken", "TakenOn", "AttemptDate", "CompletedOn",
            "SubmittedOn", "DateCompleted", "CreatedDate", "CreatedAt", "Date"
        };

        private static double Num(object value)
        {
            if (value == null || value == DBNull.Value)
                return 0;

            return Convert.ToDouble(value);
        }

        // How many attempts the signed-in student has already saved for
        // this quiz. Counted per student and per quiz, straight from the
        // Results table, so it survives closing the program or logging out.
        public static int CountAttempts(int quizId)
        {
            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(
                "SELECT COUNT(*) FROM Results " +
                "WHERE StudentID = @StudentID AND QuizID = @QuizID",
                connection))
            {
                command.Parameters.AddWithValue("@StudentID", UserId);
                command.Parameters.AddWithValue("@QuizID", quizId);

                connection.Open();

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        // The attempt limit is enforced by the database statement itself:
        // the row is inserted only if this student has fewer than
        // @MaxAttempts rows for this quiz, and the count is read under a
        // lock so two submissions at the same moment cannot both slip
        // through. The statement returns -1 when the limit is reached,
        // otherwise the new row's ID (NULL if Results has no identity).
        private static string LimitedInsertSql(string columns, string values)
        {
            return
                "INSERT INTO Results (" + columns + ") " +
                "SELECT " + values + " " +
                "WHERE (SELECT COUNT(*) FROM Results " +
                "       WITH (UPDLOCK, HOLDLOCK) " +
                "       WHERE StudentID = @StudentID " +
                "         AND QuizID = @QuizID) < @MaxAttempts; " +
                "SELECT CASE WHEN @@ROWCOUNT = 0 THEN -1 " +
                "ELSE CAST(SCOPE_IDENTITY() AS int) END;";
        }

        // Active quizzes that have at least one question.
        public static DataTable GetAvailableQuizzes()
        {
            string subject = HasColumn("Quizzes", "Subject")
                ? "ISNULL(Subject, '')" : "''";

            string sql =
                "SELECT QuizID, QuizTitle, " + subject + " AS Subject, " +
                "(SELECT COUNT(*) FROM Questions " +
                " WHERE Questions.QuizID = Quizzes.QuizID) AS QuestionCount " +
                "FROM Quizzes WHERE " + QuizStatus.StudentVisibleCondition +
                " AND EXISTS (SELECT 1 FROM Questions " +
                " WHERE Questions.QuizID = Quizzes.QuizID) " +
                "ORDER BY QuizTitle";

            DataTable table = new DataTable();

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            using (SqlDataAdapter adapter =
                new SqlDataAdapter(sql, connection))
            {
                adapter.Fill(table);
            }

            return table;
        }

        // The signed-in student's results, newest first.
        public static DataTable GetMyResults()
        {
            string dateColumn = FirstColumn("Results", DateColumns);
            string idColumn = ResultsIdColumn();

            string dateSelect = dateColumn != null
                ? "r." + dateColumn : "CAST(NULL AS datetime)";

            string idSelect = idColumn != null
                ? "r.[" + idColumn + "]" : "0";

            string order = "r.QuizID";

            if (dateColumn != null)
                order = "r." + dateColumn + " DESC" +
                    (idColumn != null ? ", r.[" + idColumn + "] DESC" : "");
            else if (idColumn != null)
                order = "r.[" + idColumn + "] DESC";

            string sql =
                "SELECT " + idSelect + " AS ResultID, " +
                "r.QuizID, z.QuizTitle, r.Score, " +
                "ISNULL(tm.TotalMarks, 0) AS TotalMarks, " +
                "ISNULL(tm.QuestionCount, 0) AS QuestionCount, " +
                "ISNULL(tm.MinMarks, 0) AS MinMarks, " +
                "ISNULL(tm.MaxMarks, 0) AS MaxMarks, " +
                dateSelect + " AS TakenOn " +
                "FROM Results r " +
                "INNER JOIN Quizzes z ON r.QuizID = z.QuizID " +
                "LEFT JOIN (SELECT QuizID, SUM(Marks) AS TotalMarks, " +
                "           COUNT(*) AS QuestionCount, " +
                "           MIN(Marks) AS MinMarks, MAX(Marks) AS MaxMarks " +
                "           FROM Questions GROUP BY QuizID) tm " +
                "  ON tm.QuizID = z.QuizID " +
                "WHERE r.StudentID = @StudentID " +
                "ORDER BY " + order;

            DataTable table = new DataTable();

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.Parameters.AddWithValue("@StudentID", UserId);
                adapter.Fill(table);
            }

            return table;
        }

        public static ResultSummary Summarize(DataTable table)
        {
            ResultSummary summary = new ResultSummary();

            if (table == null)
                return summary;

            double sum = 0;

            foreach (DataRow row in table.Rows)
            {
                ResultEntry entry = new ResultEntry();
                entry.ResultId = (int)Num(row["ResultID"]);
                entry.QuizId = Convert.ToInt32(row["QuizID"]);
                entry.Title = Convert.ToString(row["QuizTitle"]);
                entry.Score = Num(row["Score"]);
                entry.Total = Num(row["TotalMarks"]);
                entry.Percent = ToPercent(entry.Score, entry.Total);

                entry.QuestionCount = (int)Num(row["QuestionCount"]);

                double minMarks = Num(row["MinMarks"]);
                double maxMarks = Num(row["MaxMarks"]);

                entry.UniformMarks =
                    (minMarks > 0 && Math.Abs(minMarks - maxMarks) < 0.0001)
                        ? minMarks : 0;

                if (row["TakenOn"] != DBNull.Value)
                    entry.TakenAt = Convert.ToDateTime(row["TakenOn"]);

                summary.Entries.Add(entry);
                sum += entry.Percent;

                if (entry.Percent > summary.Highest)
                    summary.Highest = entry.Percent;

                double best;

                if (!summary.BestByQuiz.TryGetValue(entry.QuizId, out best) ||
                    entry.Percent > best)
                    summary.BestByQuiz[entry.QuizId] = entry.Percent;
            }

            if (summary.Entries.Count > 0)
                summary.Average = sum / summary.Entries.Count;

            return summary;
        }

        // False if the quiz is missing or not Active.
        public static bool GetQuizInfo(
            int quizId, out string title, out int minutes)
        {
            title = "";
            minutes = 0;

            string durationColumn = FirstColumn("Quizzes",
                "Duration", "DurationMinutes", "TimeLimit",
                "TimeLimitMinutes", "Minutes");

            string durationSelect = durationColumn != null
                ? "ISNULL(" + durationColumn + ", 0)" : "0";

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(
                "SELECT QuizTitle, " + durationSelect + " AS Mins " +
                "FROM Quizzes WHERE QuizID = @QuizID AND " +
                QuizStatus.StudentVisibleCondition,
                connection))
            {
                command.Parameters.AddWithValue("@QuizID", quizId);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return false;

                    title = Convert.ToString(reader["QuizTitle"]);

                    int parsed;

                    if (int.TryParse(
                        Convert.ToString(reader["Mins"]), out parsed) &&
                        parsed > 0)
                        minutes = parsed;

                    return true;
                }
            }
        }

        public static List<QuizQuestion> LoadQuestions(int quizId)
        {
            List<QuizQuestion> list = new List<QuizQuestion>();

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(
                "SELECT QuestionID, QuestionText, OptionA, OptionB, " +
                "OptionC, OptionD, CorrectAnswer, ISNULL(Marks, 1) AS Marks " +
                "FROM Questions WHERE QuizID = @QuizID ORDER BY QuestionID",
                connection))
            {
                command.Parameters.AddWithValue("@QuizID", quizId);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        QuizQuestion q = new QuizQuestion();
                        q.Id = Convert.ToInt32(reader["QuestionID"]);
                        q.Text = Convert.ToString(reader["QuestionText"]);
                        q.Options[0] = Convert.ToString(reader["OptionA"]);
                        q.Options[1] = Convert.ToString(reader["OptionB"]);
                        q.Options[2] = Convert.ToString(reader["OptionC"]);
                        q.Options[3] = Convert.ToString(reader["OptionD"]);
                        q.Correct = Convert.ToString(reader["CorrectAnswer"]);
                        q.Marks = Num(reader["Marks"]);
                        list.Add(q);
                    }
                }
            }

            return list;
        }

        // Saves the score and returns the new result's ID (0 if the Results
        // table has no identity column to read it from).
        public static int SaveResult(int quizId, double score)
        {
            string dateColumn = FirstColumn("Results", DateColumns);

            string columns = "StudentID, QuizID, Score";
            string values = "@StudentID, @QuizID, @Score";

            if (dateColumn != null)
            {
                columns += ", " + dateColumn;
                values += ", GETDATE()";
            }

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(
                LimitedInsertSql(columns, values), connection))
            {
                command.Parameters.AddWithValue("@StudentID", UserId);
                command.Parameters.AddWithValue("@QuizID", quizId);
                command.Parameters.AddWithValue("@Score", score);
                command.Parameters.AddWithValue("@MaxAttempts", MaxAttempts);

                connection.Open();

                object id = command.ExecuteScalar();

                if (id == null || id == DBNull.Value)
                    return 0;

                int saved = Convert.ToInt32(id);

                if (saved == -1)
                    throw new AttemptLimitException(RetakeUsedMessage);

                return saved;
            }
        }

        // Saves the score and every selected answer in ONE transaction, so
        // an attempt is never recorded without its answers. If an answer
        // cannot be written the whole attempt is rolled back and the
        // exception is thrown to the caller.
        //
        // answersProblem is set (and only the score is saved) when the
        // answers table cannot be used at all, or when Results does not
        // return an ID to link the answers to.
        public static int SaveAttempt(
            int quizId, double score, List<QuizQuestion> questions,
            string[] chosenLetters, out string answersProblem)
        {
            answersProblem = null;

            bool tableOk = true;

            try
            {
                EnsureAnswersTable();
            }
            catch (Exception ex)
            {
                tableOk = false;
                answersProblem = ex.Message;
            }

            string dateColumn = FirstColumn("Results", DateColumns);

            string columns = "StudentID, QuizID, Score";
            string values = "@StudentID, @QuizID, @Score";

            if (dateColumn != null)
            {
                columns += ", " + dateColumn;
                values += ", GETDATE()";
            }

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                connection.Open();

                // Disposed without Commit = rolled back.
                using (SqlTransaction transaction =
                    connection.BeginTransaction())
                {
                    int resultId;

                    using (SqlCommand command = new SqlCommand(
                        LimitedInsertSql(columns, values),
                        connection, transaction))
                    {
                        command.Parameters.AddWithValue("@StudentID", UserId);
                        command.Parameters.AddWithValue("@QuizID", quizId);
                        command.Parameters.AddWithValue("@Score", score);
                        command.Parameters.AddWithValue(
                            "@MaxAttempts", MaxAttempts);

                        object id = command.ExecuteScalar();

                        resultId = (id == null || id == DBNull.Value)
                            ? 0 : Convert.ToInt32(id);
                    }

                    // The limit was already reached: nothing was inserted.
                    // Leaving without Commit rolls the transaction back.
                    if (resultId == -1)
                        throw new AttemptLimitException(RetakeUsedMessage);

                    if (tableOk)
                    {
                        if (resultId <= 0)
                        {
                            answersProblem =
                                "The Results table did not return an ID for " +
                                "this attempt, so the answers could not be " +
                                "linked to it.";
                        }
                        else
                        {
                            for (int i = 0; i < questions.Count; i++)
                            {
                                string letter = (chosenLetters != null &&
                                    i < chosenLetters.Length)
                                    ? chosenLetters[i] : null;

                                using (SqlCommand command = new SqlCommand(
                                    "INSERT INTO QuizAttemptAnswers " +
                                    "(ResultID, QuestionID, SelectedOption) " +
                                    "VALUES (@ResultID, @QuestionID, @Option)",
                                    connection, transaction))
                                {
                                    command.Parameters.AddWithValue(
                                        "@ResultID", resultId);
                                    command.Parameters.AddWithValue(
                                        "@QuestionID", questions[i].Id);

                                    SqlParameter option = command.Parameters.Add(
                                        "@Option", SqlDbType.Char, 1);

                                    option.Value = string.IsNullOrEmpty(letter)
                                        ? (object)DBNull.Value
                                        : letter.Substring(0, 1)
                                            .ToUpperInvariant();

                                    command.ExecuteNonQuery();
                                }
                            }
                        }
                    }

                    transaction.Commit();
                    return resultId;
                }
            }
        }

        // ------------------------------------------------------------
        // Stored answers (QuizAttemptAnswers)
        // ------------------------------------------------------------
        private const string AnswersTable = "QuizAttemptAnswers";
        private static bool answersTableReady;

        // True only when the table has exactly the columns this code uses.
        private static bool AnswersTableHasColumns(SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand(
                "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS " +
                "WHERE TABLE_NAME = @T AND COLUMN_NAME IN " +
                "('ResultID', 'QuestionID', 'SelectedOption')", connection))
            {
                command.Parameters.AddWithValue("@T", AnswersTable);
                return Convert.ToInt32(command.ExecuteScalar()) == 3;
            }
        }

        // Creates the table the first time it is needed.
        private static void EnsureAnswersTable()
        {
            if (answersTableReady)
                return;

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(
                    "IF OBJECT_ID('dbo.QuizAttemptAnswers', 'U') IS NULL " +
                    "BEGIN " +
                    " CREATE TABLE dbo.QuizAttemptAnswers (" +
                    "  AnswerID INT IDENTITY(1,1) PRIMARY KEY, " +
                    "  ResultID INT NOT NULL, " +
                    "  QuestionID INT NOT NULL, " +
                    "  SelectedOption CHAR(1) NULL); " +
                    " CREATE INDEX IX_QuizAttemptAnswers_ResultID " +
                    "  ON dbo.QuizAttemptAnswers (ResultID); " +
                    "END", connection))
                {
                    command.ExecuteNonQuery();
                }

                if (!AnswersTableHasColumns(connection))
                    throw new InvalidOperationException(
                        "The table " + AnswersTable +
                        " exists but does not have the expected columns.");
            }

            answersTableReady = true;
        }

        // One row per question: the chosen letter, or NULL when skipped.
        public static void SaveAnswers(
            int resultId, List<QuizQuestion> questions, string[] chosenLetters)
        {
            if (resultId <= 0)
                return;

            EnsureAnswersTable();

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction())
                {
                    for (int i = 0; i < questions.Count; i++)
                    {
                        string letter = (chosenLetters != null &&
                            i < chosenLetters.Length) ? chosenLetters[i] : null;

                        using (SqlCommand command = new SqlCommand(
                            "INSERT INTO QuizAttemptAnswers " +
                            "(ResultID, QuestionID, SelectedOption) " +
                            "VALUES (@ResultID, @QuestionID, @Option)",
                            connection, transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@ResultID", resultId);
                            command.Parameters.AddWithValue(
                                "@QuestionID", questions[i].Id);

                            SqlParameter option = command.Parameters.Add(
                                "@Option", SqlDbType.Char, 1);

                            option.Value = string.IsNullOrEmpty(letter)
                                ? (object)DBNull.Value
                                : letter.Substring(0, 1).ToUpperInvariant();

                            command.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
            }
        }

        // QuestionID -> chosen letter (null = not answered) for one attempt,
        // or null when no answers were stored for it.
        public static Dictionary<int, string> LoadStoredAnswers(int resultId)
        {
            if (resultId <= 0)
                return null;

            Dictionary<int, string> stored = new Dictionary<int, string>();

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                connection.Open();

                // Nothing to read until a quiz has been submitted.
                if (!AnswersTableHasColumns(connection))
                    return null;

                using (SqlCommand command = new SqlCommand(
                    "SELECT QuestionID, SelectedOption FROM QuizAttemptAnswers " +
                    "WHERE ResultID = @ResultID", connection))
                {
                    command.Parameters.AddWithValue("@ResultID", resultId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            stored[Convert.ToInt32(reader["QuestionID"])] =
                                reader["SelectedOption"] == DBNull.Value
                                    ? null
                                    : Convert.ToString(reader["SelectedOption"]);
                        }
                    }
                }
            }

            return stored.Count == 0 ? null : stored;
        }
    }
}