using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QuizManagementSystem
{
    public partial class ProgressForm
    {
        private StudentPage page;
        private Rectangle barTrack;
        private double barPercent;
        private Label lblNoData;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            try
            {
                BuildProgress();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "The progress page could not be prepared:\n\n" + ex.Message,
                    "My Progress", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BuildProgress()
        {
            page = StudentChrome.Begin(
                this, pnlSidebar, pnlMain, lblAppName,
                new[] { lblDashboard, lblTakeQuiz, lblResults, lblProgress },
                Logout, 3, lblPageTitle, lblSubtitle,
                "My Progress",
                "Track your quiz performance and monitor your learning progress.");

            StudentChrome.PlaceBackButton(page, btnBackDashboard);

            ResultSummary summary = new ResultSummary();

            try
            {
                summary = StudentSession.Summarize(StudentSession.GetMyResults());
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Your progress could not be loaded:\n\n" + ex.Message,
                    "My Progress", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            bool hasData = summary.Attempts > 0;

            // Stat cards
            int gap = page.S(20);
            int cardWidth = (page.ContentWidth - gap * 3) / 4;
            int cardHeight = page.StatCardHeight;
            int top = lblSubtitle.Bottom + page.S(26);

            StudentChrome.StatCard(page, pnlTotalQuizzes,
                lblTotalQuizzesTitle, lblTotalQuizzesValue,
                "QUIZZES TAKEN", summary.QuizzesTaken.ToString(),
                new Rectangle(page.Margin, top, cardWidth, cardHeight));

            StudentChrome.StatCard(page, pnlAveragescore,
                lblAverageScoreTitle, lblAverageScoreValue,
                "AVERAGE SCORE",
                hasData ? StudentSession.Pct(summary.Average) : "-",
                new Rectangle(page.Margin + (cardWidth + gap), top,
                    cardWidth, cardHeight));

            StudentChrome.StatCard(page, pnlHighestScore,
                lblHighestScoreTitle, lblHighestScoreValue,
                "HIGHEST SCORE",
                hasData ? StudentSession.Pct(summary.Highest) : "-",
                new Rectangle(page.Margin + (cardWidth + gap) * 2, top,
                    cardWidth, cardHeight));

            StudentChrome.StatCard(page, pnlTotalTime,
                lblTotalTimeTitle, lblTotalTimeValue,
                "TOTAL ATTEMPTS", summary.Attempts.ToString(),
                new Rectangle(page.Margin + (cardWidth + gap) * 3, top,
                    cardWidth, cardHeight));

            StudentChrome.MakeClickable(pnlTotalQuizzes, () =>
                StudentSession.Open(this, typeof(ResultsForm)));

            // Chart and performance cards
            int top2 = pnlTotalQuizzes.Bottom + page.S(24);
            int height2 = pnlMain.ClientSize.Height - top2 - page.S(30);
            int leftWidth = (int)((page.ContentWidth - gap) * 0.62);
            int rightWidth = page.ContentWidth - gap - leftWidth;

            pnlProgressChart.SetBounds(page.Margin, top2, leftWidth, height2);
            StudentChrome.AddCard(page, pnlProgressChart,
                UIStyler.LightGrey, page.S(16));

            pnlOverallPerformance.SetBounds(
                page.Margin + leftWidth + gap, top2, rightWidth, height2);
            StudentChrome.AddCard(page, pnlOverallPerformance,
                UIStyler.LightGrey, page.S(16));

            BuildChart(summary, leftWidth, height2);
            BuildPerformance(summary, rightWidth, height2);

            pnlMain.Invalidate();
        }

        // ------------------------------------------------------------
        // Trend chart
        // ------------------------------------------------------------
        private void BuildChart(ResultSummary summary, int width, int height)
        {
            lblChartTitle.AutoSize = false;
            lblChartTitle.Text = "Progress Trend";
            lblChartTitle.Font = StudentChrome.F(12F, true);
            lblChartTitle.ForeColor = UIStyler.Navy;
            lblChartTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblChartTitle.SetBounds(
                page.S(26), page.S(20), width - page.S(52),
                lblChartTitle.Font.Height + page.S(6));

            ChartProgress.SetBounds(
                page.S(10), lblChartTitle.Bottom + page.S(6),
                width - page.S(20),
                height - lblChartTitle.Bottom - page.S(18));

            Color card = UIStyler.LightGrey;
            Color grid = Color.FromArgb(225, 230, 240);

            ChartProgress.BackColor = card;
            ChartProgress.BorderlineWidth = 0;

            ChartArea area = ChartProgress.ChartAreas[0];
            area.BackColor = card;
            area.BorderColor = card;

            area.AxisX.LabelStyle.Enabled = true;
            area.AxisX.LabelStyle.Font = StudentChrome.F(8F, false);
            area.AxisX.LabelStyle.ForeColor = UIStyler.MutedText;
            area.AxisX.LineColor = grid;
            area.AxisX.MajorGrid.Enabled = false;

            area.AxisY.LabelStyle.Font = StudentChrome.F(8F, false);
            area.AxisY.LabelStyle.ForeColor = UIStyler.MutedText;
            area.AxisY.LabelStyle.Format =
                "0'" + StudentSession.PercentSign + "'";
            area.AxisY.LineColor = grid;
            area.AxisY.MajorGrid.LineColor = grid;

            Series series = ChartProgress.Series["ScoreTrend"];
            series.Points.Clear();
            series.Color = UIStyler.Navy;
            series.BorderWidth = 3;
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 9;
            series.MarkerColor = UIStyler.Navy;
            series.MarkerBorderColor = Color.White;
            series.MarkerBorderWidth = 2;
            series.IsValueShownAsLabel = true;
            series.LabelFormat = "0'" + StudentSession.PercentSign + "'";
            series.LabelForeColor = UIStyler.Navy;
            series.Font = StudentChrome.F(8F, true);

            // Last 10 attempts, oldest first.
            int count = Math.Min(10, summary.Entries.Count);

            for (int i = 0; i < count; i++)
            {
                ResultEntry entry = summary.Entries[count - 1 - i];

                int index = series.Points.AddXY(i + 1, entry.Percent);
                series.Points[index].AxisLabel = "#" + (i + 1);
                series.Points[index].ToolTip =
                    entry.Title + ": " + StudentSession.Pct(entry.Percent);
            }

            bool hasData = count > 0;
            ChartProgress.Visible = hasData;

            lblNoData = new Label();
            lblNoData.Text = "Complete a quiz to see your score trend here.";
            lblNoData.Font = StudentChrome.F(10.125F, false);
            lblNoData.ForeColor = UIStyler.MutedText;
            lblNoData.BackColor = Color.Transparent;
            lblNoData.TextAlign = ContentAlignment.MiddleCenter;
            lblNoData.SetBounds(
                0, lblChartTitle.Bottom, width, height - lblChartTitle.Bottom);
            lblNoData.Visible = !hasData;
            pnlProgressChart.Controls.Add(lblNoData);
        }

        // ------------------------------------------------------------
        // Overall performance
        // ------------------------------------------------------------
        private void BuildPerformance(ResultSummary summary, int width, int height)
        {
            int pad = page.S(26);
            int inner = width - pad * 2;
            bool hasData = summary.Attempts > 0;

            lblOverallPerformanceTitle.AutoSize = false;
            lblOverallPerformanceTitle.Font = StudentChrome.F(12F, true);
            lblOverallPerformanceTitle.ForeColor = UIStyler.Navy;
            lblOverallPerformanceTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblOverallPerformanceTitle.SetBounds(
                pad, page.S(20), inner,
                lblOverallPerformanceTitle.Font.Height + page.S(6));

            lblOverallScore.AutoSize = false;
            lblOverallScore.Font = StudentChrome.F(26F, true);
            lblOverallScore.ForeColor = UIStyler.Navy;
            lblOverallScore.TextAlign = ContentAlignment.MiddleLeft;
            lblOverallScore.Text = hasData
                ? StudentSession.Pct(summary.Average) : "-";
            lblOverallScore.SetBounds(
                pad, lblOverallPerformanceTitle.Bottom + page.S(8), inner,
                lblOverallScore.Font.Height + page.S(6));

            lblPerformanceDescription.AutoSize = false;
            lblPerformanceDescription.Font = StudentChrome.F(9F, false);
            lblPerformanceDescription.ForeColor = UIStyler.MutedText;
            lblPerformanceDescription.TextAlign = ContentAlignment.MiddleLeft;
            lblPerformanceDescription.Text = hasData
                ? "Your overall average score"
                : "Take a quiz to see your average score";
            lblPerformanceDescription.SetBounds(
                pad, lblOverallScore.Bottom, inner,
                lblPerformanceDescription.Font.Height + page.S(4));

            // Progress bar (painted on the card)
            barPercent = hasData ? summary.Average : 0;
            barTrack = new Rectangle(
                pad, lblPerformanceDescription.Bottom + page.S(14),
                inner, Math.Max(8, page.S(12)));

            pnlOverallPerformance.Paint += PaintPerformanceBar;

            lblPerformanceDivider.AutoSize = false;
            lblPerformanceDivider.Text = "";
            lblPerformanceDivider.BackColor = Color.FromArgb(222, 227, 238);
            lblPerformanceDivider.SetBounds(
                pad, barTrack.Bottom + page.S(24), inner, Math.Max(1, page.S(2)));

            // Quizzes per band (by best score on each quiz)
            int excellent = 0, good = 0, needs = 0;

            foreach (double best in summary.BestByQuiz.Values)
            {
                string band = StudentSession.Band(best);

                if (band == "Excellent") excellent++;
                else if (band == "Good") good++;
                else needs++;
            }

            int y0 = lblPerformanceDivider.Bottom + page.S(16);
            int rowHeight = Math.Min(page.S(44), (height - y0 - page.S(14)) / 3);

            PlaceBandRow(lblExcellentDot, lblExcellent, lblExcellentcount,
                y0, rowHeight, pad, inner, excellent);

            PlaceBandRow(lblGoodDot, lblGood, lblGoodCount,
                y0 + rowHeight, rowHeight, pad, inner, good);

            PlaceBandRow(lblNeedsWorkDot, lblNeedsImprovement, lblNeedsWorkCount,
                y0 + rowHeight * 2, rowHeight, pad, inner, needs);
        }

        private void PlaceBandRow(
            Label dot, Label name, Label count,
            int y, int rowHeight, int pad, int inner, int quizzes)
        {
            dot.AutoSize = false;
            dot.SetBounds(pad, y, page.S(30), rowHeight);

            name.AutoSize = false;
            name.Font = StudentChrome.F(9F, true);
            name.ForeColor = UIStyler.Navy;
            name.TextAlign = ContentAlignment.MiddleLeft;
            name.SetBounds(pad + page.S(34), y, inner - page.S(34) - page.S(130), rowHeight);

            count.AutoSize = false;
            count.Text = quizzes + (quizzes == 1 ? " quiz" : " quizzes");
            count.TextAlign = ContentAlignment.MiddleRight;
            count.SetBounds(pad + inner - page.S(130), y, page.S(130), rowHeight);
        }

        private void PaintPerformanceBar(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (var path = SoftShadow.RoundedPath(barTrack, barTrack.Height / 2))
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(222, 227, 238)))
            {
                g.FillPath(brush, path);
            }

            int fill = (int)(barTrack.Width * barPercent / 100.0);

            if (fill > barTrack.Height)
            {
                Rectangle done = new Rectangle(
                    barTrack.X, barTrack.Y, fill, barTrack.Height);

                using (var path = SoftShadow.RoundedPath(done, done.Height / 2))
                using (SolidBrush brush = new SolidBrush(UIStyler.Navy))
                {
                    g.FillPath(brush, path);
                }
            }
        }
    }
}