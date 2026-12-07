using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    public partial class DashboardForm
    {
        private StudentPage page;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            try
            {
                BuildStudentDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "The dashboard could not be prepared:\n\n" + ex.Message,
                    "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BuildStudentDashboard()
        {
            page = StudentChrome.Begin(
                this, pnlSidebar, pnlMain, lblAppName,
                new[] { lblDashboard, lblTakeQuiz, lblResults, lblProgress },
                Logout, 0, lblWelcome, lblSubtitle,
                "Welcome Back!", "Here's an overview of your quiz activity.");

            // The designer's sample rows are not real data.
            foreach (Control sample in new Control[]
                { panel1, panel2, panel3, panel4, pnlMockRow1 })
                sample.Visible = false;

            string name, email, initials;
            StudentSession.GetAccount(out name, out email, out initials);

            string first = StudentSession.FirstName(name);

            if (first.Length > 0)
                lblWelcome.Text = "Welcome Back, " + first + "!";

            // Data
            DataTable quizzes = null;
            DataTable results = null;

            try
            {
                quizzes = StudentSession.GetAvailableQuizzes();
                results = StudentSession.GetMyResults();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Your quizzes could not be loaded:\n\n" + ex.Message,
                    "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            ResultSummary summary = StudentSession.Summarize(results);
            int available = quizzes == null ? 0 : quizzes.Rows.Count;

            // Stat cards
            int gap = page.S(20);
            int cardWidth = (page.ContentWidth - gap * 3) / 4;
            int cardHeight = page.StatCardHeight;
            int top = lblSubtitle.Bottom + page.S(26);

            string average = summary.Attempts == 0
                ? "-" : StudentSession.Pct(summary.Average);

            string best = summary.Attempts == 0
                ? "-" : StudentSession.Pct(summary.Highest);

            StudentChrome.StatCard(page, pnlTotalQuizzes,
                lblTotalQuizzesTitle, lblTotalQuizzesValue,
                "AVAILABLE QUIZZES", available.ToString(),
                new Rectangle(page.Margin, top, cardWidth, cardHeight));

            StudentChrome.StatCard(page, pnlTotalQuestions,
                lblTotalQuestionsTitle, lblTotalQuestionsValue,
                "QUIZZES COMPLETED", summary.QuizzesTaken.ToString(),
                new Rectangle(page.Margin + (cardWidth + gap), top,
                    cardWidth, cardHeight));

            StudentChrome.StatCard(page, pnlAverageScore,
                lblAverageScoreTitle, lblAverageScoreValue,
                "AVERAGE SCORE", average,
                new Rectangle(page.Margin + (cardWidth + gap) * 2, top,
                    cardWidth, cardHeight));

            StudentChrome.StatCard(page, pnlStudents,
                lblStudentsTitle, lblStudentsValue,
                "BEST SCORE", best,
                new Rectangle(page.Margin + (cardWidth + gap) * 3, top,
                    cardWidth, cardHeight));

            StudentChrome.MakeClickable(pnlTotalQuizzes, () =>
            {
                StudentSession.SelectedQuizId = 0;
                StudentSession.Open(this, typeof(TakeQuizForm));
            });

            StudentChrome.MakeClickable(pnlTotalQuestions, () =>
                StudentSession.Open(this, typeof(ResultsForm)));

            StudentChrome.MakeClickable(pnlAverageScore, () =>
                StudentSession.Open(this, typeof(ProgressForm)));

            StudentChrome.MakeClickable(pnlStudents, () =>
                StudentSession.Open(this, typeof(ProgressForm)));

            // Quiz overview table
            lblRecentQuizzes.Text = "Available Quizzes";
            lblRecentQuizzes.AutoSize = true;
            lblRecentQuizzes.Location = new Point(
                page.Margin, pnlTotalQuizzes.Bottom + page.S(30));

            dgvRecentQuizzes.SetBounds(
                page.Margin, lblRecentQuizzes.Bottom + page.S(12),
                page.ContentWidth, page.S(300));

            colQuizName.HeaderText = "Quiz Name";
            colSubject.HeaderText = "Subject";
            colDate.HeaderText = "Best Score";
            colStatus.HeaderText = "Status";

            // Same table design as the teacher dashboard.
            DashboardTableStyle.Apply(dgvRecentQuizzes, 3, btnViewAllQuizzes);

            dgvRecentQuizzes.Rows.Clear();

            if (quizzes != null)
            {
                foreach (DataRow row in quizzes.Rows)
                {
                    int quizId = Convert.ToInt32(row["QuizID"]);
                    string subject = Convert.ToString(row["Subject"]);

                    double bestScore;
                    bool taken = summary.BestByQuiz.TryGetValue(
                        quizId, out bestScore);

                    int index = dgvRecentQuizzes.Rows.Add(
                        Convert.ToString(row["QuizTitle"]),
                        subject.Length > 0 ? subject : "-",
                        taken ? StudentSession.Pct(bestScore) : "Not taken",
                        taken ? "Completed" : "Active");

                    dgvRecentQuizzes.Rows[index].Tag = quizId;
                }

                if (quizzes.Rows.Count == 0)
                {
                    dgvRecentQuizzes.Rows.Add(
                        "No quizzes are available right now.", "", "", "");
                }
            }

            dgvRecentQuizzes.CellClick += (s, args) =>
            {
                if (args.RowIndex < 0)
                    return;

                object tag = dgvRecentQuizzes.Rows[args.RowIndex].Tag;

                if (tag is int)
                    StudentSession.OpenQuiz(this, (int)tag);
            };

            dgvRecentQuizzes.CellMouseEnter += (s, args) =>
            {
                if (args.RowIndex >= 0 &&
                    dgvRecentQuizzes.Rows[args.RowIndex].Tag is int)
                    dgvRecentQuizzes.Cursor = Cursors.Hand;
            };

            dgvRecentQuizzes.CellMouseLeave += (s, args) =>
                dgvRecentQuizzes.Cursor = Cursors.Default;

            btnViewAllQuizzes.Text = "Take a Quiz";
            StudentChrome.Primary(page, btnViewAllQuizzes);

            btnViewAllQuizzes.Click += (s, args) =>
            {
                StudentSession.SelectedQuizId = 0;
                StudentSession.Open(this, typeof(TakeQuizForm));
            };

            pnlMain.Invalidate();
        }
    }
}