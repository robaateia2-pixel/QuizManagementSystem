namespace QuizManagementSystem
{
    partial class AddQuestionForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.lblQuestionType = new System.Windows.Forms.Label();
            this.cmbQuestionType = new System.Windows.Forms.ComboBox();
            this.lblOptions = new System.Windows.Forms.Label();
            this.txtOptionA = new System.Windows.Forms.TextBox();
            this.txtOptionB = new System.Windows.Forms.TextBox();
            this.txtOptionC = new System.Windows.Forms.TextBox();
            this.txtOptionD = new System.Windows.Forms.TextBox();
            this.lblCorrectAnswer = new System.Windows.Forms.Label();
            this.cmbCorrectAnswer = new System.Windows.Forms.ComboBox();
            this.nudMarks = new System.Windows.Forms.NumericUpDown();
            this.btnSaveQuestion = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblBubble1 = new System.Windows.Forms.Label();
            this.lblBubble2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudMarks)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHeading
            // 
            this.lblHeading.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblHeading.Location = new System.Drawing.Point(114, 12);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(720, 62);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "Add New Question";
            this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblQuestion
            // 
            this.lblQuestion.Font = new System.Drawing.Font("Century Gothic", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuestion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblQuestion.Location = new System.Drawing.Point(34, 116);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Size = new System.Drawing.Size(720, 31);
            this.lblQuestion.TabIndex = 1;
            this.lblQuestion.Text = "Question";
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.White;
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.textBox1.Location = new System.Drawing.Point(40, 150);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(699, 75);
            this.textBox1.TabIndex = 2;
            // 
            // lblQuestionType
            // 
            this.lblQuestionType.Font = new System.Drawing.Font("Century Gothic", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuestionType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblQuestionType.Location = new System.Drawing.Point(34, 247);
            this.lblQuestionType.Name = "lblQuestionType";
            this.lblQuestionType.Size = new System.Drawing.Size(340, 30);
            this.lblQuestionType.TabIndex = 3;
            this.lblQuestionType.Text = "Question Type";
            // 
            // cmbQuestionType
            // 
            this.cmbQuestionType.BackColor = System.Drawing.Color.White;
            this.cmbQuestionType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbQuestionType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.cmbQuestionType.FormattingEnabled = true;
            this.cmbQuestionType.Location = new System.Drawing.Point(40, 280);
            this.cmbQuestionType.Name = "cmbQuestionType";
            this.cmbQuestionType.Size = new System.Drawing.Size(340, 41);
            this.cmbQuestionType.TabIndex = 4;
            // 
            // lblOptions
            // 
            this.lblOptions.Font = new System.Drawing.Font("Century Gothic", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOptions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblOptions.Location = new System.Drawing.Point(34, 340);
            this.lblOptions.Name = "lblOptions";
            this.lblOptions.Size = new System.Drawing.Size(720, 35);
            this.lblOptions.TabIndex = 5;
            this.lblOptions.Text = "Answer Options";
            // 
            // txtOptionA
            // 
            this.txtOptionA.BackColor = System.Drawing.Color.White;
            this.txtOptionA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOptionA.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.txtOptionA.Location = new System.Drawing.Point(40, 378);
            this.txtOptionA.Name = "txtOptionA";
            this.txtOptionA.Size = new System.Drawing.Size(340, 41);
            this.txtOptionA.TabIndex = 6;
            // 
            // txtOptionB
            // 
            this.txtOptionB.BackColor = System.Drawing.Color.White;
            this.txtOptionB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOptionB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.txtOptionB.Location = new System.Drawing.Point(399, 378);
            this.txtOptionB.Name = "txtOptionB";
            this.txtOptionB.Size = new System.Drawing.Size(340, 41);
            this.txtOptionB.TabIndex = 7;
            // 
            // txtOptionC
            // 
            this.txtOptionC.BackColor = System.Drawing.Color.White;
            this.txtOptionC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOptionC.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.txtOptionC.Location = new System.Drawing.Point(40, 435);
            this.txtOptionC.Name = "txtOptionC";
            this.txtOptionC.Size = new System.Drawing.Size(340, 41);
            this.txtOptionC.TabIndex = 8;
            // 
            // txtOptionD
            // 
            this.txtOptionD.BackColor = System.Drawing.Color.White;
            this.txtOptionD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOptionD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.txtOptionD.Location = new System.Drawing.Point(399, 435);
            this.txtOptionD.Name = "txtOptionD";
            this.txtOptionD.Size = new System.Drawing.Size(340, 41);
            this.txtOptionD.TabIndex = 9;
            // 
            // lblCorrectAnswer
            // 
            this.lblCorrectAnswer.Font = new System.Drawing.Font("Century Gothic", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCorrectAnswer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblCorrectAnswer.Location = new System.Drawing.Point(34, 497);
            this.lblCorrectAnswer.Name = "lblCorrectAnswer";
            this.lblCorrectAnswer.Size = new System.Drawing.Size(340, 32);
            this.lblCorrectAnswer.TabIndex = 10;
            this.lblCorrectAnswer.Text = "Correct Answer";
            // 
            // cmbCorrectAnswer
            // 
            this.cmbCorrectAnswer.BackColor = System.Drawing.Color.White;
            this.cmbCorrectAnswer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCorrectAnswer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.cmbCorrectAnswer.FormattingEnabled = true;
            this.cmbCorrectAnswer.Location = new System.Drawing.Point(40, 532);
            this.cmbCorrectAnswer.Name = "cmbCorrectAnswer";
            this.cmbCorrectAnswer.Size = new System.Drawing.Size(340, 41);
            this.cmbCorrectAnswer.TabIndex = 11;
            // 
            // nudMarks
            // 
            this.nudMarks.BackColor = System.Drawing.Color.White;
            this.nudMarks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.nudMarks.Location = new System.Drawing.Point(399, 533);
            this.nudMarks.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudMarks.Name = "nudMarks";
            this.nudMarks.Size = new System.Drawing.Size(340, 41);
            this.nudMarks.TabIndex = 12;
            this.nudMarks.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnSaveQuestion
            // 
            this.btnSaveQuestion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.btnSaveQuestion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveQuestion.Font = new System.Drawing.Font("Century Gothic", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveQuestion.ForeColor = System.Drawing.Color.White;
            this.btnSaveQuestion.Location = new System.Drawing.Point(503, 592);
            this.btnSaveQuestion.Name = "btnSaveQuestion";
            this.btnSaveQuestion.Size = new System.Drawing.Size(236, 42);
            this.btnSaveQuestion.TabIndex = 13;
            this.btnSaveQuestion.Text = "Save Question";
            this.btnSaveQuestion.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Century Gothic", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.btnCancel.Location = new System.Drawing.Point(337, 592);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(150, 42);
            this.btnCancel.TabIndex = 14;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // lblBubble1
            // 
            this.lblBubble1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblBubble1.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBubble1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblBubble1.Location = new System.Drawing.Point(-42, -32);
            this.lblBubble1.Name = "lblBubble1";
            this.lblBubble1.Size = new System.Drawing.Size(150, 118);
            this.lblBubble1.TabIndex = 15;
            this.lblBubble1.Text = "Add New Question";
            this.lblBubble1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblBubble2
            // 
            this.lblBubble2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblBubble2.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBubble2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblBubble2.Location = new System.Drawing.Point(93, 71);
            this.lblBubble2.Name = "lblBubble2";
            this.lblBubble2.Size = new System.Drawing.Size(45, 45);
            this.lblBubble2.TabIndex = 16;
            this.lblBubble2.Text = "Add New Question";
            this.lblBubble2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // AddQuestionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 33F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(774, 644);
            this.Controls.Add(this.lblBubble2);
            this.Controls.Add(this.lblBubble1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSaveQuestion);
            this.Controls.Add(this.nudMarks);
            this.Controls.Add(this.cmbCorrectAnswer);
            this.Controls.Add(this.lblCorrectAnswer);
            this.Controls.Add(this.txtOptionD);
            this.Controls.Add(this.txtOptionC);
            this.Controls.Add(this.txtOptionB);
            this.Controls.Add(this.txtOptionA);
            this.Controls.Add(this.lblOptions);
            this.Controls.Add(this.cmbQuestionType);
            this.Controls.Add(this.lblQuestionType);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.lblQuestion);
            this.Controls.Add(this.lblHeading);
            this.Font = new System.Drawing.Font("Century Gothic", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "AddQuestionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Question";
            ((System.ComponentModel.ISupportInitialize)(this.nudMarks)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label lblQuestionType;
        private System.Windows.Forms.ComboBox cmbQuestionType;
        private System.Windows.Forms.Label lblOptions;
        private System.Windows.Forms.TextBox txtOptionA;
        private System.Windows.Forms.TextBox txtOptionB;
        private System.Windows.Forms.TextBox txtOptionC;
        private System.Windows.Forms.TextBox txtOptionD;
        private System.Windows.Forms.Label lblCorrectAnswer;
        private System.Windows.Forms.ComboBox cmbCorrectAnswer;
        private System.Windows.Forms.NumericUpDown nudMarks;
        private System.Windows.Forms.Button btnSaveQuestion;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblBubble1;
        private System.Windows.Forms.Label lblBubble2;
    }
}