namespace QuizManagementSystem
{
    partial class LoginForm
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
            this.lblLoginTitle = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.fieldEmail = new QuizManagementSystem.RoundedField();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.fieldPassword = new QuizManagementSystem.RoundedField();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.eyePassword = new QuizManagementSystem.EyeToggle();
            this.lBLForgotPassword = new System.Windows.Forms.Label();
            this.btnLogin = new QuizManagementSystem.LoadingButton();
            this.lblMessage = new System.Windows.Forms.Label();
            this.lblCreateAccount = new System.Windows.Forms.Label();
            this.pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picEducation)).BeginInit();
            this.pnlCard.SuspendLayout();
            this.fieldEmail.SuspendLayout();
            this.fieldPassword.SuspendLayout();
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
            this.lblSubtitle.Text = "Your journey to smarter learning starts here.";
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
            this.lblWelcome.Text = "WELCOME BACK";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.FromArgb(250, 250, 247);
            this.pnlCard.Controls.Add(this.lblTitle);
            this.pnlCard.Controls.Add(this.lblLoginTitle);
            this.pnlCard.Controls.Add(this.lblHint);
            this.pnlCard.Controls.Add(this.lblEmail);
            this.pnlCard.Controls.Add(this.fieldEmail);
            this.pnlCard.Controls.Add(this.lblPassword);
            this.pnlCard.Controls.Add(this.fieldPassword);
            this.pnlCard.Controls.Add(this.lBLForgotPassword);
            this.pnlCard.Controls.Add(this.btnLogin);
            this.pnlCard.Controls.Add(this.lblMessage);
            this.pnlCard.Controls.Add(this.lblCreateAccount);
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
            this.lblTitle.Location = new System.Drawing.Point(95, 52);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(820, 32);
            this.lblTitle.TabIndex = 10;
            this.lblTitle.Text = "Quiz Management System";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblLoginTitle
            // 
            this.lblLoginTitle.AutoSize = false;
            this.lblLoginTitle.BackColor = System.Drawing.Color.White;
            this.lblLoginTitle.Font = new System.Drawing.Font("Century Gothic", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoginTitle.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.lblLoginTitle.Location = new System.Drawing.Point(95, 84);
            this.lblLoginTitle.Name = "lblLoginTitle";
            this.lblLoginTitle.Size = new System.Drawing.Size(820, 88);
            this.lblLoginTitle.TabIndex = 2;
            this.lblLoginTitle.Text = "Login to your account";
            this.lblLoginTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = false;
            this.lblHint.BackColor = System.Drawing.Color.White;
            this.lblHint.Font = new System.Drawing.Font("Century Gothic", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(110, 120, 140);
            this.lblHint.Location = new System.Drawing.Point(95, 174);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(820, 40);
            this.lblHint.TabIndex = 11;
            this.lblHint.Text = "Enter your details to continue.";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = false;
            this.lblEmail.BackColor = System.Drawing.Color.White;
            this.lblEmail.Font = new System.Drawing.Font("Century Gothic", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.lblEmail.Location = new System.Drawing.Point(95, 244);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(820, 32);
            this.lblEmail.TabIndex = 3;
            this.lblEmail.Text = "Email Address";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // fieldEmail
            // 
            this.fieldEmail.BackColor = System.Drawing.Color.White;
            this.fieldEmail.Controls.Add(this.txtEmail);
            this.fieldEmail.Location = new System.Drawing.Point(95, 278);
            this.fieldEmail.Name = "fieldEmail";
            this.fieldEmail.Radius = 18;
            this.fieldEmail.Size = new System.Drawing.Size(820, 72);
            this.fieldEmail.TabIndex = 4;
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.FromArgb(245, 247, 252);
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.txtEmail.Location = new System.Drawing.Point(30, 19);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(760, 34);
            this.txtEmail.TabIndex = 0;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = false;
            this.lblPassword.BackColor = System.Drawing.Color.White;
            this.lblPassword.Font = new System.Drawing.Font("Century Gothic", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.lblPassword.Location = new System.Drawing.Point(95, 368);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(820, 32);
            this.lblPassword.TabIndex = 5;
            this.lblPassword.Text = "Password";
            this.lblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // fieldPassword
            // 
            this.fieldPassword.BackColor = System.Drawing.Color.White;
            this.fieldPassword.Controls.Add(this.eyePassword);
            this.fieldPassword.Controls.Add(this.txtPassword);
            this.fieldPassword.Location = new System.Drawing.Point(95, 402);
            this.fieldPassword.Name = "fieldPassword";
            this.fieldPassword.Radius = 18;
            this.fieldPassword.Size = new System.Drawing.Size(820, 72);
            this.fieldPassword.TabIndex = 6;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(245, 247, 252);
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.txtPassword.Location = new System.Drawing.Point(30, 19);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '\u25CF';
            this.txtPassword.Size = new System.Drawing.Size(700, 34);
            this.txtPassword.TabIndex = 0;
            // 
            // eyePassword
            // 
            this.eyePassword.BackColor = System.Drawing.Color.FromArgb(245, 247, 252);
            this.eyePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.eyePassword.Location = new System.Drawing.Point(746, 14);
            this.eyePassword.Name = "eyePassword";
            this.eyePassword.Size = new System.Drawing.Size(44, 44);
            this.eyePassword.TabIndex = 1;
            this.eyePassword.Target = this.txtPassword;
            // 
            // lBLForgotPassword
            // 
            this.lBLForgotPassword.AutoSize = false;
            this.lBLForgotPassword.BackColor = System.Drawing.Color.White;
            this.lBLForgotPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lBLForgotPassword.Font = new System.Drawing.Font("Century Gothic", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lBLForgotPassword.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.lBLForgotPassword.Location = new System.Drawing.Point(95, 486);
            this.lBLForgotPassword.Name = "lBLForgotPassword";
            this.lBLForgotPassword.Size = new System.Drawing.Size(820, 34);
            this.lBLForgotPassword.TabIndex = 8;
            this.lBLForgotPassword.Text = "Forgot password?";
            this.lBLForgotPassword.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lBLForgotPassword.Click += new System.EventHandler(this.lBLForgotPassword_Click);
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Century Gothic", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.LoadingText = "Logging in...";
            this.btnLogin.Location = new System.Drawing.Point(95, 538);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Radius = 22;
            this.btnLogin.Size = new System.Drawing.Size(820, 76);
            this.btnLogin.TabIndex = 7;
            this.btnLogin.Text = "LOGIN";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = false;
            this.lblMessage.BackColor = System.Drawing.Color.White;
            this.lblMessage.Font = new System.Drawing.Font("Century Gothic", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessage.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblMessage.Location = new System.Drawing.Point(95, 626);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(820, 34);
            this.lblMessage.TabIndex = 12;
            this.lblMessage.Text = "";
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMessage.Visible = false;
            // 
            // lblCreateAccount
            // 
            this.lblCreateAccount.AutoSize = false;
            this.lblCreateAccount.BackColor = System.Drawing.Color.White;
            this.lblCreateAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblCreateAccount.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreateAccount.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.lblCreateAccount.Location = new System.Drawing.Point(95, 672);
            this.lblCreateAccount.Name = "lblCreateAccount";
            this.lblCreateAccount.Size = new System.Drawing.Size(820, 40);
            this.lblCreateAccount.TabIndex = 9;
            this.lblCreateAccount.Text = "Don\'t have an account | Create one";
            this.lblCreateAccount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCreateAccount.Click += new System.EventHandler(this.lblCreateAccount_Click);
            // 
            // LoginForm
            // 
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(250, 250, 247);
            this.ClientSize = new System.Drawing.Size(1500, 800);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.pnlLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quiz Management System - Login";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.pnlLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picEducation)).EndInit();
            this.pnlCard.ResumeLayout(false);
            this.fieldEmail.ResumeLayout(false);
            this.fieldEmail.PerformLayout();
            this.fieldPassword.ResumeLayout(false);
            this.fieldPassword.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private BrandPanel pnlLeft;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.PictureBox picEducation;
        private CardPanel pnlCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblLoginTitle;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblEmail;
        private RoundedField fieldEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPassword;
        private RoundedField fieldPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private EyeToggle eyePassword;
        private System.Windows.Forms.Label lBLForgotPassword;
        private LoadingButton btnLogin;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label lblCreateAccount;
    }
}