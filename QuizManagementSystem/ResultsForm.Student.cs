using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    public partial class ResultsForm
    {
        private StudentPage page;
        private List<ResultEntry> entries = new List<ResultEntry>();
        private int shown;
        private StatCardView correctCard;
        private StatCardView wrongCard;

        private readonly Dictionary<int, List<QuizQuestion>> questionCache =
            new Dictionary<int, List<QuizQuestion>>();

        // Attempts whose stored answers were already looked up, and the
        // reason for any lookup that failed.
        private readonly HashSet<int> storedLookedUp = new HashSet<int>();
        private readonly Dictionary<int, string> storedErrors =
            new Dictionary<int, string>();

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            try
            {
                BuildResults();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "The results page could not be prepared:\n\n" + ex.Message,
                    "Results", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BuildResults()
        {
            page = StudentChrome.Begin(
                this, pnlSidebar, pnlMain, lblAppName,
                new[] { lblDashboard, label3, label2, label1 },
                Logout, 2, lblResults, lblSubtitle,
                "Results", "Review your quiz results and performance");

            StudentChrome.PlaceBackButton(page, btnBackDashboard);

            // Sample rows from the designer are not real data.
            foreach (Control sample in new Control[]
                { panel1, pnlAnswerRow1, pnlAnswerRow2, pnlAnswerRow4, pnlAccent })
                sample.Visible = false;

            // Data
            try
            {
                entries = StudentSession.Summarize(
                    StudentSession.GetMyResults()).Entries;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Your results could not be loaded:\n\n" + ex.Message,
                    "Results", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Answers remembered for this login (fallback when an attempt's
            // answers are not in the database).
            StudentSession.AttachReviews(entries);

            AttemptReview last = StudentSession.LastAttempt;

            if (last != null)
            {
                int found = entries.FindIndex(en => en.Review == last);

                if (found < 0)
                {
                    // The score row could not be matched; still show the
                    // attempt that was just submitted.
                    ResultEntry fallback = new ResultEntry();
                    fallback.QuizId = last.QuizId;
                    fallback.Title = last.QuizTitle;
                    fallback.Score = last.Score;
                    fallback.Total = last.TotalMarks;
                    fallback.Percent = last.Percent;
                    fallback.TakenAt = last.TakenAt;
                    fallback.Review = last;
                    entries.Insert(0, fallback);
                    found = 0;
                }

                shown = found;
            }

            // Top row: details | correct | incorrect | score
            int gap = page.S(20);
            int rowHeight = page.StatCardHeight;
            int top = lblSubtitle.Bottom + page.S(24);

            // The stat cards are wide enough for the full word "INCORRECT".
            int statWidth;

            using (Font titleFont = StudentChrome.F(8.25F, true))
            {
                int word = TextRenderer.MeasureText(
                    "INCORRECT", titleFont,
                    new Size(int.MaxValue, int.MaxValue),
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPadding)
                    .Width;

                statWidth = Math.Max(
                    page.S(150), word + page.S(22) * 2 + page.S(10));
            }

            int scoreWidth = page.S(260);

            int infoWidth = page.ContentWidth - statWidth * 2 - scoreWidth - gap * 3;

            pnlResultInfo.SetBounds(page.Margin, top, infoWidth, rowHeight);
            StudentChrome.AddCard(page, pnlResultInfo, UIStyler.LightGrey, page.S(16));

            // Both texts wrap instead of being cut off; ShowEntry sizes them.
            lblQuizName.AutoSize = false;
            lblQuizName.AutoEllipsis = false;
            lblQuizName.ForeColor = UIStyler.Navy;
            lblQuizName.TextAlign = ContentAlignment.TopLeft;

            lblCompletionStatus.AutoSize = false;
            lblCompletionStatus.AutoEllipsis = false;
            lblCompletionStatus.Font = StudentChrome.F(10.125F, false);
            lblCompletionStatus.ForeColor = UIStyler.MutedText;
            lblCompletionStatus.TextAlign = ContentAlignment.TopLeft;

            correctCard = StudentChrome.NewStatCard(page, "CORRECT", "-",
                new Rectangle(pnlResultInfo.Right + gap, top, statWidth, rowHeight));

            wrongCard = StudentChrome.NewStatCard(page, "INCORRECT", "-",
                new Rectangle(correctCard.Card.Right + gap, top, statWidth, rowHeight));

            // Navy score card (moved out of the old result panel).
            pnlMain.Controls.Add(pnlScore);
            pnlScore.SetBounds(wrongCard.Card.Right + gap, top, scoreWidth, rowHeight);
            StudentChrome.AddCard(page, pnlScore, UIStyler.Navy, page.S(16));

            lblScoreCaption.AutoSize = false;
            lblScoreCaption.Text = "YOUR SCORE";
            lblScoreCaption.Font = StudentChrome.F(9F, true);
            lblScoreCaption.ForeColor = Color.FromArgb(205, 214, 232);
            lblScoreCaption.TextAlign = ContentAlignment.MiddleCenter;
            lblScoreCaption.SetBounds(
                0, page.S(18), scoreWidth, lblScoreCaption.Font.Height + page.S(4));

            lblScore.AutoSize = false;
            lblScore.Font = StudentChrome.F(22.125F, true);
            lblScore.ForeColor = Color.White;
            lblScore.TextAlign = ContentAlignment.MiddleCenter;
            lblScore.SetBounds(
                0, lblScoreCaption.Bottom + page.S(4), scoreWidth,
                lblScore.Font.Height + page.S(6));

            pnlScore.BringToFront();

            // Answer review
            lblAnswerReview.AutoSize = true;
            lblAnswerReview.Location = new Point(
                page.Margin, pnlResultInfo.Bottom + page.S(28));

            // Pager
            int pagerTop = pnlMain.ClientSize.Height - page.S(30) - page.S(50);

            StudentChrome.Primary(page, btnNext);
            StudentChrome.Secondary(page, btnPreviousQuestion);

            // Fill and text are drawn by us, so the Next text stays white.
            StudentChrome.PaintOwnText(btnNext);
            StudentChrome.PaintOwnText(btnPreviousQuestion);

            btnNext.Text = "Next \u203A";
            btnPreviousQuestion.Text = "\u2039 Previous";

            btnNext.SetBounds(
                page.Margin + page.ContentWidth - page.S(160), pagerTop,
                page.S(160), page.S(50));

            lblPageNumber.AutoSize = false;
            lblPageNumber.Font = StudentChrome.F(10.125F, true);
            lblPageNumber.ForeColor = UIStyler.Navy;
            lblPageNumber.TextAlign = ContentAlignment.MiddleCenter;
            lblPageNumber.SetBounds(
                btnNext.Left - page.S(90), pagerTop, page.S(90), page.S(50));

            btnPreviousQuestion.SetBounds(
                lblPageNumber.Left - page.S(160), pagerTop,
                page.S(160), page.S(50));

            // The buttons are never really disabled (Windows draws disabled
            // button text in its own grey/black); ShowEntry ignores
            // out-of-range pages.
            btnPreviousQuestion.Click += (s, args) => ShowEntry(shown - 1);
            btnNext.Click += (s, args) => ShowEntry(shown + 1);

            // Review table
            StyleReviewGrid();

            dgvAnswerReview.SetBounds(
                page.Margin, lblAnswerReview.Bottom + page.S(12),
                page.ContentWidth,
                pagerTop - page.S(16) - (lblAnswerReview.Bottom + page.S(12)));

            StudentChrome.AddCard(page, dgvAnswerReview, Color.White, page.S(14));

            ShowEntry(shown);
        }

        // Keeps the button enabled so its colours are always ours: navy
        // with white text for Next, pale with navy text for Previous.
        // When there is nowhere to go it only looks softer.
        private void SetPagerButton(Button b, bool active, bool primary)
        {
            b.Enabled = true;
            b.UseVisualStyleBackColor = false;

            Color back;
            Color fore;
            Color hover;

            if (primary)
            {
                back = active ? UIStyler.Navy : Color.FromArgb(138, 152, 180);
                fore = Color.White;
                hover = active ? ControlPaint.Light(UIStyler.Navy, 0.12f) : back;
            }
            else
            {
                back = Color.FromArgb(232, 237, 247);
                fore = active ? UIStyler.Navy : Color.FromArgb(150, 160, 180);
                hover = active ? ControlPaint.Dark(back, 0.03f) : back;
            }

            b.BackColor = back;
            b.ForeColor = fore;
            b.FlatAppearance.MouseOverBackColor = hover;
            b.FlatAppearance.MouseDownBackColor = hover;
            b.Cursor = active ? Cursors.Hand : Cursors.Default;
            b.Invalidate();
        }

        private void StyleReviewGrid()
        {
            UIStyler.StyleDataGridView(dgvAnswerReview);

            dgvAnswerReview.ReadOnly = true;
            dgvAnswerReview.AllowUserToAddRows = false;
            dgvAnswerReview.AllowUserToResizeRows = false;
            dgvAnswerReview.AllowUserToResizeColumns = false;
            dgvAnswerReview.MultiSelect = false;
            dgvAnswerReview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvAnswerReview.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAnswerReview.ColumnHeadersHeight = page.S(54);
            dgvAnswerReview.ColumnHeadersDefaultCellStyle.Font =
                StudentChrome.F(9F, true);
            dgvAnswerReview.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(page.S(16), 0, page.S(8), 0);

            dgvAnswerReview.RowTemplate.Height = page.S(56);
            dgvAnswerReview.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            dgvAnswerReview.DefaultCellStyle.Font = StudentChrome.F(9F, false);
            dgvAnswerReview.DefaultCellStyle.Padding =
                new Padding(page.S(16), page.S(8), page.S(8), page.S(8));
            dgvAnswerReview.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            colQuestion.FillWeight = 40;
            colYourAnswer.FillWeight = 22;
            colCorrectAnswer.FillWeight = 22;
            colStatus.FillWeight = 16;

            dgvAnswerReview.CellFormatting += (s, args) =>
            {
                if (args.RowIndex < 0 || args.ColumnIndex != colStatus.Index)
                    return;

                string text = Convert.ToString(args.Value);

                if (text == "Correct")
                    args.CellStyle.ForeColor = StudentSession.BandColor("Excellent");
                else if (text == "Incorrect")
                    args.CellStyle.ForeColor = StudentSession.BandColor("Needs Work");
                else if (text == "Not Answered")
                    args.CellStyle.ForeColor = StudentSession.BandColor("Good");

                args.CellStyle.Font = StudentChrome.F(9F, true);
            };
        }

        // Questions for a quiz, loaded once per page.
        private List<QuizQuestion> QuestionsFor(int quizId)
        {
            List<QuizQuestion> list;

            if (!questionCache.TryGetValue(quizId, out list))
            {
                list = StudentSession.LoadQuestions(quizId);
                questionCache[quizId] = list;
            }

            return list;
        }

        private static string OptionText(QuizQuestion q, int index)
        {
            return "ABCD"[index] + ". " + q.Options[index];
        }

        // Loads the answers saved for this attempt and marks them against
        // the questions' correct answers in the database. If the lookup
        // fails the reason is remembered and shown on the page, and the
        // page falls back to the plain question list.
        private void LoadStoredReview(ResultEntry entry)
        {
            if (entry.Review != null || entry.ResultId <= 0 ||
                !storedLookedUp.Add(entry.ResultId))
                return;

            try
            {
                Dictionary<int, string> stored =
                    StudentSession.LoadStoredAnswers(entry.ResultId);

                if (stored == null)
                    return;

                List<QuizQuestion> used = new List<QuizQuestion>();
                List<string> picks = new List<string>();

                // Only questions that were part of this attempt.
                foreach (QuizQuestion q in QuestionsFor(entry.QuizId))
                {
                    string pick;

                    if (stored.TryGetValue(q.Id, out pick))
                    {
                        used.Add(q);
                        picks.Add(pick);
                    }
                }

                if (used.Count == 0)
                    return;

                entry.Review = StudentSession.BuildReview(
                    entry.QuizId, entry.Title, used, picks.ToArray(),
                    entry.TakenAt ?? DateTime.Now);
            }
            catch (Exception ex)
            {
                storedErrors[entry.ResultId] = ex.Message;
            }
        }

        // Why an attempt has no answers to show, in plain words.
        private string WhyNoAnswers(ResultEntry entry)
        {
            string error;

            if (entry.ResultId > 0 &&
                storedErrors.TryGetValue(entry.ResultId, out error))
            {
                return "Saved answers could not be read: " + error;
            }

            if (entry.ResultId <= 0)
            {
                return "This attempt has no ID in the Results table, so " +
                       "its answers cannot be linked to it.";
            }

            return "No saved answers were found for this attempt " +
                   "(result #" + entry.ResultId + "). It was probably " +
                   "submitted before answers were being saved.";
        }

        // Quiz name and status wrap onto as many lines as they need; the
        // name only gets a smaller font if both still would not fit. The
        // text block is centred vertically in the card.
        private void LayoutInfoText()
        {
            int pad = page.S(26);
            int width = pnlResultInfo.Width - pad * 2;
            int space = page.S(4);
            int minEdge = page.S(10);

            float size = 13.875F;
            int nameHeight;
            int statusHeight;

            while (true)
            {
                lblQuizName.Font = StudentChrome.F(size, true);

                nameHeight = MeasureWrapped(
                    lblQuizName.Text, lblQuizName.Font, width);
                statusHeight = MeasureWrapped(
                    lblCompletionStatus.Text, lblCompletionStatus.Font, width);

                if (minEdge * 2 + nameHeight + space + statusHeight
                        <= pnlResultInfo.Height || size <= 9F)
                    break;

                size -= 0.75F;
            }

            int block = nameHeight + space + statusHeight;
            int topPad = Math.Max(minEdge, (pnlResultInfo.Height - block) / 2);

            lblQuizName.SetBounds(pad, topPad, width, nameHeight);
            lblCompletionStatus.SetBounds(
                pad, lblQuizName.Bottom + space, width, statusHeight);
        }

        private int MeasureWrapped(string text, Font font, int width)
        {
            Size size = TextRenderer.MeasureText(
                string.IsNullOrEmpty(text) ? " " : text, font,
                new Size(Math.Max(10, width - page.S(8)), int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);

            return size.Height + page.S(6);
        }

        private void ShowEntry(int index)
        {
            dgvAnswerReview.Rows.Clear();

            if (entries.Count == 0)
            {
                lblQuizName.Text = "No results yet";
                lblCompletionStatus.Text = "Take a quiz to see your results here.";
                lblScore.Text = "-";
                correctCard.Value.Text = "-";
                wrongCard.Value.Text = "-";
                lblPageNumber.Text = "0/0";
                SetPagerButton(btnPreviousQuestion, false, false);
                SetPagerButton(btnNext, false, true);
                LayoutInfoText();
                return;
            }

            if (index < 0 || index >= entries.Count)
                return;

            shown = index;
            ResultEntry entry = entries[index];

            string band = StudentSession.Band(entry.Percent);

            lblQuizName.Text = entry.Title;

            lblCompletionStatus.Text =
                (entry.TakenAt.HasValue
                    ? "Completed on " + entry.TakenAt.Value.ToString("dd MMM yyyy")
                    : "Completed") + "   \u00B7   " + band;

            lblScore.Text = StudentSession.Pct(entry.Percent);

            try
            {
                // Answers saved in the database for this attempt.
                LoadStoredReview(entry);

                if (entry.Review != null)
                {
                    correctCard.Value.Text = entry.Review.CorrectCount.ToString();
                    wrongCard.Value.Text = entry.Review.WrongCount.ToString();

                    foreach (ReviewRow row in entry.Review.Rows)
                    {
                        dgvAnswerReview.Rows.Add(
                            row.Question, row.YourAnswer, row.CorrectAnswer,
                            row.Status);
                    }

                    // The score and the answers must tell the same story.
                    if (Math.Abs(entry.Review.Percent - entry.Percent) > 1.0)
                    {
                        lblCompletionStatus.Text +=
                            "\nNote: the saved score (" +
                            StudentSession.Pct(entry.Percent) +
                            ") differs from the score worked out from the " +
                            "answers (" +
                            StudentSession.Pct(entry.Review.Percent) + ").";
                    }
                }
                else
                {
                    // No answers are stored for this attempt.
                    int correct = StudentSession.DerivedCorrect(entry);

                    if (correct >= 0)
                    {
                        correctCard.Value.Text = correct.ToString();
                        wrongCard.Value.Text =
                            (entry.QuestionCount - correct).ToString();
                    }
                    else
                    {
                        correctCard.Value.Text = "-";
                        wrongCard.Value.Text = "-";
                    }

                    List<QuizQuestion> questions = QuestionsFor(entry.QuizId);

                    foreach (QuizQuestion q in questions)
                    {
                        int right = q.CorrectIndex();

                        dgvAnswerReview.Rows.Add(
                            q.Text,
                            "Not recorded",
                            right < 0 ? q.Correct : OptionText(q, right),
                            "Not available");
                    }

                    if (questions.Count == 0)
                    {
                        dgvAnswerReview.Rows.Add(
                            "The questions for this quiz are no longer " +
                            "available.", "", "", "");
                    }

                    lblCompletionStatus.Text += "\n" + WhyNoAnswers(entry);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "The answer review could not be loaded:\n\n" + ex.Message,
                    "Results", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            lblPageNumber.Text = (index + 1) + "/" + entries.Count;

            SetPagerButton(btnPreviousQuestion, index > 0, false);
            SetPagerButton(btnNext, index < entries.Count - 1, true);

            LayoutInfoText();
            pnlMain.Invalidate();
        }
    }
}