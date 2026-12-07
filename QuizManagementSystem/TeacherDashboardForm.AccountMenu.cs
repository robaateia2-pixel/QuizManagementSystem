using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    public partial class TeacherDashboardForm
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Ctrl+Shift+D: find what draws dark lines behind the table
            // (report is also copied to the clipboard).
            // Ctrl+Shift+H: hide / show the table to look underneath it.
            KeyPreview = true;

            KeyDown += (s, args) =>
            {
                if (args.Control && args.Shift && args.KeyCode == Keys.H)
                {
                    dgvRecentQuizzes.Visible = !dgvRecentQuizzes.Visible;
                    args.Handled = true;
                    args.SuppressKeyPress = true;
                }
                else if (args.Control && args.Shift &&
                         args.KeyCode == Keys.D)
                {
                    TableDiagnostics.Show(this, dgvRecentQuizzes);

                    args.Handled = true;
                    args.SuppressKeyPress = true;
                }
            };

            // Same sidebar as the other teacher pages (no Logout here;
            // it lives in the account menu).
            TeacherChrome.ApplySidebar(
                pnlSidebar,
                lblDashboard,
                lblManageQuizzes1,
                lblManageQuestions,
                null,
                0);

            TeacherChrome.AddHeadingAccent(pnlMain);

            // Recent-quizzes table: same design as Manage Quizzes, with
            // row heights and column widths sized from the real text.
            DashboardTableStyle.Apply(
                dgvRecentQuizzes, 3, btnViewAllQuizzes);

            // Re-apply the border settings once the form is on screen,
            // in case other Load code changed them.
            Shown += (s, args) =>
            {
                // Does nothing unless TableDiagnostics.RunAutomatically
                // is set to true.
                BeginInvoke(new Action(() =>
                    TableDiagnostics.RunOnce(this, dgvRecentQuizzes)));

                dgvRecentQuizzes.GridColor = UIStyler.White;
                dgvRecentQuizzes.CellBorderStyle =
                    DataGridViewCellBorderStyle.None;
                dgvRecentQuizzes.Invalidate();
            };

            if (accountButton == null)
                return;

            // Larger profile icon, kept clear of the stat cards below it.
            int size = lblSubtitle.Height + 42;

            int room = pnlTotalQuizzes.Top - 8 -
                Math.Max(2, lblWelcome.Top);

            if (size > room)
                size = Math.Max(lblSubtitle.Height + 26, room);

            accountButton.Size = new Size(size, size);

            accountButton.Left =
                pnlAverageScore.Right - size + accountButton.Pad;

            accountButton.Top = Math.Max(2,
                lblWelcome.Top + (lblWelcome.Height - size) / 2);

            // Reload name and email from the database for the logged-in
            // teacher just before the dropdown opens (MouseDown runs
            // before Click).
            accountButton.MouseDown += (s, args) =>
            {
                if (args.Button != MouseButtons.Left)
                    return;

                string name;
                string email;

                TeacherSession.LoadAccountInfo(
                    teacherId, out name, out email);

                if (name.Length > 0 || email.Length > 0)
                {
                    accountName = name;
                    accountEmail = email;
                    accountButton.Initials =
                        TeacherSession.GetInitials(name);
                }
            };
        }
    }
}