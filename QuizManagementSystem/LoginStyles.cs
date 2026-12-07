using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    // Rounded white card with a soft shadow. The shadow sits in the
    // ShadowSize margin around the card; child controls are placed
    // normally (so they appear in the Designer).
    public class CardPanel : Panel
    {
        private int radius = 20;
        private int shadowSize = 10;
        private Color surfaceColor = Color.White;

        public CardPanel()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw, true);

            BackColor = Color.FromArgb(250, 250, 247);
        }

        [DefaultValue(20)]
        public int Radius
        {
            get { return radius; }
            set { radius = Math.Max(0, value); Invalidate(); }
        }

        [DefaultValue(10)]
        public int ShadowSize
        {
            get { return shadowSize; }
            set { shadowSize = Math.Max(0, value); Invalidate(); }
        }

        [DefaultValue(typeof(Color), "White")]
        public Color SurfaceColor
        {
            get { return surfaceColor; }
            set { surfaceColor = value; Invalidate(); }
        }

        protected override void ScaleControl(
            SizeF factor, BoundsSpecified specified)
        {
            base.ScaleControl(factor, specified);

            float f = (factor.Width + factor.Height) / 2F;
            radius = (int)Math.Round(radius * f);
            shadowSize = (int)Math.Round(shadowSize * f);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle surface = new Rectangle(
                shadowSize, shadowSize,
                Width - shadowSize * 2 - 1,
                Height - shadowSize * 2 - 1);

            if (surface.Width <= 0 || surface.Height <= 0)
                return;

            // Soft shadow: stacked, very faint rounded rectangles.
            int offsetY = Math.Max(1, shadowSize / 4);

            using (SolidBrush shadow = new SolidBrush(
                Color.FromArgb(5, 30, 52, 91)))
            {
                for (int k = shadowSize; k >= 1; k--)
                {
                    Rectangle r = surface;
                    r.Inflate(k, k);
                    r.Offset(0, offsetY);

                    using (GraphicsPath path =
                        AuthStyle.Round(r, radius + k))
                    {
                        g.FillPath(shadow, path);
                    }
                }
            }

            using (GraphicsPath path = AuthStyle.Round(surface, radius))
            using (SolidBrush fill = new SolidBrush(surfaceColor))
            using (Pen border = new Pen(Color.FromArgb(232, 236, 243)))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }
        }
    }

    // A soft rounded box that holds a normal TextBox (so typing,
    // selecting, copying and pasting all work as usual).
    public class RoundedField : Panel
    {
        private int radius = 16;
        private bool focused;

        public RoundedField()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw, true);

            BackColor = Color.White;
        }

        [DefaultValue(16)]
        public int Radius
        {
            get { return radius; }
            set { radius = Math.Max(0, value); Invalidate(); }
        }

        protected override void ScaleControl(
            SizeF factor, BoundsSpecified specified)
        {
            base.ScaleControl(factor, specified);

            radius = (int)Math.Round(
                radius * (factor.Width + factor.Height) / 2F);
        }

        // Vertically centres the textbox and eye icon inside the field.
        public void CenterContent()
        {
            foreach (Control child in Controls)
            {
                if (child is TextBox || child is EyeToggle)
                    child.Top = (Height - child.Height) / 2;
            }
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);

            if (e.Control is TextBox)
            {
                e.Control.Enter += Child_Enter;
                e.Control.Leave += Child_Leave;
            }
        }

        protected override void OnControlRemoved(ControlEventArgs e)
        {
            base.OnControlRemoved(e);

            if (e.Control is TextBox)
            {
                e.Control.Enter -= Child_Enter;
                e.Control.Leave -= Child_Leave;
            }
        }

        private void Child_Enter(object sender, EventArgs e)
        {
            focused = true;
            Invalidate();
        }

        private void Child_Leave(object sender, EventArgs e)
        {
            focused = false;
            Invalidate();
        }

        // Clicking the padding focuses the textbox.
        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);

            foreach (Control child in Controls)
            {
                if (child is TextBox)
                {
                    child.Focus();
                    break;
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle r = new Rectangle(1, 1, Width - 3, Height - 3);

            if (r.Width <= 0 || r.Height <= 0)
                return;

            using (GraphicsPath path = AuthStyle.Round(r, radius))
            using (SolidBrush fill = new SolidBrush(AuthStyle.Field))
            using (Pen border = new Pen(
                focused ? AuthStyle.Navy : AuthStyle.FieldBorder,
                focused ? 1.6F : 1F))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }
        }
    }

    // The show / hide password eye icon.
    public class EyeToggle : Control
    {
        private TextBox target;
        private bool revealed;

        public EyeToggle()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw, true);

            SetStyle(ControlStyles.Selectable, false);

            BackColor = AuthStyle.Field;
            Cursor = Cursors.Hand;
        }

        // The password textbox this icon shows or hides.
        [DefaultValue(null)]
        public TextBox Target
        {
            get { return target; }
            set { target = value; }
        }

        public void Reset()
        {
            revealed = false;

            if (target != null)
                target.PasswordChar = '\u25CF';

            Invalidate();
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);

            revealed = !revealed;

            if (target != null)
            {
                target.PasswordChar = revealed ? '\0' : '\u25CF';
                target.Focus();
            }

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.ScaleTransform(Width / 24F, Height / 24F);

            using (Pen pen = new Pen(AuthStyle.Navy, 1.6F))
            {
                g.DrawBezier(pen, 2, 12, 7, 3, 17, 3, 22, 12);
                g.DrawBezier(pen, 2, 12, 7, 21, 17, 21, 22, 12);
                g.DrawEllipse(pen, 9, 8, 6, 8);

                if (!revealed)
                    g.DrawLine(pen, 3, 21, 21, 3);
            }
        }
    }

    // Rounded navy button that can show "Logging in..." with a spinner.
    public class LoadingButton : Button
    {
        private int radius = 14;
        private string loadingText = "Please wait...";
        private bool loading;
        private bool hover;
        private bool down;
        private float angle;
        private readonly Timer timer;

        public LoadingButton()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer, true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = AuthStyle.Navy;
            ForeColor = Color.White;
            Cursor = Cursors.Hand;

            // Only started while loading, never at design time.
            timer = new Timer();
            timer.Interval = 16;
            timer.Tick += (sender, args) =>
            {
                angle = (angle + 9F) % 360F;
                Invalidate();
            };
        }

        [DefaultValue(14)]
        public int Radius
        {
            get { return radius; }
            set { radius = Math.Max(0, value); Invalidate(); }
        }

        [DefaultValue("Please wait...")]
        public string LoadingText
        {
            get { return loadingText; }
            set { loadingText = value; Invalidate(); }
        }

        // Runtime only: shows the spinner and blocks repeated clicks.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Loading
        {
            get { return loading; }
            set
            {
                loading = value;
                Enabled = !value;

                if (value) timer.Start(); else timer.Stop();

                Invalidate();
            }
        }

        protected override void ScaleControl(
            SizeF factor, BoundsSpecified specified)
        {
            base.ScaleControl(factor, specified);

            radius = (int)Math.Round(
                radius * (factor.Width + factor.Height) / 2F);
        }

        protected override void OnMouseEnter(EventArgs e)
        { hover = true; Invalidate(); base.OnMouseEnter(e); }

        protected override void OnMouseLeave(EventArgs e)
        { hover = false; down = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseDown(MouseEventArgs e)
        { down = true; Invalidate(); base.OnMouseDown(e); }

        protected override void OnMouseUp(MouseEventArgs e)
        { down = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            Color fill;

            if (loading) fill = Color.FromArgb(48, 72, 113);
            else if (!Enabled) fill = Color.FromArgb(160, 170, 190);
            else if (down) fill = Color.FromArgb(22, 40, 72);
            else if (hover) fill = Color.FromArgb(40, 64, 108);
            else fill = AuthStyle.Navy;

            using (GraphicsPath path = AuthStyle.Round(
                new Rectangle(0, 0, Width - 1, Height - 1), radius))
            using (SolidBrush brush = new SolidBrush(fill))
            {
                g.FillPath(brush, path);
            }

            string text = loading ? loadingText : Text;

            Size textSize = TextRenderer.MeasureText(
                g, text, Font,
                new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.NoPadding);

            int d = (int)(Font.Height * 0.85F);
            int gap = d / 2;
            int total = textSize.Width + (loading ? d + gap : 0);
            int x = (Width - total) / 2;

            if (loading)
            {
                Rectangle spin = new Rectangle(
                    x, (Height - d) / 2, d, d);

                float thickness = Math.Max(2F, d / 8F);

                using (Pen track = new Pen(
                    Color.FromArgb(70, 255, 255, 255), thickness))
                using (Pen arc = new Pen(Color.White, thickness))
                {
                    arc.StartCap = LineCap.Round;
                    arc.EndCap = LineCap.Round;

                    g.DrawEllipse(track, spin);
                    g.DrawArc(arc, spin, angle, 100F);
                }

                x += d + gap;
            }

            TextRenderer.DrawText(
                g, text, Font,
                new Rectangle(x, 0, textSize.Width + 6, Height),
                Color.White,
                TextFormatFlags.Left |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPadding);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                timer.Dispose();

            base.Dispose(disposing);
        }
    }

    // Shared colours and helpers (kept last so the first class in this
    // file is a designable control).
    public static class AuthStyle
    {
        public static readonly Color Navy = Color.FromArgb(30, 52, 91);
        public static readonly Color Muted = Color.FromArgb(110, 120, 140);
        public static readonly Color Field = Color.FromArgb(245, 247, 252);
        public static readonly Color FieldBorder = Color.FromArgb(218, 224, 236);
        public static readonly Color Error = Color.FromArgb(192, 57, 43);
        public static readonly Color Success = Color.FromArgb(34, 107, 64);

        // True while a form is open in the Visual Studio Designer.
        public static bool IsDesignTime
        {
            get
            {
                return LicenseManager.UsageMode ==
                    LicenseUsageMode.Designtime;
            }
        }

        public static GraphicsPath Round(Rectangle r, int radius)
        {
            int d = Math.Max(2, Math.Min(radius * 2,
                Math.Min(r.Width, r.Height)));

            GraphicsPath path = new GraphicsPath();
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Hand cursor and an underline on hover (runtime only).
        public static void MakeLink(Label link)
        {
            Font normal = link.Font;
            Font hover = new Font(normal, normal.Style | FontStyle.Underline);

            link.Cursor = Cursors.Hand;
            link.MouseEnter += (sender, args) => link.Font = hover;
            link.MouseLeave += (sender, args) => link.Font = normal;
        }
    }
}