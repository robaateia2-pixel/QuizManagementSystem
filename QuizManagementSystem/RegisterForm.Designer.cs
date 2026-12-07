namespace QuizManagementSystem
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlLeft = new QuizManagementSystem.BrandPanel();
            this.picEducation = new System.Windows.Forms.PictureBox();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.pnlCard = new QuizManagementSystem.CardPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblRegisterTitle = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.fieldFullName = new QuizManagementSystem.RoundedField();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.fieldEmail = new QuizManagementSystem.RoundedField();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.fieldPassword = new QuizManagementSystem.RoundedField();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.eyePassword = new QuizManagementSystem.EyeToggle();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.fieldConfirm = new QuizManagementSystem.RoundedField();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.eyeConfirm = new QuizManagementSystem.EyeToggle();
            this.lblMessage = new System.Windows.Forms.Label();
            this.btnRegister = new QuizManagementSystem.LoadingButton();
            this.lblLoginLink = new System.Windows.Forms.Label();
            this.pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picEducation)).BeginInit();
            this.pnlCard.SuspendLayout();
            this.fieldFullName.SuspendLayout();
            this.fieldEmail.SuspendLayout();
            this.fieldPassword.SuspendLayout();
            this.fieldConfirm.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLeft
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.pnlLeft.Controls.Add(this.picEducation);
            this.pnlLeft.Controls.Add(this.lblSubtitle);
            this.pnlLeft.Controls.Add(this.lblWelcome);
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(440, 800);
            this.pnlLeft.TabIndex = 1;
            // 
            // picEducation
            // 
            this.picEducation.BackColor = System.Drawing.Color.Transparent;
            this.picEducation.Image = global::QuizManagementSystem.Properties.Resources.website_picture;
            this.picEducation.Location = new System.Drawing.Point(50, 450);
            this.picEducation.Name = "picEducation";
            this.picEducation.Size = new System.Drawing.Size(340, 290);
            this.picEducation.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picEducation.TabIndex = 2;
            this.picEducation.TabStop = false;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = false;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(214, 224, 242);
            this.lblSubtitle.Location = new System.Drawing.Point(36, 316);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(370, 90);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Create your account and start building quizzes.";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = false;
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.Font = new System.Drawing.Font("Century Gothic", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(30, 240);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(390, 66);
            this.lblWelcome.TabIndex = 2;
            this.lblWelcome.Text = "JOIN US TODAY";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.FromArgb(250, 250, 247);
            this.pnlCard.Controls.Add(this.lblTitle);
            this.pnlCard.Controls.Add(this.lblRegisterTitle);
            this.pnlCard.Controls.Add(this.lblHint);
            this.pnlCard.Controls.Add(this.lblFullName);
            this.pnlCard.Controls.Add(this.fieldFullName);
            this.pnlCard.Controls.Add(this.lblEmail);
            this.pnlCard.Controls.Add(this.fieldEmail);
            this.pnlCard.Controls.Add(this.lblPassword);
            this.pnlCard.Controls.Add(this.fieldPassword);
            this.pnlCard.Controls.Add(this.lblConfirmPassword);
            this.pnlCard.Controls.Add(this.fieldConfirm);
            this.pnlCard.Controls.Add(this.lblMessage);
            this.pnlCard.Controls.Add(this.btnRegister);
            this.pnlCard.Controls.Add(this.lblLoginLink);
            this.pnlCard.Location = new System.Drawing.Point(470, 20);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Radius = 24;
            this.pnlCard.ShadowSize = 12;
            this.pnlCard.Size = new System.Drawing.Size(1010, 760);
            this.pnlCard.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.BackColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Century Gothic", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(110, 120, 140);
            this.lblTitle.Location = new System.Drawing.Point(95, 44);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(820, 30);
            this.lblTitle.TabIndex = 20;
            this.lblTitle.Text = "Quiz Management System";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRegisterTitle
            // 
            this.lblRegisterTitle.AutoSize = false;
            this.lblRegisterTitle.BackColor = System.Drawing.Color.White;
            this.lblRegisterTitle.Font = new System.Drawing.Font("Century Gothic", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegisterTitle.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.lblRegisterTitle.Location = new System.Drawing.Point(95, 74);
            this.lblRegisterTitle.Name = "lblRegisterTitle";
            this.lblRegisterTitle.Size = new System.Drawing.Size(820, 80);
            this.lblRegisterTitle.TabIndex = 21;
            this.lblRegisterTitle.Text = "Create your account";
            this.lblRegisterTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = false;
            this.lblHint.BackColor = System.Drawing.Color.White;
            this.lblHint.Font = new System.Drawing.Font("Century Gothic", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(110, 120, 140);
            this.lblHint.Location = new System.Drawing.Point(95, 156);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(820, 38);
            this.lblHint.TabIndex = 22;
            this.lblHint.Text = "Fill in your details to get started.";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = false;
            this.lblFullName.BackColor = System.Drawing.Color.White;
            this.lblFullName.Font = new System.Drawing.Font("Century Gothic", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.lblFullName.Location = new System.Drawing.Point(95, 214);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(820, 30);
            this.lblFullName.TabIndex = 1;
            this.lblFullName.Text = "Full Name";
            this.lblFullName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // fieldFullName
            // 
            this.fieldFullName.BackColor = System.Drawing.Color.White;
            this.fieldFullName.Controls.Add(this.txtFullName);
            this.fieldFullName.Location = new System.Drawing.Point(95, 244);
            this.fieldFullName.Name = "fieldFullName";
            this.fieldFullName.Radius = 16;
            this.fieldFullName.Size = new System.Drawing.Size(820, 68);
            this.fieldFullName.TabIndex = 2;
            // 
            // txtFullName
            // 
            this.txtFullName.BackColor = System.Drawing.Color.FromArgb(245, 247, 252);
            this.txtFullName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFullName.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFullName.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.txtFullName.Location = new System.Drawing.Point(28, 17);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(764, 34);
            this.txtFullName.TabIndex = 0;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = false;
            this.lblEmail.BackColor = System.Drawing.Color.White;
            this.lblEmail.Font = new System.Drawing.Font("Century Gothic", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.lblEmail.Location = new System.Drawing.Point(95, 326);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(820, 30);
            this.lblEmail.TabIndex = 3;
            this.lblEmail.Text = "Email Address";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // fieldEmail
            // 
            this.fieldEmail.BackColor = System.Drawing.Color.White;
            this.fieldEmail.Controls.Add(this.txtEmail);
            this.fieldEmail.Location = new System.Drawing.Point(95, 356);
            this.fieldEmail.Name = "fieldEmail";
            this.fieldEmail.Radius = 16;
            this.fieldEmail.Size = new System.Drawing.Size(820, 68);
            this.fieldEmail.TabIndex = 4;
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.FromArgb(245, 247, 252);
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.txtEmail.Location = new System.Drawing.Point(28, 17);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(764, 34);
            this.txtEmail.TabIndex = 0;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = false;
            this.lblPassword.BackColor = System.Drawing.Color.White;
            this.lblPassword.Font = new System.Drawing.Font("Century Gothic", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.lblPassword.Location = new System.Drawing.Point(95, 438);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(400, 30);
            this.lblPassword.TabIndex = 5;
            this.lblPassword.Text = "Password";
            this.lblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // fieldPassword
            // 
            this.fieldPassword.BackColor = System.Drawing.Color.White;
            this.fieldPassword.Controls.Add(this.eyePassword);
            this.fieldPassword.Controls.Add(this.txtPassword);
            this.fieldPassword.Location = new System.Drawing.Point(95, 468);
            this.fieldPassword.Name = "fieldPassword";
            this.fieldPassword.Radius = 16;
            this.fieldPassword.Size = new System.Drawing.Size(400, 68);
            this.fieldPassword.TabIndex = 6;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(245, 247, 252);
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.txtPassword.Location = new System.Drawing.Point(28, 17);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '\u25CF';
            this.txtPassword.Size = new System.Drawing.Size(300, 34);
            this.txtPassword.TabIndex = 0;
            // 
            // eyePassword
            // 
            this.eyePassword.BackColor = System.Drawing.Color.FromArgb(245, 247, 252);
            this.eyePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.eyePassword.Location = new System.Drawing.Point(340, 14);
            this.eyePassword.Name = "eyePassword";
            this.eyePassword.Size = new System.Drawing.Size(40, 40);
            this.eyePassword.TabIndex = 1;
            this.eyePassword.Target = this.txtPassword;
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = false;
            this.lblConfirmPassword.BackColor = System.Drawing.Color.White;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Century Gothic", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.lblConfirmPassword.Location = new System.Drawing.Point(515, 438);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(400, 30);
            this.lblConfirmPassword.TabIndex = 7;
            this.lblConfirmPassword.Text = "Confirm Password";
            this.lblConfirmPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // fieldConfirm
            // 
            this.fieldConfirm.BackColor = System.Drawing.Color.White;
            this.fieldConfirm.Controls.Add(this.eyeConfirm);
            this.fieldConfirm.Controls.Add(this.txtConfirmPassword);
            this.fieldConfirm.Location = new System.Drawing.Point(515, 468);
            this.fieldConfirm.Name = "fieldConfirm";
            this.fieldConfirm.Radius = 16;
            this.fieldConfirm.Size = new System.Drawing.Size(400, 68);
            this.fieldConfirm.TabIndex = 8;
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.BackColor = System.Drawing.Color.FromArgb(245, 247, 252);
            this.txtConfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtConfirmPassword.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.txtConfirmPassword.Location = new System.Drawing.Point(28, 17);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.PasswordChar = '\u25CF';
            this.txtConfirmPassword.Size = new System.Drawing.Size(300, 34);
            this.txtConfirmPassword.TabIndex = 0;
            // 
            // eyeConfirm
            // 
            this.eyeConfirm.BackColor = System.Drawing.Color.FromArgb(245, 247, 252);
            this.eyeConfirm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.eyeConfirm.Location = new System.Drawing.Point(340, 14);
            this.eyeConfirm.Name = "eyeConfirm";
            this.eyeConfirm.Size = new System.Drawing.Size(40, 40);
            this.eyeConfirm.TabIndex = 1;
            this.eyeConfirm.Target = this.txtConfirmPassword;
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = false;
            this.lblMessage.BackColor = System.Drawing.Color.White;
            this.lblMessage.Font = new System.Drawing.Font("Century Gothic", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessage.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblMessage.Location = new System.Drawing.Point(95, 546);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(820, 32);
            this.lblMessage.TabIndex = 9;
            this.lblMessage.Text = "";
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMessage.Visible = false;
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Century Gothic", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.LoadingText = "Creating account...";
            this.btnRegister.Location = new System.Drawing.Point(95, 588);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Radius = 22;
            this.btnRegister.Size = new System.Drawing.Size(820, 72);
            this.btnRegister.TabIndex = 10;
            this.btnRegister.Text = "CREATE ACCOUNT";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // lblLoginLink
            // 
            this.lblLoginLink.AutoSize = false;
            this.lblLoginLink.BackColor = System.Drawing.Color.White;
            this.lblLoginLink.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblLoginLink.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoginLink.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.lblLoginLink.Location = new System.Drawing.Point(95, 674);
            this.lblLoginLink.Name = "lblLoginLink";
            this.lblLoginLink.Size = new System.Drawing.Size(820, 38);
            this.lblLoginLink.TabIndex = 11;
            this.lblLoginLink.Text = "Already have an account | Login";
            this.lblLoginLink.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLoginLink.Click += new System.EventHandler(this.lblLoginLink_Click);
            // 
            // RegisterForm
            // 
            this.AcceptButton = this.btnRegister;
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(250, 250, 247);
            this.ClientSize = new System.Drawing.Size(1500, 800);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.pnlLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "RegisterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quiz Management System - Register";
            this.Load += new System.EventHandler(this.RegisterForm_Load);
            this.pnlLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picEducation)).EndInit();
            this.pnlCard.ResumeLayout(false);
            this.fieldFullName.ResumeLayout(false);
            this.fieldFullName.PerformLayout();
            this.fieldEmail.ResumeLayout(false);
            this.fieldEmail.PerformLayout();
            this.fieldPassword.ResumeLayout(false);
            this.fieldPassword.PerformLayout();
            this.fieldConfirm.ResumeLayout(false);
            this.fieldConfirm.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private BrandPanel pnlLeft;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.PictureBox picEducation;
        private CardPanel pnlCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblRegisterTitle;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblFullName;
        private RoundedField fieldFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblEmail;
        private RoundedField fieldEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPassword;
        private RoundedField fieldPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private EyeToggle eyePassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private RoundedField fieldConfirm;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private EyeToggle eyeConfirm;
        private System.Windows.Forms.Label lblMessage;
        private LoadingButton btnRegister;
        private System.Windows.Forms.Label lblLoginLink;
    }
}