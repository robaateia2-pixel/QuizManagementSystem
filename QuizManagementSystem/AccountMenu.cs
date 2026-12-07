using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    // Small circular account icon (initials) for the dashboard's top-right.
    public class AccountButton : Control
    {
        public string Initials = "T";

        // Used to ignore the click that just closed the dropdown.
        public int LastClosedTick;

        private bool hovered;
        private bool open;
        private float amount;       // 0 = idle, 1 = hovered / open
        private readonly Timer timer;

        public AccountButton()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;

            timer = new Timer();
            timer.Interval = 16;
            timer.Tick += Timer_Tick;
        }

        // Space around the circle used for the hover halo.
        public int Pad
        {
            get { return Math.Max(3, Width / 9); }
        }

        public bool IsOpen
        {
            get { return open; }
            set
            {
                open = value;
                timer.Start();
            }
        }

        public void RefreshHover()
        {
            hovered = ClientRectangle.Contains(
                PointToClient(Cursor.Position));

            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            float target = (hovered || open) ? 1F : 0F;

            if (Math.Abs(amount - target) < 0.02F)
            {
                amount = target;
                timer.Stop();
            }
            else
            {
                amount += (target - amount) * 0.35F;
            }

            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hovered = true;
            timer.Start();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hovered = false;
            timer.Start();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAlias;

            // Soft halo on hover.
            if (amount > 0.02F)
            {
                using (SolidBrush halo = new SolidBrush(Color.FromArgb(
                    (int)(46 * amount), UIStyler.Navy)))
                {
                    g.FillEllipse(
                        halo, 0, 0, Width - 1, Height - 1);
                }
            }

            int pad = Pad;

            Rectangle circle = new Rectangle(
                pad, pad, Width - pad * 2 - 1, Height - pad * 2 - 1);

            Color fill = Color.FromArgb(
                (int)(UIStyler.Navy.R +
                    (UIStyler.SelectedNavigation.R - UIStyler.Navy.R) * amount),
                (int)(UIStyler.Navy.G +
                    (UIStyler.SelectedNavigation.G - UIStyler.Navy.G) * amount),
                (int)(UIStyler.Navy.B +
                    (UIStyler.SelectedNavigation.B - UIStyler.Navy.B) * amount));

            using (SolidBrush brush = new SolidBrush(fill))
            {
                g.FillEllipse(brush, circle);
            }

            using (Font font = new Font(
                "Century Gothic",
                Math.Max(8F, circle.Height * 0.36F),
                FontStyle.Bold,
                GraphicsUnit.Pixel))
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;

                g.DrawString(
                    Initials,
                    font,
                    Brushes.White,
                    new RectangleF(
                        circle.Left, circle.Top,
                        circle.Width, circle.Height),
                    format);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                timer.Dispose();

            base.Dispose(disposing);
        }
    }

    // The account dropdown: name, email and Log Out, on a rounded white
    // card with a soft shadow (per-pixel-alpha window).
    public class AccountPopup : Form
    {
        private readonly string name;
        private readonly string email;
        private readonly string initials;
        private readonly float u;               // DPI scale

        private readonly int margin;            // room for the shadow
        private readonly int cardW;
        private readonly int cardH;
        private readonly int radius;
        private readonly Rectangle cardRect;
        private readonly Rectangle logoutRect;

        private readonly Font nameFont;
        private readonly Font emailFont;
        private readonly Font logoutFont;
        private readonly Font initialsFont;

        private readonly Timer timer;
        private bool hoverLogout;
        private float hoverAmount;

        // True if the user clicked Log Out.
        public bool LogoutChosen;

        public int CardWidth { get { return cardW; } }
        public int ShadowMargin { get { return margin; } }

        public AccountPopup(
            string fullName, string emailAddress,
            string initialLetters, float scale)
        {
            name = string.IsNullOrWhiteSpace(fullName)
                ? "Teacher account" : fullName;

            email = string.IsNullOrWhiteSpace(emailAddress)
                ? "Teacher" : emailAddress;

            initials = initialLetters;
            u = Math.Max(1F, scale);

            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            KeyPreview = true;

            margin = (int)(16 * u);
            cardW = (int)(290 * u);
            cardH = (int)(132 * u);
            radius = (int)(14 * u);

            ClientSize = new Size(
                cardW + margin * 2, cardH + margin * 2);

            cardRect = new Rectangle(margin, margin, cardW, cardH);

            logoutRect = new Rectangle(
                cardRect.Left + (int)(8 * u),
                cardRect.Top + (int)(84 * u),
                cardW - (int)(16 * u),
                (int)(40 * u));

            nameFont = new Font("Century Gothic", 14F * u,
                FontStyle.Bold, GraphicsUnit.Pixel);

            emailFont = new Font("Century Gothic", 11.5F * u,
                FontStyle.Regular, GraphicsUnit.Pixel);

            logoutFont = new Font("Century Gothic", 12.5F * u,
                FontStyle.Bold, GraphicsUnit.Pixel);

            initialsFont = new Font("Century Gothic", 16F * u,
                FontStyle.Bold, GraphicsUnit.Pixel);

            timer = new Timer();
            timer.Interval = 16;
            timer.Tick += Timer_Tick;
        }

        // ---- layered window plumbing ----

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x00080000;   // WS_EX_LAYERED
                cp.ExStyle |= 0x00000080;   // WS_EX_TOOLWINDOW
                return cp;
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e) { }

        protected override void OnPaint(PaintEventArgs e) { }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Render();
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct NativePoint
        {
            public int X;
            public int Y;

            public NativePoint(int x, int y) { X = x; Y = y; }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct NativeSize
        {
            public int Width;
            public int Height;

            public NativeSize(int w, int h) { Width = w; Height = h; }
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        private struct BlendFunction
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UpdateLayeredWindow(
            IntPtr hwnd, IntPtr hdcDst,
            ref NativePoint pptDst, ref NativeSize psize,
            IntPtr hdcSrc, ref NativePoint pprSrc,
            int crKey, ref BlendFunction pblend, int dwFlags);

        [DllImport("user32.dll")]
        private static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateCompatibleDC(IntPtr hDC);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteDC(IntPtr hdc);

        [DllImport("gdi32.dll")]
        private static extern IntPtr SelectObject(
            IntPtr hDC, IntPtr hObject);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr hObject);

        private void SetBitmap(Bitmap bitmap)
        {
            IntPtr screenDc = GetDC(IntPtr.Zero);
            IntPtr memDc = CreateCompatibleDC(screenDc);
            IntPtr hBitmap = IntPtr.Zero;
            IntPtr oldBitmap = IntPtr.Zero;

            try
            {
                hBitmap = bitmap.GetHbitmap(Color.FromArgb(0));
                oldBitmap = SelectObject(memDc, hBitmap);

                NativeSize size = new NativeSize(
                    bitmap.Width, bitmap.Height);

                NativePoint source = new NativePoint(0, 0);
                NativePoint destination = new NativePoint(Left, Top);

                BlendFunction blend = new BlendFunction();
                blend.BlendOp = 0;                  // AC_SRC_OVER
                blend.BlendFlags = 0;
                blend.SourceConstantAlpha = 255;
                blend.AlphaFormat = 1;              // AC_SRC_ALPHA

                UpdateLayeredWindow(
                    Handle, screenDc,
                    ref destination, ref size,
                    memDc, ref source,
                    0, ref blend, 2);                // ULW_ALPHA
            }
            finally
            {
                if (oldBitmap != IntPtr.Zero)
                    SelectObject(memDc, oldBitmap);

                if (hBitmap != IntPtr.Zero)
                    DeleteObject(hBitmap);

                DeleteDC(memDc);
                ReleaseDC(IntPtr.Zero, screenDc);
            }
        }

        // ---- drawing ----

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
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

        private void Render()
        {
            if (!IsHandleCreated || IsDisposed)
                return;

            using (Bitmap bitmap = new Bitmap(
                ClientSize.Width, ClientSize.Height,
                PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    g.Clear(Color.Transparent);
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.TextRenderingHint =
                        TextRenderingHint.AntiAliasGridFit;

                    DrawShadow(g);
                    DrawCard(g);
                }

                SetBitmap(bitmap);
            }
        }

        // Soft shadow: stacked, very faint rounded rectangles.
        private void DrawShadow(Graphics g)
        {
            int layers = (int)(12 * u);
            int offsetY = (int)(3 * u);

            using (SolidBrush brush = new SolidBrush(
                Color.FromArgb(3, 24, 40, 76)))
            {
                for (int k = 0; k < layers; k++)
                {
                    Rectangle r = cardRect;
                    r.Inflate(k, k);
                    r.Offset(0, offsetY);

                    using (GraphicsPath path = RoundedRect(r, radius + k))
                    {
                        g.FillPath(brush, path);
                    }
                }
            }
        }

        private void DrawCard(Graphics g)
        {
            // Card
            using (GraphicsPath path = RoundedRect(cardRect, radius))
            using (SolidBrush brush = new SolidBrush(Color.White))
            using (Pen pen = new Pen(Color.FromArgb(232, 236, 243)))
            {
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }

            // Avatar
            int avatarSize = (int)(44 * u);

            Rectangle avatar = new Rectangle(
                cardRect.Left + (int)(16 * u),
                cardRect.Top + (int)(16 * u),
                avatarSize, avatarSize);

            using (SolidBrush brush = new SolidBrush(UIStyler.Navy))
            {
                g.FillEllipse(brush, avatar);
            }

            using (StringFormat center = new StringFormat())
            {
                center.Alignment = StringAlignment.Center;
                center.LineAlignment = StringAlignment.Center;

                g.DrawString(
                    initials, initialsFont, Brushes.White,
                    new RectangleF(
                        avatar.Left, avatar.Top,
                        avatar.Width, avatar.Height),
                    center);
            }

            // Name and email
            int textX = avatar.Right + (int)(12 * u);
            int textW = cardRect.Right - (int)(16 * u) - textX;

            using (StringFormat left = new StringFormat())
            using (SolidBrush nameBrush = new SolidBrush(UIStyler.Navy))
            using (SolidBrush mutedBrush =
                new SolidBrush(UIStyler.MutedText))
            {
                left.Alignment = StringAlignment.Near;
                left.LineAlignment = StringAlignment.Center;
                left.Trimming = StringTrimming.EllipsisCharacter;
                left.FormatFlags = StringFormatFlags.NoWrap;

                g.DrawString(
                    name, nameFont, nameBrush,
                    new RectangleF(
                        textX, avatar.Top + (int)(2 * u),
                        textW, (int)(22 * u)),
                    left);

                g.DrawString(
                    email, emailFont, mutedBrush,
                    new RectangleF(
                        textX, avatar.Top + (int)(24 * u),
                        textW, (int)(18 * u)),
                    left);
            }

            // Divider
            int dividerY = cardRect.Top + (int)(76 * u);

            using (Pen divider = new Pen(Color.FromArgb(234, 237, 243)))
            {
                g.DrawLine(
                    divider,
                    cardRect.Left + (int)(16 * u), dividerY,
                    cardRect.Right - (int)(16 * u), dividerY);
            }

            // Log Out row (soft highlight on hover)
            if (hoverAmount > 0.01F)
            {
                Color rowFill = Color.FromArgb(
                    (int)(255 + (240 - 255) * hoverAmount),
                    (int)(255 + (243 - 255) * hoverAmount),
                    (int)(255 + (249 - 255) * hoverAmount));

                using (GraphicsPath path = RoundedRect(
                    logoutRect, (int)(10 * u)))
                using (SolidBrush brush = new SolidBrush(rowFill))
                {
                    g.FillPath(brush, path);
                }
            }

            // Icon: door bracket with an arrow leaving it
            float ix = logoutRect.Left + 14 * u;
            float iy = logoutRect.Top + (logoutRect.Height - 14 * u) / 2F;

            using (Pen pen = new Pen(UIStyler.Navy, 1.6F * u))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;

                g.DrawLines(pen, new[]
                {
                    new PointF(ix + 7 * u, iy),
                    new PointF(ix, iy),
                    new PointF(ix, iy + 14 * u),
                    new PointF(ix + 7 * u, iy + 14 * u)
                });

                g.DrawLine(
                    pen,
                    ix + 5 * u, iy + 7 * u,
                    ix + 15 * u, iy + 7 * u);

                g.DrawLines(pen, new[]
                {
                    new PointF(ix + 11.5F * u, iy + 3.5F * u),
                    new PointF(ix + 15 * u, iy + 7 * u),
                    new PointF(ix + 11.5F * u, iy + 10.5F * u)
                });
            }

            using (StringFormat left = new StringFormat())
            using (SolidBrush brush = new SolidBrush(UIStyler.Navy))
            {
                left.Alignment = StringAlignment.Near;
                left.LineAlignment = StringAlignment.Center;
                left.FormatFlags = StringFormatFlags.NoWrap;

                g.DrawString(
                    "Log Out", logoutFont, brush,
                    new RectangleF(
                        ix + 27 * u, logoutRect.Top,
                        logoutRect.Right - (ix + 27 * u),
                        logoutRect.Height),
                    left);
            }
        }

        // ---- interaction ----

        private void Timer_Tick(object sender, EventArgs e)
        {
            float target = hoverLogout ? 1F : 0F;

            if (Math.Abs(hoverAmount - target) < 0.02F)
            {
                hoverAmount = target;
                timer.Stop();
            }
            else
            {
                hoverAmount += (target - hoverAmount) * 0.35F;
            }

            Render();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            bool over = logoutRect.Contains(e.Location);

            if (over != hoverLogout)
            {
                hoverLogout = over;
                timer.Start();
            }

            Cursor = over ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);

            hoverLogout = false;
            timer.Start();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            if (e.Button == MouseButtons.Left &&
                logoutRect.Contains(e.Location))
            {
                LogoutChosen = true;
                Close();
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.KeyCode == Keys.Escape)
                Close();
        }

        // Clicking anywhere else closes the dropdown.
        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);

            if (!IsDisposed && Visible)
                Close();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                timer.Dispose();
                nameFont.Dispose();
                emailFont.Dispose();
                logoutFont.Dispose();
                initialsFont.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}