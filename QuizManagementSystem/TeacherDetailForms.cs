using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    // Shared look for the teacher detail pop-ups (code-only forms).
    [DesignerCategory("Code")]
    public class TeacherDetailForm : Form
    {
        protected readonly int teacherId;

        private readonly Label lblTitle = new Label();
        private readonly Label lblSubtitle = new Label();
        private readonly Label lblSummary = new Label();
        private readonly Label lblEmpty = new Label();
        private readonly DataGridView grid = new DataGridView();
        private readonly ShadowPanel tableShadow = new ShadowPanel();
        private readonly Button btnClose = new Button();

        // Horizontal space the layout needs around the grid
        // (30px margins + 10px inset on each side).
        private const int GridSideSpace = 80;

        // The window never gets narrower than this.
        private const int MinClientWidth = 720;

        protected TeacherDetailForm(
            int userId, string title, string subtitle)
        {
            teacherId = userId;

            Text = title;
            ClientSize = new Size(900, 640);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = UIStyler.OffWhite;
            Font = new Font("Century Gothic", 9F);

            lblTitle.AutoSize = false;
            lblTitle.Text = title;
            lblTitle.Font = new Font("Century Gothic", 18F, FontStyle.Bold);
            lblTitle.ForeColor = UIStyler.Navy;
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            lblSubtitle.AutoSize = false;
            lblSubtitle.Text = subtitle;
            lblSubtitle.Font = new Font("Century Gothic", 9F);
            lblSubtitle.ForeColor = UIStyler.MutedText;
            lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;

            lblSummary.AutoSize = false;
            lblSummary.Font = new Font("Century Gothic", 10F, FontStyle.Bold);
            lblSummary.ForeColor = UIStyler.Navy;
            lblSummary.TextAlign = ContentAlignment.MiddleLeft;

            UIStyler.StyleShadowPanel(tableShadow, UIStyler.White, 12);

            ConfigureGrid();

            lblEmpty.AutoSize = false;
            lblEmpty.Font = new Font("Century Gothic", 10F);
            lblEmpty.ForeColor = UIStyler.MutedText;
            lblEmpty.BackColor = UIStyler.White;
            lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
            lblEmpty.Visible = false;

            tableShadow.Controls.Add(grid);
            tableShadow.Controls.Add(lblEmpty);
            lblEmpty.BringToFront();

            btnClose.Text = "Close";
            btnClose.DialogResult = DialogResult.Cancel;
            UIStyler.StyleButton(
                btnClose, UIStyler.Navy, UIStyler.White, 12);

            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(lblSummary);
            Controls.Add(tableShadow);
            Controls.Add(btnClose);

            CancelButton = btnClose;

            LayoutControls();
        }

        // Every height is based on the font's real pixel height, so the
        // text is never clipped whatever the screen scaling is.
        private void LayoutControls()
        {
            const int left = 30;
            int width = ClientSize.Width - (left * 2);
            int y = 18;

            int titleHeight = lblTitle.Font.Height + 16;
            lblTitle.SetBounds(left, y, width, titleHeight);
            y += titleHeight;

            int subtitleHeight = lblSubtitle.Font.Height + 12;
            lblSubtitle.SetBounds(left, y, width, subtitleHeight);
            y += subtitleHeight + 2;

            int summaryHeight = lblSummary.Font.Height + 12;
            lblSummary.SetBounds(left, y, width, summaryHeight);
            y += summaryHeight + 8;

            int buttonHeight = btnClose.Font.Height + 18;
            btnClose.SetBounds(
                ClientSize.Width - left - 140,
                ClientSize.Height - buttonHeight - 16,
                140,
                buttonHeight);

            // Table container. ShadowPanel paints its card 5px in from the
            // top/left and 8px short of the bottom/right.
            int surfaceTop = y;
            int surfaceHeight = btnClose.Top - 12 - surfaceTop;

            tableShadow.SetBounds(
                left - 5,
                surfaceTop - 5,
                width + 13,
                surfaceHeight + 13);

            // Grid sits 10px inside the white surface.
            grid.SetBounds(15, 15, width - 20, surfaceHeight - 20);

            int headerHeight = grid.ColumnHeadersHeight;

            lblEmpty.SetBounds(
                15,
                15 + headerHeight,
                width - 20,
                Math.Max(0, surfaceHeight - 20 - headerHeight));
        }

        private void ConfigureGrid()
        {
            grid.AutoGenerateColumns = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Fallback only; FitColumns switches to explicit widths once
            // the data has loaded.
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            UIStyler.StyleDataGridView(grid);

            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.GridColor = Color.FromArgb(230, 235, 243);

            // Header: fixed font, centred vertically, never wrapped.
            Font headerFont =
                new Font("Century Gothic", 9F, FontStyle.Bold);

            grid.ColumnHeadersDefaultCellStyle.Font = headerFont;
            grid.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersDefaultCellStyle.WrapMode =
                DataGridViewTriState.False;
            grid.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(10, 0, 0, 0);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                UIStyler.Navy;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                UIStyler.White;

            grid.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = headerFont.Height + 26;

            // Cells
            Font cellFont = new Font("Century Gothic", 9F);

            grid.DefaultCellStyle.Font = cellFont;
            grid.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            grid.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);

            grid.RowTemplate.Height = cellFont.Height + 22;

            UIStyler.RoundControl(grid, 8);
        }

        protected DataGridViewTextBoxColumn AddColumn(
            string header, string dataProperty,
            float fillWeight, string format = null)
        {
            DataGridViewTextBoxColumn column =
                new DataGridViewTextBoxColumn();

            column.Name = "col" + dataProperty;
            column.HeaderText = header;
            column.DataPropertyName = dataProperty;
            column.FillWeight = fillWeight;
            column.MinimumWidth = 60;
            column.ReadOnly = true;

            if (format != null)
                column.DefaultCellStyle.Format = format;

            grid.Columns.Add(column);
            return column;
        }

        protected void SetSummary(string text)
        {
            lblSummary.Text = text;
        }

        protected void SetData(DataTable table, string emptyMessage)
        {
            grid.DataSource = table;

            FitColumns(table);

            grid.ClearSelection();

            lblEmpty.Text = emptyMessage;
            lblEmpty.Visible = table.Rows.Count == 0;
        }

        // ------------------------------------------------------------
        // Column sizing: headers and values are never truncated, and the
        // columns fill the table width evenly without large gaps.
        // ------------------------------------------------------------
        private string FormatCellText(DataGridViewColumn column, object value)
        {
            if (value == null || value == DBNull.Value)
                return Convert.ToString(column.DefaultCellStyle.NullValue);

            string format = column.DefaultCellStyle.Format;
            IFormattable formattable = value as IFormattable;

            if (!string.IsNullOrEmpty(format) && formattable != null)
                return formattable.ToString(format, CultureInfo.CurrentCulture);

            return value.ToString();
        }

        private void FitColumns(DataTable table)
        {
            int columnCount = grid.Columns.Count;

            if (columnCount == 0)
                return;

            const int cellExtra = 24;            // 10px padding + breathing room
            const int headerExtra = 10 + 26 + 8; // padding + sort arrow + slack
            const int maxCellWidth = 300;
            const int maxRowsToMeasure = 200;

            // Reserve room for the vertical scroll bar only if the rows
            // will overflow the grid.
            int scrollBarWidth = SystemInformation.VerticalScrollBarWidth;

            bool needsScrollBar =
                table.Rows.Count * grid.RowTemplate.Height >
                grid.Height - grid.ColumnHeadersHeight;

            int reserved = needsScrollBar ? scrollBarWidth : 0;

            // Widest value in each column (as it will be displayed).
            int[] cellWidths = new int[columnCount];
            Font cellFont = grid.DefaultCellStyle.Font;

            for (int i = 0; i < columnCount; i++)
            {
                DataGridViewColumn column = grid.Columns[i];
                int widest = 0;

                if (table.Columns.Contains(column.DataPropertyName))
                {
                    int rows = Math.Min(table.Rows.Count, maxRowsToMeasure);

                    for (int r = 0; r < rows; r++)
                    {
                        string text = FormatCellText(
                            column, table.Rows[r][column.DataPropertyName]);

                        int textWidth = TextRenderer.MeasureText(
                            text, cellFont, Size.Empty,
                            TextFormatFlags.NoPadding).Width;

                        widest = Math.Max(widest, textWidth);
                    }
                }

                cellWidths[i] = Math.Min(maxCellWidth, widest + cellExtra);
            }

            // Largest grid width the screen allows.
            int maxClientWidth =
                Screen.PrimaryScreen.WorkingArea.Width - 40;
            int maxGridWidth =
                maxClientWidth - GridSideSpace - reserved - 2;

            // Shrink the header font (down to 8F) only if the widest
            // allowed window is still too narrow.
            float headerSize = 9F;
            int[] required = new int[columnCount];
            int total;

            while (true)
            {
                total = 0;

                using (Font headerFont = new Font(
                    "Century Gothic", headerSize, FontStyle.Bold))
                {
                    for (int i = 0; i < columnCount; i++)
                    {
                        int headerWidth = TextRenderer.MeasureText(
                            grid.Columns[i].HeaderText, headerFont,
                            Size.Empty, TextFormatFlags.NoPadding).Width
                            + headerExtra;

                        required[i] = Math.Max(cellWidths[i], headerWidth);
                        total += required[i];
                    }
                }

                if (total <= maxGridWidth || headerSize <= 8F)
                    break;

                headerSize -= 0.25F;
            }

            grid.ColumnHeadersDefaultCellStyle.Font = new Font(
                "Century Gothic", headerSize, FontStyle.Bold);

            // Size the window to the columns (never below the minimum,
            // never beyond the screen).
            int neededClientWidth = total + GridSideSpace + reserved + 2;
            int newClientWidth = Math.Min(
                maxClientWidth,
                Math.Max(MinClientWidth, neededClientWidth));

            if (newClientWidth != ClientSize.Width)
            {
                ClientSize = new Size(newClientWidth, ClientSize.Height);
                LayoutControls();
            }

            // Explicit widths: each column gets what it needs plus a
            // proportional share of any leftover space, so the columns
            // end exactly at the table edge with no gap.
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            int usable = grid.ClientSize.Width - reserved;
            int extra = Math.Max(0, usable - total);
            int extraGiven = 0;

            for (int i = 0; i < columnCount; i++)
            {
                int share;

                if (i == columnCount - 1)
                {
                    share = extra - extraGiven;
                }
                else
                {
                    share = (int)(extra * (double)required[i] / total);
                    extraGiven += share;
                }

                grid.Columns[i].MinimumWidth = required[i];
                grid.Columns[i].Width = required[i] + share;
            }
        }

        protected void ShowLoadError(Exception ex)
        {
            MessageBox.Show(
                "Unable to load data: " + ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    // ------------------------------------------------------------------
    // Total Students card -> students who took the teacher's quizzes
    // ------------------------------------------------------------------
    [DesignerCategory("Code")]
    public class TeacherStudentsForm : TeacherDetailForm
    {
        public TeacherStudentsForm(int userId)
            : base(userId, "Students",
                "Students who have taken at least one of your quizzes.")
        {
            AddColumn("Student", "FullName", 30);
            AddColumn("Email", "Email", 35);
            AddColumn("Quizzes Taken", "QuizzesTaken", 15);
            AddColumn("Last Attempt", "LastAttempt", 20, "dd/MM/yyyy HH:mm");

            LoadStudents();
        }

        private void LoadStudents()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            u.FullName,
                            u.Email,
                            COUNT(r.ResultID) AS QuizzesTaken,
                            MAX(r.CompletionDate) AS LastAttempt
                        FROM Results r
                        INNER JOIN Quizzes z ON r.QuizID = z.QuizID
                        INNER JOIN Users u ON r.StudentID = u.UserID
                        WHERE z.CreatedBy = @TeacherID
                        GROUP BY u.UserID, u.FullName, u.Email
                        ORDER BY u.FullName";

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

                        SetSummary(table.Rows.Count == 1
                            ? "1 student"
                            : table.Rows.Count + " students");

                        SetData(table,
                            "No students have taken your quizzes yet.");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowLoadError(ex);
            }
        }
    }

    // ------------------------------------------------------------------
    // Average Score card -> every result used in the average
    // ------------------------------------------------------------------
    [DesignerCategory("Code")]
    public class TeacherResultsForm : TeacherDetailForm
    {
        // false: Results.Score holds marks obtained, and the percentage is
        //        Score / (total marks of the quiz's questions) * 100.
        // true:  Results.Score already is a percentage.
        public const bool ScoreIsPercentage = false;

        public static double? CalculatePercentage(int score, int totalMarks)
        {
            if (ScoreIsPercentage)
                return score;

            if (totalMarks <= 0)
                return null;

            return score * 100.0 / totalMarks;
        }

        public TeacherResultsForm(int userId)
            : base(userId, "Student Results",
                "Every result recorded for your quizzes.")
        {
            AddColumn("Student", "Student", 24);
            AddColumn("Quiz", "QuizTitle", 26);
            AddColumn("Score", "Score", 10);
            AddColumn("Out Of", "TotalMarks", 10);

            DataGridViewTextBoxColumn percentColumn =
                AddColumn("Percentage", "Percentage", 14, "0.0'%'");
            percentColumn.DefaultCellStyle.NullValue = "N/A";

            AddColumn("Completed", "CompletionDate", 16, "dd/MM/yyyy HH:mm");

            LoadResults();
        }

        private void LoadResults()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            u.FullName AS Student,
                            z.QuizTitle,
                            r.Score,
                            ISNULL(tm.TotalMarks, 0) AS TotalMarks,
                            r.CompletionDate
                        FROM Results r
                        INNER JOIN Quizzes z ON r.QuizID = z.QuizID
                        INNER JOIN Users u ON r.StudentID = u.UserID
                        LEFT JOIN
                        (
                            SELECT QuizID, SUM(Marks) AS TotalMarks
                            FROM Questions
                            GROUP BY QuizID
                        ) tm ON tm.QuizID = z.QuizID
                        WHERE z.CreatedBy = @TeacherID
                        ORDER BY r.CompletionDate DESC";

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

                        table.Columns.Add("Percentage", typeof(double));

                        double sum = 0;
                        int counted = 0;

                        foreach (DataRow row in table.Rows)
                        {
                            if (row["Score"] == DBNull.Value)
                                continue;

                            double? percentage = CalculatePercentage(
                                Convert.ToInt32(row["Score"]),
                                Convert.ToInt32(row["TotalMarks"]));

                            if (percentage.HasValue)
                            {
                                row["Percentage"] = percentage.Value;
                                sum += percentage.Value;
                                counted++;
                            }
                        }

                        if (counted > 0)
                        {
                            SetSummary("Average score: " +
                                (sum / counted).ToString("0.#") +
                                "%  across " + counted +
                                (counted == 1 ? " result" : " results"));
                        }
                        else
                        {
                            SetSummary("No results recorded yet.");
                        }

                        SetData(table,
                            "No students have completed your quizzes yet.");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowLoadError(ex);
            }
        }
    }
}