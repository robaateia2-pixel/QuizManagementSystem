namespace QuizManagementSystem
{
    partial class TakeQuizForm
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
            this.pnlMain = new System.Windows.Forms.Panel();
            this.btnBackDashboard = new System.Windows.Forms.Button();
            this.pnlNavigation = new System.Windows.Forms.Panel();
            this.btnSubmitQuiz = new System.Windows.Forms.Button();
            this.lblProgress = new System.Windows.Forms.Label();
            this.btnNextQuestion = new System.Windows.Forms.Button();
            this.btnPreviousQuestion = new System.Windows.Forms.Button();
            this.pnlQuestion = new System.Windows.Forms.Panel();
            this.rdoOptionA = new System.Windows.Forms.RadioButton();
            this.rdoOptionD = new System.Windows.Forms.RadioButton();
            this.rdoOptionC = new System.Windows.Forms.RadioButton();
            this.rdoOptionB = new System.Windows.Forms.RadioButton();
            this.lblQuestionText = new System.Windows.Forms.Label();
            this.lblQuestionNumber = new System.Windows.Forms.Label();
            this.pnlQuizInfo = new System.Windows.Forms.Panel();
            this.lblTimer = new System.Windows.Forms.Label();
            this.lblQuestionCount = new System.Windows.Forms.Label();
            this.lblQuizName = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTakeQuiz = new System.Windows.Forms.Label();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.Logout = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblResults = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblDashboard = new System.Windows.Forms.Label();
            this.lblAppName = new System.Windows.Forms.Label();
            this.pnlMain.SuspendLayout();
            this.pnlNavigation.SuspendLayout();
            this.pnlQuestion.SuspendLayout();
            this.pnlQuizInfo.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(247)))));
            this.pnlMain.Controls.Add(this.btnBackDashboard);
            this.pnlMain.Controls.Add(this.pnlNavigation);
            this.pnlMain.Controls.Add(this.pnlQuestion);
            this.pnlMain.Controls.Add(this.pnlQuizInfo);
            this.pnlMain.Controls.Add(this.lblSubtitle);
            this.pnlMain.Controls.Add(this.lblTakeQuiz);
            this.pnlMain.Location = new System.Drawing.Point(147, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1204, 750);
            this.pnlMain.TabIndex = 0;
            // 
            // btnBackDashboard
            // 
            this.btnBackDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(247)))));
            this.btnBackDashboard.FlatAppearance.BorderSize = 0;
            this.btnBackDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackDashboard.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.btnBackDashboard.Location = new System.Drawing.Point(869, 30);
            this.btnBackDashboard.Name = "btnBackDashboard";
            this.btnBackDashboard.Size = new System.Drawing.Size(270, 35);
            this.btnBackDashboard.TabIndex = 6;
            this.btnBackDashboard.Text = "‹‹ Back to Dashboard";
            this.btnBackDashboard.UseVisualStyleBackColor = false;
            // 
            // pnlNavigation
            // 
            this.pnlNavigation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(247)))));
            this.pnlNavigation.Controls.Add(this.btnSubmitQuiz);
            this.pnlNavigation.Controls.Add(this.lblProgress);
            this.pnlNavigation.Controls.Add(this.btnNextQuestion);
            this.pnlNavigation.Controls.Add(this.btnPreviousQuestion);
            this.pnlNavigation.Location = new System.Drawing.Point(40, 576);
            this.pnlNavigation.Name = "pnlNavigation";
            this.pnlNavigation.Size = new System.Drawing.Size(1120, 90);
            this.pnlNavigation.TabIndex = 4;
            // 
            // btnSubmitQuiz
            // 
            this.btnSubmitQuiz.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(80)))));
            this.btnSubmitQuiz.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmitQuiz.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmitQuiz.ForeColor = System.Drawing.Color.White;
            this.btnSubmitQuiz.Location = new System.Drawing.Point(701, 38);
            this.btnSubmitQuiz.Name = "btnSubmitQuiz";
            this.btnSubmitQuiz.Size = new System.Drawing.Size(160, 40);
            this.btnSubmitQuiz.TabIndex = 2;
            this.btnSubmitQuiz.Text = "Submit Quiz";
            this.btnSubmitQuiz.UseVisualStyleBackColor = false;
            // 
            // lblProgress
            // 
            this.lblProgress.AutoSize = true;
            this.lblProgress.BackColor = System.Drawing.Color.Transparent;
            this.lblProgress.Font = new System.Drawing.Font("Century Gothic", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProgress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblProgress.Location = new System.Drawing.Point(110, 10);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(193, 25);
            this.lblProgress.TabIndex = 5;
            this.lblProgress.Text = "Answered: 0 of 10";
            // 
            // btnNextQuestion
            // 
            this.btnNextQuestion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.btnNextQuestion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNextQuestion.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNextQuestion.ForeColor = System.Drawing.Color.White;
            this.btnNextQuestion.Location = new System.Drawing.Point(878, 38);
            this.btnNextQuestion.Name = "btnNextQuestion";
            this.btnNextQuestion.Size = new System.Drawing.Size(202, 40);
            this.btnNextQuestion.TabIndex = 1;
            this.btnNextQuestion.Text = "Next Question ›";
            this.btnNextQuestion.UseVisualStyleBackColor = false;
            // 
            // btnPreviousQuestion
            // 
            this.btnPreviousQuestion.FlatAppearance.BorderSize = 0;
            this.btnPreviousQuestion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreviousQuestion.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPreviousQuestion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.btnPreviousQuestion.Location = new System.Drawing.Point(115, 38);
            this.btnPreviousQuestion.Name = "btnPreviousQuestion";
            this.btnPreviousQuestion.Size = new System.Drawing.Size(160, 40);
            this.btnPreviousQuestion.TabIndex = 0;
            this.btnPreviousQuestion.Text = "‹ Previous";
            this.btnPreviousQuestion.UseVisualStyleBackColor = false;
            this.btnPreviousQuestion.Click += new System.EventHandler(this.btnPreviousQuestion_Click);
            // 
            // pnlQuestion
            // 
            this.pnlQuestion.BackColor = System.Drawing.Color.White;
            this.pnlQuestion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlQuestion.Controls.Add(this.rdoOptionA);
            this.pnlQuestion.Controls.Add(this.rdoOptionD);
            this.pnlQuestion.Controls.Add(this.rdoOptionC);
            this.pnlQuestion.Controls.Add(this.rdoOptionB);
            this.pnlQuestion.Controls.Add(this.lblQuestionText);
            this.pnlQuestion.Controls.Add(this.lblQuestionNumber);
            this.pnlQuestion.Location = new System.Drawing.Point(139, 270);
            this.pnlQuestion.Name = "pnlQuestion";
            this.pnlQuestion.Size = new System.Drawing.Size(1021, 300);
            this.pnlQuestion.TabIndex = 3;
            // 
            // rdoOptionA
            // 
            this.rdoOptionA.BackColor = System.Drawing.Color.Transparent;
            this.rdoOptionA.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoOptionA.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.rdoOptionA.Location = new System.Drawing.Point(25, 150);
            this.rdoOptionA.Name = "rdoOptionA";
            this.rdoOptionA.Size = new System.Drawing.Size(500, 35);
            this.rdoOptionA.TabIndex = 7;
            this.rdoOptionA.TabStop = true;
            this.rdoOptionA.Text = "To store and organize data";
            this.rdoOptionA.UseVisualStyleBackColor = false;
            // 
            // rdoOptionD
            // 
            this.rdoOptionD.BackColor = System.Drawing.Color.Transparent;
            this.rdoOptionD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.rdoOptionD.Location = new System.Drawing.Point(570, 195);
            this.rdoOptionD.Name = "rdoOptionD";
            this.rdoOptionD.Size = new System.Drawing.Size(500, 35);
            this.rdoOptionD.TabIndex = 5;
            this.rdoOptionD.TabStop = true;
            this.rdoOptionD.Text = "To connect to the internet";
            this.rdoOptionD.UseVisualStyleBackColor = false;
            // 
            // rdoOptionC
            // 
            this.rdoOptionC.BackColor = System.Drawing.Color.Transparent;
            this.rdoOptionC.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.rdoOptionC.Location = new System.Drawing.Point(570, 150);
            this.rdoOptionC.Name = "rdoOptionC";
            this.rdoOptionC.Size = new System.Drawing.Size(500, 35);
            this.rdoOptionC.TabIndex = 4;
            this.rdoOptionC.TabStop = true;
            this.rdoOptionC.Text = "To create computer hardware";
            this.rdoOptionC.UseVisualStyleBackColor = false;
            // 
            // rdoOptionB
            // 
            this.rdoOptionB.BackColor = System.Drawing.Color.Transparent;
            this.rdoOptionB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.rdoOptionB.Location = new System.Drawing.Point(25, 195);
            this.rdoOptionB.Name = "rdoOptionB";
            this.rdoOptionB.Size = new System.Drawing.Size(500, 35);
            this.rdoOptionB.TabIndex = 3;
            this.rdoOptionB.TabStop = true;
            this.rdoOptionB.Text = "To design web pages";
            this.rdoOptionB.UseVisualStyleBackColor = false;
            // 
            // lblQuestionText
            // 
            this.lblQuestionText.BackColor = System.Drawing.Color.Transparent;
            this.lblQuestionText.Font = new System.Drawing.Font("Century Gothic", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuestionText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblQuestionText.Location = new System.Drawing.Point(25, 60);
            this.lblQuestionText.Name = "lblQuestionText";
            this.lblQuestionText.Size = new System.Drawing.Size(1050, 70);
            this.lblQuestionText.TabIndex = 1;
            this.lblQuestionText.Text = "What is the purpose of a database?";
            // 
            // lblQuestionNumber
            // 
            this.lblQuestionNumber.AutoSize = true;
            this.lblQuestionNumber.BackColor = System.Drawing.Color.Transparent;
            this.lblQuestionNumber.Font = new System.Drawing.Font("Century Gothic", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuestionNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(130)))), ((int)(((byte)(145)))));
            this.lblQuestionNumber.Location = new System.Drawing.Point(25, 20);
            this.lblQuestionNumber.Name = "lblQuestionNumber";
            this.lblQuestionNumber.Size = new System.Drawing.Size(152, 32);
            this.lblQuestionNumber.TabIndex = 0;
            this.lblQuestionNumber.Text = "Question 1";
            // 
            // pnlQuizInfo
            // 
            this.pnlQuizInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.pnlQuizInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlQuizInfo.Controls.Add(this.lblTimer);
            this.pnlQuizInfo.Controls.Add(this.lblQuestionCount);
            this.pnlQuizInfo.Controls.Add(this.lblQuizName);
            this.pnlQuizInfo.Location = new System.Drawing.Point(139, 145);
            this.pnlQuizInfo.Name = "pnlQuizInfo";
            this.pnlQuizInfo.Size = new System.Drawing.Size(1021, 100);
            this.pnlQuizInfo.TabIndex = 2;
            // 
            // lblTimer
            // 
            this.lblTimer.AutoSize = true;
            this.lblTimer.BackColor = System.Drawing.Color.Transparent;
            this.lblTimer.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimer.ForeColor = System.Drawing.Color.White;
            this.lblTimer.Location = new System.Drawing.Point(750, 42);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(249, 38);
            this.lblTimer.TabIndex = 2;
            this.lblTimer.Text = "Time Left: 15:00";
            // 
            // lblQuestionCount
            // 
            this.lblQuestionCount.AutoSize = true;
            this.lblQuestionCount.BackColor = System.Drawing.Color.Transparent;
            this.lblQuestionCount.Font = new System.Drawing.Font("Century Gothic", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuestionCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(225)))), ((int)(((byte)(235)))));
            this.lblQuestionCount.Location = new System.Drawing.Point(20, 55);
            this.lblQuestionCount.Name = "lblQuestionCount";
            this.lblQuestionCount.Size = new System.Drawing.Size(225, 33);
            this.lblQuestionCount.TabIndex = 1;
            this.lblQuestionCount.Text = "Question 1 of 10";
            // 
            // lblQuizName
            // 
            this.lblQuizName.AutoSize = true;
            this.lblQuizName.BackColor = System.Drawing.Color.Transparent;
            this.lblQuizName.Font = new System.Drawing.Font("Century Gothic", 10.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuizName.ForeColor = System.Drawing.Color.White;
            this.lblQuizName.Location = new System.Drawing.Point(20, 15);
            this.lblQuizName.Name = "lblQuizName";
            this.lblQuizName.Size = new System.Drawing.Size(357, 36);
            this.lblQuizName.TabIndex = 0;
            this.lblQuizName.Text = "Database Fundamentals";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Century Gothic", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(130)))), ((int)(((byte)(145)))));
            this.lblSubtitle.Location = new System.Drawing.Point(133, 98);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(552, 33);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Answer questions and track your progress";
            // 
            // lblTakeQuiz
            // 
            this.lblTakeQuiz.AutoSize = true;
            this.lblTakeQuiz.BackColor = System.Drawing.Color.Transparent;
            this.lblTakeQuiz.Font = new System.Drawing.Font("Century Gothic", 22.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTakeQuiz.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblTakeQuiz.Location = new System.Drawing.Point(127, 30);
            this.lblTakeQuiz.Name = "lblTakeQuiz";
            this.lblTakeQuiz.Size = new System.Drawing.Size(308, 68);
            this.lblTakeQuiz.TabIndex = 0;
            this.lblTakeQuiz.Text = "Take Quiz";
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.pnlSidebar.Controls.Add(this.Logout);
            this.pnlSidebar.Controls.Add(this.label1);
            this.pnlSidebar.Controls.Add(this.lblResults);
            this.pnlSidebar.Controls.Add(this.label2);
            this.pnlSidebar.Controls.Add(this.lblDashboard);
            this.pnlSidebar.Controls.Add(this.lblAppName);
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(250, 762);
            this.pnlSidebar.TabIndex = 3;
            // 
            // Logout
            // 
            this.Logout.BackColor = System.Drawing.Color.Transparent;
            this.Logout.Font = new System.Drawing.Font("Century Gothic", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Logout.ForeColor = System.Drawing.Color.White;
            this.Logout.Location = new System.Drawing.Point(25, 669);
            this.Logout.Name = "Logout";
            this.Logout.Size = new System.Drawing.Size(190, 40);
            this.Logout.TabIndex = 7;
            this.Logout.Text = "Logout";
            this.Logout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(25, 290);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(190, 40);
            this.label1.TabIndex = 5;
            this.label1.Text = "My Progress";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblResults
            // 
            this.lblResults.BackColor = System.Drawing.Color.Transparent;
            this.lblResults.Font = new System.Drawing.Font("Century Gothic", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResults.ForeColor = System.Drawing.Color.White;
            this.lblResults.Location = new System.Drawing.Point(25, 240);
            this.lblResults.Name = "lblResults";
            this.lblResults.Size = new System.Drawing.Size(190, 40);
            this.lblResults.TabIndex = 4;
            this.lblResults.Text = "My Results";
            this.lblResults.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(68)))), ((int)(((byte)(108)))));
            this.label2.Font = new System.Drawing.Font("Century Gothic", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(25, 190);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(190, 40);
            this.label2.TabIndex = 3;
            this.label2.Text = "Take Quiz";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDashboard
            // 
            this.lblDashboard.BackColor = System.Drawing.Color.Transparent;
            this.lblDashboard.Font = new System.Drawing.Font("Century Gothic", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashboard.ForeColor = System.Drawing.Color.White;
            this.lblDashboard.Location = new System.Drawing.Point(25, 140);
            this.lblDashboard.Name = "lblDashboard";
            this.lblDashboard.Size = new System.Drawing.Size(190, 40);
            this.lblDashboard.TabIndex = 2;
            this.lblDashboard.Text = "Dashboard";
            this.lblDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAppName
            // 
            this.lblAppName.BackColor = System.Drawing.Color.Transparent;
            this.lblAppName.Font = new System.Drawing.Font("Century Gothic", 10.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppName.ForeColor = System.Drawing.Color.White;
            this.lblAppName.Location = new System.Drawing.Point(25, 30);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(210, 75);
            this.lblAppName.TabIndex = 1;
            this.lblAppName.Text = "Quiz Management ";
            this.lblAppName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TakeQuizForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 30F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(1376, 750);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlMain);
            this.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "TakeQuizForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Take Quiz";
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlNavigation.ResumeLayout(false);
            this.pnlNavigation.PerformLayout();
            this.pnlQuestion.ResumeLayout(false);
            this.pnlQuestion.PerformLayout();
            this.pnlQuizInfo.ResumeLayout(false);
            this.pnlQuizInfo.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblTakeQuiz;
        private System.Windows.Forms.Panel pnlQuizInfo;
        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.Label lblQuestionCount;
        private System.Windows.Forms.Label lblQuizName;
        private System.Windows.Forms.Panel pnlQuestion;
        private System.Windows.Forms.Label lblQuestionText;
        private System.Windows.Forms.Label lblQuestionNumber;
        private System.Windows.Forms.RadioButton rdoOptionD;
        private System.Windows.Forms.RadioButton rdoOptionC;
        private System.Windows.Forms.RadioButton rdoOptionB;
        private System.Windows.Forms.Panel pnlNavigation;
        private System.Windows.Forms.Button btnSubmitQuiz;
        private System.Windows.Forms.Button btnNextQuestion;
        private System.Windows.Forms.Button btnPreviousQuestion;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.Button btnBackDashboard;
        private System.Windows.Forms.RadioButton rdoOptionA;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label Logout;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblResults;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblDashboard;
        private System.Windows.Forms.Label lblAppName;
    }
}