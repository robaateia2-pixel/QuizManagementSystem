using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    public class StatCardView
    {
        public Panel Card;
        public Label Title;
        public Label Value;
    }

    // Layout state for one student page. All sizes are written for a
    // 1376 x 750 page at the teacher forms' text size and scaled from
    // the real font height, so every page comes out identical.
    public class StudentPage
    {
        public Form Form;
        public Panel Sidebar;
        public Panel Main;
        public Label Title;
        public Label Subtitle;
        public AccountButton Account;
        public double Unit;

        public readonly List<Control> Cards = new List<Control>();
        public readonly Dictionary<Control, int> Radii =
            new Dictionary<Control, int>();

        public int S(double design)
        {
            return (int)Math.Round(design * Unit / 30.0);
        }

        public int Margin { get { return S(40); } }

        public int ContentWidth
        {
            get { return Main.ClientSize.Width - Margin * 2; }
        }

        public int StatCardHeight { get { return StudentChrome.StatHeight(this); } }
    }

    public static class StudentChrome
    {
        private static readonly Color NavHover = Color.FromArgb(40, 64, 106);

        public static Font F(float size, bool bold)
        {
            return new Font("Century Gothic", size,
                bold ? FontStyle.Bold : FontStyle.Regular);
        }

        public static int StatHeight(StudentPage p)
        {
            using (Font t = F(8.25F, true))
            using (Font v = F(19.875F, true))
            {
                return p.S(18) + t.Height + p.S(4) + p.S(4) +
                       v.Height + p.S(6) + p.S(16);
            }
        }

        // Sidebar, page heading, profile button and card shadows.
        // selected: 0 Dashboard, 1 Take Quiz, 2 My Results, 3 My Progress.
        public static StudentPage Begin(
            Form form, Panel sidebar, Panel main, Label brand,
            Label[] nav, Label logout, int selected,
            Label title, Label subtitle,
            string titleText, string subtitleText)
        {
            StudentPage p = new StudentPage();
            p.Form = form;
            p.Sidebar = sidebar;
            p.Main = main;
            p.Title = title;
            p.Subtitle = subtitle;

            using (Font f = F(9F, false))
                p.Unit = f.Height;

            form.SuspendLayout();

            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.MaximizeBox = false;
            form.BackColor = UIStyler.OffWhite;
            form.ClientSize = new Size(p.S(1376), p.S(750));

            // Centre on the screen (CenterToScreen is protected, so the
            // position is worked out here).
            if (form.StartPosition == FormStartPosition.CenterScreen)
            {
                Rectangle area = Screen.FromControl(form).WorkingArea;

                form.Location = new Point(
                    area.Left + (area.Width - form.Width) / 2,
                    area.Top + (area.Height - form.Height) / 2);
            }

            int sidebarWidth = p.S(250);

            sidebar.SetBounds(0, 0, sidebarWidth, form.ClientSize.Height);

            main.SetBounds(
                sidebarWidth, 0,
                form.ClientSize.Width - sidebarWidth,
                form.ClientSize.Height);

            main.BackColor = UIStyler.OffWhite;
            main.ForeColor = UIStyler.Navy;
            UIStyler.SetDoubleBuffered(main);

            ApplySidebar(p, brand, nav, selected);

            // Logout lives in the profile menu, as on the teacher pages.
            if (logout != null)
            {
                logout.Visible = false;
                logout.Click += (s, e) => StudentSession.LogOut(form);
            }

            // Heading
            title.AutoSize = true;
            title.Text = titleText;
            title.Font = F(19.875F, true);
            title.ForeColor = UIStyler.Navy;
            title.BackColor = Color.Transparent;
            title.Size = title.GetPreferredSize(Size.Empty);
            title.Location = new Point(p.Margin, p.S(25));

            subtitle.AutoSize = true;
            subtitle.Text = subtitleText;
            subtitle.Font = F(10.125F, false);
            subtitle.ForeColor = UIStyler.MutedText;
            subtitle.BackColor = Color.Transparent;
            subtitle.Size = subtitle.GetPreferredSize(Size.Empty);
            subtitle.Location = new Point(p.Margin, title.Bottom);

            AttachAccount(p);

            TeacherChrome.AddHeadingAccent(main);

            // Soft shadows behind every registered card.
            main.Paint += (s, e) =>
            {
                foreach (Control card in p.Cards)
                {
                    if (card.Visible && !card.IsDisposed)
                    {
                        SoftShadow.Draw(
                            e.Graphics, card.Bounds, p.Radii[card],
                            4, 3, 10);
                    }
                }
            };

            form.FormClosed += (s, e) => StudentSession.OnStudentFormClosed();

            form.ResumeLayout(true);

            return p;
        }

        // ------------------------------------------------------------
        // Sidebar (same geometry and look as TeacherChrome.ApplySidebar)
        // ------------------------------------------------------------
        private static void ApplySidebar(
            StudentPage p, Label brand, Label[] items, int selected)
        {
            Panel sidebar = p.Sidebar;

            UIStyler.StyleSidebar(sidebar);

            foreach (Label item in items)
                UIStyler.StyleNavigationItem(item);

            NavigationFont.Apply(items);

            int unit = items[0].Font.Height;
            int itemHeight = (int)Math.Round(unit * 2.7);
            int left = (int)Math.Round(unit * 0.75);
            int width = sidebar.ClientSize.Width - left * 2;
            int gap = (int)Math.Round(unit * 0.55);
            int top = (int)Math.Round(sidebar.ClientSize.Height * 0.253);

            for (int i = 0; i < items.Length; i++)
            {
                items[i].SetBounds(
                    left, top + i * (itemHeight + gap), width, itemHeight);
            }

            if (brand != null)
                PlaceBrand(brand, sidebar, left, unit);

            Type[] targets =
            {
                typeof(DashboardForm), typeof(TakeQuizForm),
                typeof(ResultsForm), typeof(ProgressForm)
            };

            for (int i = 0; i < items.Length; i++)
            {
                if (i == selected)
                {
                    UIStyler.StyleSelectedNavigationItem(items[i]);
                    continue;
                }

                UIStyler.RoundControl(items[i], 9);

                Label label = items[i];

                label.MouseEnter += (s, e) => label.BackColor = NavHover;
                label.MouseLeave += (s, e) => label.BackColor = Color.Transparent;

                int index = i;

                label.Click += (s, e) =>
                {
                    if (index == 1)
                        StudentSession.SelectedQuizId = 0;

                    StudentSession.Open(p.Form, targets[index]);
                };
            }

            // StyleSelectedNavigationItem resets the font; set it last.
            NavigationFont.Apply(items);
        }

        // The original two-line "Quiz Management" heading (10.875pt bold).
        // The font is not changed; the label is only given enough width
        // that the longer word, "Management", is shown in full.
        private static void PlaceBrand(
            Label brand, Panel sidebar, int left, int unit)
        {
            const int padLeft = 15;

            brand.AutoSize = false;
            brand.AutoEllipsis = false;
            brand.UseMnemonic = false;
            brand.UseCompatibleTextRendering = false;
            brand.Text = "Quiz Management";
            brand.Font = F(10.875F, true);
            brand.ForeColor = Color.White;
            brand.BackColor = Color.Transparent;
            brand.TextAlign = ContentAlignment.MiddleLeft;
            brand.Padding = new Padding(padLeft, 0, 0, 0);

            int word;

            using (Font font = F(10.875F, true))
            {
                word = TextRenderer.MeasureText(
                    "Management", font,
                    new Size(int.MaxValue, int.MaxValue),
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPadding)
                    .Width;
            }

            int slack = (int)Math.Round(unit * 0.6);
            int right = sidebar.ClientSize.Width;

            // Normally lines up with the nav items; only moves left if the
            // word would not fit.
            int labelLeft = left;

            if (labelLeft + padLeft + word + slack > right)
                labelLeft = Math.Max(0, right - word - slack - padLeft);

            brand.SetBounds(
                labelLeft,
                (int)Math.Round(sidebar.ClientSize.Height * 0.07),
                right - labelLeft,
                (int)Math.Round(unit * 3.2));
        }

        // ------------------------------------------------------------
        // Profile button and dropdown (same controls as the teacher page)
        // ------------------------------------------------------------
        private static void AttachAccount(StudentPage p)
        {
            string name, email, initials;
            StudentSession.GetAccount(out name, out email, out initials);

            AccountButton button = new AccountButton();
            button.Name = "btnAccount";
            button.Initials = initials;

            int size = p.S(72);
            button.Size = new Size(size, size);

            button.Left = p.Main.ClientSize.Width - p.Margin - size + button.Pad;
            button.Top = p.Title.Top + (p.Title.Height - size) / 2;
            button.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            new ToolTip().SetToolTip(button, "Account");

            button.Click += (s, e) => ShowAccountMenu(p);

            p.Account = button;
            p.Main.Controls.Add(button);
            button.BringToFront();
        }

        private static void ShowAccountMenu(StudentPage p)
        {
            AccountButton button = p.Account;

            // Ignore the click that just closed the dropdown.
            if (Math.Abs(Environment.TickCount - button.LastClosedTick) < 250)
                return;

            string name, email, initials;
            StudentSession.GetAccount(out name, out email, out initials);

            button.Initials = initials;

            AccountPopup popup = new AccountPopup(
                name.Length > 0 ? name : "Student account",
                email.Length > 0 ? email : "Student",
                initials,
                p.Form.DeviceDpi / 96F);

            Rectangle area = Screen.FromControl(button).WorkingArea;

            Point anchor = button.PointToScreen(new Point(
                button.Width - button.Pad,
                button.Height - button.Pad + 6));

            int cardLeft = anchor.X - popup.CardWidth;

            if (cardLeft < area.Left + 4)
                cardLeft = area.Left + 4;

            popup.Location = new Point(
                cardLeft - popup.ShadowMargin,
                anchor.Y - popup.ShadowMargin);

            popup.FormClosed += (s, args) =>
            {
                bool logout = popup.LogoutChosen;

                if (!button.IsDisposed)
                {
                    button.IsOpen = false;
                    button.LastClosedTick = Environment.TickCount;
                    button.RefreshHover();
                }

                popup.Dispose();

                if (logout)
                {
                    p.Form.BeginInvoke(new Action(() =>
                        StudentSession.LogOut(p.Form)));
                }
            };

            button.IsOpen = true;
            popup.Show(p.Form);
        }

        // ------------------------------------------------------------
        // Cards, buttons, options
        // ------------------------------------------------------------
        public static void AddCard(StudentPage p, Control card, Color fill, int radius)
        {
            card.BackColor = fill;

            Panel panel = card as Panel;

            if (panel != null)
                panel.BorderStyle = BorderStyle.None;

            UIStyler.RoundControl(card, radius);

            if (!p.Cards.Contains(card))
                p.Cards.Add(card);

            p.Radii[card] = radius;
        }

        public static void StatCard(
            StudentPage p, Panel card, Label title, Label value,
            string titleText, string valueText, Rectangle bounds)
        {
            card.SetBounds(bounds.X, bounds.Y, bounds.Width, bounds.Height);
            AddCard(p, card, UIStyler.LightGrey, p.S(16));

            int pad = p.S(22);
            int width = card.Width - pad * 2;

            title.AutoSize = false;
            title.AutoEllipsis = false;
            title.UseMnemonic = false;
            title.Text = titleText;
            title.Font = F(8.25F, true);
            title.ForeColor = UIStyler.MutedText;
            title.BackColor = Color.Transparent;
            title.TextAlign = ContentAlignment.MiddleLeft;

            value.AutoSize = false;
            value.AutoEllipsis = false;
            value.UseMnemonic = false;
            value.Text = valueText;
            value.Font = F(19.875F, true);
            value.ForeColor = UIStyler.Navy;
            value.BackColor = Color.Transparent;
            value.TextAlign = ContentAlignment.MiddleLeft;

            // Title and number are centred vertically as one block.
            int titleHeight = title.Font.Height + p.S(4);
            int valueHeight = value.Font.Height + p.S(6);
            int block = titleHeight + p.S(4) + valueHeight;
            int top = Math.Max(p.S(8), (card.Height - block) / 2);

            title.SetBounds(pad, top, width, titleHeight);
            value.SetBounds(pad, title.Bottom + p.S(4), width, valueHeight);
        }

        public static StatCardView NewStatCard(
            StudentPage p, string title, string value, Rectangle bounds)
        {
            StatCardView view = new StatCardView();
            view.Card = new Panel();
            view.Title = new Label();
            view.Value = new Label();

            view.Card.Controls.Add(view.Title);
            view.Card.Controls.Add(view.Value);
            p.Main.Controls.Add(view.Card);

            StatCard(p, view.Card, view.Title, view.Value, title, value, bounds);

            return view;
        }

        public static void Primary(StudentPage p, Button b)
        {
            UIStyler.StyleButton(b, UIStyler.Navy, Color.White, p.S(10));
            b.FlatAppearance.BorderSize = 0;
        }

        public static void Secondary(StudentPage p, Button b)
        {
            UIStyler.StyleButton(
                b, Color.FromArgb(232, 237, 247), UIStyler.Navy, p.S(10));
            b.FlatAppearance.BorderSize = 0;
        }

        // Draws the button's fill and text ourselves, so the text colour is
        // always the one we set (never the default Windows colour).
        public static void PaintOwnText(Button b)
        {
            b.Paint += (s, e) =>
            {
                Color back = b.BackColor;

                bool over = b.ClientRectangle.Contains(
                    b.PointToClient(Cursor.Position));

                if (over && Control.MouseButtons == MouseButtons.Left)
                    back = b.FlatAppearance.MouseDownBackColor;
                else if (over)
                    back = b.FlatAppearance.MouseOverBackColor;

                if (back.IsEmpty)
                    back = b.BackColor;

                using (SolidBrush brush = new SolidBrush(back))
                    e.Graphics.FillRectangle(brush, b.ClientRectangle);

                TextRenderer.DrawText(
                    e.Graphics, b.Text, b.Font, b.ClientRectangle,
                    b.ForeColor,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis |
                    TextFormatFlags.NoPrefix);
            };

            b.MouseEnter += (s, e) => b.Invalidate();
            b.MouseLeave += (s, e) => b.Invalidate();
            b.MouseDown += (s, e) => b.Invalidate();
            b.MouseUp += (s, e) => b.Invalidate();
        }

        // "Back to Dashboard", placed left of the profile button. The width
        // comes from the text, so the label is never cut off.
        public static void PlaceBackButton(StudentPage p, Button b)
        {
            Secondary(p, b);

            b.AutoSize = false;
            b.Text = "\u2039\u2039 Back to Dashboard";

            int textWidth = TextRenderer.MeasureText(
                b.Text, b.Font, new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width;

            int width = Math.Max(p.S(250), textWidth + p.S(48));

            b.Size = new Size(width, p.S(46));
            b.Top = p.Account.Top + (p.Account.Height - b.Height) / 2;
            b.Left = p.Account.Left + p.Account.Pad - p.S(20) - b.Width;
            b.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            b.Click += (s, e) =>
                StudentSession.Open(p.Form, typeof(DashboardForm));

            b.BringToFront();
        }

        // Answer choice: a rounded row that turns navy when selected.
        public static void StyleOption(StudentPage p, RadioButton r)
        {
            r.Appearance = Appearance.Button;
            r.FlatStyle = FlatStyle.Flat;
            r.AutoSize = false;
            r.TextAlign = ContentAlignment.MiddleLeft;
            r.Padding = new Padding(p.S(20), 0, p.S(10), 0);
            r.Cursor = Cursors.Hand;
            r.UseVisualStyleBackColor = false;

            r.FlatAppearance.BorderSize = 1;
            r.FlatAppearance.BorderColor = Color.FromArgb(214, 222, 238);

            Action apply = () =>
            {
                bool on = r.Checked;

                r.BackColor = on ? UIStyler.Navy : Color.White;
                r.ForeColor = on ? Color.White : UIStyler.Navy;
                r.Font = F(10.5F, on);

                Color hover = on ? UIStyler.Navy : Color.FromArgb(238, 242, 250);

                r.FlatAppearance.CheckedBackColor = UIStyler.Navy;
                r.FlatAppearance.MouseOverBackColor = hover;
                r.FlatAppearance.MouseDownBackColor = hover;
            };

            r.CheckedChanged += (s, e) => apply();
            apply();

            UIStyler.RoundControl(r, p.S(12));
        }

        // Whole card (and its labels) clickable, with a gentle hover tint.
        public static void MakeClickable(Panel card, Action onClick)
        {
            EventHandler click = (s, e) => onClick();

            card.Cursor = Cursors.Hand;
            card.Click += click;

            foreach (Control child in card.Controls)
            {
                child.Cursor = Cursors.Hand;
                child.Click += click;
            }

            TeacherChrome.AddRowHover(
                card, UIStyler.LightGrey, Color.FromArgb(236, 241, 250));
        }
    }
}