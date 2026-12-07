using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    public partial class ManageQuizzesForm
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            TeacherChrome.ApplySidebar(
                pnlSidebar,
                lblDashboard,
                lblManageQuizzes1,
                lblManageQuestions,
                Logout,
                1);

            TeacherChrome.AddHeadingAccent(pnlMain);

            // Pale, rounded, hover-tinted rows for rows that exist now
            // and any created later (paging, refreshes).
            foreach (Control control in quizContainer.Controls)
                StyleGeneratedRow(control);

            quizContainer.ControlAdded += (sender, args) =>
            {
                StyleGeneratedRow(args.Control);
                quizContainer.Invalidate();
            };

            quizContainer.ControlRemoved += (sender, args) =>
                quizContainer.Invalidate();

            // Soft shadows behind the header row and every quiz row,
            // painted in the gaps between them.
            UIStyler.SetDoubleBuffered(quizContainer);
            quizContainer.Paint += QuizContainer_PaintShadows;
            quizContainer.Invalidate();

            // A quiz with no questions cannot be published.
            InstallPublishGuard();
        }

        private void QuizContainer_PaintShadows(
            object sender, PaintEventArgs e)
        {
            if (quizHeaderPanel != null && quizHeaderPanel.Visible)
            {
                SoftShadow.Draw(
                    e.Graphics, quizHeaderPanel.Bounds, 8, 3, 2, 9);
            }

            foreach (Control control in quizContainer.Controls)
            {
                if (control.Visible &&
                    control.Name.StartsWith("generatedQuizRow"))
                {
                    SoftShadow.Draw(
                        e.Graphics, control.Bounds, 8, 4, 2, 10);
                }
            }
        }

        private static void StyleGeneratedRow(Control control)
        {
            Panel row = control as Panel;

            if (row != null && row.Name.StartsWith("generatedQuizRow"))
            {
                UIStyler.RoundControl(row, 8);

                TeacherChrome.AddRowHover(
                    row,
                    UIStyler.LightGrey,
                    Color.FromArgb(236, 241, 250));
            }
        }
    }
}