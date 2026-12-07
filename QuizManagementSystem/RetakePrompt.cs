using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    // "You have already attempted this quiz. Would you like to retake it?"
    // with two buttons: Retake Quiz and Cancel. (A standard message box
    // cannot rename its buttons, so this small dialog is used instead.)
    public static class RetakePrompt
    {
        public static bool Ask(IWin32Window owner)
        {
            using (Form dialog = new Form())
            using (Label message = new Label())
            using (Button retake = new Button())
            using (Button cancel = new Button())
            {
                dialog.Text = "Retake Quiz";
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                dialog.ShowInTaskbar = false;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.BackColor = UIStyler.OffWhite;
                dialog.Font = new Font("Century Gothic", 10F);

                int margin = 28;
                int contentWidth = 440;

                message.AutoSize = true;
                message.MaximumSize = new Size(contentWidth, 0);
                message.Font = new Font("Century Gothic", 10.5F);
                message.ForeColor = UIStyler.Navy;
                message.BackColor = Color.Transparent;
                message.Text =
                    "You have already attempted this quiz. " +
                    "Would you like to retake it?";
                message.Location = new Point(margin, margin);

                Size textSize = TextRenderer.MeasureText(
                    message.Text, message.Font,
                    new Size(contentWidth, 10000),
                    TextFormatFlags.WordBreak);

                int buttonsTop = margin + textSize.Height + 28;

                retake.Text = "Retake Quiz";
                retake.Size = new Size(170, 44);
                retake.DialogResult = DialogResult.OK;

                cancel.Text = "Cancel";
                cancel.Size = new Size(130, 44);
                cancel.DialogResult = DialogResult.Cancel;

                int right = margin + contentWidth;

                retake.Location = new Point(right - retake.Width, buttonsTop);
                cancel.Location = new Point(
                    retake.Left - 14 - cancel.Width, buttonsTop);

                UIStyler.StyleButton(
                    retake, UIStyler.Navy, Color.White, 9);

                UIStyler.StyleButton(
                    cancel, Color.FromArgb(235, 238, 243),
                    UIStyler.Navy, 9);

                dialog.ClientSize = new Size(
                    margin * 2 + contentWidth,
                    buttonsTop + retake.Height + margin);

                dialog.Controls.Add(message);
                dialog.Controls.Add(cancel);
                dialog.Controls.Add(retake);

                dialog.AcceptButton = retake;
                dialog.CancelButton = cancel;

                return dialog.ShowDialog(owner) == DialogResult.OK;
            }
        }
    }
}