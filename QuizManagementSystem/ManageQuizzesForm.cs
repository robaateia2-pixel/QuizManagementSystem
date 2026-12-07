using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    public partial class ManageQuizzesForm : Form
    {
        private int teacherId;
        private Panel quizRowTemplate;
        private Control quizContainer;
        private ToolTip titleToolTip;
        private Panel quizHeaderPanel;
        private int currentPage = 1;
        private const int PageSize = 4;

        private List<QuizRecord> allQuizzes = new List<QuizRecord>();
        private List<QuizRecord> filteredQuizzes = new List<QuizRecord>();

        private ShadowPanel quizTableShadow;
        private Label lblEmptyQuizzes;

        // Action text sizing / spacing in the Actions column.
        private const float ActionFontMax = 8.5F;
        private const float ActionFontMin = 7F;
        private const int ActionGap = 6;

        // The Actions column only holds Edit and Delete. Status changes
        // are made from the status pill.
        private static readonly string[] RowActions = { "Edit", "Delete" };

        // Shared fonts for the status pill and its dropdown.
        private static readonly Font PillFont =
            new Font("Century Gothic", 8.5F, FontStyle.Bold);

        private static readonly Font PopupFont =
            new Font("Century Gothic", 9F, FontStyle.Regular);

        private static readonly Font PopupFontBold =
            new Font("Century Gothic", 9F, FontStyle.Bold);

        // Database values, in the order shown in the dropdown.
        // (Active is displayed as "Published".)
        private static readonly string[] StatusOrder =
        {
            QuizStatus.Draft,
            QuizStatus.Active,
            QuizStatus.Closed,
            QuizStatus.Archived
        };

        private class QuizRecord
        {
            public int QuizID;
            public string QuizTitle;
            public string Subject;
            public string QuestionCount;
            public string Duration;
            public string Status;      // raw database value
        }

        // Stored in each Actions panel's / status pill's Tag.
        private class QuizActionInfo
        {
            public int QuizID;
            public string Status;
        }

        private class ActionHit
        {
            public string Text;
            public Rectangle Bounds;
            public bool IsSeparator;
        }

        // --------------------------------------------------
        // STATUS COLOURS (soft background + matching text)
        // --------------------------------------------------

        private static Color PillBack(string dbStatus)
        {
            if (QuizStatus.Is(dbStatus, QuizStatus.Draft))
                return Color.FromArgb(253, 241, 214);   // soft amber

            if (QuizStatus.Is(dbStatus, QuizStatus.Active))
                return Color.FromArgb(221, 242, 229);   // soft green

            if (QuizStatus.Is(dbStatus, QuizStatus.Closed))
                return Color.FromArgb(225, 231, 240);   // muted grey-blue

            if (QuizStatus.Is(dbStatus, QuizStatus.Archived))
                return Color.FromArgb(234, 227, 245);   // muted purple

            return Color.FromArgb(235, 238, 243);
        }

        private static Color PillText(string dbStatus)
        {
            if (QuizStatus.Is(dbStatus, QuizStatus.Draft))
                return Color.FromArgb(166, 106, 16);

            if (QuizStatus.Is(dbStatus, QuizStatus.Active))
                return Color.FromArgb(34, 107, 64);

            if (QuizStatus.Is(dbStatus, QuizStatus.Closed))
                return Color.FromArgb(84, 99, 124);

            if (QuizStatus.Is(dbStatus, QuizStatus.Archived))
                return Color.FromArgb(110, 82, 150);

            return Color.FromArgb(100, 110, 125);
        }

        private static Color Lerp(Color a, Color b, float t)
        {
            t = Math.Max(0F, Math.Min(1F, t));

            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }

        private static GraphicsPath RoundedPath(Rectangle r, int radius)
        {
            int d = Math.Max(2, radius * 2);

            GraphicsPath path = new GraphicsPath();

            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            return path;
        }

        // --------------------------------------------------
        // STATUS PILL: small, flat, rounded. A chevron fades in
        // on hover (no borders, no button look).
        // --------------------------------------------------

        private class StatusPill : Control
        {
            public string DbStatus = "";

            // Used to ignore the click that closed the dropdown.
            public int LastClosedTick;

            private bool hovered;
            private bool open;
            private float amount;       // 0 = idle, 1 = hovered / open
            private readonly Timer timer;

            public StatusPill()
            {
                SetStyle(
                    ControlStyles.UserPaint |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.ResizeRedraw |
                    ControlStyles.SupportsTransparentBackColor,
                    true);

                BackColor = Color.Transparent;
                Cursor = Cursors.Hand;
                Font = PillFont;

                timer = new Timer();
                timer.Interval = 16;
                timer.Tick += Timer_Tick;
            }

            public string PillLabel
            {
                get { return QuizStatus.ToDisplay(DbStatus); }
            }

            public bool IsOpen
            {
                get { return open; }
                set
                {
                    open = value;
                    timer.Start();
                }
            }

            // Re-checks whether the mouse is still over the pill
            // (used after the dropdown closes).
            public void RefreshHover()
            {
                hovered = ClientRectangle.Contains(
                    PointToClient(Cursor.Position));

                timer.Start();
            }

            private void Timer_Tick(object sender, EventArgs e)
            {
                float target = (hovered || open) ? 1F : 0F;

                if (Math.Abs(amount - target) < 0.02F)
                {
                    amount = target;
                    timer.Stop();
                }
                else
                {
                    amount += (target - amount) * 0.35F;
                }

                Invalidate();
            }

            protected override void OnMouseEnter(EventArgs e)
            {
                hovered = true;
                timer.Start();
                base.OnMouseEnter(e);
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                hovered = false;
                timer.Start();
                base.OnMouseLeave(e);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Color back = PillBack(DbStatus);
                Color text = PillText(DbStatus);

                // Slightly deeper fill on hover.
                Color fill = Lerp(back, text, 0.10F * amount);

                Rectangle r = new Rectangle(
                    0, 0, Width - 1, Height - 1);

                using (GraphicsPath path = RoundedPath(r, r.Height / 2))
                using (SolidBrush brush = new SolidBrush(fill))
                {
                    g.FillPath(brush, path);
                }

                // The text slides a few pixels left to make room
                // for the chevron.
                int textX = (int)Math.Round(14 - 4 * amount);

                TextRenderer.DrawText(
                    g,
                    PillLabel,
                    Font,
                    new Rectangle(
                        textX, 0, Width - textX - 4, Height),
                    text,
                    TextFormatFlags.Left |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.NoPadding |
                    TextFormatFlags.EndEllipsis);

                // Chevron (fades in on hover).
                if (amount > 0.03F)
                {
                    float cx = Width - 12F;
                    float cy = Height / 2F;

                    using (Pen pen = new Pen(
                        Color.FromArgb((int)(255 * amount), text), 1.6F))
                    {
                        pen.StartCap = LineCap.Round;
                        pen.EndCap = LineCap.Round;
                        pen.LineJoin = LineJoin.Round;

                        g.DrawLines(pen, new[]
                        {
                            new PointF(cx - 3.5F, cy - 1.5F),
                            new PointF(cx, cy + 2F),
                            new PointF(cx + 3.5F, cy - 1.5F)
                        });
                    }
                }
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                    timer.Dispose();

                base.Dispose(disposing);
            }
        }

        // --------------------------------------------------
        // STATUS DROPDOWN: a clean floating list. Not a menu of
        // boxed buttons; options are plain rows with a soft
        // highlight for the current status.
        // --------------------------------------------------

        private class StatusPopup : Form
        {
            private const int Pad = 6;
            private const int ItemGap = 2;

            private readonly string current;
            private readonly HashSet<string> allowed;
            private readonly float[] hover = new float[4];
            private readonly Timer timer;
            private readonly int itemHeight;
            private int hotIndex = -1;

            // The database status the user picked (null = nothing).
            public string Selected;

            public StatusPopup(string currentStatus,
                HashSet<string> allowedTargets)
            {
                current = currentStatus;
                allowed = allowedTargets;

                FormBorderStyle = FormBorderStyle.None;
                ShowInTaskbar = false;
                StartPosition = FormStartPosition.Manual;
                BackColor = Color.White;
                DoubleBuffered = true;
                KeyPreview = true;

                itemHeight = PopupFontBold.Height + 12;

                int widest = 0;

                foreach (string status in StatusOrder)
                {
                    widest = Math.Max(widest,
                        TextRenderer.MeasureText(
                            QuizStatus.ToDisplay(status),
                            PopupFontBold,
                            Size.Empty,
                            TextFormatFlags.NoPadding).Width);
                }

                int width = Pad * 2 + 32 + widest + 18;

                int height = Pad * 2 +
                    StatusOrder.Length * itemHeight +
                    (StatusOrder.Length - 1) * ItemGap;

                ClientSize = new Size(width, height);

                using (GraphicsPath path = RoundedPath(
                    new Rectangle(0, 0, width, height), 11))
                {
                    Region = new Region(path);
                }

                timer = new Timer();
                timer.Interval = 16;
                timer.Tick += Timer_Tick;
            }

            private Rectangle ItemRect(int index)
            {
                return new Rectangle(
                    Pad,
                    Pad + index * (itemHeight + ItemGap),
                    Width - Pad * 2,
                    itemHeight);
            }

            private bool IsSelectable(int index)
            {
                string status = StatusOrder[index];

                return allowed.Contains(status) &&
                    !QuizStatus.Is(status, current);
            }

            private void Timer_Tick(object sender, EventArgs e)
            {
                bool moving = false;

                for (int i = 0; i < hover.Length; i++)
                {
                    float target = (i == hotIndex && IsSelectable(i))
                        ? 1F : 0F;

                    if (Math.Abs(hover[i] - target) < 0.02F)
                    {
                        hover[i] = target;
                    }
                    else
                    {
                        hover[i] += (target - hover[i]) * 0.35F;
                        moving = true;
                    }
                }

                if (!moving)
                    timer.Stop();

                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Very faint hairline so the white list reads against
                // a white table.
                using (GraphicsPath outline = RoundedPath(
                    new Rectangle(0, 0, Width - 1, Height - 1), 11))
                using (Pen pen = new Pen(Color.FromArgb(228, 232, 239)))
                {
                    g.DrawPath(pen, outline);
                }

                for (int i = 0; i < StatusOrder.Length; i++)
                {
                    string status = StatusOrder[i];
                    Rectangle rect = ItemRect(i);

                    bool isCurrent = QuizStatus.Is(status, current);
                    bool enabled = isCurrent || allowed.Contains(status);

                    // Current status: soft tint. Others: gentle hover.
                    if (isCurrent)
                    {
                        using (GraphicsPath p = RoundedPath(rect, 8))
                        using (SolidBrush b = new SolidBrush(
                            PillBack(status)))
                        {
                            g.FillPath(b, p);
                        }
                    }
                    else if (hover[i] > 0.01F)
                    {
                        using (GraphicsPath p = RoundedPath(rect, 8))
                        using (SolidBrush b = new SolidBrush(Lerp(
                            Color.White,
                            Color.FromArgb(241, 244, 250),
                            hover[i])))
                        {
                            g.FillPath(b, p);
                        }
                    }

                    Color dot = PillText(status);
                    Color text = UIStyler.Navy;

                    if (!enabled)
                    {
                        dot = Color.FromArgb(205, 211, 220);
                        text = Color.FromArgb(172, 180, 193);
                    }

                    using (SolidBrush dotBrush = new SolidBrush(dot))
                    {
                        g.FillEllipse(
                            dotBrush,
                            rect.Left + 12,
                            rect.Top + (rect.Height - 8) / 2,
                            8, 8);
                    }

                    TextRenderer.DrawText(
                        g,
                        QuizStatus.ToDisplay(status),
                        isCurrent ? PopupFontBold : PopupFont,
                        new Rectangle(
                            rect.Left + 30, rect.Top,
                            rect.Width - 30, rect.Height),
                        text,
                        TextFormatFlags.Left |
                        TextFormatFlags.VerticalCenter |
                        TextFormatFlags.NoPadding);
                }
            }

            private int IndexAt(Point point)
            {
                for (int i = 0; i < StatusOrder.Length; i++)
                {
                    if (ItemRect(i).Contains(point))
                        return i;
                }

                return -1;
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);

                int index = IndexAt(e.Location);

                if (index != hotIndex)
                {
                    hotIndex = index;
                    timer.Start();
                }

                Cursor = (index >= 0 && IsSelectable(index))
                    ? Cursors.Hand
                    : Cursors.Default;
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);

                hotIndex = -1;
                timer.Start();
            }

            protected override void OnMouseUp(MouseEventArgs e)
            {
                base.OnMouseUp(e);

                if (e.Button != MouseButtons.Left)
                    return;

                int index = IndexAt(e.Location);

                if (index >= 0 && IsSelectable(index))
                {
                    Selected = StatusOrder[index];
                    Close();
                }
            }

            protected override void OnKeyDown(KeyEventArgs e)
            {
                base.OnKeyDown(e);

                if (e.KeyCode == Keys.Escape)
                    Close();
            }

            protected override void OnDeactivate(EventArgs e)
            {
                base.OnDeactivate(e);
                Close();
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                    timer.Dispose();

                base.Dispose(disposing);
            }
        }

        public ManageQuizzesForm(int userId)
        {
            InitializeComponent();

            // Search events
            txtSearchQuiz.KeyDown += new KeyEventHandler(txtSearchQuiz_KeyDown);
            lblSearchIcon.Cursor = Cursors.Hand;
            lblSearchIcon.Click += new EventHandler(lblSearchIcon_Click);

            // Pagination events
            btnPrevious.Click -= btnPrevious_Click;
            btnPrevious.Click += btnPrevious_Click;

            btnNext.Click -= btnNext_Click;
            btnNext.Click += btnNext_Click;

            teacherId = userId;

            // Navigation events
            lblDashboard.Click += lblDashboard_Click;
            lblManageQuestions.Click += lblManageQuestions_Click;
            Logout.Click += Logout_Click;

            lblDashboard.Cursor = Cursors.Hand;
            lblManageQuestions.Cursor = Cursors.Hand;
            Logout.Cursor = Cursors.Hand;

            quizRowTemplate = pnlQuizRow1;
            quizContainer = quizRowTemplate.Parent;
            SetupQuizTableShadow();

            titleToolTip = new ToolTip();
            titleToolTip.AutoPopDelay = 3000;
            titleToolTip.InitialDelay = 400;
            titleToolTip.ReshowDelay = 100;
            titleToolTip.ShowAlways = true;

            quizRowTemplate.Visible = false;

            HideDemoRow(pnlQuizRow2);
            HideDemoRow(pnlQuizRow3);
            HideDemoRow(pnlQuizRow4);

            if (quizContainer is ScrollableControl)
            {
                ((ScrollableControl)quizContainer).AutoScroll = true;
            }

            ApplyFormStyling();

            // Logout: same place, size and font as on Manage Questions.
            TeacherSession.ApplySidebarLogout(
                Logout, lblDashboard, pnlSidebar);

            // Clicking X closes the application; logging out does not.
            FormClosed += (s, e) => TeacherSession.OnTeacherFormClosed();

            LoadQuizzes();
        }
        // --------------------------------------------------
        // FORM STYLING
        // --------------------------------------------------

        private void ApplyFormStyling()
        {
            BackColor = UIStyler.OffWhite;
            pnlMain.BackColor = UIStyler.OffWhite;
            // Sidebar styling
            UIStyler.StyleSidebar(pnlSidebar);

            UIStyler.StyleNavigationItem(lblDashboard);
            UIStyler.StyleSelectedNavigationItem(lblManageQuizzes1);
            UIStyler.StyleNavigationItem(lblManageQuestions);
            UIStyler.StyleNavigationItem(Logout);
            // Main heading
            lblManageQuizzes.Font = new Font(
                "Century Gothic", 22F, FontStyle.Bold);

            lblManageQuizzes.ForeColor = UIStyler.Navy;

            lblSubtitle.Font = new Font(
                "Century Gothic", 10F, FontStyle.Regular);

            lblSubtitle.ForeColor = UIStyler.MutedText;

            // Search box
            UIStyler.StyleTextBox(txtSearchQuiz);
            UIStyler.RoundControl(txtSearchQuiz, 8);

            // Keep the original search box dimensions.

            lblSearchIcon.ForeColor = UIStyler.Navy;

            // Buttons
            UIStyler.StyleButton(
                btnCreateQuiz,
                UIStyler.Navy,
                Color.White,
                10);

            UIStyler.StyleButton(
                btnNext,
                UIStyler.Navy,
                Color.White,

                9);
            btnNext.ForeColor = Color.White;
            btnNext.UseVisualStyleBackColor = false;
            btnNext.ForeColor = Color.White;
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.FlatAppearance.BorderSize = 0;
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Enabled = true;
            UIStyler.StyleButton(
                btnPrevious,
                UIStyler.LightGrey,
                UIStyler.Navy,
                9);
            btnPrevious.ForeColor = UIStyler.Navy;
            btnNext.ForeColor = Color.White;

            btnNext.UseVisualStyleBackColor = false;

            btnPrevious.Left -= 45;
            lblPageNumber.Left -= 60;
            btnNext.Left -= 40;
            // Keep both pagination buttons visible and readable.
            btnPrevious.Visible = true;
            btnNext.Visible = true;

            btnPrevious.ForeColor = UIStyler.Navy;
            btnNext.ForeColor = Color.White;

            btnPrevious.BackColor = UIStyler.LightGrey;
            btnNext.BackColor = UIStyler.Navy;

            btnPrevious.FlatStyle = FlatStyle.Flat;
            btnNext.FlatStyle = FlatStyle.Flat;

            btnPrevious.FlatAppearance.BorderSize = 0;
            btnNext.FlatAppearance.BorderSize = 0;

            btnPrevious.Font = new Font(
                "Century Gothic", 9F, FontStyle.Bold);

            btnNext.Font = new Font(
                "Century Gothic", 9F, FontStyle.Bold);

            btnPrevious.BringToFront();
            btnNext.BringToFront();
            lblPageNumber.BringToFront();
            // Pagination
            lblPageNumber.Font = new Font(
                "Century Gothic", 9F, FontStyle.Regular);

            lblPageNumber.ForeColor = UIStyler.MutedText;
            btnCreateQuiz.Text = "+ Create New Quiz";
            btnCreateQuiz.Width = 290;
            btnCreateQuiz.Left -= 40;
            btnPrevious.Text = "‹ Previous";
            btnNext.Text = "Next ›";
            btnNext.ForeColor = Color.White;
            btnNext.BackColor = UIStyler.Navy;
            btnNext.UseVisualStyleBackColor = false;

            btnPrevious.Visible = true;
            btnNext.Visible = true;

            btnPrevious.Enabled = false;
            btnNext.Enabled = false;

            lblPageNumber.Text = "1 / 1";
            lblPageNumber.TextAlign = ContentAlignment.MiddleCenter;

            // The DataGridView is hidden because the quiz records
            // are displayed using the dynamic row panels.
            dgvQuizzes.Visible = false;

            // Status and Actions keep their original Designer positions
            // (the Actions column only holds Edit | Delete).
            StyleQuizRow(quizRowTemplate);

            CreateQuizHeader();

            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.FlatAppearance.BorderSize = 0;
            btnNext.BackColor = Color.FromArgb(30, 52, 91);
            btnNext.ForeColor = Color.White;
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Font = new Font(
                "Century Gothic",
                9F,
                FontStyle.Bold
            );
            btnNext.Text = "Next ›";

            SetupEmptyLabel();

            // Standard sidebar font, applied after every styling call.
            NavigationFont.Apply(
                lblDashboard,
                lblManageQuizzes1,
                lblManageQuestions,
                Logout);
        }

        // Message shown over the table when there is nothing to list.
        private void SetupEmptyLabel()
        {
            lblEmptyQuizzes = new Label();

            lblEmptyQuizzes.Name = "lblEmptyQuizzes";
            lblEmptyQuizzes.AutoSize = false;
            lblEmptyQuizzes.Font = new Font("Century Gothic", 10F);
            lblEmptyQuizzes.ForeColor = UIStyler.MutedText;
            lblEmptyQuizzes.BackColor = Color.Transparent;
            lblEmptyQuizzes.TextAlign = ContentAlignment.MiddleCenter;
            lblEmptyQuizzes.Bounds = new Rectangle(
                quizRowTemplate.Left,
                quizRowTemplate.Top + 10,
                quizRowTemplate.Width,
                200);
            lblEmptyQuizzes.Visible = false;

            quizContainer.Controls.Add(lblEmptyQuizzes);
            lblEmptyQuizzes.BringToFront();
        }

        private void StyleQuizRow(Panel row)
        {
            if (row == null)
                return;

            UIStyler.StylePanel(
                row,
                UIStyler.LightGrey,
                10);

            foreach (Control control in row.Controls)
            {
                if (!(control is Label))
                    continue;

                Label label = (Label)control;

                label.Font = new Font(
                    "Century Gothic",
                    9F,
                    FontStyle.Regular);

                if (label.Name.StartsWith("lblStatus"))
                {
                    label.Font = new Font(
                        "Century Gothic",
                        9F,
                        FontStyle.Bold);
                }
                else if (label.Name.StartsWith("lblActions"))
                {
                    label.Font = new Font(
                        "Century Gothic",
                        8.5F,
                        FontStyle.Bold);
                }
                else
                {
                    label.ForeColor = UIStyler.Navy;
                }
            }
        }

        // --------------------------------------------------
        // QUIZ TABLE HEADER
        // --------------------------------------------------

        private void CreateQuizHeader()
        {
            if (quizContainer == null || quizRowTemplate == null)
                return;

            quizHeaderPanel = new Panel();

            quizHeaderPanel.Name = "pnlQuizHeader";
            quizHeaderPanel.Location = new Point(
                quizRowTemplate.Left,
                dgvQuizzes.Top);

            quizHeaderPanel.Size = new Size(
                quizRowTemplate.Width,
                dgvQuizzes.ColumnHeadersHeight);

            quizHeaderPanel.BackColor = UIStyler.Navy;
            quizHeaderPanel.BorderStyle = BorderStyle.None;
            UIStyler.RoundControl(quizHeaderPanel, 10);

            string[] columnNames =
            {
                "Quiz Name",
                "Subject",
                "Questions",
                "Duration",
                "Status",
                "Actions"
            };

            string[] sourceLabels =
            {
                "lblQuizName1",
                "lblSubject1",
                "lblQuestions1",
                "lblDuration1",
                "lblStatus1",
                "lblActions1"
            };

            int[] columnStarts = new int[sourceLabels.Length];

            for (int i = 0; i < sourceLabels.Length; i++)
            {
                Label sourceLabel =
                    FindRowLabel(quizRowTemplate, sourceLabels[i]);

                if (sourceLabel == null)
                    return;

                columnStarts[i] = sourceLabel.Left;
            }

            for (int i = 0; i < columnNames.Length; i++)
            {
                int columnWidth;

                if (i < columnNames.Length - 1)
                {
                    columnWidth =
                        columnStarts[i + 1] - columnStarts[i];
                }
                else
                {
                    columnWidth =
                        quizHeaderPanel.Width - columnStarts[i] - 5;
                }

                Label headerLabel = new Label();

                headerLabel.Name = "lblQuizHeader" + i;
                headerLabel.Text = columnNames[i];

                headerLabel.Location = new Point(
                    columnStarts[i], 0);

                headerLabel.Size = new Size(
                    Math.Max(30, columnWidth),
                    quizHeaderPanel.Height);

                headerLabel.Font = new Font(
                    "Century Gothic",
                    9F,
                    FontStyle.Bold);

                headerLabel.ForeColor = Color.White;
                headerLabel.BackColor = Color.Transparent;

                headerLabel.TextAlign =
                    ContentAlignment.MiddleLeft;

                headerLabel.Padding =
                    new Padding(5, 0, 0, 0);

                headerLabel.AutoSize = false;

                quizHeaderPanel.Controls.Add(headerLabel);
            }

            quizContainer.Controls.Add(quizHeaderPanel);
            quizHeaderPanel.BringToFront();
        }

        // --------------------------------------------------
        // NAVIGATION
        // --------------------------------------------------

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
                if (formType == typeof(TeacherDashboardForm))
                {
                    targetForm =
                        new TeacherDashboardForm(teacherId);
                }
                else if (formType == typeof(ManageQuestionsForm))
                {
                    targetForm =
                        new ManageQuestionsForm(teacherId);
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

        private void HideDemoRow(Panel row)
        {
            if (row != null)
                row.Visible = false;
        }
        private void SetupQuizTableShadow()
        {
            if (quizContainer == null || quizContainer.Parent == null)
                return;

            Control originalParent = quizContainer.Parent;
            int originalIndex = originalParent.Controls.GetChildIndex(quizContainer);

            Point originalLocation = quizContainer.Location;
            Size originalSize = quizContainer.Size;
            AnchorStyles originalAnchor = quizContainer.Anchor;

            originalParent.Controls.Remove(quizContainer);

            quizTableShadow = new ShadowPanel();
            quizTableShadow.Name = "pnlQuizTableShadow";
            quizTableShadow.Location = originalLocation;
            quizTableShadow.Size = originalSize;
            quizTableShadow.Anchor = originalAnchor;

            UIStyler.StyleShadowPanel(
                quizTableShadow,
                Color.White,
                14);

            quizTableShadow.Padding = new Padding(12);
            quizTableShadow.BackColor = UIStyler.OffWhite;
            quizTableShadow.BringToFront();

            quizContainer.Location = new Point(12, 12);
            quizContainer.Size = new Size(
                originalSize.Width - 24,
                originalSize.Height - 24);

            quizContainer.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            quizContainer.BackColor = Color.White;

            quizTableShadow.Controls.Add(quizContainer);

            originalParent.Controls.Add(quizTableShadow);
            originalParent.Controls.SetChildIndex(
                quizTableShadow,
                originalIndex);
        }

        // --------------------------------------------------
        // LOAD QUIZZES
        // --------------------------------------------------

        private void LoadQuizzes()
        {
            allQuizzes.Clear();

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                SELECT
                    q.QuizID,
                    q.QuizTitle,
                    q.Subject,
                    COUNT(qu.QuestionID) AS QuestionCount,
                    q.DurationMinutes,
                    q.QuizStatus
                FROM Quizzes q
                LEFT JOIN Questions qu
                    ON q.QuizID = qu.QuizID
                WHERE q.CreatedBy = @TeacherID
                GROUP BY
                    q.QuizID,
                    q.QuizTitle,
                    q.Subject,
                    q.DurationMinutes,
                    q.QuizStatus,
                    q.CreatedDate
                ORDER BY q.CreatedDate DESC";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@TeacherID", teacherId);

                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                QuizRecord quiz = new QuizRecord();

                                quiz.QuizID =
                                    Convert.ToInt32(reader["QuizID"]);

                                quiz.QuizTitle =
                                    reader["QuizTitle"].ToString();

                                quiz.Subject =
                                    reader["Subject"] == DBNull.Value
                                    ? ""
                                    : reader["Subject"].ToString();

                                quiz.QuestionCount =
                                    reader["QuestionCount"].ToString();

                                quiz.Duration =
                                    reader["DurationMinutes"].ToString()
                                    + " min";

                                quiz.Status =
                                    reader["QuizStatus"].ToString();

                                allQuizzes.Add(quiz);
                            }
                        }
                    }
                }

                // Apply any search text, return to the first page
                // and display.
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading quizzes: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void DisplayCurrentPage()
        {
            // Remove previously generated quiz rows.
            for (int i = quizContainer.Controls.Count - 1; i >= 0; i--)
            {
                Control control = quizContainer.Controls[i];

                if (control != quizRowTemplate &&
                    control != quizHeaderPanel &&
                    control.Name.StartsWith("generatedQuizRow"))
                {
                    control.Dispose();
                }
            }

            int totalPages = Math.Max(
                1,
                (int)Math.Ceiling(
                    filteredQuizzes.Count / (double)PageSize));

            int startIndex = (currentPage - 1) * PageSize;

            int endIndex = Math.Min(
                startIndex + PageSize,
                filteredQuizzes.Count);

            int rowNumber = 0;

            for (int i = startIndex; i < endIndex; i++)
            {
                QuizRecord quiz = filteredQuizzes[i];

                Panel newRow = CreateQuizRow(quiz, rowNumber);

                SetRowLabel(newRow, "lblQuizName1", quiz.QuizTitle);
                SetRowLabel(newRow, "lblSubject1", quiz.Subject);
                SetRowLabel(newRow, "lblQuestions1", quiz.QuestionCount);
                SetRowLabel(newRow, "lblDuration1", quiz.Duration);

                Label infoIcon =
                    FindRowLabel(newRow, "lblTitleInfo1");

                if (infoIcon != null)
                {
                    titleToolTip.SetToolTip(infoIcon, quiz.QuizTitle);
                }

                rowNumber++;
            }

            // Empty-state message
            if (lblEmptyQuizzes != null)
            {
                if (filteredQuizzes.Count == 0)
                {
                    lblEmptyQuizzes.Text = allQuizzes.Count == 0
                        ? "You haven't created any quizzes yet.\r\n" +
                          "Click \"+ Create New Quiz\" to get started."
                        : "No quizzes match your search.";

                    lblEmptyQuizzes.Visible = true;
                    lblEmptyQuizzes.BringToFront();
                }
                else
                {
                    lblEmptyQuizzes.Visible = false;
                }
            }

            lblPageNumber.Text =
                currentPage + " / " + totalPages;

            btnPrevious.Visible = true;
            btnNext.Visible = true;

            btnPrevious.Enabled = currentPage > 1;
            btnNext.Enabled = true;
            btnNext.ForeColor = Color.White;
            btnNext.ForeColor = Color.White;
            btnNext.UseVisualStyleBackColor = false;
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.FlatAppearance.BorderSize = 0;

            btnNext.ForeColor = Color.White;
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.FlatAppearance.BorderSize = 0;
        }
        // --------------------------------------------------
        // CREATE QUIZ ROWS
        // --------------------------------------------------

        private Panel CreateQuizRow(QuizRecord quiz, int rowNumber)
        {
            Panel newRow = new Panel();

            newRow.Name = "generatedQuizRow" + rowNumber;
            newRow.Size = quizRowTemplate.Size;
            newRow.BackColor = UIStyler.LightGrey;
            newRow.BorderStyle = BorderStyle.None;

            newRow.Location = new Point(
                quizRowTemplate.Left,
                quizRowTemplate.Top +
                (rowNumber * (quizRowTemplate.Height + 10)));

            foreach (Control original in quizRowTemplate.Controls)
            {
                if (!(original is Label))
                    continue;

                Label originalLabel = (Label)original;

                // Status: a small flat pill that opens a dropdown.
                if (originalLabel.Name == "lblStatus1")
                {
                    StatusPill pill = new StatusPill();

                    pill.Name = "pnlStatus" + rowNumber;
                    pill.DbStatus = quiz.Status;

                    QuizActionInfo statusInfo = new QuizActionInfo();
                    statusInfo.QuizID = quiz.QuizID;
                    statusInfo.Status = quiz.Status;
                    pill.Tag = statusInfo;

                    int textWidth = TextRenderer.MeasureText(
                        pill.PillLabel,
                        pill.Font,
                        Size.Empty,
                        TextFormatFlags.NoPadding).Width;

                    int pillWidth = Math.Min(
                        originalLabel.Width,
                        textWidth + 30);

                    int pillHeight = Math.Min(
                        Math.Max(18, originalLabel.Height - 6),
                        pill.Font.Height + 8);

                    pill.Size = new Size(pillWidth, pillHeight);

                    pill.Location = new Point(
                        originalLabel.Left,
                        originalLabel.Top +
                            (originalLabel.Height - pillHeight) / 2);

                    pill.Click += StatusPill_Click;

                    titleToolTip.SetToolTip(
                        pill, "Click to change the status");

                    newRow.Controls.Add(pill);
                    continue;
                }

                // Custom Actions panel (Edit | Delete).
                if (originalLabel.Name == "lblActions1")
                {
                    Panel actionsPanel = new Panel();

                    actionsPanel.Name = "pnlActions" + rowNumber;

                    QuizActionInfo info = new QuizActionInfo();
                    info.QuizID = quiz.QuizID;
                    info.Status = quiz.Status;
                    actionsPanel.Tag = info;

                    actionsPanel.Location = originalLabel.Location;
                    actionsPanel.Size = originalLabel.Size;

                    actionsPanel.BackColor = Color.Transparent;
                    actionsPanel.Cursor = Cursors.Hand;

                    actionsPanel.Paint += ActionsPanel_Paint;
                    actionsPanel.MouseClick += ActionsPanel_MouseClick;

                    newRow.Controls.Add(actionsPanel);
                    continue;
                }

                Label newLabel = new Label();

                newLabel.Name = originalLabel.Name;
                newLabel.Text = originalLabel.Text;
                newLabel.Location = originalLabel.Location;
                newLabel.Size = originalLabel.Size;

                newLabel.Font = new Font(
                    "Century Gothic",
                    9F,
                    FontStyle.Regular);

                newLabel.ForeColor = originalLabel.ForeColor;
                newLabel.BackColor = Color.Transparent;
                newLabel.TextAlign = originalLabel.TextAlign;
                newLabel.AutoSize = originalLabel.AutoSize;

                if (originalLabel.Name == "lblQuizName1")
                {
                    newLabel.AutoSize = false;

                    newLabel.Width =
                        Math.Max(40, originalLabel.Width - 35);

                    newLabel.AutoEllipsis = true;
                }

                newRow.Controls.Add(newLabel);

                if (originalLabel.Name == "lblQuizName1")
                {
                    Label infoIcon = new Label();

                    infoIcon.Name = "lblTitleInfo1";
                    infoIcon.Text = "\u24D8";

                    infoIcon.Location = new Point(
                        originalLabel.Left +
                        originalLabel.Width - 30,
                        originalLabel.Top);

                    infoIcon.Size = new Size(
                        25, originalLabel.Height);

                    infoIcon.Font = new Font(
                        "Century Gothic",
                        11F,
                        FontStyle.Bold);

                    infoIcon.ForeColor = UIStyler.Navy;
                    infoIcon.BackColor = Color.Transparent;

                    infoIcon.TextAlign =
                        ContentAlignment.MiddleCenter;

                    infoIcon.Cursor = Cursors.Hand;

                    newRow.Controls.Add(infoIcon);
                }
            }

            UIStyler.StylePanel(
                newRow,
                Color.White,
                10);

            quizContainer.Controls.Add(newRow);
            newRow.BringToFront();

            return newRow;
        }

        // --------------------------------------------------
        // STATUS DROPDOWN
        //
        // Shows all four statuses. Only the moves the lifecycle
        // allows are selectable; the others are dimmed.
        //   Draft     -> Published
        //   Published -> Closed, Archived
        //   Closed    -> Published (reopen), Archived
        //   Archived  -> Closed (restore)
        // --------------------------------------------------

        private static HashSet<string> GetAllowedTargets(string dbStatus)
        {
            HashSet<string> targets = new HashSet<string>();

            if (QuizStatus.Is(dbStatus, QuizStatus.Draft))
            {
                targets.Add(QuizStatus.Active);
            }
            else if (QuizStatus.Is(dbStatus, QuizStatus.Active))
            {
                targets.Add(QuizStatus.Closed);
                targets.Add(QuizStatus.Archived);
            }
            else if (QuizStatus.Is(dbStatus, QuizStatus.Closed))
            {
                targets.Add(QuizStatus.Active);
                targets.Add(QuizStatus.Archived);
            }
            else if (QuizStatus.Is(dbStatus, QuizStatus.Archived))
            {
                targets.Add(QuizStatus.Closed);
            }

            return targets;
        }

        // The existing lifecycle action for a move.
        private static string ActionFor(string fromStatus, string toStatus)
        {
            if (QuizStatus.Is(toStatus, QuizStatus.Active))
                return "Publish";                  // Draft / Closed

            if (QuizStatus.Is(toStatus, QuizStatus.Archived))
                return "Archive";                  // Active / Closed

            if (QuizStatus.Is(toStatus, QuizStatus.Closed))
            {
                return QuizStatus.Is(fromStatus, QuizStatus.Archived)
                    ? "Restore"
                    : "Close";
            }

            return null;
        }

        private void StatusPill_Click(object sender, EventArgs e)
        {
            StatusPill pill = (StatusPill)sender;
            QuizActionInfo info = pill.Tag as QuizActionInfo;

            if (info == null)
                return;

            // Ignore the click that just closed the dropdown.
            if (Math.Abs(Environment.TickCount - pill.LastClosedTick) < 250)
                return;

            // Use the canonical spelling of the current status.
            string current = null;

            foreach (string status in StatusOrder)
            {
                if (QuizStatus.Is(info.Status, status))
                    current = status;
            }

            if (current == null)
                return;

            StatusPopup popup = new StatusPopup(
                current, GetAllowedTargets(current));

            // Directly below the pill, or above it near the screen edge.
            Rectangle area = Screen.FromControl(pill).WorkingArea;

            Point location = pill.PointToScreen(
                new Point(-6, pill.Height + 4));

            if (location.Y + popup.Height > area.Bottom)
            {
                location.Y = pill.PointToScreen(Point.Empty).Y
                    - popup.Height - 4;
            }

            if (location.X + popup.Width > area.Right)
                location.X = area.Right - popup.Width;

            popup.Location = location;

            popup.FormClosed += (s, args) =>
            {
                string chosen = popup.Selected;

                if (!pill.IsDisposed)
                {
                    pill.IsOpen = false;
                    pill.LastClosedTick = Environment.TickCount;
                    pill.RefreshHover();
                }

                popup.Dispose();

                if (chosen != null)
                {
                    string action = ActionFor(current, chosen);
                    QuizActionInfo captured = info;

                    // Run after the dropdown has fully closed.
                    BeginInvoke(new Action(() =>
                    {
                        if (action != null)
                            HandleAction(captured, action);
                    }));
                }
            };

            pill.IsOpen = true;
            popup.Show(this);
        }

        // --------------------------------------------------
        // ACTIONS COLUMN: Edit | Delete
        // --------------------------------------------------

        private int MeasureActionText(string text, Font font)
        {
            return TextRenderer.MeasureText(
                text,
                font,
                Size.Empty,
                TextFormatFlags.NoPadding).Width;
        }

        // Works out where each action (and separator) sits. The font
        // shrinks a little if the actions do not fit in the column.
        private List<ActionHit> BuildActionLayout(
            Panel panel, out float fontSize)
        {
            string[] actions = RowActions;
            List<ActionHit> hits;

            fontSize = ActionFontMax;

            while (true)
            {
                hits = new List<ActionHit>();

                using (Font font = new Font(
                    "Century Gothic", fontSize, FontStyle.Bold))
                {
                    int separatorWidth = MeasureActionText("|", font);
                    int[] widths = new int[actions.Length];
                    int total = 0;

                    for (int i = 0; i < actions.Length; i++)
                    {
                        widths[i] = MeasureActionText(actions[i], font);
                        total += widths[i];
                    }

                    total += (actions.Length - 1) *
                        (separatorWidth + (ActionGap * 2));

                    if (total <= panel.Width - 6 ||
                        fontSize <= ActionFontMin)
                    {
                        int x = 5;

                        for (int i = 0; i < actions.Length; i++)
                        {
                            ActionHit action = new ActionHit();
                            action.Text = actions[i];
                            action.Bounds = new Rectangle(
                                x, 0, widths[i], panel.Height);
                            hits.Add(action);

                            x += widths[i];

                            if (i < actions.Length - 1)
                            {
                                x += ActionGap;

                                ActionHit separator = new ActionHit();
                                separator.Text = "|";
                                separator.IsSeparator = true;
                                separator.Bounds = new Rectangle(
                                    x, 0, separatorWidth, panel.Height);
                                hits.Add(separator);

                                x += separatorWidth + ActionGap;
                            }
                        }

                        break;
                    }
                }

                fontSize -= 0.25F;
            }

            return hits;
        }

        private void ActionsPanel_Paint(
            object sender,
            PaintEventArgs e)
        {
            Panel panel = (Panel)sender;

            float fontSize;
            List<ActionHit> hits =
                BuildActionLayout(panel, out fontSize);

            using (Font font = new Font(
                "Century Gothic", fontSize, FontStyle.Bold))
            {
                foreach (ActionHit hit in hits)
                {
                    TextRenderer.DrawText(
                        e.Graphics,
                        hit.Text,
                        font,
                        hit.Bounds,
                        hit.IsSeparator
                            ? Color.FromArgb(155, 165, 180)
                            : UIStyler.Navy,
                        TextFormatFlags.Left |
                        TextFormatFlags.VerticalCenter |
                        TextFormatFlags.NoPadding);
                }
            }
        }

        private void ActionsPanel_MouseClick(
            object sender,
            MouseEventArgs e)
        {
            Panel panel = (Panel)sender;
            QuizActionInfo info = panel.Tag as QuizActionInfo;

            if (info == null)
                return;

            float fontSize;
            List<ActionHit> hits =
                BuildActionLayout(panel, out fontSize);

            foreach (ActionHit hit in hits)
            {
                if (!hit.IsSeparator && hit.Bounds.Contains(e.Location))
                {
                    HandleAction(info, hit.Text);
                    return;
                }
            }
        }

        private void HandleAction(QuizActionInfo info, string action)
        {
            switch (action)
            {
                case "Edit":
                case "View":
                    EditQuiz(info.QuizID);
                    break;

                case "Delete":
                    ConfirmDeleteQuiz(info.QuizID);
                    break;

                case "Publish":
                case "Reopen":
                    PublishQuiz(info.QuizID);
                    break;

                case "Close":
                    CloseQuiz(info.QuizID);
                    break;

                case "Archive":
                    ArchiveQuiz(info.QuizID);
                    break;

                case "Restore":
                    RestoreQuiz(info.QuizID);
                    break;
            }
        }

        // --------------------------------------------------
        // STATUS CHANGES (always update the SAME quiz record,
        // saved to the database immediately)
        // --------------------------------------------------

        private void PublishQuiz(int quizId)
        {
            try
            {
                string message;

                if (!QuizStatus.Publish(quizId, teacherId, out message))
                {
                    MessageBox.Show(
                        message,
                        "Cannot Publish",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                // Refresh so the pill shows the new (or unchanged) status.
                LoadQuizzes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to publish this quiz.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CloseQuiz(int quizId)
        {
            DialogResult result = MessageBox.Show(
                "Close this quiz?\n\n" +
                "Students will no longer be able to take or submit it. " +
                "You can reopen it later.",
                "Confirm Close",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            ChangeStatusAndRefresh(
                quizId,
                QuizStatus.Closed,
                new[] { QuizStatus.Active });
        }

        private void ArchiveQuiz(int quizId)
        {
            DialogResult result = MessageBox.Show(
                "Archive this quiz?\n\n" +
                "It will be unavailable to students. Its questions and " +
                "student results are kept, and you can restore it " +
                "at any time from its status.",
                "Confirm Archive",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            ChangeStatusAndRefresh(
                quizId,
                QuizStatus.Archived,
                new[] { QuizStatus.Active, QuizStatus.Closed });
        }

        // Restoring brings the quiz back as Closed; choose Published
        // afterwards to reopen it.
        private void RestoreQuiz(int quizId)
        {
            ChangeStatusAndRefresh(
                quizId,
                QuizStatus.Closed,
                new[] { QuizStatus.Archived });
        }

        private void ChangeStatusAndRefresh(
            int quizId,
            string newStatus,
            string[] allowedFrom)
        {
            try
            {
                if (!QuizStatus.ChangeStatus(
                    quizId, teacherId, newStatus, allowedFrom))
                {
                    MessageBox.Show(
                        "The quiz status could not be changed. " +
                        "It may already have been changed. " +
                        "The list has been refreshed.",
                        "Not Updated",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                LoadQuizzes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update this quiz.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // --------------------------------------------------
        // ROW LABEL HELPERS
        // --------------------------------------------------

        private Label FindRowLabel(
            Panel row,
            string labelName)
        {
            foreach (Control control in row.Controls)
            {
                if (control is Label &&
                    control.Name == labelName)
                {
                    return (Label)control;
                }
            }

            return null;
        }

        private void SetRowLabel(
            Panel row,
            string labelName,
            string value)
        {
            Label label = FindRowLabel(row, labelName);

            if (label != null)
                label.Text = value;
        }

        // --------------------------------------------------
        // EDIT / VIEW QUIZ
        // --------------------------------------------------

        private void EditQuiz(int quizId)
        {
            using (CreateQuizForm editForm =
                new CreateQuizForm(teacherId, quizId))
            {
                editForm.ShowDialog();
            }

            LoadQuizzes();
        }

        // --------------------------------------------------
        // DELETE QUIZ (drafts only, never removes other records)
        // --------------------------------------------------

        private void ConfirmDeleteQuiz(int quizId)
        {
            int questionCount;
            int resultCount;
            bool isOwnDraft;

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            (SELECT COUNT(*) FROM Questions
                             WHERE QuizID = @QuizID) AS QuestionCount,
                            (SELECT COUNT(*) FROM Results
                             WHERE QuizID = @QuizID) AS ResultCount,
                            (SELECT COUNT(*) FROM Quizzes
                             WHERE QuizID = @QuizID
                               AND CreatedBy = @TeacherID
                               AND QuizStatus = 'Draft') AS IsDraft";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@QuizID", quizId);

                        command.Parameters.AddWithValue(
                            "@TeacherID", teacherId);

                        connection.Open();

                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            reader.Read();

                            questionCount =
                                Convert.ToInt32(reader["QuestionCount"]);

                            resultCount =
                                Convert.ToInt32(reader["ResultCount"]);

                            isOwnDraft =
                                Convert.ToInt32(reader["IsDraft"]) > 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to check this quiz.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (!isOwnDraft)
            {
                MessageBox.Show(
                    "Only draft quizzes can be deleted.\n\n" +
                    "To take a published or closed quiz out of use, " +
                    "close or archive it from its status instead. " +
                    "Its questions and student results are kept.",
                    "Cannot Delete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadQuizzes();
                return;
            }

            if (resultCount > 0)
            {
                MessageBox.Show(
                    "This quiz has student results, which are always " +
                    "kept, so it can't be deleted.",
                    "Cannot Delete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            if (questionCount > 0)
            {
                MessageBox.Show(
                    "This draft still has " + questionCount +
                    (questionCount == 1 ? " question" : " questions") +
                    ".\n\nQuestions are never deleted automatically. " +
                    "Delete them in Manage Questions first, then delete " +
                    "the draft.",
                    "Cannot Delete Yet",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this draft quiz?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                DeleteQuiz(quizId);
                LoadQuizzes();
            }
        }

        private void DeleteQuiz(int quizId)
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Only the teacher's own Draft is removed. Questions
                    // and results are never touched.
                    string query = @"
                        DELETE FROM Quizzes
                        WHERE QuizID = @QuizID
                        AND CreatedBy = @TeacherID
                        AND QuizStatus = 'Draft'";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@QuizID", quizId);

                        command.Parameters.AddWithValue(
                            "@TeacherID", teacherId);

                        int rowsAffected =
                            command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show(
                                "Draft deleted successfully.",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show(
                                "The draft could not be deleted. " +
                                "It may already have been changed.",
                                "Not Deleted",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "This quiz is linked to other records (questions or " +
                    "results), so it was not deleted.\n\n" + ex.Message,
                    "Delete Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to delete this quiz.\n\n" + ex.Message,
                    "Delete Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // --------------------------------------------------
        // CREATE QUIZ
        // --------------------------------------------------

        private void btnCreateQuiz_Click(
            object sender,
            EventArgs e)
        {
            using (CreateQuizForm createForm =
                new CreateQuizForm(teacherId))
            {
                createForm.ShowDialog();
            }

            LoadQuizzes();
        }

        // --------------------------------------------------
        // SIDEBAR EVENTS
        // --------------------------------------------------

        private void lblDashboard_Click(
            object sender,
            EventArgs e)
        {
            OpenTeacherForm(typeof(TeacherDashboardForm));
        }

        private void lblManageQuestions_Click(
            object sender,
            EventArgs e)
        {
            OpenTeacherForm(typeof(ManageQuestionsForm));
        }

        // Logs out of every teacher page and returns to the login form.
        private void Logout_Click(
            object sender,
            EventArgs e)
        {
            TeacherSession.LogOut(this);
        }

        // --------------------------------------------------
        // PAGINATION AND UNUSED DESIGNER EVENTS
        // --------------------------------------------------

        private void btnPrevious_Click(
    object sender,
    EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                DisplayCurrentPage();
            }
        }

        private void btnNext_Click(
            object sender,
            EventArgs e)
        {
            int totalPages = Math.Max(
                1,
                (int)Math.Ceiling(
                    filteredQuizzes.Count / (double)PageSize));

            if (currentPage < totalPages)
            {
                currentPage++;
                DisplayCurrentPage();
            }
        }

        private void label3_Click(
            object sender,
            EventArgs e)
        {
        }

        private void label4_Click(
            object sender,
            EventArgs e)
        {
        }

        private void lblAppName_Click(
            object sender,
            EventArgs e)
        {
        }

        private void dgvQuizzes_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }

        // --------------------------------------------------
        // SEARCH
        // --------------------------------------------------

        // The search matches title, subject and the status as displayed
        // (so "published" finds Active quizzes).
        private void ApplyFilters()
        {
            string searchText = txtSearchQuiz.Text.Trim();

            filteredQuizzes = allQuizzes
                .Where(q =>
                    searchText.Length == 0 ||

                    (q.QuizTitle ?? "").IndexOf(
                        searchText,
                        StringComparison.OrdinalIgnoreCase) >= 0 ||

                    (q.Subject ?? "").IndexOf(
                        searchText,
                        StringComparison.OrdinalIgnoreCase) >= 0 ||

                    QuizStatus.ToDisplay(q.Status).IndexOf(
                        searchText,
                        StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            currentPage = 1;
            DisplayCurrentPage();
        }

        private void SearchQuizzes()
        {
            ApplyFilters();
        }

        private void txtSearchQuiz_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SearchQuizzes();
                e.SuppressKeyPress = true;
            }
        }

        private void lblSearchIcon_Click(
            object sender,
            EventArgs e)
        {
            SearchQuizzes();
        }
    }
}