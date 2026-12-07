using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    public partial class CreateQuizForm : Form
    {
        private int teacherId;
        private int quizId;
        private bool isEditing = false;

        private string currentStatus = QuizStatus.Draft;
        private Button btnSaveDraft;
        private Label lblQuizInfo;

        // Complete questions saved for this quiz (0 for a new quiz).
        // Publishing is only possible when this is at least 1.
        private int validQuestionCount = 0;
        private Label lblPublishHint;

        // Top of the button row (below every input field).
        private const int ButtonsTop = 535;

        private enum FormMode
        {
            NewOrDraft,   // Save as Draft + Publish Quiz
            SaveChanges,  // Published / Closed quizzes: just Save Changes
            ReadOnly      // Archived quizzes: view only
        }

        private FormMode mode = FormMode.NewOrDraft;

        // Create new quiz
        public CreateQuizForm(int userId)
        {
            InitializeComponent();

            teacherId = userId;
            quizId = 0;
            isEditing = false;

            ApplyFormStyling();

            MakeCircle(lblBubble1);
            MakeCircle(lblBubble2);
        }

        // Edit existing quiz
        public CreateQuizForm(int userId, int existingQuizId)
        {
            InitializeComponent();

            teacherId = userId;
            quizId = existingQuizId;
            isEditing = true;

            lblHeading.Text = "Edit Quiz";

            ApplyFormStyling();

            MakeCircle(lblBubble1);
            MakeCircle(lblBubble2);

            LoadQuizDetails();
        }

        // Puts Duration and Subject side by side and moves the buttons
        // below the inputs, so nothing overlaps. The form size is unchanged.
        // This runs before AddShadowCard(), which copies each control's
        // position.
        private void ArrangeLayout()
        {
            // Duration keeps its position (left column).
            // Subject sits to its right, ending at the same edge as the
            // Quiz Title / Description boxes (x = 725).
            lblSubject.Location = new Point(374, lblDuration.Top);

            txtSubject.Location = new Point(380, nudDuration.Top);
            txtSubject.Width = 345;

            // Buttons: one row under all the inputs.
            btnCancel.Top = ButtonsTop;
            btnCreateQuiz.Top = ButtonsTop;
        }

        // Apply form styling
        private void ApplyFormStyling()
        {
            BackColor = UIStyler.OffWhite;
            Font = new Font("Century Gothic", 10F);

            lblHeading.ForeColor = UIStyler.Navy;
            lblHeading.BackColor = Color.Transparent;

            Label[] headingLabels =
            {
                lblQuizTitle,
                lblSubject,
                lblDescription,
                lblDuration
            };

            foreach (Label label in headingLabels)
            {
                label.ForeColor = UIStyler.Navy;
                label.BackColor = Color.Transparent;
                label.Font = new Font(
                    "Century Gothic",
                    10F,
                    FontStyle.Bold);
            }

            ArrangeLayout();

            // Rounded input fields with subtle shadows.
            AddShadowCard(txtQuizTitle);
            AddShadowCard(txtSubject);
            AddShadowCard(txtDescription);
            AddShadowCard(nudDuration);

            UIStyler.StyleTextBox(txtQuizTitle);
            UIStyler.StyleTextBox(txtSubject);
            UIStyler.StyleTextBox(txtDescription);

            nudDuration.BorderStyle = BorderStyle.None;
            nudDuration.BackColor = Color.White;
            nudDuration.ForeColor = UIStyler.Navy;
            nudDuration.Font = new Font("Century Gothic", 10F);

            // "Save as Draft" button (created here so the designer file
            // does not need to change).
            btnSaveDraft = new Button();
            btnSaveDraft.Name = "btnSaveDraft";
            btnSaveDraft.Text = "Create Quiz";
            btnSaveDraft.Size = new Size(190, 45);
            btnSaveDraft.Location = new Point(341, ButtonsTop);
            btnSaveDraft.TabIndex = 8;
            btnSaveDraft.Click += btnSaveDraft_Click;
            Controls.Add(btnSaveDraft);

            // Rounded buttons with subtle shadows.
            AddShadowCard(btnCancel);
            AddShadowCard(btnSaveDraft);
            AddShadowCard(btnCreateQuiz);

            UIStyler.StyleButton(
                btnCreateQuiz,
                UIStyler.Navy,
                Color.White,
                9);

            UIStyler.StyleButton(
                btnSaveDraft,
                Color.FromArgb(232, 237, 245),
                UIStyler.Navy,
                9);

            UIStyler.StyleButton(
                btnCancel,
                Color.FromArgb(235, 238, 243),
                UIStyler.Navy,
                9);

            // Remove text from decorative bubbles.
            lblBubble1.Text = "";
            lblBubble2.Text = "";

            // Status / question-count line (shown when editing).
            lblQuizInfo = new Label();
            lblQuizInfo.Name = "lblQuizInfo";
            lblQuizInfo.AutoSize = false;
            lblQuizInfo.Font = new Font("Century Gothic", 9F);
            lblQuizInfo.ForeColor = UIStyler.MutedText;
            lblQuizInfo.BackColor = Color.Transparent;
            lblQuizInfo.TextAlign = ContentAlignment.MiddleLeft;
            lblQuizInfo.SetBounds(140, 88, 560, 28);
            lblQuizInfo.Visible = false;
            Controls.Add(lblQuizInfo);
            lblQuizInfo.BringToFront();

            // Explains why Publish Quiz is unavailable.
            lblPublishHint = new Label();
            lblPublishHint.Name = "lblPublishHint";
            lblPublishHint.AutoSize = false;
            lblPublishHint.Font = new Font("Century Gothic", 8.5F);
            lblPublishHint.ForeColor = UIStyler.MutedText;
            lblPublishHint.BackColor = Color.Transparent;
            lblPublishHint.TextAlign = ContentAlignment.MiddleRight;
            lblPublishHint.SetBounds(189, ButtonsTop + 52, 554, 22);
            lblPublishHint.Text = QuizReadiness.NeedQuestionMessage;
            lblPublishHint.Visible = false;
            Controls.Add(lblPublishHint);
            lblPublishHint.BringToFront();

            // Make sure the hint line fits inside the window.
            int neededHeight = ButtonsTop + 52 + 22 + 12;

            if (ClientSize.Height < neededHeight)
                ClientSize = new Size(ClientSize.Width, neededHeight);

            ConfigureForMode(FormMode.NewOrDraft);
        }

        // Add rounded white shadow card around a control.
        private void AddShadowCard(Control control)
        {
            Control parent = control.Parent;

            Point originalLocation = control.Location;
            Size originalSize = control.Size;
            int originalTabIndex = control.TabIndex;

            ShadowPanel card = new ShadowPanel
            {
                Location = new Point(
                    originalLocation.X - 7,
                    originalLocation.Y - 6),

                Size = new Size(
                    originalSize.Width + 14,
                    originalSize.Height + 12),

                TabIndex = originalTabIndex,
                TabStop = false
            };

            UIStyler.StyleShadowPanel(
                card,
                Color.White,
                10);

            parent.Controls.Add(card);
            card.Controls.Add(control);

            control.Location = new Point(7, 6);
            control.Size = originalSize;
            control.TabIndex = 0;

            card.SendToBack();
        }

        // Positions a button (inside its shadow card) at a form position.
        private void PlaceButton(Button button, int left, int width)
        {
            ShadowPanel card = button.Parent as ShadowPanel;

            if (card == null)
                return;

            button.Width = width;
            card.Width = width + 14;
            card.Left = left - 7;
        }

        // Shows the buttons that make sense for the quiz's status.
        private void ConfigureForMode(FormMode newMode)
        {
            mode = newMode;

            ShadowPanel draftCard = btnSaveDraft.Parent as ShadowPanel;
            ShadowPanel primaryCard = btnCreateQuiz.Parent as ShadowPanel;

            switch (mode)
            {
                case FormMode.NewOrDraft:
                    btnCreateQuiz.Text = "Publish Quiz";
                    btnCancel.Text = "Cancel";

                    // New quiz: "Create Quiz". Existing draft: "Save Changes".
                    btnSaveDraft.Text =
                        isEditing ? "Save Changes" : "Create Quiz";

                    if (draftCard != null) draftCard.Visible = true;
                    if (primaryCard != null) primaryCard.Visible = true;

                    PlaceButton(btnCancel, 189, 140);
                    PlaceButton(btnSaveDraft, 341, 190);
                    PlaceButton(btnCreateQuiz, 543, 200);

                    UpdatePublishState();
                    break;

                case FormMode.SaveChanges:
                    SetPublishButtonLook(true);
                    lblPublishHint.Visible = false;

                    btnCreateQuiz.Text = "Save Changes";
                    btnCancel.Text = "Cancel";

                    if (draftCard != null) draftCard.Visible = false;
                    if (primaryCard != null) primaryCard.Visible = true;

                    PlaceButton(btnCancel, 398, 140);
                    PlaceButton(btnCreateQuiz, 546, 197);
                    break;

                case FormMode.ReadOnly:
                    lblPublishHint.Visible = false;
                    btnCancel.Text = "Close";

                    if (draftCard != null) draftCard.Visible = false;
                    if (primaryCard != null) primaryCard.Visible = false;

                    PlaceButton(btnCancel, 603, 140);

                    txtQuizTitle.ReadOnly = true;
                    txtSubject.ReadOnly = true;
                    txtDescription.ReadOnly = true;
                    nudDuration.Enabled = false;
                    break;
            }
        }

        // Publish Quiz is available only when the quiz has at least one
        // complete question. A new quiz has none yet, so it starts disabled.
        private void UpdatePublishState()
        {
            bool canPublish = validQuestionCount > 0;

            btnCreateQuiz.Enabled = canPublish;
            SetPublishButtonLook(canPublish);

            lblPublishHint.Text = QuizReadiness.NeedQuestionMessage;
            lblPublishHint.Visible = !canPublish;
        }

        // Navy when available, soft grey when not.
        private void SetPublishButtonLook(bool available)
        {
            btnCreateQuiz.Enabled = available || mode != FormMode.NewOrDraft;

            if (available)
            {
                btnCreateQuiz.BackColor = UIStyler.Navy;
                btnCreateQuiz.ForeColor = Color.White;
                btnCreateQuiz.Cursor = Cursors.Hand;
            }
            else
            {
                btnCreateQuiz.BackColor = Color.FromArgb(214, 220, 230);
                btnCreateQuiz.ForeColor = Color.FromArgb(120, 130, 148);
                btnCreateQuiz.Cursor = Cursors.Default;
            }
        }

        // Turn square decorations into circles.
        private void MakeCircle(Control control)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(
                    0,
                    0,
                    control.Width,
                    control.Height);

                Region oldRegion = control.Region;
                control.Region = new Region(path);

                if (oldRegion != null)
                    oldRegion.Dispose();
            }
        }

        // Load existing quiz details (including status and question count)
        private void LoadQuizDetails()
        {
            try
            {
                int questionCount = 0;

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT QuizTitle, Subject, Description,
                               DurationMinutes, QuizStatus,
                               (SELECT COUNT(*)
                                FROM Questions
                                WHERE Questions.QuizID = Quizzes.QuizID)
                                   AS QuestionCount
                        FROM Quizzes
                        WHERE QuizID = @QuizID
                          AND CreatedBy = @TeacherID";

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
                            if (reader.Read())
                            {
                                txtQuizTitle.Text =
                                    reader["QuizTitle"].ToString();

                                txtSubject.Text =
                                    reader["Subject"] == DBNull.Value
                                        ? ""
                                        : reader["Subject"].ToString();

                                txtDescription.Text =
                                    reader["Description"] == DBNull.Value
                                        ? ""
                                        : reader["Description"].ToString();

                                nudDuration.Value =
                                    Convert.ToDecimal(
                                        reader["DurationMinutes"]);

                                currentStatus =
                                    reader["QuizStatus"] == DBNull.Value
                                        ? QuizStatus.Draft
                                        : reader["QuizStatus"].ToString();

                                questionCount =
                                    Convert.ToInt32(reader["QuestionCount"]);
                            }
                            else
                            {
                                MessageBox.Show("Quiz not found.");
                                Close();
                                return;
                            }
                        }
                    }
                }

                // Count only complete questions (the same rule the
                // database check uses when publishing).
                validQuestionCount = QuizReadiness.ValidQuestionCount(quizId);

                // Choose the buttons and heading for this status.
                if (QuizStatus.Is(currentStatus, QuizStatus.Archived))
                {
                    lblHeading.Text = "View Quiz";
                    ConfigureForMode(FormMode.ReadOnly);
                }
                else if (QuizStatus.Is(currentStatus, QuizStatus.Draft))
                {
                    lblHeading.Text = "Edit Draft";
                    ConfigureForMode(FormMode.NewOrDraft);
                }
                else
                {
                    lblHeading.Text = "Edit Quiz";
                    ConfigureForMode(FormMode.SaveChanges);
                }

                lblQuizInfo.Text =
                    QuizStatus.ToDisplay(currentStatus) + "   |   " +
                    questionCount +
                    (questionCount == 1 ? " question" : " questions") +
                    " saved";

                lblQuizInfo.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load quiz details.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool ValidateInputs()
        {
            string title = txtQuizTitle.Text.Trim();
            string subject = txtSubject.Text.Trim();
            string description = txtDescription.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Please enter a quiz title.");
                txtQuizTitle.Focus();
                return false;
            }

            if (title.Length > 100)
            {
                MessageBox.Show(
                    "The quiz title can be at most 100 characters.");
                txtQuizTitle.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(subject))
            {
                MessageBox.Show("Please enter a subject.");
                txtSubject.Focus();
                return false;
            }

            if (subject.Length > 100)
            {
                MessageBox.Show(
                    "The subject can be at most 100 characters.");
                txtSubject.Focus();
                return false;
            }

            if (description.Length > 500)
            {
                MessageBox.Show(
                    "The description can be at most 500 characters.");
                txtDescription.Focus();
                return false;
            }

            if (nudDuration.Value < 1)
            {
                MessageBox.Show("The duration must be at least 1 minute.");
                nudDuration.Focus();
                return false;
            }

            return true;
        }

        // Saves the quiz details (insert as Draft, or update the SAME
        // record). Optionally publishes it afterwards.
        private void SaveQuiz(bool publish)
        {
            if (!ValidateInputs())
                return;

            if (publish && validQuestionCount < 1)
            {
                MessageBox.Show(
                    QuizReadiness.NeedQuestionMessage,
                    "Cannot Publish",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            bool wasNewQuiz = !isEditing;

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query;

                    if (isEditing)
                    {
                        // Status is not touched here: editing never
                        // changes a quiz's status.
                        query = @"
                            UPDATE Quizzes
                            SET QuizTitle = @QuizTitle,
                                Subject = @Subject,
                                Description = @Description,
                                DurationMinutes = @DurationMinutes
                            WHERE QuizID = @QuizID
                              AND CreatedBy = @TeacherID";
                    }
                    else
                    {
                        query = @"
                            INSERT INTO Quizzes
                            (
                                QuizTitle,
                                Subject,
                                Description,
                                DurationMinutes,
                                CreatedBy,
                                QuizStatus
                            )
                            VALUES
                            (
                                @QuizTitle,
                                @Subject,
                                @Description,
                                @DurationMinutes,
                                @TeacherID,
                                @QuizStatus
                            );
                            SELECT CAST(SCOPE_IDENTITY() AS int);";
                    }

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@QuizTitle",
                            txtQuizTitle.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@Subject",
                            txtSubject.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@Description",
                            string.IsNullOrWhiteSpace(txtDescription.Text)
                                ? (object)DBNull.Value
                                : txtDescription.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@DurationMinutes",
                            Convert.ToInt32(nudDuration.Value));

                        command.Parameters.AddWithValue(
                            "@TeacherID", teacherId);

                        connection.Open();

                        if (isEditing)
                        {
                            command.Parameters.AddWithValue(
                                "@QuizID", quizId);

                            int rowsAffected = command.ExecuteNonQuery();

                            if (rowsAffected == 0)
                            {
                                MessageBox.Show(
                                    "Quiz could not be found or updated.");

                                return;
                            }
                        }
                        else
                        {
                            command.Parameters.AddWithValue(
                                "@QuizStatus", QuizStatus.Draft);

                            quizId = Convert.ToInt32(
                                command.ExecuteScalar());

                            isEditing = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save quiz.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (publish)
            {
                string message;
                bool published;

                try
                {
                    published = QuizStatus.Publish(
                        quizId, teacherId, out message);
                }
                catch (Exception ex)
                {
                    published = false;
                    message = ex.Message;
                }

                if (published)
                {
                    MessageBox.Show(
                        message,
                        "Quiz Published",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Your quiz was saved as a draft, but it was not " +
                        "published.\n\n" + message,
                        "Not Published",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show(
                    wasNewQuiz
                        ? "Quiz created successfully! Add questions in " +
                          "Manage Questions, then publish it."
                        : "Changes saved successfully!");
            }

            Close();
        }

        // Publish Quiz (new quiz / draft) or Save Changes (published / closed)
        private void btnCreateQuiz_Click(object sender, EventArgs e)
        {
            if (mode == FormMode.ReadOnly)
                return;

            SaveQuiz(mode == FormMode.NewOrDraft);
        }

        private void btnSaveDraft_Click(object sender, EventArgs e)
        {
            SaveQuiz(false);
        }

        // Cancel / Close
        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}