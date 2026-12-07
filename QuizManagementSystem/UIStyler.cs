using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    public static class UIStyler
    {
        public static readonly Color Navy =
            Color.FromArgb(30, 52, 91);

        public static readonly Color OffWhite =
            Color.FromArgb(250, 250, 247);

        public static readonly Color White =
            Color.White;

        public static readonly Color LightGrey =
            Color.FromArgb(245, 247, 252);

        public static readonly Color MutedText =
            Color.FromArgb(120, 130, 145);

        public static readonly Color SelectedNavigation =
            Color.FromArgb(60, 88, 138);

        // Soft hairline used around cards and between table rows.
        public static readonly Color Hairline =
            Color.FromArgb(235, 239, 246);

        private sealed class RoundInfo
        {
            public int Radius;
            public EventHandler ResizeHandler;
        }

        private static readonly ConditionalWeakTable<Control, RoundInfo>
            RoundedControls =
                new ConditionalWeakTable<Control, RoundInfo>();

        private static readonly ConditionalWeakTable<Panel, object>
            GradientSidebars =
                new ConditionalWeakTable<Panel, object>();

        // Turns on double buffering for any control (smoother painting).
        public static void SetDoubleBuffered(Control control)
        {
            if (control == null)
                return;

            PropertyInfo property = typeof(Control).GetProperty(
                "DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic);

            if (property != null)
                property.SetValue(control, true, null);
        }

        public static void RoundControl(Control control, int radius)
        {
            if (control == null)
                return;

            RoundInfo info;

            if (!RoundedControls.TryGetValue(control, out info))
            {
                info = new RoundInfo();

                info.ResizeHandler = (sender, e) =>
                {
                    ApplyRoundedCorners(control, info.Radius);
                };

                RoundedControls.Add(control, info);
                control.Resize += info.ResizeHandler;
            }

            info.Radius = Math.Max(1, radius);

            ApplyRoundedCorners(control, info.Radius);
        }

        // Undoes RoundControl completely: no clipping region and no
        // resize handler that would re-apply one.
        public static void RemoveRounding(Control control)
        {
            if (control == null)
                return;

            RoundInfo info;

            if (RoundedControls.TryGetValue(control, out info))
            {
                control.Resize -= info.ResizeHandler;
                RoundedControls.Remove(control);
            }

            Region old = control.Region;
            control.Region = null;

            if (old != null)
                old.Dispose();
        }

        private static void ApplyRoundedCorners(
            Control control, int radius)
        {
            if (control == null ||
                control.Width <= 0 ||
                control.Height <= 0)
                return;

            int safeRadius = Math.Min(
                radius,
                Math.Min(control.Width, control.Height) / 2);

            if (safeRadius < 1)
                return;

            int diameter = safeRadius * 2;

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(
                    0, 0, diameter, diameter, 180, 90);

                path.AddArc(
                    control.Width - diameter, 0,
                    diameter, diameter, 270, 90);

                path.AddArc(
                    control.Width - diameter,
                    control.Height - diameter,
                    diameter, diameter, 0, 90);

                path.AddArc(
                    0, control.Height - diameter,
                    diameter, diameter, 90, 90);

                path.CloseFigure();

                Region oldRegion = control.Region;
                control.Region = new Region(path);

                if (oldRegion != null)
                    oldRegion.Dispose();
            }
        }

        // Rounded flat button with hover and pressed effects. Dark
        // buttons get lighter on hover; pale buttons get slightly darker.
        public static void StyleButton(
            Button button,
            Color background,
            Color foreground,
            int radius = 10)
        {
            if (button == null)
                return;

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;

            bool pale =
                (background.R + background.G + background.B) / 3 > 215;

            button.FlatAppearance.MouseOverBackColor = pale
                ? ControlPaint.Dark(background, 0.03f)
                : ControlPaint.Light(background, 0.12f);

            button.FlatAppearance.MouseDownBackColor = pale
                ? ControlPaint.Dark(background, 0.10f)
                : ControlPaint.Dark(background, 0.08f);

            button.BackColor = background;
            button.ForeColor = foreground;
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;

            button.Font = new Font(
                "Century Gothic",
                10F,
                FontStyle.Bold);

            RoundControl(button, radius);
        }

        public static void StylePanel(
            Panel panel,
            Color background,
            int radius = 12)
        {
            if (panel == null)
                return;

            panel.BackColor = background;
            panel.BorderStyle = BorderStyle.None;

            RoundControl(panel, radius);
        }

        // The sidebar itself stays square. It is painted with the same
        // brand background as the Login side panel (BrandPaint).
        public static void StyleSidebar(Panel panel)
        {
            if (panel == null)
                return;

            panel.BackColor = Navy;
            panel.BorderStyle = BorderStyle.None;

            SetDoubleBuffered(panel);

            object marker;

            if (!GradientSidebars.TryGetValue(panel, out marker))
            {
                GradientSidebars.Add(panel, new object());
                panel.Paint += SidebarPaint;
                panel.Resize += (sender, e) => panel.Invalidate();
                panel.Invalidate();
            }
        }

        private static void SidebarPaint(object sender, PaintEventArgs e)
        {
            Panel panel = (Panel)sender;

            BrandPaint.DrawBackground(e.Graphics, panel.ClientRectangle);
        }

        // Applies consistent styling to every sidebar navigation label.
        public static void StyleNavigationItem(Label label)
        {
            if (label == null)
                return;

            label.AutoSize = false;
            label.ForeColor = White;
            label.Font = new Font(
                "Century Gothic",
                9.5F,
                FontStyle.Bold);

            label.TextAlign = ContentAlignment.MiddleLeft;
            label.BackColor = Color.Transparent;
            label.Padding = new Padding(15, 0, 5, 0);
            label.Cursor = Cursors.Hand;
            label.UseCompatibleTextRendering = true;
        }

        // Styles only the currently selected navigation item.
        public static void StyleSelectedNavigationItem(
            Label label)
        {
            if (label == null)
                return;

            StyleNavigationItem(label);

            label.BackColor = SelectedNavigation;
            label.ForeColor = White;

            RoundControl(label, 9);
        }

        public static void StyleHeading(Label label)
        {
            if (label == null)
                return;

            label.BackColor = Color.Transparent;
            label.ForeColor = White;

            label.Font = new Font(
                "Century Gothic",
                11F,
                FontStyle.Bold);

            label.Cursor = Cursors.Default;
        }

        public static void StyleTextBox(TextBox textBox)
        {
            if (textBox == null)
                return;

            textBox.BorderStyle = BorderStyle.None;
            textBox.BackColor = White;
            textBox.ForeColor = Navy;

            textBox.Font = new Font(
                "Century Gothic",
                10F,
                FontStyle.Regular);
        }

        public static void StyleComboBox(ComboBox comboBox)
        {
            if (comboBox == null)
                return;

            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.BackColor = White;
            comboBox.ForeColor = Navy;

            comboBox.Font = new Font(
                "Century Gothic",
                10F,
                FontStyle.Regular);
        }

        // Soft table styling. Row heights are left alone so existing
        // layouts do not change.
        public static void StyleDataGridView(DataGridView grid)
        {
            if (grid == null)
                return;

            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = White;
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;

            grid.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            grid.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            grid.GridColor = Hairline;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Navy;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = White;

            grid.ColumnHeadersDefaultCellStyle.Font = new Font(
                "Century Gothic", 9F, FontStyle.Bold);

            grid.DefaultCellStyle.BackColor = White;
            grid.DefaultCellStyle.ForeColor = Navy;

            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(232, 238, 248);

            grid.DefaultCellStyle.SelectionForeColor = Navy;

            grid.AlternatingRowsDefaultCellStyle.BackColor =
                LightGrey;
        }

        // Creates a rounded card with a soft shadow.
        public static void StyleShadowPanel(
            ShadowPanel panel,
            Color background,
            int radius = 12)
        {
            if (panel == null)
                return;

            panel.CardColor = background;
            panel.CornerRadius = radius;
            panel.BackColor = OffWhite;
            panel.Padding = new Padding(9);
            panel.Invalidate();
        }
    }

    // A card that looks slightly raised from the background. The card
    // surface is drawn at (5,5) with size (Width-13, Height-13); the
    // shadow fills the margin around it.
    public class ShadowPanel : Panel
    {
        public Color CardColor { get; set; } = Color.White;

        public int CornerRadius { get; set; } = 12;

        public ShadowPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BorderStyle = BorderStyle.None;
            BackColor = UIStyler.OffWhite;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int radius = Math.Max(2, CornerRadius);
            int cardWidth = Width - 13;
            int cardHeight = Height - 13;

            if (cardWidth <= 0 || cardHeight <= 0)
                return;

            // Soft shadow: stacked, faint, navy-tinted rounded rectangles
            // that grow outward and sit a little lower than the card.
            using (SolidBrush shadow = new SolidBrush(
                Color.FromArgb(8, 30, 52, 91)))
            {
                for (int k = 5; k >= 1; k--)
                {
                    using (GraphicsPath path = CreateRoundedPath(
                        5 - k,
                        5 - k + 3,
                        cardWidth + k * 2,
                        cardHeight + k * 2,
                        radius + k))
                    {
                        g.FillPath(shadow, path);
                    }
                }
            }

            // Card surface with a hairline edge.
            using (GraphicsPath cardPath = CreateRoundedPath(
                5, 5, cardWidth, cardHeight, radius))
            using (SolidBrush cardBrush = new SolidBrush(CardColor))
            using (Pen edge = new Pen(UIStyler.Hairline))
            {
                g.FillPath(cardBrush, cardPath);
                g.DrawPath(edge, cardPath);
            }
        }

        private GraphicsPath CreateRoundedPath(
            int x,
            int y,
            int width,
            int height,
            int radius)
        {
            GraphicsPath path = new GraphicsPath();

            if (width <= 0 || height <= 0)
                return path;

            int safeRadius = Math.Min(
                radius,
                Math.Min(width, height) / 2);

            int diameter = Math.Max(2, safeRadius * 2);

            path.AddArc(
                x, y, diameter, diameter, 180, 90);

            path.AddArc(
                x + width - diameter, y,
                diameter, diameter, 270, 90);

            path.AddArc(
                x + width - diameter,
                y + height - diameter,
                diameter, diameter, 0, 90);

            path.AddArc(
                x, y + height - diameter,
                diameter, diameter, 90, 90);

            path.CloseFigure();

            return path;
        }
    }
}