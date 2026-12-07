namespace QuizManagementSystem
{
    partial class ManageQuizzesForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.lblPageNumber = new System.Windows.Forms.Label();
            this.pnlQuizRow4 = new System.Windows.Forms.Panel();
            this.lblActions4 = new System.Windows.Forms.Label();
            this.lblStatus4 = new System.Windows.Forms.Label();
            this.lblDuration4 = new System.Windows.Forms.Label();
            this.lblQuestions4 = new System.Windows.Forms.Label();
            this.lblSubject4 = new System.Windows.Forms.Label();
            this.lblQuizeName4 = new System.Windows.Forms.Label();
            this.pnlQuizRow3 = new System.Windows.Forms.Panel();
            this.lblActions3 = new System.Windows.Forms.Label();
            this.lblStatus3 = new System.Windows.Forms.Label();
            this.lblDuration3 = new System.Windows.Forms.Label();
            this.lblQuestions3 = new System.Windows.Forms.Label();
            this.lblSubject3 = new System.Windows.Forms.Label();
            this.lblQuizeName3 = new System.Windows.Forms.Label();
            this.pnlQuizRow2 = new System.Windows.Forms.Panel();
            this.lblActions = new System.Windows.Forms.Label();
            this.lblStatus2 = new System.Windows.Forms.Label();
            this.lblDuration2 = new System.Windows.Forms.Label();
            this.lblQuestion2 = new System.Windows.Forms.Label();
            this.lblSubject2 = new System.Windows.Forms.Label();
            this.lblQuizeName2 = new System.Windows.Forms.Label();
            this.pnlQuizRow1 = new System.Windows.Forms.Panel();
            this.lblActions1 = new System.Windows.Forms.Label();
            this.lblStatus1 = new System.Windows.Forms.Label();
            this.lblDuration1 = new System.Windows.Forms.Label();
            this.lblQuestions1 = new System.Windows.Forms.Label();
            this.lblSubject1 = new System.Windows.Forms.Label();
            this.lblQuizName1 = new System.Windows.Forms.Label();
            this.dgvQuizzes = new System.Windows.Forms.DataGridView();
            this.colQuizName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubject = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuestions = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDuration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActions = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSearchIcon = new System.Windows.Forms.Label();
            this.txtSearchQuiz = new System.Windows.Forms.TextBox();
            this.btnCreateQuiz = new System.Windows.Forms.Button();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblManageQuizzes = new System.Windows.Forms.Label();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblTeachersPortal = new System.Windows.Forms.Label();
            this.Logout = new System.Windows.Forms.Label();
            this.lblManageQuestions = new System.Windows.Forms.Label();
            this.lblManageQuizzes1 = new System.Windows.Forms.Label();
            this.lblDashboard = new System.Windows.Forms.Label();
            this.lblAppName = new System.Windows.Forms.Label();
            this.pnlMain.SuspendLayout();
            this.pnlQuizRow4.SuspendLayout();
            this.pnlQuizRow3.SuspendLayout();
            this.pnlQuizRow2.SuspendLayout();
            this.pnlQuizRow1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuizzes)).BeginInit();
            this.pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(247)))));
            this.pnlMain.Controls.Add(this.btnNext);
            this.pnlMain.Controls.Add(this.btnPrevious);
            this.pnlMain.Controls.Add(this.lblPageNumber);
            this.pnlMain.Controls.Add(this.pnlQuizRow4);
            this.pnlMain.Controls.Add(this.pnlQuizRow3);
            this.pnlMain.Controls.Add(this.pnlQuizRow2);
            this.pnlMain.Controls.Add(this.pnlQuizRow1);
            this.pnlMain.Controls.Add(this.dgvQuizzes);
            this.pnlMain.Controls.Add(this.lblSearchIcon);
            this.pnlMain.Controls.Add(this.txtSearchQuiz);
            this.pnlMain.Controls.Add(this.btnCreateQuiz);
            this.pnlMain.Controls.Add(this.lblSubtitle);
            this.pnlMain.Controls.Add(this.lblManageQuizzes);
            this.pnlMain.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(247)))));
            this.pnlMain.Location = new System.Drawing.Point(219, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1169, 788);
            this.pnlMain.TabIndex = 0;
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.btnNext.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(70)))), ((int)(((byte)(110)))));
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(1025, 635);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(110, 35);
            this.btnNext.TabIndex = 12;
            this.btnNext.Text = "Next › ";
            this.btnNext.UseVisualStyleBackColor = false;
            // 
            // btnPrevious
            // 
            this.btnPrevious.FlatAppearance.BorderSize = 0;
            this.btnPrevious.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.btnPrevious.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(70)))), ((int)(((byte)(110)))));
            this.btnPrevious.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrevious.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.btnPrevious.Location = new System.Drawing.Point(822, 632);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(142, 35);
            this.btnPrevious.TabIndex = 11;
            this.btnPrevious.Text = "‹ Previous";
            this.btnPrevious.UseVisualStyleBackColor = false;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // lblPageNumber
            // 
            this.lblPageNumber.AutoSize = true;
            this.lblPageNumber.BackColor = System.Drawing.Color.Transparent;
            this.lblPageNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(130)))), ((int)(((byte)(145)))));
            this.lblPageNumber.Location = new System.Drawing.Point(970, 637);
            this.lblPageNumber.Name = "lblPageNumber";
            this.lblPageNumber.Size = new System.Drawing.Size(49, 30);
            this.lblPageNumber.TabIndex = 10;
            this.lblPageNumber.Text = "1/1";
            // 
            // pnlQuizRow4
            // 
            this.pnlQuizRow4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.pnlQuizRow4.Controls.Add(this.lblActions4);
            this.pnlQuizRow4.Controls.Add(this.lblStatus4);
            this.pnlQuizRow4.Controls.Add(this.lblDuration4);
            this.pnlQuizRow4.Controls.Add(this.lblQuestions4);
            this.pnlQuizRow4.Controls.Add(this.lblSubject4);
            this.pnlQuizRow4.Controls.Add(this.lblQuizeName4);
            this.pnlQuizRow4.Location = new System.Drawing.Point(76, 485);
            this.pnlQuizRow4.Name = "pnlQuizRow4";
            this.pnlQuizRow4.Size = new System.Drawing.Size(1042, 75);
            this.pnlQuizRow4.TabIndex = 9;
            // 
            // lblActions4
            // 
            this.lblActions4.BackColor = System.Drawing.Color.Transparent;
            this.lblActions4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblActions4.Location = new System.Drawing.Point(867, 20);
            this.lblActions4.Name = "lblActions4";
            this.lblActions4.Size = new System.Drawing.Size(166, 35);
            this.lblActions4.TabIndex = 5;
            this.lblActions4.Text = "Edit | Delete";
            this.lblActions4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus4
            // 
            this.lblStatus4.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(80)))));
            this.lblStatus4.Location = new System.Drawing.Point(719, 20);
            this.lblStatus4.Name = "lblStatus4";
            this.lblStatus4.Size = new System.Drawing.Size(157, 35);
            this.lblStatus4.TabIndex = 4;
            this.lblStatus4.Text = "Completed";
            this.lblStatus4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDuration4
            // 
            this.lblDuration4.BackColor = System.Drawing.Color.Transparent;
            this.lblDuration4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblDuration4.Location = new System.Drawing.Point(548, 20);
            this.lblDuration4.Name = "lblDuration4";
            this.lblDuration4.Size = new System.Drawing.Size(110, 35);
            this.lblDuration4.TabIndex = 3;
            this.lblDuration4.Text = "45 min";
            this.lblDuration4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblQuestions4
            // 
            this.lblQuestions4.BackColor = System.Drawing.Color.Transparent;
            this.lblQuestions4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblQuestions4.Location = new System.Drawing.Point(375, 20);
            this.lblQuestions4.Name = "lblQuestions4";
            this.lblQuestions4.Size = new System.Drawing.Size(100, 35);
            this.lblQuestions4.TabIndex = 2;
            this.lblQuestions4.Text = "30";
            this.lblQuestions4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubject4
            // 
            this.lblSubject4.BackColor = System.Drawing.Color.Transparent;
            this.lblSubject4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblSubject4.Location = new System.Drawing.Point(190, 2);
            this.lblSubject4.Name = "lblSubject4";
            this.lblSubject4.Size = new System.Drawing.Size(205, 70);
            this.lblSubject4.TabIndex = 1;
            this.lblSubject4.Text = "Software\r\nEngineering\r\n";
            this.lblSubject4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblQuizeName4
            // 
            this.lblQuizeName4.BackColor = System.Drawing.Color.Transparent;
            this.lblQuizeName4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblQuizeName4.Location = new System.Drawing.Point(5, 2);
            this.lblQuizeName4.Name = "lblQuizeName4";
            this.lblQuizeName4.Size = new System.Drawing.Size(190, 70);
            this.lblQuizeName4.TabIndex = 0;
            this.lblQuizeName4.Text = "Software\r\nEngineering\r\n";
            this.lblQuizeName4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlQuizRow3
            // 
            this.pnlQuizRow3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.pnlQuizRow3.Controls.Add(this.lblActions3);
            this.pnlQuizRow3.Controls.Add(this.lblStatus3);
            this.pnlQuizRow3.Controls.Add(this.lblDuration3);
            this.pnlQuizRow3.Controls.Add(this.lblQuestions3);
            this.pnlQuizRow3.Controls.Add(this.lblSubject3);
            this.pnlQuizRow3.Controls.Add(this.lblQuizeName3);
            this.pnlQuizRow3.Location = new System.Drawing.Point(76, 410);
            this.pnlQuizRow3.Name = "pnlQuizRow3";
            this.pnlQuizRow3.Size = new System.Drawing.Size(1042, 75);
            this.pnlQuizRow3.TabIndex = 8;
            // 
            // lblActions3
            // 
            this.lblActions3.BackColor = System.Drawing.Color.Transparent;
            this.lblActions3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblActions3.Location = new System.Drawing.Point(867, 20);
            this.lblActions3.Name = "lblActions3";
            this.lblActions3.Size = new System.Drawing.Size(166, 35);
            this.lblActions3.TabIndex = 5;
            this.lblActions3.Text = "Edit | Delete";
            this.lblActions3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus3
            // 
            this.lblStatus3.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(80)))));
            this.lblStatus3.Location = new System.Drawing.Point(719, 20);
            this.lblStatus3.Name = "lblStatus3";
            this.lblStatus3.Size = new System.Drawing.Size(157, 35);
            this.lblStatus3.TabIndex = 4;
            this.lblStatus3.Text = "Completed";
            this.lblStatus3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDuration3
            // 
            this.lblDuration3.BackColor = System.Drawing.Color.Transparent;
            this.lblDuration3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblDuration3.Location = new System.Drawing.Point(548, 20);
            this.lblDuration3.Name = "lblDuration3";
            this.lblDuration3.Size = new System.Drawing.Size(110, 35);
            this.lblDuration3.TabIndex = 3;
            this.lblDuration3.Text = "40 min";
            this.lblDuration3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblQuestions3
            // 
            this.lblQuestions3.BackColor = System.Drawing.Color.Transparent;
            this.lblQuestions3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblQuestions3.Location = new System.Drawing.Point(375, 20);
            this.lblQuestions3.Name = "lblQuestions3";
            this.lblQuestions3.Size = new System.Drawing.Size(100, 35);
            this.lblQuestions3.TabIndex = 2;
            this.lblQuestions3.Text = "25";
            this.lblQuestions3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubject3
            // 
            this.lblSubject3.BackColor = System.Drawing.Color.Transparent;
            this.lblSubject3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblSubject3.Location = new System.Drawing.Point(190, 2);
            this.lblSubject3.Name = "lblSubject3";
            this.lblSubject3.Size = new System.Drawing.Size(205, 70);
            this.lblSubject3.TabIndex = 1;
            this.lblSubject3.Text = "Web\r\nTechnologies";
            this.lblSubject3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblQuizeName3
            // 
            this.lblQuizeName3.BackColor = System.Drawing.Color.Transparent;
            this.lblQuizeName3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblQuizeName3.Location = new System.Drawing.Point(5, 2);
            this.lblQuizeName3.Name = "lblQuizeName3";
            this.lblQuizeName3.Size = new System.Drawing.Size(190, 70);
            this.lblQuizeName3.TabIndex = 0;
            this.lblQuizeName3.Text = "Web\r\nDevelopment";
            this.lblQuizeName3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlQuizRow2
            // 
            this.pnlQuizRow2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.pnlQuizRow2.Controls.Add(this.lblActions);
            this.pnlQuizRow2.Controls.Add(this.lblStatus2);
            this.pnlQuizRow2.Controls.Add(this.lblDuration2);
            this.pnlQuizRow2.Controls.Add(this.lblQuestion2);
            this.pnlQuizRow2.Controls.Add(this.lblSubject2);
            this.pnlQuizRow2.Controls.Add(this.lblQuizeName2);
            this.pnlQuizRow2.Location = new System.Drawing.Point(76, 335);
            this.pnlQuizRow2.Name = "pnlQuizRow2";
            this.pnlQuizRow2.Size = new System.Drawing.Size(1042, 75);
            this.pnlQuizRow2.TabIndex = 7;
            // 
            // lblActions
            // 
            this.lblActions.BackColor = System.Drawing.Color.Transparent;
            this.lblActions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblActions.Location = new System.Drawing.Point(867, 20);
            this.lblActions.Name = "lblActions";
            this.lblActions.Size = new System.Drawing.Size(166, 35);
            this.lblActions.TabIndex = 5;
            this.lblActions.Text = "Edit | Delete";
            this.lblActions.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus2
            // 
            this.lblStatus2.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(145)))), ((int)(((byte)(40)))));
            this.lblStatus2.Location = new System.Drawing.Point(719, 20);
            this.lblStatus2.Name = "lblStatus2";
            this.lblStatus2.Size = new System.Drawing.Size(100, 35);
            this.lblStatus2.TabIndex = 4;
            this.lblStatus2.Text = "Active";
            this.lblStatus2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDuration2
            // 
            this.lblDuration2.BackColor = System.Drawing.Color.Transparent;
            this.lblDuration2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblDuration2.Location = new System.Drawing.Point(548, 20);
            this.lblDuration2.Name = "lblDuration2";
            this.lblDuration2.Size = new System.Drawing.Size(110, 35);
            this.lblDuration2.TabIndex = 3;
            this.lblDuration2.Text = "20 min";
            this.lblDuration2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblQuestion2
            // 
            this.lblQuestion2.BackColor = System.Drawing.Color.Transparent;
            this.lblQuestion2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblQuestion2.Location = new System.Drawing.Point(375, 20);
            this.lblQuestion2.Name = "lblQuestion2";
            this.lblQuestion2.Size = new System.Drawing.Size(100, 35);
            this.lblQuestion2.TabIndex = 2;
            this.lblQuestion2.Text = "15";
            this.lblQuestion2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubject2
            // 
            this.lblSubject2.BackColor = System.Drawing.Color.Transparent;
            this.lblSubject2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblSubject2.Location = new System.Drawing.Point(190, 2);
            this.lblSubject2.Name = "lblSubject2";
            this.lblSubject2.Size = new System.Drawing.Size(205, 70);
            this.lblSubject2.TabIndex = 1;
            this.lblSubject2.Text = "Databases";
            this.lblSubject2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblQuizeName2
            // 
            this.lblQuizeName2.BackColor = System.Drawing.Color.Transparent;
            this.lblQuizeName2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblQuizeName2.Location = new System.Drawing.Point(5, 2);
            this.lblQuizeName2.Name = "lblQuizeName2";
            this.lblQuizeName2.Size = new System.Drawing.Size(190, 70);
            this.lblQuizeName2.TabIndex = 0;
            this.lblQuizeName2.Text = "Database\r\nFundamentals";
            this.lblQuizeName2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlQuizRow1
            // 
            this.pnlQuizRow1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.pnlQuizRow1.Controls.Add(this.lblActions1);
            this.pnlQuizRow1.Controls.Add(this.lblStatus1);
            this.pnlQuizRow1.Controls.Add(this.lblDuration1);
            this.pnlQuizRow1.Controls.Add(this.lblQuestions1);
            this.pnlQuizRow1.Controls.Add(this.lblSubject1);
            this.pnlQuizRow1.Controls.Add(this.lblQuizName1);
            this.pnlQuizRow1.Location = new System.Drawing.Point(76, 260);
            this.pnlQuizRow1.Name = "pnlQuizRow1";
            this.pnlQuizRow1.Size = new System.Drawing.Size(1042, 75);
            this.pnlQuizRow1.TabIndex = 6;
            // 
            // lblActions1
            // 
            this.lblActions1.BackColor = System.Drawing.Color.Transparent;
            this.lblActions1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblActions1.Location = new System.Drawing.Point(867, 20);
            this.lblActions1.Name = "lblActions1";
            this.lblActions1.Size = new System.Drawing.Size(172, 35);
            this.lblActions1.TabIndex = 5;
            this.lblActions1.Text = "Edit | Delete";
            this.lblActions1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus1
            // 
            this.lblStatus1.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(145)))), ((int)(((byte)(40)))));
            this.lblStatus1.Location = new System.Drawing.Point(719, 20);
            this.lblStatus1.Name = "lblStatus1";
            this.lblStatus1.Size = new System.Drawing.Size(100, 35);
            this.lblStatus1.TabIndex = 4;
            this.lblStatus1.Text = "Active";
            this.lblStatus1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDuration1
            // 
            this.lblDuration1.BackColor = System.Drawing.Color.Transparent;
            this.lblDuration1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblDuration1.Location = new System.Drawing.Point(548, 20);
            this.lblDuration1.Name = "lblDuration1";
            this.lblDuration1.Size = new System.Drawing.Size(110, 35);
            this.lblDuration1.TabIndex = 3;
            this.lblDuration1.Text = "30 min";
            this.lblDuration1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDuration1.Click += new System.EventHandler(this.label4_Click);
            // 
            // lblQuestions1
            // 
            this.lblQuestions1.BackColor = System.Drawing.Color.Transparent;
            this.lblQuestions1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblQuestions1.Location = new System.Drawing.Point(375, 20);
            this.lblQuestions1.Name = "lblQuestions1";
            this.lblQuestions1.Size = new System.Drawing.Size(100, 35);
            this.lblQuestions1.TabIndex = 2;
            this.lblQuestions1.Text = "20";
            this.lblQuestions1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblQuestions1.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblSubject1
            // 
            this.lblSubject1.BackColor = System.Drawing.Color.Transparent;
            this.lblSubject1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblSubject1.Location = new System.Drawing.Point(190, 2);
            this.lblSubject1.Name = "lblSubject1";
            this.lblSubject1.Size = new System.Drawing.Size(205, 70);
            this.lblSubject1.TabIndex = 1;
            this.lblSubject1.Text = "Computer\r\nScience\r\n";
            this.lblSubject1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblQuizName1
            // 
            this.lblQuizName1.BackColor = System.Drawing.Color.Transparent;
            this.lblQuizName1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblQuizName1.Location = new System.Drawing.Point(5, 2);
            this.lblQuizName1.Name = "lblQuizName1";
            this.lblQuizName1.Size = new System.Drawing.Size(190, 70);
            this.lblQuizName1.TabIndex = 0;
            this.lblQuizName1.Text = "Programming \r\nBasics\r\n";
            this.lblQuizName1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvQuizzes
            // 
            this.dgvQuizzes.AllowUserToAddRows = false;
            this.dgvQuizzes.AllowUserToDeleteRows = false;
            this.dgvQuizzes.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.dgvQuizzes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvQuizzes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvQuizzes.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(247)))));
            this.dgvQuizzes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvQuizzes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvQuizzes.ColumnHeadersHeight = 40;
            this.dgvQuizzes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvQuizzes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colQuizName,
            this.colSubject,
            this.colQuestions,
            this.colDuration,
            this.colStatus,
            this.colActions});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(245)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvQuizzes.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvQuizzes.EnableHeadersVisualStyles = false;
            this.dgvQuizzes.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.dgvQuizzes.Location = new System.Drawing.Point(76, 220);
            this.dgvQuizzes.Name = "dgvQuizzes";
            this.dgvQuizzes.ReadOnly = true;
            this.dgvQuizzes.RowHeadersVisible = false;
            this.dgvQuizzes.RowHeadersWidth = 82;
            this.dgvQuizzes.RowTemplate.Height = 33;
            this.dgvQuizzes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvQuizzes.Size = new System.Drawing.Size(1042, 450);
            this.dgvQuizzes.TabIndex = 5;
            this.dgvQuizzes.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvQuizzes_CellContentClick);
            // 
            // colQuizName
            // 
            this.colQuizName.HeaderText = "Quiz Name";
            this.colQuizName.MinimumWidth = 10;
            this.colQuizName.Name = "colQuizName";
            this.colQuizName.ReadOnly = true;
            // 
            // colSubject
            // 
            this.colSubject.HeaderText = "Subject";
            this.colSubject.MinimumWidth = 10;
            this.colSubject.Name = "colSubject";
            this.colSubject.ReadOnly = true;
            // 
            // colQuestions
            // 
            this.colQuestions.HeaderText = "Questions";
            this.colQuestions.MinimumWidth = 10;
            this.colQuestions.Name = "colQuestions";
            this.colQuestions.ReadOnly = true;
            // 
            // colDuration
            // 
            this.colDuration.HeaderText = "Duration";
            this.colDuration.MinimumWidth = 10;
            this.colDuration.Name = "colDuration";
            this.colDuration.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 10;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // colActions
            // 
            this.colActions.HeaderText = "Actions";
            this.colActions.MinimumWidth = 10;
            this.colActions.Name = "colActions";
            this.colActions.ReadOnly = true;
            // 
            // lblSearchIcon
            // 
            this.lblSearchIcon.AutoSize = true;
            this.lblSearchIcon.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchIcon.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblSearchIcon.Location = new System.Drawing.Point(426, 152);
            this.lblSearchIcon.Name = "lblSearchIcon";
            this.lblSearchIcon.Size = new System.Drawing.Size(45, 38);
            this.lblSearchIcon.TabIndex = 4;
            this.lblSearchIcon.Text = "⌕ ";
            // 
            // txtSearchQuiz
            // 
            this.txtSearchQuiz.Font = new System.Drawing.Font("Century Gothic", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchQuiz.Location = new System.Drawing.Point(70, 152);
            this.txtSearchQuiz.Name = "txtSearchQuiz";
            this.txtSearchQuiz.Size = new System.Drawing.Size(350, 41);
            this.txtSearchQuiz.TabIndex = 3;
            // 
            // btnCreateQuiz
            // 
            this.btnCreateQuiz.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.btnCreateQuiz.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateQuiz.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateQuiz.ForeColor = System.Drawing.Color.White;
            this.btnCreateQuiz.Location = new System.Drawing.Point(878, 30);
            this.btnCreateQuiz.Name = "btnCreateQuiz";
            this.btnCreateQuiz.Size = new System.Drawing.Size(240, 42);
            this.btnCreateQuiz.TabIndex = 2;
            this.btnCreateQuiz.Text = "+ Create New Quiz";
            this.btnCreateQuiz.UseVisualStyleBackColor = false;
            this.btnCreateQuiz.Click += new System.EventHandler(this.btnCreateQuiz_Click);
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Century Gothic", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(130)))), ((int)(((byte)(145)))));
            this.lblSubtitle.Location = new System.Drawing.Point(64, 98);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(578, 33);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Create, manage and organize your quizzes";
            // 
            // lblManageQuizzes
            // 
            this.lblManageQuizzes.AutoSize = true;
            this.lblManageQuizzes.BackColor = System.Drawing.Color.Transparent;
            this.lblManageQuizzes.Font = new System.Drawing.Font("Century Gothic", 22.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblManageQuizzes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.lblManageQuizzes.Location = new System.Drawing.Point(58, 30);
            this.lblManageQuizzes.Name = "lblManageQuizzes";
            this.lblManageQuizzes.Size = new System.Drawing.Size(506, 68);
            this.lblManageQuizzes.TabIndex = 0;
            this.lblManageQuizzes.Text = "Manage Quizzes";
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(52)))), ((int)(((byte)(91)))));
            this.pnlSidebar.Controls.Add(this.pictureBox1);
            this.pnlSidebar.Controls.Add(this.lblTeachersPortal);
            this.pnlSidebar.Controls.Add(this.Logout);
            this.pnlSidebar.Controls.Add(this.lblManageQuestions);
            this.pnlSidebar.Controls.Add(this.lblManageQuizzes1);
            this.pnlSidebar.Controls.Add(this.lblDashboard);
            this.pnlSidebar.Controls.Add(this.lblAppName);
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(271, 750);
            this.pnlSidebar.TabIndex = 3;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = global::QuizManagementSystem.Properties.Resources.b7f68308_639e_488e_bc0f_08561a5dcddb_removebg_preview__2_;
            this.pictureBox1.Location = new System.Drawing.Point(188, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(56, 60);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 13;
            this.pictureBox1.TabStop = false;
            // 
            // lblTeachersPortal
            // 
            this.lblTeachersPortal.BackColor = System.Drawing.Color.Transparent;
            this.lblTeachersPortal.Font = new System.Drawing.Font("Century Gothic", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTeachersPortal.ForeColor = System.Drawing.Color.White;
            this.lblTeachersPortal.Location = new System.Drawing.Point(12, 20);
            this.lblTeachersPortal.Name = "lblTeachersPortal";
            this.lblTeachersPortal.Size = new System.Drawing.Size(215, 32);
            this.lblTeachersPortal.TabIndex = 13;
            this.lblTeachersPortal.Text = "TEACHER PORTAL";
            this.lblTeachersPortal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            // lblManageQuestions
            // 
            this.lblManageQuestions.BackColor = System.Drawing.Color.Transparent;
            this.lblManageQuestions.Font = new System.Drawing.Font("Century Gothic", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblManageQuestions.ForeColor = System.Drawing.Color.White;
            this.lblManageQuestions.Location = new System.Drawing.Point(11, 310);
            this.lblManageQuestions.Name = "lblManageQuestions";
            this.lblManageQuestions.Size = new System.Drawing.Size(269, 40);
            this.lblManageQuestions.TabIndex = 4;
            this.lblManageQuestions.Text = "Manage Questions";
            this.lblManageQuestions.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblManageQuizzes1
            // 
            this.lblManageQuizzes1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(68)))), ((int)(((byte)(108)))));
            this.lblManageQuizzes1.Font = new System.Drawing.Font("Century Gothic", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblManageQuizzes1.ForeColor = System.Drawing.Color.White;
            this.lblManageQuizzes1.Location = new System.Drawing.Point(12, 248);
            this.lblManageQuizzes1.Name = "lblManageQuizzes1";
            this.lblManageQuizzes1.Size = new System.Drawing.Size(242, 40);
            this.lblManageQuizzes1.TabIndex = 3;
            this.lblManageQuizzes1.Text = "Manage Quizzes";
            this.lblManageQuizzes1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDashboard
            // 
            this.lblDashboard.BackColor = System.Drawing.Color.Transparent;
            this.lblDashboard.Font = new System.Drawing.Font("Century Gothic", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashboard.ForeColor = System.Drawing.Color.White;
            this.lblDashboard.Location = new System.Drawing.Point(11, 190);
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
            this.lblAppName.Location = new System.Drawing.Point(12, 77);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(210, 75);
            this.lblAppName.TabIndex = 1;
            this.lblAppName.Text = "Quiz Management ";
            this.lblAppName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAppName.Click += new System.EventHandler(this.lblAppName_Click);
            // 
            // ManageQuizzesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 30F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1376, 750);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlMain);
            this.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ManageQuizzesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage Quizzes";
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlQuizRow4.ResumeLayout(false);
            this.pnlQuizRow3.ResumeLayout(false);
            this.pnlQuizRow2.ResumeLayout(false);
            this.pnlQuizRow1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuizzes)).EndInit();
            this.pnlSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Label lblManageQuizzes;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnCreateQuiz;
        private System.Windows.Forms.Label lblSearchIcon;
        private System.Windows.Forms.TextBox txtSearchQuiz;
        private System.Windows.Forms.DataGridView dgvQuizzes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuizName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubject;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuestions;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDuration;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActions;
        private System.Windows.Forms.Panel pnlQuizRow1;
        private System.Windows.Forms.Label lblActions1;
        private System.Windows.Forms.Label lblStatus1;
        private System.Windows.Forms.Label lblDuration1;
        private System.Windows.Forms.Label lblQuestions1;
        private System.Windows.Forms.Label lblSubject1;
        private System.Windows.Forms.Label lblQuizName1;
        private System.Windows.Forms.Panel pnlQuizRow2;
        private System.Windows.Forms.Label lblActions;
        private System.Windows.Forms.Label lblStatus2;
        private System.Windows.Forms.Label lblDuration2;
        private System.Windows.Forms.Label lblQuestion2;
        private System.Windows.Forms.Label lblSubject2;
        private System.Windows.Forms.Label lblQuizeName2;
        private System.Windows.Forms.Panel pnlQuizRow3;
        private System.Windows.Forms.Label lblActions3;
        private System.Windows.Forms.Label lblStatus3;
        private System.Windows.Forms.Label lblDuration3;
        private System.Windows.Forms.Label lblQuestions3;
        private System.Windows.Forms.Label lblSubject3;
        private System.Windows.Forms.Label lblQuizeName3;
        private System.Windows.Forms.Panel pnlQuizRow4;
        private System.Windows.Forms.Label lblActions4;
        private System.Windows.Forms.Label lblStatus4;
        private System.Windows.Forms.Label lblDuration4;
        private System.Windows.Forms.Label lblQuestions4;
        private System.Windows.Forms.Label lblSubject4;
        private System.Windows.Forms.Label lblQuizeName4;
        private System.Windows.Forms.Label lblPageNumber;
        private System.Windows.Forms.Button btnPrevious;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label Logout;
        private System.Windows.Forms.Label lblManageQuestions;
        private System.Windows.Forms.Label lblManageQuizzes1;
        private System.Windows.Forms.Label lblDashboard;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblTeachersPortal;
    }
}