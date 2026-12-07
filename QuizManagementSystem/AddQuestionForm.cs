using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    public partial class AddQuestionForm : Form
    {
        // These two strings are what the database already stores in the
        // Questions.[Type] column.
        private const string TypeMultipleChoice = "Multiple Choice";
        private const string TypeTrueFalse = "True / False";

        private int quizId;
        private int questionId = 0;
        private bool isLoading = false;

        // Questions saved from this window (Add Another Question keeps
        // the window open, so the list behind it must refresh when it
        // finally closes).
        private bool savedAny = false;
        private int savedCount = 0;

        private string baseHeading = "";
        private string optionsCaption = "";
        private decimal defaultMarks = 1;

        // True / False answer controls (created in code, so the Designer
        // file does not need to change).
        private Panel tfPanel;
        private RadioButton rdoTrue;
        private RadioButton rdoFalse;
        private Label lblTfInfo;

        // "Add Another Question" button (new questions only).
        private Button btnAddAnother;
        private Timer savedFlashTimer;

        public AddQuestionForm(int selectedQuizId)
        {
            InitializeForm(selectedQuizId, 0);
        }

        public AddQuestionForm(int selectedQuizId, int selectedQuestionId)
        {
            InitializeForm(selectedQuizId, selectedQuestionId);
        }

        private void InitializeForm(int selectedQuizId, int selectedQuestionId)
        {
            InitializeComponent();

            quizId = selectedQuizId;
            questionId = selectedQuestionId;

            ApplyFormStyling();

            MakeCircle(lblBubble1);
            MakeCircle(lblBubble2);

            baseHeading = lblHeading.Text;
            optionsCaption = lblOptions.Text;
            defaultMarks = nudMarks.Value;

            cmbQuestionType.Items.Clear();
            cmbQuestionType.Items.Add(TypeMultipleChoice);
            cmbQuestionType.Items.Add(TypeTrueFalse);
            cmbQuestionType.SelectedIndex = 0;

            cmbCorrectAnswer.DropDownStyle = ComboBoxStyle.DropDownList;
            UpdateCorrectAnswerOptions();

            BuildTrueFalseControls();

            if (questionId == 0)
                BuildAddAnotherButton();

            cmbQuestionType.SelectedIndexChanged +=
                cmbQuestionType_SelectedIndexChanged;

            btnSaveQuestion.Click += btnSaveQuestion_Click;
            btnCancel.Click += btnCancel_Click;

            ApplyTypeLayout(false);

            if (questionId > 0)
            {
                lblHeading.Text = "Edit Question";
                btnSaveQuestion.Text = "Update Question";
                LoadQuestionDetails();
            }
        }

        // ---------------------------------------------------------------
        // Styling (unchanged from the previous version)
        // ---------------------------------------------------------------
        private void ApplyFormStyling()
        {
            BackColor = UIStyler.OffWhite;
            Font = new Font("Century Gothic", 10F);

            lblHeading.ForeColor = UIStyler.Navy;
            lblHeading.BackColor = Color.Transparent;

            Label[] headingLabels =
            {
                lblQuestion,
                lblQuestionType,
                lblOptions,
                lblCorrectAnswer
            };

            foreach (Label label in headingLabels)
            {
                label.ForeColor = UIStyler.Navy;
                label.BackColor = Color.Transparent;
                label.Font = new Font(
                    "Century Gothic", 10F, FontStyle.Bold);
            }

            // Input fields: rounded white backgrounds and shadows.
            AddShadowCard(textBox1);
            AddShadowCard(txtOptionA);
            AddShadowCard(txtOptionB);
            AddShadowCard(txtOptionC);
            AddShadowCard(txtOptionD);
            AddShadowCard(cmbQuestionType);
            AddShadowCard(cmbCorrectAnswer);
            AddShadowCard(nudMarks);

            TextBox[] textBoxes =
            {
                textBox1,
                txtOptionA,
                txtOptionB,
                txtOptionC,
                txtOptionD
            };

            foreach (TextBox textBox in textBoxes)
            {
                UIStyler.StyleTextBox(textBox);
            }

            UIStyler.StyleComboBox(cmbQuestionType);
            UIStyler.StyleComboBox(cmbCorrectAnswer);

            nudMarks.BorderStyle = BorderStyle.None;
            nudMarks.BackColor = Color.White;
            nudMarks.ForeColor = UIStyler.Navy;
            nudMarks.Font = new Font("Century Gothic", 10F);

            // Buttons with rounded corners and subtle shadows.
            AddShadowCard(btnCancel);
            AddShadowCard(btnSaveQuestion);

            UIStyler.StyleButton(
                btnSaveQuestion,
                UIStyler.Navy,
                Color.White,
                9);

            UIStyler.StyleButton(
                btnCancel,
                Color.FromArgb(235, 238, 243),
                UIStyler.Navy,
                9);
        }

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

        private void MakeCircle(Control control)
        {
            using (System.Drawing.Drawing2D.GraphicsPath path =
                new System.Drawing.Drawing2D.GraphicsPath())
            {
                path.AddEllipse(
                    0, 0,
                    control.Width,
                    control.Height);

                Region oldRegion = control.Region;
                control.Region = new Region(path);

                if (oldRegion != null)
                    oldRegion.Dispose();
            }
        }

        // ---------------------------------------------------------------
        // True / False controls
        //
        // Multiple Choice: the four option boxes and the "correct answer"
        // drop-down are shown.
        // True / False: the four option boxes are hidden and the "correct
        // answer" row becomes two buttons, True and False.
        // ---------------------------------------------------------------
        private void BuildTrueFalseControls()
        {
            Control answerCard = cmbCorrectAnswer.Parent;
            Control answerHost = answerCard.Parent;

            // Two toggle buttons where the "correct answer" drop-down is.
            int width = Math.Max(answerCard.Width, 300);
            int room = answerHost.ClientSize.Width - answerCard.Left - 12;

            if (room > 0 && width > room)
                width = room;

            tfPanel = new Panel();
            tfPanel.Name = "pnlTrueFalse";
            tfPanel.BackColor = Color.Transparent;
            tfPanel.Bounds = new Rectangle(
                answerCard.Left, answerCard.Top + 2,
                width, Math.Max(36, answerCard.Height - 4));

            int gap = 12;
            int buttonWidth = (width - gap) / 2;

            rdoTrue = CreateToggle("True", 0, buttonWidth, tfPanel.Height);
            rdoFalse = CreateToggle(
                "False", buttonWidth + gap, buttonWidth, tfPanel.Height);

            tfPanel.Controls.Add(rdoTrue);
            tfPanel.Controls.Add(rdoFalse);
            tfPanel.Visible = false;

            answerHost.Controls.Add(tfPanel);
            tfPanel.BringToFront();

            // A short explanation where the four option boxes were.
            Control cardA = txtOptionA.Parent;
            Control cardD = txtOptionD.Parent;
            Control optionsHost = cardA.Parent;

            lblTfInfo = new Label();
            lblTfInfo.Name = "lblTrueFalseInfo";
            lblTfInfo.AutoSize = false;
            lblTfInfo.Bounds = Rectangle.Union(cardA.Bounds, cardD.Bounds);
            lblTfInfo.Font = new Font("Century Gothic", 10F);
            lblTfInfo.ForeColor = UIStyler.MutedText;
            lblTfInfo.BackColor = Color.Transparent;
            lblTfInfo.TextAlign = ContentAlignment.MiddleCenter;
            lblTfInfo.Text =
                "True / False question\r\n\r\n" +
                "Students will see two choices: True and False.\r\n" +
                "Choose the correct one below.";
            lblTfInfo.Visible = false;

            optionsHost.Controls.Add(lblTfInfo);
            lblTfInfo.BringToFront();
        }

        private RadioButton CreateToggle(
            string text, int left, int width, int height)
        {
            RadioButton toggle = new RadioButton();

            toggle.Name = "rdo" + text;
            toggle.Text = text;
            toggle.Appearance = Appearance.Button;
            toggle.FlatStyle = FlatStyle.Flat;
            toggle.TextAlign = ContentAlignment.MiddleCenter;
            toggle.Font = new Font("Century Gothic", 10.5F, FontStyle.Bold);
            toggle.Cursor = Cursors.Hand;
            toggle.UseVisualStyleBackColor = false;
            toggle.SetBounds(left, 0, width, height);

            toggle.FlatAppearance.BorderSize = 1;
            toggle.FlatAppearance.BorderColor = Color.FromArgb(200, 208, 222);
            toggle.FlatAppearance.CheckedBackColor = UIStyler.Navy;
            toggle.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(236, 241, 250);
            toggle.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(222, 230, 244);

            toggle.CheckedChanged += (s, e) => ToggleLook((RadioButton)s);
            ToggleLook(toggle);

            UIStyler.RoundControl(toggle, 10);

            return toggle;
        }

        private void ToggleLook(RadioButton toggle)
        {
            toggle.BackColor = toggle.Checked ? UIStyler.Navy : Color.White;
            toggle.ForeColor = toggle.Checked ? Color.White : UIStyler.Navy;
        }

        private bool IsTrueFalseSelected()
        {
            return cmbQuestionType.SelectedItem != null &&
                cmbQuestionType.SelectedItem.ToString() == TypeTrueFalse;
        }

        // Shows the right controls for the chosen question type.
        private void ApplyTypeLayout(bool trueFalse)
        {
            txtOptionA.Parent.Visible = !trueFalse;
            txtOptionB.Parent.Visible = !trueFalse;
            txtOptionC.Parent.Visible = !trueFalse;
            txtOptionD.Parent.Visible = !trueFalse;

            cmbCorrectAnswer.Parent.Visible = !trueFalse;

            lblTfInfo.Visible = trueFalse;
            tfPanel.Visible = trueFalse;

            lblOptions.Text = trueFalse ? "Answer Choices" : optionsCaption;
        }

        private void cmbQuestionType_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (isLoading)
                return;

            ApplyTypeLayout(IsTrueFalseSelected());
        }

        // Multiple Choice only: the drop-down lists A to D.
        private void UpdateCorrectAnswerOptions()
        {
            int keep = cmbCorrectAnswer.SelectedIndex;

            cmbCorrectAnswer.Items.Clear();
            cmbCorrectAnswer.Items.Add("A - Option A");
            cmbCorrectAnswer.Items.Add("B - Option B");
            cmbCorrectAnswer.Items.Add("C - Option C");
            cmbCorrectAnswer.Items.Add("D - Option D");

            cmbCorrectAnswer.SelectedIndex = keep >= 0 ? keep : 0;
        }

        // ---------------------------------------------------------------
        // Add Another Question
        // ---------------------------------------------------------------
        private void BuildAddAnotherButton()
        {
            Control saveCard = btnSaveQuestion.Parent;
            Control cancelCard = btnCancel.Parent;
            Control host = saveCard.Parent;

            // The left-most of the two existing buttons moves left to make
            // room; the right-most stays where it is.
            Control leftCard = saveCard.Left < cancelCard.Left
                ? saveCard : cancelCard;
            Control rightCard = leftCard == saveCard ? cancelCard : saveCard;

            int gap = 12;
            int margin = 12;
            int cardWidth = Math.Max(btnSaveQuestion.Width, 190) + 14;

            int needed = leftCard.Width + gap + cardWidth + gap;
            int leftNew = rightCard.Left - needed;

            if (leftNew < margin)
            {
                cardWidth = Math.Max(150, cardWidth - (margin - leftNew));
                needed = leftCard.Width + gap + cardWidth + gap;
                leftNew = Math.Max(margin, rightCard.Left - needed);
            }

            leftCard.Left = leftNew;

            int addCardLeft = leftCard.Left + leftCard.Width + gap;

            btnAddAnother = new Button();
            btnAddAnother.Name = "btnAddAnotherQuestion";
            btnAddAnother.Text = "Add Another Question";
            btnAddAnother.Size = new Size(cardWidth - 14, btnSaveQuestion.Height);
            btnAddAnother.Location = new Point(addCardLeft + 7, saveCard.Top + 6);
            btnAddAnother.TabIndex = btnSaveQuestion.TabIndex;
            btnAddAnother.Click += btnAddAnother_Click;

            host.Controls.Add(btnAddAnother);

            AddShadowCard(btnAddAnother);

            UIStyler.StyleButton(
                btnAddAnother,
                Color.FromArgb(232, 237, 245),
                UIStyler.Navy,
                9);

            // Shorter wording if the button is too narrow for the text.
            int textWidth = TextRenderer.MeasureText(
                btnAddAnother.Text, btnAddAnother.Font).Width;

            if (textWidth + 24 > btnAddAnother.Width)
                btnAddAnother.Text = "Add Another";

            savedFlashTimer = new Timer();
            savedFlashTimer.Interval = 1400;
            savedFlashTimer.Tick += (s, e) =>
            {
                savedFlashTimer.Stop();
                btnAddAnother.Text = addAnotherCaption;
            };

            addAnotherCaption = btnAddAnother.Text;
        }

        private string addAnotherCaption = "Add Another Question";

        private void btnAddAnother_Click(object sender, EventArgs e)
        {
            if (!SaveQuestion())
                return;

            savedCount++;

            ResetForNewQuestion();

            // Quiet confirmation instead of a pop-up.
            btnAddAnother.Text = "Saved!";
            savedFlashTimer.Stop();
            savedFlashTimer.Start();
        }

        // Clears the previous question. The quiz and the question type
        // stay as they were, so the next question can be typed straight in.
        private void ResetForNewQuestion()
        {
            textBox1.Clear();
            txtOptionA.Clear();
            txtOptionB.Clear();
            txtOptionC.Clear();
            txtOptionD.Clear();

            cmbCorrectAnswer.SelectedIndex = 0;

            rdoTrue.Checked = false;
            rdoFalse.Checked = false;

            nudMarks.Value = defaultMarks;

            lblHeading.Text = baseHeading + " #" + (savedCount + 1);

            textBox1.Focus();
        }

        // ---------------------------------------------------------------
        // Loading a question for editing
        // ---------------------------------------------------------------
        private void LoadQuestionDetails()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT QuestionText, OptionA, OptionB,
                               OptionC, OptionD, CorrectAnswer,
                               [Type], Marks
                        FROM Questions
                        WHERE QuestionID = @QuestionID
                          AND QuizID = @QuizID";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@QuestionID", questionId);

                        command.Parameters.AddWithValue(
                            "@QuizID", quizId);

                        connection.Open();

                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show(
                                    "The selected question could not be found.",
                                    "Question Not Found",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                btnSaveQuestion.Enabled = false;
                                return;
                            }

                            isLoading = true;

                            textBox1.Text =
                                reader["QuestionText"].ToString();

                            string type = reader["Type"] == DBNull.Value
                                ? "" : reader["Type"].ToString();

                            string correctAnswer =
                                reader["CorrectAnswer"] == DBNull.Value
                                    ? ""
                                    : reader["CorrectAnswer"].ToString().Trim();

                            string optionA = reader["OptionA"] == DBNull.Value
                                ? "" : reader["OptionA"].ToString();

                            // Any spelling of "true/false" is recognised,
                            // so older rows still open correctly.
                            bool trueFalse =
                                type.IndexOf("true",
                                    StringComparison.OrdinalIgnoreCase) >= 0;

                            cmbQuestionType.SelectedIndex = trueFalse ? 1 : 0;

                            if (trueFalse)
                            {
                                bool? isTrue = null;

                                if (correctAnswer.Equals("True",
                                        StringComparison.OrdinalIgnoreCase) ||
                                    correctAnswer.Equals("T",
                                        StringComparison.OrdinalIgnoreCase))
                                    isTrue = true;
                                else if (correctAnswer.Equals("False",
                                        StringComparison.OrdinalIgnoreCase) ||
                                    correctAnswer.Equals("F",
                                        StringComparison.OrdinalIgnoreCase))
                                    isTrue = false;
                                else if (correctAnswer.Equals("A",
                                    StringComparison.OrdinalIgnoreCase))
                                    isTrue = true;   // Option A is "True"
                                else if (correctAnswer.Equals("B",
                                    StringComparison.OrdinalIgnoreCase))
                                    isTrue = false;  // Option B is "False"

                                rdoTrue.Checked = isTrue == true;
                                rdoFalse.Checked = isTrue == false;
                            }
                            else
                            {
                                txtOptionA.Text = optionA;

                                txtOptionB.Text =
                                    reader["OptionB"] == DBNull.Value
                                        ? "" : reader["OptionB"].ToString();

                                txtOptionC.Text =
                                    reader["OptionC"] == DBNull.Value
                                        ? "" : reader["OptionC"].ToString();

                                txtOptionD.Text =
                                    reader["OptionD"] == DBNull.Value
                                        ? "" : reader["OptionD"].ToString();

                                int answerIndex =
                                    correctAnswer.Equals("A",
                                        StringComparison.OrdinalIgnoreCase) ? 0 :
                                    correctAnswer.Equals("B",
                                        StringComparison.OrdinalIgnoreCase) ? 1 :
                                    correctAnswer.Equals("C",
                                        StringComparison.OrdinalIgnoreCase) ? 2 : 3;

                                cmbCorrectAnswer.SelectedIndex = answerIndex;
                            }

                            decimal marks =
                                Convert.ToDecimal(reader["Marks"]);

                            if (marks < nudMarks.Minimum)
                                marks = nudMarks.Minimum;

                            if (marks > nudMarks.Maximum)
                                marks = nudMarks.Maximum;

                            nudMarks.Value = marks;

                            ApplyTypeLayout(trueFalse);

                            isLoading = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                isLoading = false;

                MessageBox.Show(
                    "Unable to load question details.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                btnSaveQuestion.Enabled = false;
            }
        }

        // ---------------------------------------------------------------
        // Saving
        // ---------------------------------------------------------------

        // Validates and writes ONE question (insert, or update when
        // editing). Returns false, after telling the user why, if nothing
        // was saved.
        private bool SaveQuestion()
        {
            string questionText = textBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(questionText))
            {
                MessageBox.Show("Please enter the question.");
                textBox1.Focus();
                return false;
            }

            bool trueFalse = IsTrueFalseSelected();

            string questionType =
                trueFalse ? TypeTrueFalse : TypeMultipleChoice;

            string optionA;
            string optionB;
            string optionC;
            string optionD;
            string correctAnswer;

            if (trueFalse)
            {
                // The two fixed answers are stored in Option A ("True")
                // and Option B ("False"). The CorrectAnswer column holds
                // a single character, so the correct answer is saved the
                // same way as a multiple-choice letter: "A" means True
                // and "B" means False. Options C and D are not used.
                if (!rdoTrue.Checked && !rdoFalse.Checked)
                {
                    MessageBox.Show(
                        "Please choose the correct answer: True or False.");
                    return false;
                }

                optionA = "True";
                optionB = "False";
                optionC = "";
                optionD = "";
                correctAnswer = rdoTrue.Checked ? "A" : "B";
            }
            else
            {
                optionA = txtOptionA.Text.Trim();
                optionB = txtOptionB.Text.Trim();
                optionC = txtOptionC.Text.Trim();
                optionD = txtOptionD.Text.Trim();

                if (string.IsNullOrWhiteSpace(optionA) ||
                    string.IsNullOrWhiteSpace(optionB) ||
                    string.IsNullOrWhiteSpace(optionC) ||
                    string.IsNullOrWhiteSpace(optionD))
                {
                    MessageBox.Show(
                        "Please enter all four answer options.");
                    return false;
                }

                if (cmbCorrectAnswer.SelectedItem == null)
                {
                    MessageBox.Show("Please select the correct answer.");
                    return false;
                }

                correctAnswer =
                    cmbCorrectAnswer.SelectedItem.ToString().Substring(0, 1);
            }

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query;

                    if (questionId == 0)
                    {
                        query = @"
                            INSERT INTO Questions
                            (
                                QuizID, QuestionText, OptionA, OptionB,
                                OptionC, OptionD, CorrectAnswer, [Type], Marks
                            )
                            VALUES
                            (
                                @QuizID, @QuestionText, @OptionA, @OptionB,
                                @OptionC, @OptionD, @CorrectAnswer, @Type, @Marks
                            )";
                    }
                    else
                    {
                        query = @"
                            UPDATE Questions
                            SET QuestionText = @QuestionText,
                                OptionA = @OptionA,
                                OptionB = @OptionB,
                                OptionC = @OptionC,
                                OptionD = @OptionD,
                                CorrectAnswer = @CorrectAnswer,
                                [Type] = @Type,
                                Marks = @Marks
                            WHERE QuestionID = @QuestionID
                              AND QuizID = @QuizID";
                    }

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@QuizID", quizId);
                        command.Parameters.AddWithValue(
                            "@QuestionText", questionText);
                        command.Parameters.AddWithValue("@OptionA", optionA);
                        command.Parameters.AddWithValue("@OptionB", optionB);

                        // OptionC and OptionD do not allow NULL in the
                        // database, so an unused option is saved as an
                        // empty string (True / False questions).
                        command.Parameters.AddWithValue(
                            "@OptionC", optionC ?? "");

                        command.Parameters.AddWithValue(
                            "@OptionD", optionD ?? "");

                        command.Parameters.AddWithValue(
                            "@CorrectAnswer", correctAnswer);

                        command.Parameters.AddWithValue(
                            "@Type", questionType);

                        command.Parameters.AddWithValue(
                            "@Marks", Convert.ToInt32(nudMarks.Value));

                        if (questionId > 0)
                        {
                            command.Parameters.AddWithValue(
                                "@QuestionID", questionId);
                        }

                        connection.Open();

                        int affectedRows = command.ExecuteNonQuery();

                        if (affectedRows == 0)
                        {
                            MessageBox.Show(
                                "The question could not be saved.",
                                "Unable to Save",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return false;
                        }
                    }
                }

                savedAny = true;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save question.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        // Save Question / Update Question: save, confirm, close.
        private void btnSaveQuestion_Click(object sender, EventArgs e)
        {
            if (!SaveQuestion())
                return;

            MessageBox.Show(
                questionId == 0
                    ? "Question saved successfully!"
                    : "Question updated successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // If questions were already saved with Add Another Question,
            // the list behind this window still needs to refresh.
            DialogResult = savedAny ? DialogResult.OK : DialogResult.Cancel;
            Close();
        }

        // Closing with the X after saving questions also refreshes the list.
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (!e.Cancel && savedAny && DialogResult != DialogResult.OK)
                DialogResult = DialogResult.OK;
        }
    }
}