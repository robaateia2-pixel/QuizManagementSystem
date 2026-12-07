namespace QuizManagementSystem
{
    partial class ForgotPasswordForm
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
            this.pnlCard = new QuizManagementSystem.CardPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblInstruction = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.fieldEmail = new QuizManagementSystem.RoundedField();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblNewPassword = new System.Windows.Forms.Label();
            this.fieldNew = new QuizManagementSystem.RoundedField();
            this.txtNewPassword = new System.Windows.Forms.TextBox();
            this.eyeNew = new QuizManagementSystem.EyeToggle();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.fieldConfirm = new QuizManagementSystem.RoundedField();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.eyeConfirm = new QuizManagementSystem.EyeToggle();
            this.lblMessage = new System.Windows.Forms.Label();
            this.btnReset = new QuizManagementSystem.LoadingButton();
            this.lblBack = new System.Windows.Forms.Label();
            this.pnlCard.SuspendLayout();
            this.fieldEmail.SuspendLayout();
            this.fieldNew.SuspendLayout();
            this.fieldConfirm.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.FromArgb(250, 250, 247);
            this.pnlCard.Controls.Add(this.lblTitle);
            this.pnlCard.Controls.Add(this.lblHeading);
            this.pnlCard.Controls.Add(this.lblInstruction);
            this.pnlCard.Controls.Add(this.lblEmail);
            this.pnlCard.Controls.Add(this.fieldEmail);
            this.pnlCard.Controls.Add(this.lblNewPassword);
            this.pnlCard.Controls.Add(this.fieldNew);
            this.pnlCard.Controls.Add(this.lblConfirm);
            this.pnlCard.Controls.Add(this.fieldConfirm);
            this.pnlCard.Controls.Add(this.lblMessage);
            this.pnlCard.Controls.Add(this.btnReset);
            this.pnlCard.Controls.Add(this.lblBack);
            this.pnlCard.Location = new System.Drawing.Point(25, 20);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Radius = 24;
            this.pnlCard.ShadowSize = 12;
            this.pnlCard.Size = new System.Drawing.Size(1010, 700);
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
            // lblHeading
            // 
            this.lblHeading.AutoSize = false;
            this.lblHeading.BackColor = System.Drawing.Color.White;
            this.lblHeading.Font = new System.Drawing.Font("Century Gothic", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.lblHeading.Location = new System.Drawing.Point(95, 74);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(820, 80);
            this.lblHeading.TabIndex = 21;
            this.lblHeading.Text = "Reset your password";
            this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblInstruction
            // 
            this.lblInstruction.AutoSize = false;
            this.lblInstruction.BackColor = System.Drawing.Color.White;
            this.lblInstruction.Font = new System.Drawing.Font("Century Gothic", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstruction.ForeColor = System.Drawing.Color.FromArgb(110, 120, 140);
            this.lblInstruction.Location = new System.Drawing.Point(95, 156);
            this.lblInstruction.Name = "lblInstruction";
            this.lblInstruction.Size = new System.Drawing.Size(820, 70);
            this.lblInstruction.TabIndex = 22;
            this.lblInstruction.Text = "Enter your registered email address and choose a new password.";
            this.lblInstruction.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = false;
            this.lblEmail.BackColor = System.Drawing.Color.White;
            this.lblEmail.Font = new System.Drawing.Font("Century Gothic", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.lblEmail.Location = new System.Drawing.Point(95, 240);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(820, 30);
            this.lblEmail.TabIndex = 1;
            this.lblEmail.Text = "Email Address";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // fieldEmail
            // 
            this.fieldEmail.BackColor = System.Drawing.Color.White;
            this.fieldEmail.Controls.Add(this.txtEmail);
            this.fieldEmail.Location = new System.Drawing.Point(95, 270);
            this.fieldEmail.Name = "fieldEmail";
            this.fieldEmail.Radius = 16;
            this.fieldEmail.Size = new System.Drawing.Size(820, 68);
            this.fieldEmail.TabIndex = 2;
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
            // lblNewPassword
            // 
            this.lblNewPassword.AutoSize = false;
            this.lblNewPassword.BackColor = System.Drawing.Color.White;
            this.lblNewPassword.Font = new System.Drawing.Font("Century Gothic", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNewPassword.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.lblNewPassword.Location = new System.Drawing.Point(95, 356);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.Size = new System.Drawing.Size(400, 30);
            this.lblNewPassword.TabIndex = 3;
            this.lblNewPassword.Text = "New Password";
            this.lblNewPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // fieldNew
            // 
            this.fieldNew.BackColor = System.Drawing.Color.White;
            this.fieldNew.Controls.Add(this.eyeNew);
            this.fieldNew.Controls.Add(this.txtNewPassword);
            this.fieldNew.Location = new System.Drawing.Point(95, 386);
            this.fieldNew.Name = "fieldNew";
            this.fieldNew.Radius = 16;
            this.fieldNew.Size = new System.Drawing.Size(400, 68);
            this.fieldNew.TabIndex = 4;
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.BackColor = System.Drawing.Color.FromArgb(245, 247, 252);
            this.txtNewPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNewPassword.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNewPassword.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.txtNewPassword.Location = new System.Drawing.Point(28, 17);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.PasswordChar = '\u25CF';
            this.txtNewPassword.Size = new System.Drawing.Size(300, 34);
            this.txtNewPassword.TabIndex = 0;
            // 
            // eyeNew
            // 
            this.eyeNew.BackColor = System.Drawing.Color.FromArgb(245, 247, 252);
            this.eyeNew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.eyeNew.Location = new System.Drawing.Point(340, 14);
            this.eyeNew.Name = "eyeNew";
            this.eyeNew.Size = new System.Drawing.Size(40, 40);
            this.eyeNew.TabIndex = 1;
            this.eyeNew.Target = this.txtNewPassword;
            // 
            // lblConfirm
            // 
            this.lblConfirm.AutoSize = false;
            this.lblConfirm.BackColor = System.Drawing.Color.White;
            this.lblConfirm.Font = new System.Drawing.Font("Century Gothic", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirm.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.lblConfirm.Location = new System.Drawing.Point(515, 356);
            this.lblConfirm.Name = "lblConfirm";
            this.lblConfirm.Size = new System.Drawing.Size(400, 30);
            this.lblConfirm.TabIndex = 5;
            this.lblConfirm.Text = "Confirm Password";
            this.lblConfirm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // fieldConfirm
            // 
            this.fieldConfirm.BackColor = System.Drawing.Color.White;
            this.fieldConfirm.Controls.Add(this.eyeConfirm);
            this.fieldConfirm.Controls.Add(this.txtConfirmPassword);
            this.fieldConfirm.Location = new System.Drawing.Point(515, 386);
            this.fieldConfirm.Name = "fieldConfirm";
            this.fieldConfirm.Radius = 16;
            this.fieldConfirm.Size = new System.Drawing.Size(400, 68);
            this.fieldConfirm.TabIndex = 6;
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
            this.lblMessage.Location = new System.Drawing.Point(95, 466);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(820, 40);
            this.lblMessage.TabIndex = 7;
            this.lblMessage.Text = "";
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMessage.Visible = false;
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Century Gothic", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.LoadingText = "Updating...";
            this.btnReset.Location = new System.Drawing.Point(95, 518);
            this.btnReset.Name = "btnReset";
            this.btnReset.Radius = 22;
            this.btnReset.Size = new System.Drawing.Size(820, 72);
            this.btnReset.TabIndex = 8;
            this.btnReset.Text = "RESET PASSWORD";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // lblBack
            // 
            this.lblBack.AutoSize = false;
            this.lblBack.BackColor = System.Drawing.Color.White;
            this.lblBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblBack.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBack.ForeColor = System.Drawing.Color.FromArgb(30, 52, 91);
            this.lblBack.Location = new System.Drawing.Point(95, 604);
            this.lblBack.Name = "lblBack";
            this.lblBack.Size = new System.Drawing.Size(820, 38);
            this.lblBack.TabIndex = 9;
            this.lblBack.Text = "\u2039  Back to Login";
            this.lblBack.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBack.Click += new System.EventHandler(this.lblBack_Click);
            // 
            // ForgotPasswordForm
            // 
            this.AcceptButton = this.btnReset;
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(250, 250, 247);
            this.ClientSize = new System.Drawing.Size(1060, 740);
            this.Controls.Add(this.pnlCard);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ForgotPasswordForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Reset Password";
            this.Load += new System.EventHandler(this.ForgotPasswordForm_Load);
            this.pnlCard.ResumeLayout(false);
            this.fieldEmail.ResumeLayout(false);
            this.fieldEmail.PerformLayout();
            this.fieldNew.ResumeLayout(false);
            this.fieldNew.PerformLayout();
            this.fieldConfirm.ResumeLayout(false);
            this.fieldConfirm.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private CardPanel pnlCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblInstruction;
        private System.Windows.Forms.Label lblEmail;
        private RoundedField fieldEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblNewPassword;
        private RoundedField fieldNew;
        private System.Windows.Forms.TextBox txtNewPassword;
        private EyeToggle eyeNew;
        private System.Windows.Forms.Label lblConfirm;
        private RoundedField fieldConfirm;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private EyeToggle eyeConfirm;
        private System.Windows.Forms.Label lblMessage;
        private LoadingButton btnReset;
        private System.Windows.Forms.Label lblBack;
    }
}