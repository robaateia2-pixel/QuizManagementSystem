using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    // Shared look for the three teacher pages, so the sidebar, headings
    // and rows are identical everywhere.
    public static class TeacherChrome
    {
        private static readonly Color NavHover = Color.FromArgb(40, 64, 106);

        // selected: 0 = Dashboard, 1 = Manage Quizzes, 2 = Manage Questions.
        // logout may be null (the dashboard has no sidebar Logout).
        // Sizes come from the nav font height and the sidebar size, so
        // the result is identical on pages with different Designer scaling.
        public static void ApplySidebar(
            Panel sidebar,
            Label dashboard,
            Label quizzes,
            Label questions,
            Label logout,
            int selected)
        {
            if (sidebar == null || dashboard == null ||
                quizzes == null || questions == null)
                return;

            Label[] items = { dashboard, quizzes, questions };

            UIStyler.StyleSidebar(sidebar);

            foreach (Label item in items)
                UIStyler.StyleNavigationItem(item);

            if (logout != null)
                UIStyler.StyleNavigationItem(logout);

            // Standard 9F bold nav font everywhere.
            NavigationFont.Apply(items);

            if (logout != null)
                NavigationFont.Apply(logout);

            int unit = dashboard.Font.Height;
            int itemHeight = (int)Math.Round(unit * 2.7);
            int left = (int)Math.Round(unit * 0.75);
            int width = sidebar.ClientSize.Width - left * 2;
            int gap = (int)Math.Round(unit * 0.55);
            int top = (int)Math.Round(sidebar.ClientSize.Height * 0.253);

            for (int i = 0; i < items.Length; i++)
            {
                items[i].SetBounds(
                    left,
                    top + i * (itemHeight + gap),
                    width,
                    itemHeight);
            }

            if (logout != null)
            {
                logout.SetBounds(
                    left,
                    sidebar.ClientSize.Height - itemHeight -
                        (int)Math.Round(itemHeight * 0.9),
                    width,
                    itemHeight);

                logout.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            }

            for (int i = 0; i < items.Length; i++)
            {
                if (i == selected)
                {
                    UIStyler.StyleSelectedNavigationItem(items[i]);
                }
                else
                {
                    UIStyler.RoundControl(items[i], 9);
                    AddNavHover(items[i]);
                }
            }

            if (logout != null)
            {
                UIStyler.RoundControl(logout, 9);
                AddNavHover(logout);
            }

            // StyleSelectedNavigationItem resets the font; set it last.
            NavigationFont.Apply(items);

            if (logout != null)
            {
                NavigationFont.Apply(logout);
                logout.BringToFront();
            }
        }

        private static void AddNavHover(Label label)
        {
            label.MouseEnter += (sender, args) =>
                label.BackColor = NavHover;

            label.MouseLeave += (sender, args) =>
                label.BackColor = Color.Transparent;
        }

        // A small rounded navy bar to the left of the page heading
        // (the largest label directly inside the container).
        public static void AddHeadingAccent(Control container)
        {
            if (container == null)
                return;

            Label heading = null;

            foreach (Control control in container.Controls)
            {
                Label label = control as Label;

                if (label == null || !label.Visible)
                    continue;

                if (heading == null ||
                    label.Font.Size > heading.Font.Size)
                    heading = label;
            }

            if (heading == null || heading.Font.Size < 16F)
                return;

            int barWidth = Math.Max(4, heading.Font.Height / 7);
            int barHeight = (int)(heading.Font.Height * 0.8);
            int x = heading.Left - barWidth * 3;

            if (x < 4)
                return;

            Panel bar = new Panel();
            bar.Name = "pnlHeadingAccent";
            bar.BackColor = UIStyler.Navy;
            bar.Size = new Size(barWidth, barHeight);
            bar.Location = new Point(
                x,
                heading.Top + (heading.Height - barHeight) / 2);

            UIStyler.RoundControl(bar, barWidth / 2 + 1);

            container.Controls.Add(bar);
            bar.BringToFront();
        }

        // Pale row that tints slightly on hover (also over its children).
        public static void AddRowHover(
            Panel row, Color normal, Color hover)
        {
            if (row == null)
                return;

            row.BackColor = normal;

            EventHandler enter = (sender, args) => row.BackColor = hover;

            EventHandler leave = (sender, args) =>
            {
                if (!row.ClientRectangle.Contains(
                    row.PointToClient(Cursor.Position)))
                {
                    row.BackColor = normal;
                }
            };

            row.MouseEnter += enter;
            row.MouseLeave += leave;

            foreach (Control child in row.Controls)
            {
                child.MouseEnter += enter;
                child.MouseLeave += leave;
            }
        }
    }
}