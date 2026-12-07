using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    public partial class TakeQuizForm : IStudentPage
    {
        private StudentPage page;

        private List<QuizQuestion> questions = new List<QuizQuestion>();
        private string[] answers = new string[0];
        private int current;
        private int quizId;
        private int minutes;
        private DateTime startedAt;

        private System.Windows.Forms.Timer quizTimer;
        private bool inProgress;
        private bool submitted;
        private bool leaveConfirmed;
        private bool suppressChange;

        private RadioButton[] options;
        private readonly string[] letters = { "A", "B", "C", "D" };

        private SoftDropDown cboQuiz;
        private List<int> pickerIds = new List<int>();

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            try
            {
                BuildTakeQuiz();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "The quiz page could not be prepared:\n\n" + ex.Message,
                    "Take Quiz", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ------------------------------------------------------------
        // Leaving the page
        // ------------------------------------------------------------
        public bool ConfirmLeave()
        {
            if (!inProgress || submitted || leaveConfirmed)
                return true;

            DialogResult result = MessageBox.Show(
                this,
                "Leave this quiz? Your answers so far will not be saved.",
                "Leave Quiz",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                leaveConfirmed = true;
                return true;
            }

            return false;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!StudentSession.IsLoggingOut && !ConfirmLeave())
            {
                e.Cancel = true;
                return;
            }

            base.OnFormClosing(e);
        }

        // ------------------------------------------------------------
        // Setup
        // ------------------------------------------------------------
        private void BuildTakeQuiz()
        {
            page = StudentChrome.Begin(
                this, pnlSidebar, pnlMain, lblAppName,
                new[] { lblDashboard, label2, lblResults, label1 },
                Logout, 1, lblTakeQuiz, lblSubtitle,
                "Take Quiz", "Answer questions and track your progress");

            StudentChrome.PlaceBackButton(page, btnBackDashboard);

            options = new[] { rdoOptionA, rdoOptionB, rdoOptionC, rdoOptionD };

            foreach (RadioButton r in options)
            {
                StudentChrome.StyleOption(page, r);
                r.CheckedChanged += Option_CheckedChanged;
            }

            // Quiz banner
            pnlQuizInfo.SetBounds(
                page.Margin, lblSubtitle.Bottom + page.S(24),
                page.ContentWidth, page.S(110));

            StudentChrome.AddCard(page, pnlQuizInfo, UIStyler.Navy, page.S(18));

            lblQuizName.Font = StudentChrome.F(10.875F, true);
            lblQuizName.ForeColor = Color.White;
            lblQuizName.Location = new Point(page.S(30), page.S(16));

            lblQuestionCount.Font = StudentChrome.F(10.125F, false);
            lblQuestionCount.ForeColor = Color.FromArgb(220, 225, 235);

            lblTimer.Font = StudentChrome.F(12F, true);
            lblTimer.ForeColor = Color.White;

            pnlQuizInfo.Paint += PaintQuizProgress;

            // Question card
            StudentChrome.AddCard(
                page, pnlQuestion, UIStyler.LightGrey, page.S(18));

            lblQuestionNumber.AutoSize = true;
            lblQuestionNumber.Font = StudentChrome.F(9F, true);
            lblQuestionNumber.ForeColor = UIStyler.MutedText;

            lblQuestionText.AutoSize = false;
            lblQuestionText.Font = StudentChrome.F(13.875F, true);
            lblQuestionText.ForeColor = UIStyler.Navy;

            // Navigation row
            pnlNavigation.BackColor = UIStyler.OffWhite;

            StudentChrome.Secondary(page, btnPreviousQuestion);
            StudentChrome.Primary(page, btnNextQuestion);
            StudentChrome.Primary(page, btnSubmitQuiz);
            btnSubmitQuiz.BackColor = UIStyler.SelectedNavigation;

            btnPreviousQuestion.Size = new Size(page.S(190), page.S(52));
            btnNextQuestion.Size = new Size(page.S(230), page.S(52));
            btnSubmitQuiz.Size = new Size(page.S(210), page.S(52));

            lblProgress.AutoSize = false;
            lblProgress.Font = StudentChrome.F(9F, true);
            lblProgress.ForeColor = UIStyler.Navy;
            lblProgress.TextAlign = ContentAlignment.MiddleLeft;

            quizTimer = new System.Windows.Forms.Timer();
            quizTimer.Interval = 1000;
            quizTimer.Tick += QuizTimer_Tick;

            FormClosed += (s, args) =>
            {
                quizTimer.Stop();
                quizTimer.Dispose();
            };

            btnNextQuestion.Click += (s, args) => NextClicked();

            // The designer already wires btnPreviousQuestion_Click (empty);
            // this extra handler does the work.
            btnPreviousQuestion.Click += (s, args) => ShowQuestion(current - 1);

            btnSubmitQuiz.Click += (s, args) => SubmitQuiz(false);

            // Lay the page out once more when the window is really on
            // screen, so the first question is measured at its final size.
            Shown += (s, args) => LayoutPage();

            if (StudentSession.SelectedQuizId > 0)
            {
                int id = StudentSession.SelectedQuizId;
                StudentSession.SelectedQuizId = 0;
                StartQuiz(id);
            }
            else
            {
                ShowPicker();
            }
        }

        // ------------------------------------------------------------
        // Choosing a quiz
        // ------------------------------------------------------------
        private void ShowPicker()
        {
            inProgress = false;
            quizTimer.Stop();

            DataTable quizzes = null;

            try
            {
                quizzes = StudentSession.GetAvailableQuizzes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "The quizzes could not be loaded:\n\n" + ex.Message,
                    "Take Quiz", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            int count = quizzes == null ? 0 : quizzes.Rows.Count;

            if (cboQuiz == null)
            {
                // Rounded drop-down (replaces the system combo box).
                cboQuiz = new SoftDropDown();
                cboQuiz.Font = StudentChrome.F(10.5F, false);
                cboQuiz.Radius = page.S(12);
                cboQuiz.Height = page.S(50);

                pnlQuestion.Controls.Add(cboQuiz);
            }

            cboQuiz.ClearItems();
            pickerIds.Clear();

            if (quizzes != null)
            {
                foreach (DataRow row in quizzes.Rows)
                {
                    pickerIds.Add(Convert.ToInt32(row["QuizID"]));

                    cboQuiz.AddItem(
                        Convert.ToString(row["QuizTitle"]) + "   \u00B7   " +
                        Convert.ToString(row["QuestionCount"]) + " questions");
                }
            }

            if (count > 0)
                cboQuiz.SelectedIndex = 0;

            lblQuizName.Text = "No quiz selected";
            lblQuestionCount.Text = count + (count == 1 ? " quiz" : " quizzes") +
                " available";
            lblTimer.Text = "";

            lblQuestionNumber.Text = "CHOOSE A QUIZ";

            lblQuestionText.Text = count == 0
                ? "No quizzes are available right now. Please check again later."
                : "Select a quiz from the list, then press Start Quiz.";

            foreach (RadioButton r in options)
                r.Visible = false;

            cboQuiz.Visible = count > 0;

            btnPreviousQuestion.Visible = false;
            btnSubmitQuiz.Visible = false;
            btnNextQuestion.Visible = true;
            btnNextQuestion.Enabled = count > 0;
            btnNextQuestion.Text = "Start Quiz \u203A";

            lblProgress.Text = "";

            LayoutPage();
            pnlQuizInfo.Invalidate();
        }

        private void NextClicked()
        {
            if (!inProgress)
            {
                if (cboQuiz == null || cboQuiz.SelectedIndex < 0)
                {
                    MessageBox.Show(this, "Please choose a quiz first.",
                        "Take Quiz", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                StartQuiz(pickerIds[cboQuiz.SelectedIndex]);
                return;
            }

            ShowQuestion(current + 1);
        }

        private void StartQuiz(int id)
        {
            string title;
            int limit;

            // Attempts are counted per student and per quiz, from the
            // database.
            //   0 attempts : start normally
            //   1 attempt  : ask whether to retake
            //   2 or more  : the retake has been used, do not start
            int attempts;

            try
            {
                attempts = StudentSession.CountAttempts(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Your previous attempts could not be checked:\n\n" +
                    ex.Message,
                    "Take Quiz", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ShowPicker();
                return;
            }

            if (attempts >= StudentSession.MaxAttempts)
            {
                MessageBox.Show(this,
                    StudentSession.RetakeUsedMessage,
                    "Take Quiz", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                ShowPicker();
                return;
            }

            if (attempts > 0 && !RetakePrompt.Ask(this))
            {
                // Cancel: back to the quiz list, nothing is created.
                ShowPicker();
                return;
            }

            try
            {
                if (!StudentSession.GetQuizInfo(id, out title, out limit))
                {
                    MessageBox.Show(this,
                        "This quiz is not available.",
                        "Take Quiz", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    ShowPicker();
                    return;
                }

                questions = StudentSession.LoadQuestions(id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "The quiz could not be loaded:\n\n" + ex.Message,
                    "Take Quiz", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ShowPicker();
                return;
            }

            if (questions.Count == 0)
            {
                MessageBox.Show(this, "This quiz has no questions yet.",
                    "Take Quiz", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                ShowPicker();
                return;
            }

            quizId = id;
            minutes = limit;
            answers = new string[questions.Count];
            current = 0;
            startedAt = DateTime.Now;
            inProgress = true;
            submitted = false;
            leaveConfirmed = false;

            lblQuizName.Text = title;

            if (cboQuiz != null)
                cboQuiz.Visible = false;

            btnNextQuestion.Enabled = true;
            btnNextQuestion.Text = "Next Question \u203A";
            btnSubmitQuiz.Visible = true;

            QuizTimer_Tick(null, EventArgs.Empty);
            quizTimer.Start();

            ShowQuestion(0);
        }

        // ------------------------------------------------------------
        // Questions
        // ------------------------------------------------------------
        private void ShowQuestion(int index)
        {
            if (!inProgress || index < 0 || index >= questions.Count)
                return;

            current = index;
            QuizQuestion q = questions[index];

            suppressChange = true;

            lblQuestionNumber.Text = "QUESTION " + (index + 1);
            lblQuestionText.Text = q.Text;
            lblQuestionCount.Text =
                "Question " + (index + 1) + " of " + questions.Count;

            for (int k = 0; k < 4; k++)
            {
                string text = q.Options[k];
                bool has = !string.IsNullOrWhiteSpace(text);

                options[k].Visible = has;
                options[k].Text = letters[k] + "      " + (text ?? "");
                options[k].Checked = answers[index] == letters[k];
            }

            suppressChange = false;

            btnPreviousQuestion.Visible = true;
            btnPreviousQuestion.Enabled = index > 0;
            btnNextQuestion.Visible = index < questions.Count - 1;
            btnSubmitQuiz.Visible = true;

            UpdateProgress();
            LayoutPage();
        }

        private void Option_CheckedChanged(object sender, EventArgs e)
        {
            if (suppressChange || !inProgress)
                return;

            RadioButton r = (RadioButton)sender;

            if (!r.Checked)
                return;

            for (int k = 0; k < 4; k++)
            {
                if (options[k] == r)
                    answers[current] = letters[k];
            }

            UpdateProgress();
        }

        private int AnsweredCount()
        {
            int count = 0;

            foreach (string a in answers)
            {
                if (a != null)
                    count++;
            }

            return count;
        }

        private void UpdateProgress()
        {
            lblProgress.Text =
                "Answered: " + AnsweredCount() + " of " + answers.Length;

            pnlQuizInfo.Invalidate();
        }

        // ------------------------------------------------------------
        // Layout
        // ------------------------------------------------------------
        private void LayoutPage()
        {
            int pad = page.S(30);

            // ---------------------------------------------------------
            // Banner. Heights come from the fonts, not from the labels'
            // Bottom, because an auto-sized label can still report its
            // old size during the very first layout (the first question).
            // "Question 1 of 5" sits just under the quiz name (a few
            // pixels higher than before).
            // ---------------------------------------------------------
            int nameBottom = lblQuizName.Top + lblQuizName.Font.Height;

            lblQuestionCount.Location = new Point(
                pad, nameBottom + page.S(1));

            lblTimer.Location = new Point(
                pnlQuizInfo.Width - pad - lblTimer.Width,
                (pnlQuizInfo.Height - lblTimer.Height) / 2 - page.S(8));

            // ---------------------------------------------------------
            // Question card
            // ---------------------------------------------------------
            pnlQuestion.Left = page.Margin;
            pnlQuestion.Width = page.ContentWidth;
            pnlQuestion.Top = pnlQuizInfo.Bottom + page.S(22);

            int width = pnlQuestion.Width - pad * 2;

            lblQuestionNumber.Location = new Point(pad, page.S(22));

            int numberBottom = page.S(22) + lblQuestionNumber.Font.Height;
            int textTop = numberBottom + page.S(8);

            Size measured = TextRenderer.MeasureText(
                lblQuestionText.Text,
                lblQuestionText.Font,
                new Size(width, 10000),
                TextFormatFlags.WordBreak);

            int lineHeight = lblQuestionText.Font.Height;

            int visibleOptions = 0;

            foreach (RadioButton r in options)
            {
                if (r.Visible)
                    visibleOptions++;
            }

            bool pickerShown = cboQuiz != null && cboQuiz.Visible;

            // The navigation row must stay fully on the page. Work out
            // how tall the card may be, then shrink the answer rows (and,
            // if really needed, the allowed question lines) until it fits.
            int bottomPad = page.S(26);
            int maxNavTop =
                pnlMain.ClientSize.Height - page.S(24) - page.S(52);
            int maxCardHeight =
                maxNavTop - page.S(20) - pnlQuestion.Top;

            int optionHeight = page.S(52);
            int optionGap = page.S(12);
            int maxLines = 3;

            int textHeight;
            int startY;
            int needed;

            while (true)
            {
                textHeight = Math.Max(lineHeight,
                    Math.Min(measured.Height + page.S(6),
                        lineHeight * maxLines));

                startY = textTop + textHeight + page.S(18);

                needed = startY + bottomPad;

                if (visibleOptions > 0)
                {
                    needed += visibleOptions * optionHeight +
                        (visibleOptions - 1) * optionGap;
                }

                if (pickerShown)
                    needed += page.S(50);

                if (needed <= maxCardHeight)
                    break;

                if (optionHeight > page.S(38))
                {
                    optionHeight -= page.S(2);
                    optionGap = Math.Max(page.S(6), optionGap - page.S(1));
                    continue;
                }

                if (maxLines > 2)
                {
                    maxLines--;
                    continue;
                }

                break;
            }

            lblQuestionText.SetBounds(pad, textTop, width, textHeight);

            int y = startY;

            foreach (RadioButton r in options)
            {
                if (!r.Visible)
                    continue;

                r.SetBounds(pad, y, width, optionHeight);
                y += optionHeight + optionGap;
            }

            if (pickerShown)
            {
                cboQuiz.SetBounds(
                    pad, y, Math.Min(width, page.S(640)), page.S(50));
            }

            pnlQuestion.Height = needed;

            // ---------------------------------------------------------
            // Buttons
            // ---------------------------------------------------------
            pnlNavigation.SetBounds(
                page.Margin, pnlQuestion.Bottom + page.S(20),
                page.ContentWidth, page.S(52));

            btnPreviousQuestion.Location = new Point(0, 0);

            btnNextQuestion.Location = new Point(
                pnlNavigation.Width - btnNextQuestion.Width, 0);

            btnSubmitQuiz.Location = new Point(
                (btnNextQuestion.Visible
                    ? btnNextQuestion.Left - page.S(16)
                    : pnlNavigation.Width) - btnSubmitQuiz.Width, 0);

            lblProgress.SetBounds(
                btnPreviousQuestion.Right + page.S(24), 0,
                page.S(320), pnlNavigation.Height);

            pnlMain.Invalidate();
        }

        private void PaintQuizProgress(object sender, PaintEventArgs e)
        {
            if (!inProgress || answers.Length == 0)
                return;

            int pad = page.S(30);

            Rectangle track = new Rectangle(
                pad, pnlQuizInfo.Height - page.S(26),
                pnlQuizInfo.Width - pad * 2, page.S(8));

            int fill = (int)(track.Width *
                (AnsweredCount() / (double)answers.Length));

            e.Graphics.SmoothingMode =
                System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (var path = SoftShadow.RoundedPath(track, track.Height / 2))
            using (SolidBrush brush = new SolidBrush(
                Color.FromArgb(55, 255, 255, 255)))
            {
                e.Graphics.FillPath(brush, path);
            }

            if (fill > track.Height)
            {
                Rectangle done = new Rectangle(
                    track.X, track.Y, fill, track.Height);

                using (var path = SoftShadow.RoundedPath(done, done.Height / 2))
                {
                    e.Graphics.FillPath(Brushes.White, path);
                }
            }
        }

        // ------------------------------------------------------------
        // Timer
        // ------------------------------------------------------------
        private void QuizTimer_Tick(object sender, EventArgs e)
        {
            if (!inProgress)
                return;

            TimeSpan elapsed = DateTime.Now - startedAt;

            if (minutes > 0)
            {
                TimeSpan left = TimeSpan.FromMinutes(minutes) - elapsed;

                if (left <= TimeSpan.Zero)
                {
                    quizTimer.Stop();

                    MessageBox.Show(this,
                        "Time is up. Your quiz will now be submitted.",
                        "Time Up", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    SubmitQuiz(true);
                    return;
                }

                lblTimer.Text = "Time Left: " +
                    ((int)left.TotalMinutes).ToString("00") + ":" +
                    left.Seconds.ToString("00");
            }
            else
            {
                lblTimer.Text = "Time: " +
                    ((int)elapsed.TotalMinutes).ToString("00") + ":" +
                    elapsed.Seconds.ToString("00");
            }

            lblTimer.Left = pnlQuizInfo.Width - page.S(30) - lblTimer.Width;
        }

        // ------------------------------------------------------------
        // Submitting
        // ------------------------------------------------------------
        private void SubmitQuiz(bool auto)
        {
            if (!inProgress || submitted)
                return;

            if (!auto)
            {
                int unanswered = answers.Length - AnsweredCount();

                string message = unanswered > 0
                    ? "You have " + unanswered + " unanswered question" +
                      (unanswered == 1 ? "" : "s") + ". Submit anyway?"
                    : "Submit your quiz now? You can't change your answers afterwards.";

                if (MessageBox.Show(this, message, "Submit Quiz",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    != DialogResult.Yes)
                    return;
            }

            string answersProblem = null;

            try
            {
                if (!QuizStatus.IsAvailableToStudents(quizId))
                {
                    quizTimer.Stop();

                    MessageBox.Show(this,
                        "This quiz is no longer available, so your answers " +
                        "can't be submitted.",
                        "Submit Quiz", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    inProgress = false;
                    leaveConfirmed = true;
                    StudentSession.Open(this, typeof(DashboardForm));
                    return;
                }

                // Compare every chosen option with the correct answer.
                AttemptReview review = StudentSession.BuildReview(
                    quizId, lblQuizName.Text, questions, answers,
                    DateTime.Now);

                // Saves the score and every selected answer together. If
                // any answer cannot be saved nothing is saved and the
                // exception lands in the catch below, so the student can
                // submit again.
                StudentSession.SaveAttempt(
                    quizId,
                    StudentSession.ScoreToStore(review.Score, review.Percent),
                    questions, answers, out answersProblem);

                StudentSession.LastAttempt = review;
            }
            catch (AttemptLimitException ex)
            {
                // Another attempt was saved in the meantime (or the quiz
                // was opened some other way): nothing was written.
                quizTimer.Stop();

                MessageBox.Show(this,
                    ex.Message,
                    "Submit Quiz", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                inProgress = false;
                leaveConfirmed = true;
                ShowPicker();
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Your answers could not be saved:\n\n" + ex.Message,
                    "Submit Quiz", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                if (auto)
                    quizTimer.Start();

                return;
            }

            quizTimer.Stop();
            submitted = true;
            inProgress = false;
            leaveConfirmed = true;

            if (answersProblem != null)
            {
                MessageBox.Show(this,
                    "Your score was saved, but your individual answers " +
                    "could not be stored for later review:\n\n" +
                    answersProblem,
                    "Submit Quiz", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            StudentSession.Open(this, typeof(ResultsForm));
        }
    }
}