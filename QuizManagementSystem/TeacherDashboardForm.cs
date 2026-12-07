using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    public partial class TeacherDashboardForm : Form
    {
        private int teacherId;

        // How far the recent-quizzes table is moved to the right.
        private const int TableShift = 20;

        private Label lblRecentEmpty;
        private readonly ToolTip cardToolTip = new ToolTip();
        private readonly Font statusFont =
            new Font("Century Gothic", 9F, FontStyle.Bold);

        // Account menu (top-right).
        private AccountButton accountButton;
        private string accountName = "";
        private string accountEmail = "";

        // Remembered for each row of the recent-quizzes table.
        private class DashboardQuiz
        {
            public int QuizID;
            public string Status;   // raw database value
        }

        public TeacherDashboardForm(int userId)
        {
            InitializeComponent();

            teacherId = userId;

            RoundCorners(pnlMain, 20);

            RemoveDemoRows();
            RemoveSidebarLogout();
            ApplyModernStyling();
            SetupInteractions();
            SetupAccountMenu();

            // lblManageQuizzes1.Click is already wired in the Designer;
            // subscribing again made it fire twice.
            lblManageQuestions.Click += lblManageQuestions_Click;

            lblManageQuizzes1.Cursor = Cursors.Hand;
            lblManageQuestions.Cursor = Cursors.Hand;

            FormClosed += TeacherDashboardForm_FormClosed;

            // Reload the figures every time the dashboard is shown again
            // (it is hidden, not closed, when the teacher navigates away).
            VisibleChanged += TeacherDashboardForm_VisibleChanged;

            // Re-fit the card titles once the form has its final scaling.
            Shown += (s, e) => FitCardTitles();

            LoadDashboardData();
        }

        private void TeacherDashboardForm_VisibleChanged(
            object sender, EventArgs e)
        {
            if (Visible)
                LoadDashboardData();
        }

        // ---------------------------------------------------------------
        // Remove the hardcoded sample rows from the designer
        // ---------------------------------------------------------------
        private void RemoveDemoRows()
        {
            Panel[] demoRows =
            {
                pnlMockRow1, panel1, panel2, panel3, panel4
            };

            foreach (Panel row in demoRows)
            {
                pnlMain.Controls.Remove(row);
                row.Dispose();
            }
        }

        // ---------------------------------------------------------------
        // Logout now lives in the account menu, not the sidebar.
        // ---------------------------------------------------------------
        private void RemoveSidebarLogout()
        {
            pnlSidebar.Controls.Remove(Logout);
            Logout.Dispose();
        }

        // ---------------------------------------------------------------
        // Styling
        // ---------------------------------------------------------------
        private void ApplyModernStyling()
        {
            BackColor = UIStyler.OffWhite;
            pnlMain.BackColor = UIStyler.OffWhite;
            pnlMain.ForeColor = UIStyler.Navy;

            // ----- Sidebar -----
            UIStyler.StyleSidebar(pnlSidebar);

            Label[] navItems =
            {
                lblDashboard,
                lblManageQuizzes1,
                lblManageQuestions
            };

            foreach (Label item in navItems)
                UIStyler.StyleNavigationItem(item);

            UIStyler.StyleSelectedNavigationItem(lblDashboard);

            // Standard 9F bold sidebar font, applied last so nothing
            // overwrites it.
            NavigationFont.Apply(navItems);

            // ----- Stat cards -----
            StyleStatCard(pnlTotalQuizzes,
                lblTotalQuizzesTitle, lblTotalQuizzesValue);
            StyleStatCard(pnlTotalQuestions,
                lblTotalQuestionsTitle, lblTotalQuestionsValue);
            StyleStatCard(pnlStudents,
                lblStudentsTitle, lblStudentsValue);
            StyleStatCard(pnlAverageScore,
                lblAverageScoreTitle, lblAverageScoreValue);

            FitCardTitles();

            // ----- Recent quizzes table -----
            UIStyler.StyleDataGridView(dgvRecentQuizzes);

            dgvRecentQuizzes.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRecentQuizzes.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;
            dgvRecentQuizzes.GridColor = Color.FromArgb(230, 235, 243);
            dgvRecentQuizzes.AllowUserToResizeRows = false;
            dgvRecentQuizzes.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(10, 0, 0, 0);
            dgvRecentQuizzes.DefaultCellStyle.Padding =
                new Padding(10, 0, 0, 0);

            colQuizName.FillWeight = 35;
            colSubject.FillWeight = 25;
            colDate.FillWeight = 20;
            colStatus.FillWeight = 20;
            colDate.SortMode = DataGridViewColumnSortMode.NotSortable;

            // Move the table to the right (size unchanged).
            dgvRecentQuizzes.Left += TableShift;
            dgvRecentQuizzes.Anchor =
                AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            UIStyler.RoundControl(dgvRecentQuizzes, 8);

            AddShadowBehind(new Rectangle(
                dgvRecentQuizzes.Left - 10,
                dgvRecentQuizzes.Top - 10,
                dgvRecentQuizzes.Width + 20,
                dgvRecentQuizzes.Height + 20), 12);

            // Empty-state message shown over the table body.
            int headerHeight = dgvRecentQuizzes.ColumnHeadersHeight;

            lblRecentEmpty = new Label();
            lblRecentEmpty.Name = "lblRecentEmpty";
            lblRecentEmpty.Text =
                "No quizzes to show yet.\r\n" +
                "Open Manage Quizzes to create or restore a quiz.";
            lblRecentEmpty.Font = new Font("Century Gothic", 9.5F);
            lblRecentEmpty.ForeColor = UIStyler.MutedText;
            lblRecentEmpty.BackColor = UIStyler.White;
            lblRecentEmpty.TextAlign = ContentAlignment.MiddleCenter;
            lblRecentEmpty.Bounds = new Rectangle(
                dgvRecentQuizzes.Left,
                dgvRecentQuizzes.Top + headerHeight,
                dgvRecentQuizzes.Width,
                dgvRecentQuizzes.Height - headerHeight);
            lblRecentEmpty.Visible = false;

            pnlMain.Controls.Add(lblRecentEmpty);
            lblRecentEmpty.BringToFront();

            // ----- Button -----
            UIStyler.StyleButton(
                btnViewAllQuizzes, UIStyler.Navy, UIStyler.White, 12);
            btnViewAllQuizzes.Left =
                dgvRecentQuizzes.Left +
                (dgvRecentQuizzes.Width - btnViewAllQuizzes.Width) / 2;
        }

        private void StyleStatCard(Panel card, Label title, Label value)
        {
            UIStyler.StylePanel(card, UIStyler.White, 12);
            AddShadowBehind(card.Bounds, 12);

            // Wide and tall enough for the full heading, with wrapping
            // prevented by FitCardTitles (which sizes the font to fit).
            title.AutoSize = false;
            title.UseCompatibleTextRendering = false;
            title.SetBounds(15, 12, card.Width - 25, 30);
            title.TextAlign = ContentAlignment.MiddleLeft;

            value.AutoSize = false;
            value.SetBounds(15, 45, 215, 60);
            value.TextAlign = ContentAlignment.MiddleLeft;
        }

        // Gives all four card headings the same font size: the largest
        // size (up to 9F) at which the longest heading fits on one line.
        private void FitCardTitles()
        {
            Label[] titles =
            {
                lblTotalQuizzesTitle,
                lblTotalQuestionsTitle,
                lblStudentsTitle,
                lblAverageScoreTitle
            };

            float size = 9F;

            foreach (Label title in titles)
            {
                size = Math.Min(size,
                    LargestFittingSize(title, 9F, 7F));
            }

            foreach (Label title in titles)
            {
                title.Font = new Font(
                    "Century Gothic", size, FontStyle.Regular);
            }
        }

        private float LargestFittingSize(
            Label label, float startSize, float minSize)
        {
            float size = startSize;

            while (size > minSize)
            {
                using (Font test = new Font(
                    "Century Gothic", size, FontStyle.Regular))
                {
                    int textWidth = TextRenderer.MeasureText(
                        label.Text, test, Size.Empty,
                        TextFormatFlags.NoPadding).Width;

                    if (textWidth <= label.Width - 6)
                        break;
                }

                size -= 0.25F;
            }

            return size;
        }

        // ShadowPanel paints its card at offset (5,5) with size
        // (Width-13, Height-13), so the panel is made larger to match.
        private void AddShadowBehind(Rectangle surface, int radius)
        {
            ShadowPanel shadow = new ShadowPanel();

            shadow.SetBounds(
                surface.Left - 5,
                surface.Top - 5,
                surface.Width + 13,
                surface.Height + 13);

            UIStyler.StyleShadowPanel(shadow, UIStyler.White, radius);

            pnlMain.Controls.Add(shadow);
            shadow.SendToBack();
        }

        // ---------------------------------------------------------------
        // Account menu: small profile icon, top-right
        // ---------------------------------------------------------------
        private void SetupAccountMenu()
        {
            TeacherSession.LoadAccountInfo(
                teacherId, out accountName, out accountEmail);

            accountButton = new AccountButton();
            accountButton.Name = "btnAccount";
            accountButton.Initials =
                TeacherSession.GetInitials(accountName);

            int size = lblSubtitle.Height + 12;
            accountButton.Size = new Size(size, size);

            // The circle's right edge lines up with the right edge of the
            // stat cards; vertically it is centred on the heading row.
            accountButton.Left =
                pnlAverageScore.Right - size + accountButton.Pad;

            accountButton.Top =
                lblWelcome.Top + (lblWelcome.Height - size) / 2;

            accountButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            accountButton.Click += AccountButton_Click;

            cardToolTip.SetToolTip(accountButton, "Account");

            pnlMain.Controls.Add(accountButton);
            accountButton.BringToFront();
        }

        private void AccountButton_Click(object sender, EventArgs e)
        {
            // Ignore the click that just closed the dropdown.
            if (Math.Abs(
                Environment.TickCount - accountButton.LastClosedTick) < 250)
                return;

            AccountPopup popup = new AccountPopup(
                accountName,
                accountEmail,
                TeacherSession.GetInitials(accountName),
                DeviceDpi / 96F);

            Rectangle area = Screen.FromControl(accountButton).WorkingArea;

            // Right-aligned with the icon, just below it.
            Point anchor = accountButton.PointToScreen(new Point(
                accountButton.Width - accountButton.Pad,
                accountButton.Height - accountButton.Pad + 6));

            int cardLeft = anchor.X - popup.CardWidth;
            int cardTop = anchor.Y;

            if (cardLeft < area.Left + 4)
                cardLeft = area.Left + 4;

            popup.Location = new Point(
                cardLeft - popup.ShadowMargin,
                cardTop - popup.ShadowMargin);

            popup.FormClosed += (s, args) =>
            {
                bool logout = popup.LogoutChosen;

                if (!accountButton.IsDisposed)
                {
                    accountButton.IsOpen = false;
                    accountButton.LastClosedTick = Environment.TickCount;
                    accountButton.RefreshHover();
                }

                popup.Dispose();

                if (logout)
                {
                    // Run after the dropdown has fully closed.
                    BeginInvoke(new Action(() =>
                        TeacherSession.LogOut(this)));
                }
            };

            accountButton.IsOpen = true;
            popup.Show(this);
        }

        // ---------------------------------------------------------------
        // Interactions: clickable cards, button and table
        // ---------------------------------------------------------------
        private void SetupInteractions()
        {
            MakeCardClickable(pnlTotalQuizzes,
                "Click to view all your quizzes",
                OpenManageQuizzes);

            MakeCardClickable(pnlTotalQuestions,
                "Click to view all your questions",
                OpenAllQuestions);

            MakeCardClickable(pnlStudents,
                "Click to view your students",
                OpenStudentsView);

            MakeCardClickable(pnlAverageScore,
                "Click to view student results",
                OpenResultsView);

            btnViewAllQuizzes.Click += (s, e) => OpenManageQuizzes();

            dgvRecentQuizzes.CellFormatting += dgvRecentQuizzes_CellFormatting;
            dgvRecentQuizzes.CellClick += dgvRecentQuizzes_CellClick;
            dgvRecentQuizzes.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    dgvRecentQuizzes.Cursor = Cursors.Hand;
            };
            dgvRecentQuizzes.CellMouseLeave += (s, e) =>
            {
                dgvRecentQuizzes.Cursor = Cursors.Default;
            };
        }

        // Makes the whole card (and every label on it) clickable with a
        // hand cursor and a subtle hover colour.
        private void MakeCardClickable(
            Panel card, string toolTipText, Action onClick)
        {
            List<Control> targets = new List<Control>();
            targets.Add(card);

            foreach (Control child in card.Controls)
                targets.Add(child);

            foreach (Control target in targets)
            {
                target.Cursor = Cursors.Hand;
                cardToolTip.SetToolTip(target, toolTipText);

                target.Click += (s, e) => onClick();

                target.MouseEnter += (s, e) =>
                {
                    card.BackColor = UIStyler.LightGrey;
                };

                target.MouseLeave += (s, e) =>
                {
                    // Ignore leaving a label while still inside the card.
                    if (!card.ClientRectangle.Contains(
                        card.PointToClient(Cursor.Position)))
                    {
                        card.BackColor = UIStyler.White;
                    }
                };
            }
        }

        private void dgvRecentQuizzes_CellFormatting(
            object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 ||
                e.ColumnIndex != colStatus.Index ||
                e.Value == null)
                return;

            DashboardQuiz quiz =
                dgvRecentQuizzes.Rows[e.RowIndex].Tag as DashboardQuiz;

            e.CellStyle.Font = statusFont;
            e.CellStyle.ForeColor = QuizStatus.GetColor(
                quiz != null ? quiz.Status : "");
        }

        // Draft rows open the quiz for editing; any other row opens
        // Manage Quizzes.
        private void dgvRecentQuizzes_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DashboardQuiz quiz =
                dgvRecentQuizzes.Rows[e.RowIndex].Tag as DashboardQuiz;

            if (quiz != null && QuizStatus.Is(quiz.Status, QuizStatus.Draft))
            {
                using (CreateQuizForm form =
                    new CreateQuizForm(teacherId, quiz.QuizID))
                {
                    form.ShowDialog(this);
                }

                // Reload after the click has finished processing.
                BeginInvoke(new Action(LoadDashboardData));
            }
            else
            {
                OpenManageQuizzes();
            }
        }

        // ---------------------------------------------------------------
        // Real data from QuizManagementDB
        // ---------------------------------------------------------------
        private object ScalarForTeacher(SqlConnection connection, string sql)
        {
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@TeacherID", teacherId);
                return command.ExecuteScalar();
            }
        }

        private void LoadDashboardData()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Total quizzes: every status (Draft, Published,
                    // Closed and Archived).
                    lblTotalQuizzesValue.Text = Convert.ToInt32(
                        ScalarForTeacher(connection,
                            @"SELECT COUNT(*)
                              FROM Quizzes
                              WHERE CreatedBy = @TeacherID")).ToString();

                    // Total questions across the teacher's quizzes
                    lblTotalQuestionsValue.Text = Convert.ToInt32(
                        ScalarForTeacher(connection,
                            @"SELECT COUNT(*)
                              FROM Questions q
                              INNER JOIN Quizzes z ON q.QuizID = z.QuizID
                              WHERE z.CreatedBy = @TeacherID")).ToString();

                    // Students who have taken one of the teacher's quizzes
                    lblStudentsValue.Text = Convert.ToInt32(
                        ScalarForTeacher(connection,
                            @"SELECT COUNT(DISTINCT r.StudentID)
                              FROM Results r
                              INNER JOIN Quizzes z ON r.QuizID = z.QuizID
                              WHERE z.CreatedBy = @TeacherID")).ToString();

                    // Average score (percentage) across those results
                    string averageSql = TeacherResultsForm.ScoreIsPercentage
                        ? @"SELECT AVG(CAST(r.Score AS float))
                            FROM Results r
                            INNER JOIN Quizzes z ON r.QuizID = z.QuizID
                            WHERE z.CreatedBy = @TeacherID"
                        : @"SELECT AVG(CASE WHEN tm.TotalMarks > 0
                                THEN r.Score * 100.0 / tm.TotalMarks END)
                            FROM Results r
                            INNER JOIN Quizzes z ON r.QuizID = z.QuizID
                            LEFT JOIN
                            (
                                SELECT QuizID, SUM(Marks) AS TotalMarks
                                FROM Questions
                                GROUP BY QuizID
                            ) tm ON tm.QuizID = z.QuizID
                            WHERE z.CreatedBy = @TeacherID";

                    object average = ScalarForTeacher(connection, averageSql);

                    lblAverageScoreValue.Text =
                        (average == null || average == DBNull.Value)
                        ? "N/A"
                        : Convert.ToDouble(average).ToString("0.#") + "\uFF05";

                    // Recent quizzes (newest first). Archived quizzes are
                    // kept out of this normal list.
                    dgvRecentQuizzes.Rows.Clear();

                    using (SqlCommand command = new SqlCommand(
                        @"SELECT TOP 4
                              QuizID, QuizTitle, Subject,
                              CreatedDate, QuizStatus
                          FROM Quizzes
                          WHERE CreatedBy = @TeacherID
                            AND QuizStatus <> 'Archived'
                          ORDER BY CreatedDate DESC", connection))
                    {
                        command.Parameters.AddWithValue(
                            "@TeacherID", teacherId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string subject =
                                    reader["Subject"] == DBNull.Value
                                    ? "" : reader["Subject"].ToString();

                                string date =
                                    reader["CreatedDate"] == DBNull.Value
                                    ? "" : Convert.ToDateTime(
                                        reader["CreatedDate"])
                                        .ToString("dd/MM/yyyy");

                                string rawStatus =
                                    reader["QuizStatus"] == DBNull.Value
                                    ? "" : reader["QuizStatus"].ToString();

                                int rowIndex = dgvRecentQuizzes.Rows.Add(
                                    reader["QuizTitle"].ToString(),
                                    subject,
                                    date,
                                    QuizStatus.ToDisplay(rawStatus));

                                DashboardQuiz quiz = new DashboardQuiz();
                                quiz.QuizID =
                                    Convert.ToInt32(reader["QuizID"]);
                                quiz.Status = rawStatus;

                                dgvRecentQuizzes.Rows[rowIndex].Tag = quiz;
                            }
                        }
                    }

                    dgvRecentQuizzes.ClearSelection();
                    lblRecentEmpty.Visible =
                        dgvRecentQuizzes.Rows.Count == 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load dashboard data: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ---------------------------------------------------------------
        // Navigation
        // ---------------------------------------------------------------
        private void RoundCorners(Control control, int radius)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                int diameter = radius * 2;

                path.AddArc(0, 0, diameter, diameter, 180, 90);
                path.AddArc(control.Width - diameter, 0,
                    diameter, diameter, 270, 90);
                path.AddArc(control.Width - diameter,
                    control.Height - diameter,
                    diameter, diameter, 0, 90);
                path.AddArc(0, control.Height - diameter,
                    diameter, diameter, 90, 90);

                path.CloseFigure();
                control.Region = new Region(path);
            }
        }

        private void OpenTeacherForm(Type formType)
        {
            Form targetForm = null;

            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm.GetType() == formType)
                {
                    targetForm = openForm;
                    break;
                }
            }

            if (targetForm == null)
            {
                if (formType == typeof(ManageQuizzesForm))
                {
                    targetForm = new ManageQuizzesForm(teacherId);
                }
                else if (formType == typeof(ManageQuestionsForm))
                {
                    targetForm = new ManageQuestionsForm(teacherId);
                }
            }

            if (targetForm == null || targetForm == this)
                return;

            Hide();

            targetForm.Show();
            targetForm.WindowState = FormWindowState.Normal;
            targetForm.BringToFront();
            targetForm.Activate();
        }

        private void OpenManageQuizzes()
        {
            OpenTeacherForm(typeof(ManageQuizzesForm));
        }

        // Opens Manage Questions showing every question the teacher owns,
        // with the quiz each question belongs to.
        private void OpenAllQuestions()
        {
            ManageQuestionsForm target = null;

            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm is ManageQuestionsForm)
                {
                    target = (ManageQuestionsForm)openForm;
                    break;
                }
            }

            if (target == null)
                target = new ManageQuestionsForm(teacherId);

            target.ShowAllQuestions();

            Hide();

            target.Show();
            target.WindowState = FormWindowState.Normal;
            target.BringToFront();
            target.Activate();
        }

        private void OpenStudentsView()
        {
            using (TeacherStudentsForm form =
                new TeacherStudentsForm(teacherId))
            {
                form.ShowDialog(this);
            }
        }

        private void OpenResultsView()
        {
            using (TeacherResultsForm form =
                new TeacherResultsForm(teacherId))
            {
                form.ShowDialog(this);
            }
        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {
        }

        private void lblManageQuizzes1_Click(object sender, EventArgs e)
        {
            OpenTeacherForm(typeof(ManageQuizzesForm));
        }

        private void lblManageQuestions_Click(object sender, EventArgs e)
        {
            OpenTeacherForm(typeof(ManageQuestionsForm));
        }

        // The sidebar Logout label has been removed, but the Designer
        // file still references this handler, so it must remain.
        private void Logout_Click(object sender, EventArgs e)
        {
            TeacherSession.LogOut(this);
        }

        // Clicking X closes the application; logging out does not.
        private void TeacherDashboardForm_FormClosed(
            object sender, FormClosedEventArgs e)
        {
            TeacherSession.OnTeacherFormClosed();
        }
    }
}