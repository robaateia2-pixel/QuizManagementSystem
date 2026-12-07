using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    public partial class ManageQuestionsForm
    {
        // True while the grid shows every question the teacher owns
        // (opened from the dashboard's Total Questions card).
        private bool showingAllQuestions = false;

        // Runs after the constructor has finished all of its styling, so
        // nothing below is overwritten.
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Same sidebar, spacing and Logout as the other teacher pages.
            TeacherChrome.ApplySidebar(
                pnlSidebar,
                lblDashboard,
                lblManageQuizzes1,
                label1,
                Logout,
                2);

            TeacherChrome.AddHeadingAccent(pnlMain);

            // Replace the old Logout handler (which only hid this form)
            // with the shared one that returns to the login form and
            // closes every teacher page. Removed twice in case it was
            // also wired in the Designer.
            Logout.Click -= Logout_Click;
            Logout.Click -= Logout_Click;
            Logout.Click += (s, args) => TeacherSession.LogOut(this);

            // Clicking X closes the application; logging out does not.
            FormClosed += (s, args) => TeacherSession.OnTeacherFormClosed();

            // This page is created once and only hidden afterwards, so
            // its numbers go stale when quizzes or questions change
            // elsewhere. Refresh whenever it is shown again.
            VisibleChanged += (s, args) =>
            {
                if (Visible)
                    RefreshOnShow();
            };

            // Statistics cards: always read live from the database.
            overviewPanel.VisibleChanged += (s, args) =>
            {
                if (overviewPanel.Visible)
                    RefreshStatistics();
            };

            dgvQuestions.DataSourceChanged +=
                (s, args) => RefreshStatistics();

            RefreshStatistics();

            // Card actions.
            MakeStatCardClickable(quizCard,
                () => OpenTeacherForm(typeof(ManageQuizzesForm)));

            MakeStatCardClickable(questionCard, ShowAllQuestions);
            MakeStatCardClickable(marksCard, ShowAllQuestions);

            // Taller, easier-to-read quiz dropdown.
            StyleQuizDropdown();
        }

        // Total quizzes, questions and marks for the logged-in teacher,
        // counted straight from the database (no sample numbers).
        private void RefreshStatistics()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    int quizzes = Convert.ToInt32(Scalar(connection,
                        @"SELECT COUNT(*)
                          FROM Quizzes
                          WHERE CreatedBy = @TeacherID"));

                    int questions = Convert.ToInt32(Scalar(connection,
                        @"SELECT COUNT(*)
                          FROM Questions q
                          INNER JOIN Quizzes z ON q.QuizID = z.QuizID
                          WHERE z.CreatedBy = @TeacherID"));

                    decimal marks = Convert.ToDecimal(Scalar(connection,
                        @"SELECT ISNULL(SUM(q.Marks), 0)
                          FROM Questions q
                          INNER JOIN Quizzes z ON q.QuizID = z.QuizID
                          WHERE z.CreatedBy = @TeacherID"));

                    lblTotalQuizzesValue.Text = quizzes.ToString();
                    lblTotalQuestionsValue.Text = questions.ToString();
                    lblTotalMarksValue.Text = marks.ToString("0.##");
                }
            }
            catch
            {
                // Keep the numbers already on screen if the query fails.
            }
        }

        private object Scalar(SqlConnection connection, string sql)
        {
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@TeacherID", teacherId);
                return command.ExecuteScalar();
            }
        }

        private void MakeStatCardClickable(Panel card, Action action)
        {
            if (card == null)
                return;

            ShadowPanel shadow = card as ShadowPanel;
            Color normal = shadow != null ? shadow.CardColor : Color.White;

            EventHandler click = (s, args) => action();

            EventHandler enter = (s, args) =>
            {
                if (shadow != null)
                {
                    shadow.CardColor = UIStyler.LightGrey;
                    shadow.Invalidate(true);
                }
            };

            EventHandler leave = (s, args) =>
            {
                if (shadow != null &&
                    !card.ClientRectangle.Contains(
                        card.PointToClient(Cursor.Position)))
                {
                    shadow.CardColor = normal;
                    shadow.Invalidate(true);
                }
            };

            card.Cursor = Cursors.Hand;
            card.Click += click;
            card.MouseEnter += enter;
            card.MouseLeave += leave;

            foreach (Control child in card.Controls)
            {
                child.Cursor = Cursors.Hand;
                child.Click += click;
                child.MouseEnter += enter;
                child.MouseLeave += leave;
            }
        }

        // Reloads the quiz dropdown and the statistics without nagging
        // the user, and keeps the current selection where it still exists.
        private void RefreshOnShow()
        {
            try
            {
                int previousQuizId = 0;

                if (cmbQuizFilter.SelectedValue != null)
                {
                    int.TryParse(
                        cmbQuizFilter.SelectedValue.ToString(),
                        out previousQuizId);
                }

                bool wasShowingAll = showingAllQuestions;

                DataTable quizzes = new DataTable();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT QuizID, QuizTitle
                        FROM Quizzes
                        WHERE CreatedBy = @TeacherID
                        ORDER BY QuizTitle";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@TeacherID", teacherId);

                        connection.Open();

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(command))
                        {
                            adapter.Fill(quizzes);
                        }
                    }
                }

                bool stillExists = false;

                foreach (DataRow row in quizzes.Rows)
                {
                    if (Convert.ToInt32(row["QuizID"]) == previousQuizId)
                        stillExists = true;
                }

                DataRow placeholder = quizzes.NewRow();
                placeholder["QuizID"] = 0;
                placeholder["QuizTitle"] = "Select a quiz...";
                quizzes.Rows.InsertAt(placeholder, 0);

                cmbQuizFilter.DataSource = quizzes;
                cmbQuizFilter.DisplayMember = "QuizTitle";
                cmbQuizFilter.ValueMember = "QuizID";

                if (wasShowingAll)
                {
                    cmbQuizFilter.SelectedIndex = 0;
                    LoadAllQuestions();
                }
                else if (previousQuizId > 0 && stillExists)
                {
                    cmbQuizFilter.SelectedValue = previousQuizId;
                }
                else
                {
                    cmbQuizFilter.SelectedIndex = 0;
                }

                RefreshStatistics();
            }
            catch
            {
                // A failed refresh should never interrupt the user; the
                // previously shown numbers simply stay on screen.
            }
        }

        public void ShowAllQuestions()
        {
            txtSearchQuestion.Clear();

            if (cmbQuizFilter.SelectedIndex > 0)
                cmbQuizFilter.SelectedIndex = 0;

            LoadAllQuestions();
        }

        private void LoadAllQuestions()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            Questions.QuestionID,
                            Questions.QuizID,
                            Questions.QuestionText,
                            Quizzes.QuizTitle,
                            Quizzes.Subject,
                            Questions.[Type] AS [Type],
                            Questions.Marks
                        FROM Questions
                        INNER JOIN Quizzes
                            ON Questions.QuizID = Quizzes.QuizID
                        WHERE Quizzes.CreatedBy = @TeacherID
                        ORDER BY Quizzes.QuizTitle, Questions.QuestionID";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@TeacherID", teacherId);

                        DataTable table = new DataTable();

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(command))
                        {
                            adapter.Fill(table);
                        }

                        dgvQuestions.Columns["colQuestion"]
                            .DataPropertyName = "QuestionText";
                        dgvQuestions.Columns["colQuizName"]
                            .DataPropertyName = "QuizTitle";
                        dgvQuestions.Columns["colSubject"]
                            .DataPropertyName = "Subject";
                        dgvQuestions.Columns["colType"]
                            .DataPropertyName = "Type";
                        dgvQuestions.Columns["colMarks"]
                            .DataPropertyName = "Marks";

                        questionsTable = table;
                        showingAllQuestions = true;

                        dgvQuestions.DataSource = questionsTable;

                        overviewPanel.Visible = false;
                        dgvQuestions.Visible = true;

                        btnBackToOverview.Visible = true;
                        btnBackToOverview.BringToFront();

                        LoadTeacherOverview();
                        UpdateEmptyStateLabel();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load questions: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // The quiz a grid row belongs to: taken from the row itself in
        // "all questions" mode, otherwise from the quiz dropdown.
        private int GetQuizIdForRow(DataRowView rowView)
        {
            if (showingAllQuestions &&
                rowView.Row.Table.Columns.Contains("QuizID"))
            {
                return Convert.ToInt32(rowView["QuizID"]);
            }

            int quizId;

            if (cmbQuizFilter.SelectedValue != null &&
                int.TryParse(cmbQuizFilter.SelectedValue.ToString(),
                    out quizId))
            {
                return quizId;
            }

            return 0;
        }

        private void RefreshQuestionsView(int quizId)
        {
            if (showingAllQuestions)
                LoadAllQuestions();
            else
                LoadQuestions(quizId);
        }
    }
}