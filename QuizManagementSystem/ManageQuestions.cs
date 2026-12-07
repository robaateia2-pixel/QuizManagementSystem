using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    public partial class ManageQuestionsForm : Form
    {
        private int teacherId;
        private DataTable questionsTable;
        private bool isLoggingOut = false;

        private Panel overviewPanel;
        private Panel overviewHeader;
        private Panel quizCard;
        private Panel questionCard;
        private Panel marksCard;
        private Panel questionsTablePanel;

        private Label lblTotalQuizzesValue;
        private Label lblTotalQuestionsValue;
        private Label lblTotalMarksValue;
        private Label emptyStateLabel;
        private Button btnBackToOverview;

        public ManageQuestionsForm(int userId)
        {
            InitializeComponent();

            teacherId = userId;

            lblDashboard.Click += lblDashboard_Click;
            lblManageQuizzes1.Click += lblManageQuizzes_Click;
            Logout.Click += Logout_Click;

            lblDashboard.Cursor = Cursors.Hand;
            lblManageQuizzes1.Cursor = Cursors.Hand;
            Logout.Cursor = Cursors.Hand;

            pnlQuestionRow1.Visible = false;
            pnlQuestionRow2.Visible = false;
            pnlQuestionRow3.Visible = false;
            pnlQuestionRow4.Visible = false;

            btnPrevious.Visible = false;
            btnNext.Visible = false;
            lblPageNumber.Visible = false;

            ApplyFormStyling();

            SetupQuestionsTableContainer();

            pnlSidebar.BringToFront();

            cmbQuizFilter.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbQuizFilter.DrawMode =
                DrawMode.OwnerDrawFixed;

            cmbQuizFilter.Font =
                new Font("Century Gothic", 9F);

            cmbQuizFilter.ForeColor = UIStyler.Navy;
            cmbQuizFilter.BackColor = Color.White;
            cmbQuizFilter.FlatStyle = FlatStyle.Flat;

            cmbQuizFilter.DrawItem -= cmbQuizFilter_DrawItem;
            cmbQuizFilter.DrawItem += cmbQuizFilter_DrawItem;

            btnAddQuestion.Text = "+ Add New Question";
            btnAddQuestion.TextAlign =
                ContentAlignment.MiddleCenter;

            btnAddQuestion.AutoSize = false;
            btnAddQuestion.AutoEllipsis = false;
            btnAddQuestion.Width = 270;
            btnAddQuestion.Enabled = true;
            btnAddQuestion.Padding = new Padding(5, 0, 5, 0);

            UIStyler.StyleButton(
                btnAddQuestion,
                UIStyler.Navy,
                Color.White,
                12);

            btnAddQuestion.Font =
                new Font("Century Gothic", 9F, FontStyle.Bold);

            btnAddQuestion.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(45, 67, 105);

            btnAddQuestion.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(20, 40, 75);

            dgvQuestions.AutoGenerateColumns = false;
            dgvQuestions.AllowUserToAddRows = false;
            dgvQuestions.ReadOnly = true;

            dgvQuestions.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvQuestions.MultiSelect = false;
            dgvQuestions.AllowUserToDeleteRows = false;

            dgvQuestions.BorderStyle = BorderStyle.None;
            dgvQuestions.BackgroundColor = Color.White;
            dgvQuestions.GridColor =
                Color.FromArgb(240, 242, 246);

            dgvQuestions.EnableHeadersVisualStyles = false;
            dgvQuestions.RowHeadersVisible = false;

            dgvQuestions.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvQuestions.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            dgvQuestions.ColumnHeadersHeight = 44;
            dgvQuestions.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvQuestions.RowTemplate.Height = 42;

            dgvQuestions.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvQuestions.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            dgvQuestions.ColumnHeadersDefaultCellStyle.BackColor =
                UIStyler.Navy;

            dgvQuestions.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvQuestions.ColumnHeadersDefaultCellStyle.Font =
                new Font("Century Gothic", 9F, FontStyle.Bold);

            dgvQuestions.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(10, 0, 5, 0);

            dgvQuestions.DefaultCellStyle.Font =
                new Font("Century Gothic", 9F);

            dgvQuestions.DefaultCellStyle.ForeColor =
                UIStyler.Navy;

            dgvQuestions.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(232, 237, 245);

            dgvQuestions.DefaultCellStyle.SelectionForeColor =
                UIStyler.Navy;

            dgvQuestions.DefaultCellStyle.Padding =
                new Padding(10, 5, 5, 5);

            dgvQuestions.DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            dgvQuestions.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(247, 248, 250);

            SetupActionColumns();
            SetupEmptyStateLabel();
            SetupOverviewPanel();
            SetupBackButton();

            cmbQuizFilter.SelectedIndexChanged +=
                cmbQuizFilter_SelectedIndexChanged;

            txtSearchQuestion.TextChanged +=
                txtSearchQuestion_TextChanged;

            btnAddQuestion.Click -= btnAddQuestion_Click;
            btnAddQuestion.Click += btnAddQuestion_Click;

            dgvQuestions.CellMouseClick -=
                dgvQuestions_CellMouseClick;

            dgvQuestions.CellMouseClick +=
                dgvQuestions_CellMouseClick;

            dgvQuestions.CellPainting -=
                dgvQuestions_CellPainting;

            dgvQuestions.CellPainting +=
                dgvQuestions_CellPainting;

            LoadTeacherQuizzes();

            pnlSidebar.BringToFront();
        }

        // FORM STYLING

        private void ApplyFormStyling()
        {
            pnlMain.BackColor = UIStyler.OffWhite;

            UIStyler.StyleSidebar(pnlSidebar);

            lblAppName.Text = "Quiz Management";
            lblAppName.AutoSize = false;
            lblAppName.Size = new Size(245, 75);
            lblAppName.Font = new Font(
                "Century Gothic", 11F, FontStyle.Bold);
            lblAppName.BackColor = Color.Transparent;
            lblAppName.TextAlign = ContentAlignment.MiddleLeft;
            lblAppName.Cursor = Cursors.Default;

            lblDashboard.Text = "Dashboard";
            lblManageQuizzes1.Text = "Manage Quizzes";
            label1.Text = "Manage Questions";

            lblDashboard.Size = new Size(242, 40);
            lblManageQuizzes1.Size = new Size(242, 40);
            label1.Size = new Size(260, 40);
            lblDashboard.Font = new Font("Century Gothic", 8.5F, FontStyle.Bold);
            lblManageQuizzes1.Font = new Font("Century Gothic", 8.5F, FontStyle.Bold);
            label1.AutoSize = false;
            label1.Text = "Manage Questions";
            label1.Font = new Font("Century Gothic", 9.5F, FontStyle.Bold);
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.Padding = new Padding(15, 0, 0, 0);

            UIStyler.StyleNavigationItem(lblDashboard);
            UIStyler.StyleNavigationItem(lblManageQuizzes1);
            UIStyler.StyleSelectedNavigationItem(label1);
            label1.UseCompatibleTextRendering = false;
            label1.AutoSize = false;
            label1.AutoEllipsis = true;
            label1.Width = pnlSidebar.ClientSize.Width - label1.Left - 5;
            label1.AutoEllipsis = false;
            label1.Font = new Font("Century Gothic", 8.5F, FontStyle.Bold);
            lblTeachersPortal.Cursor = Cursors.Default;
            lblTeachersPortal.Cursor = Cursors.Default;

            lblTeachersPortal.Text = "TEACHER PORTAL";
            lblTeachersPortal.AutoSize = false;
            lblTeachersPortal.Location = new Point(12, 20);
            lblTeachersPortal.Size = new Size(215, 32);
            lblTeachersPortal.Font = new Font("Century Gothic", 7.875F, FontStyle.Bold);
            lblTeachersPortal.ForeColor = Color.White;
            lblTeachersPortal.BackColor = Color.Transparent;
            lblTeachersPortal.TextAlign = ContentAlignment.MiddleLeft;

            UIStyler.StyleTextBox(txtSearchQuestion);
            UIStyler.StyleComboBox(cmbQuizFilter);

            UIStyler.RoundControl(txtSearchQuestion, 8);
            UIStyler.RoundControl(cmbQuizFilter, 8);
        }

        // ROUNDED TABLE CONTAINER

        private void SetupQuestionsTableContainer()
        {
            Control originalParent = dgvQuestions.Parent;

            if (originalParent == null)
                return;

            Point originalLocation = dgvQuestions.Location;
            Size originalSize = dgvQuestions.Size;

            questionsTablePanel = new ShadowPanel();

            questionsTablePanel.Name =
                "pnlQuestionsTableContainer";

            questionsTablePanel.Location = originalLocation;

            int availableHeight =
                originalParent.ClientSize.Height -
                originalLocation.Y - 25;

            int containerHeight = Math.Min(
                originalSize.Height + 50,
                availableHeight);

            questionsTablePanel.Size = new Size(
                originalSize.Width,
                Math.Max(originalSize.Height, containerHeight));

            UIStyler.StyleShadowPanel(
                (ShadowPanel)questionsTablePanel,
                Color.White,
                12);

            originalParent.Controls.Add(questionsTablePanel);
            originalParent.Controls.Remove(dgvQuestions);

            questionsTablePanel.Controls.Add(dgvQuestions);

            dgvQuestions.Dock = DockStyle.Fill;

            UIStyler.RoundControl(dgvQuestions, 10);

            questionsTablePanel.BringToFront();
        }

        // QUESTIONS OVERVIEW

        private void SetupOverviewPanel()
        {
            overviewPanel = new Panel();

            overviewPanel.Name = "pnlQuestionsOverview";
            overviewPanel.BackColor = UIStyler.OffWhite;
            overviewPanel.Visible = false;

            overviewHeader = new ShadowPanel();

            overviewHeader.Name = "pnlOverviewHeader";

            UIStyler.StyleShadowPanel(
                (ShadowPanel)overviewHeader,
                UIStyler.Navy,
                12);

            Label title = new Label();

            title.Text = "Questions Overview";
            title.Font = new Font(
                "Century Gothic", 16F, FontStyle.Bold);

            title.ForeColor = Color.White;
            title.AutoSize = false;
            title.Size = new Size(900, 50);
            title.TextAlign = ContentAlignment.MiddleLeft;
            title.Location = new Point(28, 15);
            title.BackColor = Color.Transparent;

            Label subtitle = new Label();

            subtitle.Text =
                "A quick look at your quizzes and questions.";

            subtitle.Font = new Font("Century Gothic", 9F);
            subtitle.ForeColor =
                Color.FromArgb(220, 227, 239);

            subtitle.AutoSize = false;
            subtitle.Size = new Size(900, 35);
            subtitle.TextAlign = ContentAlignment.MiddleLeft;
            subtitle.Location = new Point(30, 65);
            subtitle.BackColor = Color.Transparent;

            overviewHeader.Controls.Add(title);
            overviewHeader.Controls.Add(subtitle);

            quizCard = CreateStatCard(
                "TOTAL QUIZZES", out lblTotalQuizzesValue);

            questionCard = CreateStatCard(
                "TOTAL QUESTIONS", out lblTotalQuestionsValue);

            marksCard = CreateStatCard(
                "TOTAL MARKS", out lblTotalMarksValue);

            Label instruction = new Label();

            instruction.Text =
                "Select a quiz from the dropdown above to manage its questions.";

            instruction.Font = new Font("Century Gothic", 9F);
            instruction.ForeColor =
                Color.FromArgb(105, 115, 130);

            instruction.AutoSize = false;
            instruction.TextAlign = ContentAlignment.MiddleLeft;
            instruction.BackColor = Color.Transparent;

            overviewPanel.Controls.Add(overviewHeader);
            overviewPanel.Controls.Add(quizCard);
            overviewPanel.Controls.Add(questionCard);
            overviewPanel.Controls.Add(marksCard);
            overviewPanel.Controls.Add(instruction);

            overviewPanel.Tag = instruction;

            questionsTablePanel.Controls.Add(overviewPanel);

            questionsTablePanel.SizeChanged +=
                overviewPanel_SizeChanged;

            PositionOverviewPanel();
        }

        private Panel CreateStatCard(
            string heading, out Label valueLabel)
        {
            Panel card = new ShadowPanel();

            UIStyler.StyleShadowPanel(
                (ShadowPanel)card,
                Color.White,
                12);

            Label headingLabel = new Label();

            headingLabel.Text = heading;
            headingLabel.Font = new Font(
                "Century Gothic", 8.5F, FontStyle.Bold);

            headingLabel.ForeColor =
                Color.FromArgb(125, 135, 150);

            headingLabel.AutoSize = false;
            headingLabel.Location = new Point(18, 19);
            headingLabel.Size = new Size(280, 22);
            headingLabel.TextAlign = ContentAlignment.MiddleLeft;
            headingLabel.BackColor = Color.Transparent;

            valueLabel = new Label();

            valueLabel.Text = "0";
            valueLabel.Font = new Font(
                "Century Gothic", 23F, FontStyle.Bold);

            valueLabel.ForeColor = UIStyler.Navy;
            valueLabel.AutoSize = false;
            valueLabel.Location = new Point(17, 49);
            valueLabel.Size = new Size(250, 70);

            valueLabel.TextAlign =
                ContentAlignment.MiddleLeft;

            valueLabel.BackColor = Color.Transparent;

            card.Controls.Add(headingLabel);
            card.Controls.Add(valueLabel);

            return card;
        }

        private void PositionOverviewPanel()
        {
            if (overviewPanel == null ||
                questionsTablePanel == null)
                return;

            overviewPanel.Location = new Point(0, 0);
            overviewPanel.Size = questionsTablePanel.ClientSize;

            int panelWidth = overviewPanel.ClientSize.Width;

            overviewHeader.Location = new Point(0, 0);
            overviewHeader.Size = new Size(panelWidth, 150);

            int cardTop = 165;
            int cardHeight = 145;
            int sideMargin = 28;
            int gap = 15;

            int availableWidth =
                panelWidth - (sideMargin * 2) - (gap * 2);

            int cardWidth = Math.Max(120, availableWidth / 3);

            quizCard.Location =
                new Point(sideMargin, cardTop);

            questionCard.Location =
                new Point(sideMargin + cardWidth + gap, cardTop);

            marksCard.Location =
                new Point(
                    sideMargin + (cardWidth + gap) * 2,
                    cardTop);

            quizCard.Size = new Size(cardWidth, cardHeight);
            questionCard.Size = new Size(cardWidth, cardHeight);
            marksCard.Size = new Size(cardWidth, cardHeight);

            lblTotalQuizzesValue.Width = cardWidth - 36;
            lblTotalQuestionsValue.Width = cardWidth - 36;
            lblTotalMarksValue.Width = cardWidth - 36;

            Label instruction = overviewPanel.Tag as Label;

            if (instruction != null)
            {
                instruction.Location =
                    new Point(
                        sideMargin,
                        cardTop + cardHeight + 17);

                instruction.Size = new Size(
                    Math.Max(100, panelWidth - (sideMargin * 2)),
                    35);
            }
        }

        private void overviewPanel_SizeChanged(
            object sender, EventArgs e)
        {
            PositionOverviewPanel();
        }

        private void ShowOverview()
        {
            dgvQuestions.Visible = false;

            if (emptyStateLabel != null)
                emptyStateLabel.Visible = false;

            overviewPanel.Visible = true;

            PositionOverviewPanel();
            overviewPanel.BringToFront();
        }

        private void LoadTeacherOverview()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            COUNT(DISTINCT Quizzes.QuizID) AS TotalQuizzes,
                            COUNT(Questions.QuestionID) AS TotalQuestions,
                            ISNULL(SUM(Questions.Marks), 0) AS TotalMarks
                        FROM Quizzes
                        LEFT JOIN Questions
                            ON Quizzes.QuizID = Questions.QuizID
                        WHERE Quizzes.CreatedBy = @TeacherID";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@TeacherID", teacherId);

                        connection.Open();

                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblTotalQuizzesValue.Text =
                                    reader["TotalQuizzes"].ToString();

                                lblTotalQuestionsValue.Text =
                                    reader["TotalQuestions"].ToString();

                                lblTotalMarksValue.Text =
                                    reader["TotalMarks"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load the questions overview: "
                    + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // EMPTY STATE

        private void SetupEmptyStateLabel()
        {
            emptyStateLabel = new Label();

            emptyStateLabel.Name = "lblQuestionsEmptyState";

            emptyStateLabel.Font =
                new Font("Century Gothic", 10F);

            emptyStateLabel.ForeColor =
                Color.FromArgb(125, 135, 150);

            emptyStateLabel.BackColor = Color.White;

            emptyStateLabel.TextAlign =
                ContentAlignment.MiddleCenter;

            emptyStateLabel.Visible = false;

            questionsTablePanel.Controls.Add(emptyStateLabel);

            dgvQuestions.SizeChanged +=
                dgvQuestions_SizeChanged;

            PositionEmptyStateLabel();
        }

        private void PositionEmptyStateLabel()
        {
            if (emptyStateLabel == null ||
                dgvQuestions.Parent == null)
                return;

            int headerHeight = dgvQuestions.ColumnHeadersVisible
                ? dgvQuestions.ColumnHeadersHeight
                : 0;

            emptyStateLabel.Location = new Point(
                dgvQuestions.Left,
                dgvQuestions.Top + headerHeight);

            emptyStateLabel.Size = new Size(
                dgvQuestions.Width,
                Math.Max(
                    0,
                    dgvQuestions.Height - headerHeight));
        }

        private void dgvQuestions_SizeChanged(
            object sender, EventArgs e)
        {
            PositionEmptyStateLabel();
        }

        private void UpdateEmptyStateLabel()
        {
            if (emptyStateLabel == null)
                return;

            if (dgvQuestions.Rows.Count == 0)
            {
                if (!string.IsNullOrWhiteSpace(
                    txtSearchQuestion.Text))
                {
                    emptyStateLabel.Text =
                        "No questions match your search.";
                }
                else
                {
                    emptyStateLabel.Text = showingAllQuestions
                        ? "You haven't added any questions yet."
                        : "No questions have been added to this quiz yet.";
                }

                emptyStateLabel.Visible = true;
                emptyStateLabel.BringToFront();
            }
            else
            {
                emptyStateLabel.Visible = false;
            }

            PositionEmptyStateLabel();
        }

        // NAVIGATION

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
                else if (formType == typeof(ManageQuizzesForm))
                {
                    targetForm =
                        new ManageQuizzesForm(teacherId);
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

        private void lblDashboard_Click(
            object sender, EventArgs e)
        {
            OpenTeacherForm(typeof(TeacherDashboardForm));
        }

        private void lblManageQuizzes_Click(
            object sender, EventArgs e)
        {
            OpenTeacherForm(typeof(ManageQuizzesForm));
        }

        private void Logout_Click(
            object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                isLoggingOut = true;

                LoginForm loginForm = null;

                foreach (Form openForm in Application.OpenForms)
                {
                    if (openForm is LoginForm)
                    {
                        loginForm = (LoginForm)openForm;
                        break;
                    }
                }

                if (loginForm == null)
                    loginForm = new LoginForm();

                loginForm.Show();
                Hide();
            }
        }

        // ACTION COLUMN

        private void SetupActionColumns()
        {
            if (dgvQuestions.Columns.Contains("colActions"))
                dgvQuestions.Columns.Remove("colActions");

            if (dgvQuestions.Columns.Contains("colEdit"))
                dgvQuestions.Columns.Remove("colEdit");

            if (dgvQuestions.Columns.Contains("colDelete"))
                dgvQuestions.Columns.Remove("colDelete");

            DataGridViewTextBoxColumn actionsColumn =
                new DataGridViewTextBoxColumn();

            actionsColumn.Name = "colActions";
            actionsColumn.HeaderText = "Actions";
            actionsColumn.ReadOnly = true;
            actionsColumn.Width = 145;
            actionsColumn.MinimumWidth = 145;

            actionsColumn.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.None;

            actionsColumn.SortMode =
                DataGridViewColumnSortMode.NotSortable;

            dgvQuestions.Columns.Add(actionsColumn);

            dgvQuestions.Columns["colQuestion"].FillWeight = 35;
            dgvQuestions.Columns["colQuizName"].FillWeight = 21;
            dgvQuestions.Columns["colSubject"].FillWeight = 17;
            dgvQuestions.Columns["colType"].FillWeight = 15;
            dgvQuestions.Columns["colMarks"].FillWeight = 12;

            dgvQuestions.Columns["colQuestion"].MinimumWidth = 190;
            dgvQuestions.Columns["colQuizName"].MinimumWidth = 125;
            dgvQuestions.Columns["colSubject"].MinimumWidth = 100;
            dgvQuestions.Columns["colType"].MinimumWidth = 100;
            dgvQuestions.Columns["colMarks"].MinimumWidth = 85;
        }

        private void GetActionLayout(
            int cellWidth,
            Font font,
            out int editX,
            out int editWidth,
            out int separatorX,
            out int separatorWidth,
            out int deleteX,
            out int deleteWidth)
        {
            editWidth =
    TextRenderer.MeasureText("Edit", font,
        Size.Empty, TextFormatFlags.NoPadding).Width;

            separatorWidth =
                TextRenderer.MeasureText("|", font,
                    Size.Empty, TextFormatFlags.NoPadding).Width;

            deleteWidth =
                TextRenderer.MeasureText("Delete", font,
                    Size.Empty, TextFormatFlags.NoPadding).Width;

            int spacing = -8;

            int totalWidth =
                editWidth + separatorWidth +
                deleteWidth + (spacing * 2);

            int startX = Math.Max(
                0,
                (cellWidth - totalWidth) / 2);

            editX = startX;
            separatorX = editX + editWidth + spacing;
            deleteX = separatorX + separatorWidth + spacing;
        }

        private void dgvQuestions_CellPainting(
            object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 ||
                e.ColumnIndex < 0 ||
                dgvQuestions.Columns[e.ColumnIndex].Name != "colActions")
                return;

            e.PaintBackground(e.CellBounds, true);

            using (Font actionFont =
                new Font("Century Gothic", 8.5F, FontStyle.Bold))
            {
                int editX, editWidth, separatorX, separatorWidth;
                int deleteX, deleteWidth;

                GetActionLayout(
                    e.CellBounds.Width,
                    actionFont,
                    out editX, out editWidth,
                    out separatorX, out separatorWidth,
                    out deleteX, out deleteWidth);

                TextRenderer.DrawText(
                    e.Graphics, "Edit", actionFont,
                    new Rectangle(e.CellBounds.X + editX,
                        e.CellBounds.Y, editWidth, e.CellBounds.Height),
                    UIStyler.Navy,
                    TextFormatFlags.Left |
TextFormatFlags.VerticalCenter |
TextFormatFlags.NoPadding);

                TextRenderer.DrawText(
                    e.Graphics, "|", actionFont,
                    new Rectangle(e.CellBounds.X + separatorX,
                        e.CellBounds.Y, separatorWidth, e.CellBounds.Height),
                    Color.FromArgb(155, 165, 180),
                   TextFormatFlags.Left |
TextFormatFlags.VerticalCenter |
TextFormatFlags.NoPadding);

                TextRenderer.DrawText(
                    e.Graphics, "Delete", actionFont,
                    new Rectangle(e.CellBounds.X + deleteX,
                        e.CellBounds.Y, deleteWidth, e.CellBounds.Height),
                    UIStyler.Navy,
                    TextFormatFlags.Left |
TextFormatFlags.VerticalCenter |
TextFormatFlags.NoPadding);
            }

            e.Paint(e.CellBounds, DataGridViewPaintParts.Border);
            e.Handled = true;
        }

        private void dgvQuestions_CellMouseClick(
            object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvQuestions.Columns[e.ColumnIndex].Name != "colActions")
                return;

            DataGridViewRow row = dgvQuestions.Rows[e.RowIndex];
            DataRowView rowView = row.DataBoundItem as DataRowView;

            if (rowView == null)
                return;

            int questionId = Convert.ToInt32(rowView["QuestionID"]);
            int selectedQuizId = GetQuizIdForRow(rowView);

            if (selectedQuizId == 0)
                return;

            using (Font actionFont =
                new Font("Century Gothic", 8.5F, FontStyle.Bold))
            {
                int editX, editWidth, separatorX, separatorWidth;
                int deleteX, deleteWidth;

                GetActionLayout(
                    dgvQuestions.Columns[e.ColumnIndex].Width,
                    actionFont,
                    out editX, out editWidth,
                    out separatorX, out separatorWidth,
                    out deleteX, out deleteWidth);

                if (e.X >= editX && e.X <= editX + editWidth)
                    EditQuestion(questionId, selectedQuizId);
                else if (e.X >= deleteX && e.X <= deleteX + deleteWidth)
                    DeleteQuestion(questionId, selectedQuizId);
            }
        }

        // BACK TO OVERVIEW BUTTON

        private void SetupBackButton()
        {
            btnBackToOverview = new Button();

            btnBackToOverview.Name = "btnBackToOverview";
            btnBackToOverview.Text = "← Back to Quizzes";
            btnBackToOverview.Size = new Size(190, 36);

            btnBackToOverview.Location = new Point(
                questionsTablePanel.Left,
                questionsTablePanel.Top - 45);

            btnBackToOverview.Visible = false;

            UIStyler.StyleButton(
                btnBackToOverview,
                UIStyler.Navy,
                Color.White,
                10);

            btnBackToOverview.Font =
                new Font("Century Gothic", 8.5F, FontStyle.Bold);

            btnBackToOverview.Click += btnBackToOverview_Click;

            pnlMain.Controls.Add(btnBackToOverview);
            btnBackToOverview.BringToFront();
        }

        private void btnBackToOverview_Click(object sender, EventArgs e)
        {
            txtSearchQuestion.Clear();

            cmbQuizFilter.SelectedIndex = 0;

            dgvQuestions.DataSource = null;
            questionsTable = null;

            btnBackToOverview.Visible = false;

            LoadTeacherOverview();
            ShowOverview();
        }

        // QUIZ DROPDOWN

        private void cmbQuizFilter_DrawItem(
            object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
                return;

            e.Graphics.FillRectangle(Brushes.White, e.Bounds);

            DataRowView item =
                cmbQuizFilter.Items[e.Index] as DataRowView;

            if (item == null)
                return;

            string text = item["QuizTitle"].ToString();

            TextRenderer.DrawText(
                e.Graphics, text, cmbQuizFilter.Font, e.Bounds,
                UIStyler.Navy,
                TextFormatFlags.Left |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis);
        }

        private void LoadTeacherQuizzes()
        {
            try
            {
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

                        DataTable quizzes = new DataTable();

                        connection.Open();

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(command))
                        {
                            adapter.Fill(quizzes);
                        }

                        DataRow placeholder = quizzes.NewRow();
                        placeholder["QuizID"] = 0;
                        placeholder["QuizTitle"] = "Select a quiz...";

                        quizzes.Rows.InsertAt(placeholder, 0);

                        cmbQuizFilter.DataSource = quizzes;
                        cmbQuizFilter.DisplayMember = "QuizTitle";
                        cmbQuizFilter.ValueMember = "QuizID";
                        cmbQuizFilter.SelectedIndex = 0;

                        dgvQuestions.DataSource = null;
                        questionsTable = null;

                        LoadTeacherOverview();
                        ShowOverview();

                        if (quizzes.Rows.Count == 1)
                        {
                            MessageBox.Show(
                                "No quizzes were found for this teacher.",
                                "No Quizzes",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load quizzes: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void cmbQuizFilter_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (cmbQuizFilter.SelectedValue == null)
                return;

            int selectedQuizId;

            if (!int.TryParse(
                cmbQuizFilter.SelectedValue.ToString(),
                out selectedQuizId))
                return;

            if (selectedQuizId == 0)
            {
                dgvQuestions.DataSource = null;
                questionsTable = null;
                ShowOverview();
                return;
            }

            btnBackToOverview.Visible = true;
            btnBackToOverview.BringToFront();

            LoadQuestions(selectedQuizId);
        }

        // ADD QUESTION

        private void btnAddQuestion_Click(object sender, EventArgs e)
        {
            if (cmbQuizFilter.SelectedValue == null)
                return;

            int selectedQuizId;

            if (!int.TryParse(
                cmbQuizFilter.SelectedValue.ToString(),
                out selectedQuizId) ||
                selectedQuizId == 0)
            {
                MessageBox.Show(
                    "Please select a quiz first.",
                    "Select a Quiz",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            using (AddQuestionForm form =
                new AddQuestionForm(selectedQuizId))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadQuestions(selectedQuizId);
                    LoadTeacherOverview();
                }
            }
        }

        // LOAD QUESTIONS

        private void LoadQuestions(int quizId)
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            Questions.QuestionID,
                            Questions.QuestionText,
                            Quizzes.QuizTitle,
                            Quizzes.Subject,
                            Questions.[Type] AS [Type],
                            Questions.Marks
                        FROM Questions
                        INNER JOIN Quizzes
                            ON Questions.QuizID = Quizzes.QuizID
                        WHERE Questions.QuizID = @QuizID
                            AND Quizzes.CreatedBy = @TeacherID
                        ORDER BY Questions.QuestionID";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@QuizID", quizId);
                        command.Parameters.AddWithValue("@TeacherID", teacherId);

                        showingAllQuestions = false;
                        questionsTable = new DataTable();

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(command))
                        {
                            adapter.Fill(questionsTable);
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

                        dgvQuestions.DataSource = questionsTable;

                        overviewPanel.Visible = false;
                        dgvQuestions.Visible = true;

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

        // EDIT QUESTION

        private void EditQuestion(int questionId, int selectedQuizId)
        {
            using (AddQuestionForm form =
                new AddQuestionForm(selectedQuizId, questionId))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    RefreshQuestionsView(selectedQuizId);
                    LoadTeacherOverview();
                }
            }
        }

        // DELETE QUESTION

        private void DeleteQuestion(int questionId, int selectedQuizId)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this question?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query = @"
                        DELETE FROM Questions
                        WHERE QuestionID = @QuestionID
                        AND QuizID = @QuizID
                        AND EXISTS
                        (
                            SELECT 1
                            FROM Quizzes
                            WHERE Quizzes.QuizID = Questions.QuizID
                            AND Quizzes.CreatedBy = @TeacherID
                        )";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@QuestionID", questionId);

                        command.Parameters.AddWithValue(
                            "@QuizID", selectedQuizId);

                        command.Parameters.AddWithValue(
                            "@TeacherID", teacherId);

                        connection.Open();

                        int affectedRows = command.ExecuteNonQuery();

                        if (affectedRows > 0)
                        {
                            MessageBox.Show(
                                "Question deleted successfully.",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            RefreshQuestionsView(selectedQuizId);
                            LoadTeacherOverview();
                        }
                        else
                        {
                            MessageBox.Show(
                                "The question could not be found or deleted.",
                                "Delete Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Unable to delete this question. It may be linked to existing student answers or results.\n\n"
                    + ex.Message,
                    "Delete Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An unexpected error occurred.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // SEARCH

        private void txtSearchQuestion_TextChanged(
            object sender, EventArgs e)
        {
            if (questionsTable == null)
                return;

            string searchText = txtSearchQuestion.Text.Trim()
                .Replace("'", "''")
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("*", "[*]");

            if (string.IsNullOrWhiteSpace(searchText))
            {
                questionsTable.DefaultView.RowFilter = "";
            }
            else
            {
                questionsTable.DefaultView.RowFilter =
                    "QuestionText LIKE '%" + searchText + "%'";
            }

            UpdateEmptyStateLabel();
        }

        private void lblPageNumber_Click(object sender, EventArgs e)
        {
        }
    }
}