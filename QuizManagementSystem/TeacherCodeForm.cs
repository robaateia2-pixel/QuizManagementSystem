using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    // Small dialog that asks for the Teacher Registration Code.
    // Returns DialogResult.OK only when the code is correct.
    public class TeacherCodeForm : Form
    {
        private readonly RoundedField field;
        private readonly TextBox txtCode;
        private readonly EyeToggle eye;
        private readonly Label lblMessage;
        private readonly Button btnContinue;

        public string EnteredCode { get; private set; }

        public TeacherCodeForm()
        {
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(480, 384);
            BackColor = UIStyler.OffWhite;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            KeyPreview = true;
            Text = "Teacher Registration";

            Label heading = new Label();
            heading.AutoSize = false;
            heading.Text = "Teacher Registration";
            heading.Font = new Font(
                "Century Gothic", 15F, FontStyle.Bold);
            heading.ForeColor = UIStyler.Navy;
            heading.Location = new Point(32, 24);
            heading.Size = new Size(416, 42);
            heading.TextAlign = ContentAlignment.MiddleLeft;

            Label instruction = new Label();
            instruction.AutoSize = false;
            instruction.Text =
                "Enter the Teacher Registration Code provided " +
                "by your administrator.";
            instruction.Font = new Font("Century Gothic", 9F);
            instruction.ForeColor = AuthStyle.Muted;
            instruction.Location = new Point(32, 70);
            instruction.Size = new Size(416, 44);

            Label caption = new Label();
            caption.AutoSize = false;
            caption.Text = "Registration Code";
            caption.Font = new Font(
                "Century Gothic", 9F, FontStyle.Bold);
            caption.ForeColor = UIStyler.Navy;
            caption.Location = new Point(32, 120);
            caption.Size = new Size(416, 26);
            caption.TextAlign = ContentAlignment.MiddleLeft;

            field = new RoundedField();
            field.Radius = 14;
            field.BackColor = Color.White;
            field.Location = new Point(32, 148);
            field.Size = new Size(416, 50);

            txtCode = new TextBox();
            txtCode.BorderStyle = BorderStyle.None;
            txtCode.BackColor = AuthStyle.Field;
            txtCode.ForeColor = UIStyler.Navy;
            txtCode.Font = new Font("Century Gothic", 10F);
            txtCode.PasswordChar = '\u25CF';
            txtCode.Location = new Point(16, 13);
            txtCode.Size = new Size(340, 24);

            eye = new EyeToggle();
            eye.BackColor = AuthStyle.Field;
            eye.Cursor = Cursors.Hand;
            eye.Location = new Point(366, 7);
            eye.Size = new Size(36, 36);
            eye.Target = txtCode;

            field.Controls.Add(eye);
            field.Controls.Add(txtCode);

            lblMessage = new Label();
            lblMessage.AutoSize = false;
            lblMessage.Font = new Font("Century Gothic", 9F);
            lblMessage.ForeColor = AuthStyle.Error;
            lblMessage.Location = new Point(32, 204);
            lblMessage.Size = new Size(416, 64);
            lblMessage.TextAlign = ContentAlignment.TopLeft;
            lblMessage.AutoEllipsis = false;
            lblMessage.Visible = false;

            btnContinue = new Button();
            btnContinue.Text = "CONTINUE";
            btnContinue.Location = new Point(32, 278);
            btnContinue.Size = new Size(416, 50);
            UIStyler.StyleButton(
                btnContinue, UIStyler.Navy, UIStyler.White, 14);
            btnContinue.Click += (s, e) => TryContinue();

            Label cancel = new Label();
            cancel.AutoSize = false;
            cancel.Text = "Cancel";
            cancel.Font = new Font("Century Gothic", 9.5F);
            cancel.ForeColor = UIStyler.Navy;
            cancel.Location = new Point(32, 338);
            cancel.Size = new Size(416, 28);
            cancel.TextAlign = ContentAlignment.MiddleCenter;
            AuthStyle.MakeLink(cancel);
            cancel.Click += (s, e) => DialogResult = DialogResult.Cancel;

            Controls.Add(heading);
            Controls.Add(instruction);
            Controls.Add(caption);
            Controls.Add(field);
            Controls.Add(lblMessage);
            Controls.Add(btnContinue);
            Controls.Add(cancel);

            AcceptButton = btnContinue;

            txtCode.TextChanged += (s, e) => lblMessage.Visible = false;

            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                    DialogResult = DialogResult.Cancel;
            };

            Load += (s, e) =>
            {
                field.CenterContent();
                ActiveControl = txtCode;
            };
        }

        private void Fail(string text)
        {
            lblMessage.Text = text;
            lblMessage.Visible = true;
        }

        private void TryContinue()
        {
            if (!TeacherInvitation.IsEnabled)
            {
                Fail("Teacher registration is not available. " +
                     "Please contact your administrator.");
                return;
            }

            int seconds;

            if (TeacherInvitation.IsLocked(out seconds))
            {
                Fail("Too many attempts. Try again in " +
                     seconds + " seconds.");
                return;
            }

            string code = txtCode.Text.Trim();

            if (code.Length == 0)
            {
                Fail("Please enter the Teacher Registration Code.");
                return;
            }

            if (!TeacherInvitation.IsValid(code))
            {
                Fail("Incorrect Teacher Registration Code.");
                txtCode.SelectAll();
                txtCode.Focus();
                return;
            }

            EnteredCode = code;
            DialogResult = DialogResult.OK;
        }
    }
}