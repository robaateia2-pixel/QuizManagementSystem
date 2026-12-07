using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace QuizManagementSystem
{
    public static class SoftShadow
    {
        public static void Draw(
            Graphics g, Rectangle r, int radius,
            int layers = 4, int offsetY = 2, int alpha = 9)
        {
            Draw(g, r, radius, layers, offsetY, alpha, UIStyler.Navy);
        }

        // Stacked, faint, rounded rectangles that grow outward.
        public static void Draw(
            Graphics g, Rectangle r, int radius,
            int layers, int offsetY, int alpha, Color tint)
        {
            SmoothingMode old = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (SolidBrush brush = new SolidBrush(
                Color.FromArgb(alpha, tint)))
            {
                for (int k = layers; k >= 1; k--)
                {
                    Rectangle grown = new Rectangle(
                        r.X - k,
                        r.Y - k + offsetY,
                        r.Width + k * 2,
                        r.Height + k * 2);

                    using (GraphicsPath path =
                        RoundedPath(grown, radius + k))
                    {
                        g.FillPath(brush, path);
                    }
                }
            }

            g.SmoothingMode = old;
        }

        public static GraphicsPath RoundedPath(Rectangle r, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            if (r.Width <= 0 || r.Height <= 0)
                return path;

            int d = Math.Max(2,
                Math.Min(radius, Math.Min(r.Width, r.Height) / 2) * 2);

            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            return path;
        }
    }
}