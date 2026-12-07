using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    // The shared "brand" background used by the Login side panel and by
    // every sidebar: navy gradient, faint circles, inner edge shadow.
    public static class BrandPaint
    {
        public static void DrawBackground(Graphics g, Rectangle area)
        {
            if (area.Width <= 0 || area.Height <= 0)
                return;

            SmoothingMode old = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle bg = Rectangle.Inflate(area, 1, 1);

            using (LinearGradientBrush brush = new LinearGradientBrush(
                bg,
                Color.FromArgb(42, 70, 120),
                Color.FromArgb(19, 34, 63),
                65F))
            {
                g.FillRectangle(brush, bg);
            }

            // Soft decorative circles.
            using (SolidBrush circle = new SolidBrush(
                Color.FromArgb(14, 255, 255, 255)))
            {
                int d = (int)(area.Width * 0.95);

                g.FillEllipse(circle,
                    area.X - d / 3, area.Y - d / 3, d, d);

                g.FillEllipse(circle,
                    area.Right - d / 2, area.Bottom - d / 2, d, d);
            }

            // Inner shadow on the right edge, so the panel sits above
            // the page.
            Rectangle strip = new Rectangle(
                area.Right - 24, area.Y, 24, area.Height);

            using (LinearGradientBrush shade = new LinearGradientBrush(
                Rectangle.Inflate(strip, 1, 0),
                Color.FromArgb(0, 0, 0, 0),
                Color.FromArgb(80, 0, 0, 0),
                0F))
            {
                g.FillRectangle(shade, strip);
            }

            g.SmoothingMode = old;
        }
    }

    public class BrandPanel : Panel
    {
        public BrandPanel()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw, true);

            BackColor = Color.FromArgb(30, 52, 91);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle area = ClientRectangle;

            if (area.Width <= 0 || area.Height <= 0)
                return;

            g.SmoothingMode = SmoothingMode.AntiAlias;

            BrandPaint.DrawBackground(g, area);

            // Accent bar above the first label (the heading).
            Label heading = null;
            PictureBox picture = null;

            foreach (Control c in Controls)
            {
                Label l = c as Label;

                if (l != null && (heading == null || l.Top < heading.Top))
                    heading = l;

                if (c is PictureBox)
                    picture = (PictureBox)c;
            }

            if (heading != null)
            {
                using (GraphicsPath bar = SoftShadow.RoundedPath(
                    new Rectangle(heading.Left + 6, heading.Top - 26, 56, 6), 3))
                using (SolidBrush b = new SolidBrush(
                    Color.FromArgb(190, 205, 235)))
                {
                    g.FillPath(b, bar);
                }
            }

            // Raised glass frame behind the picture.
            if (picture != null)
            {
                Rectangle frame = Rectangle.Inflate(picture.Bounds, 18, 18);

                SoftShadow.Draw(g, frame, 26, 6, 7, 16, Color.Black);

                using (GraphicsPath path = SoftShadow.RoundedPath(frame, 26))
                using (SolidBrush fill = new SolidBrush(
                    Color.FromArgb(26, 255, 255, 255)))
                using (Pen edge = new Pen(Color.FromArgb(55, 255, 255, 255)))
                {
                    g.FillPath(fill, path);
                    g.DrawPath(edge, path);
                }
            }
        }
    }
}