using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    // Rounded drop-down used instead of the standard Windows ComboBox.
    public class SoftDropDown : Control
    {
        private readonly List<string> items = new List<string>();
        private int selected = -1;
        private bool hovered;
        private bool open;
        private int lastClosedTick;

        private ToolStripDropDown drop;
        private ToolStripControlHost host;
        private DropList list;

        public int Radius = 12;

        public event EventHandler SelectedIndexChanged;

        public SoftDropDown()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor |
                ControlStyles.Selectable,
                true);

            TabStop = true;
            BackColor = Color.Transparent;
            ForeColor = UIStyler.Navy;
            Cursor = Cursors.Hand;
            Font = StudentChrome.F(10.5F, false);
            Size = new Size(300, 44);
        }

        public int Count { get { return items.Count; } }

        public string SelectedText
        {
            get { return selected >= 0 ? items[selected] : ""; }
        }

        public int SelectedIndex
        {
            get { return selected; }
            set
            {
                if (value >= items.Count)
                    value = items.Count - 1;

                if (value < -1)
                    value = -1;

                if (value == selected)
                    return;

                selected = value;
                Invalidate();

                if (SelectedIndexChanged != null)
                    SelectedIndexChanged(this, EventArgs.Empty);
            }
        }

        public void ClearItems()
        {
            items.Clear();
            selected = -1;
            Invalidate();
        }

        public void AddItem(string text)
        {
            items.Add(text);
            Invalidate();
        }

        // ------------------------------------------------------------
        // Painting
        // ------------------------------------------------------------
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle box = new Rectangle(1, 1, Width - 3, Height - 3);

            Color border = (open || Focused)
                ? Color.FromArgb(120, 138, 175)
                : hovered
                    ? Color.FromArgb(170, 184, 210)
                    : Color.FromArgb(214, 222, 238);

            using (GraphicsPath path = SoftShadow.RoundedPath(box, Radius))
            using (SolidBrush fill = new SolidBrush(Color.White))
            using (Pen pen = new Pen(border, 1.5F))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }

            int pad = Math.Max(10, Height / 3);
            int chevronRoom = Height;

            Rectangle textArea = new Rectangle(
                pad, 0, Width - pad - chevronRoom, Height);

            TextRenderer.DrawText(
                g, SelectedText, Font, textArea, UIStyler.Navy,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            // Chevron
            int cx = Width - Height / 2 - 2;
            int cy = Height / 2;
            int w = Math.Max(4, Height / 9);
            int dir = open ? -1 : 1;

            using (Pen chevron = new Pen(UIStyler.Navy, 2F))
            {
                chevron.StartCap = LineCap.Round;
                chevron.EndCap = LineCap.Round;
                chevron.LineJoin = LineJoin.Round;

                g.DrawLines(chevron, new[]
                {
                    new Point(cx - w, cy - dir * w / 2),
                    new Point(cx, cy + dir * w / 2),
                    new Point(cx + w, cy - dir * w / 2)
                });
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hovered = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            Invalidate();
            base.OnGotFocus(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            Invalidate();
            base.OnLostFocus(e);
        }

        // ------------------------------------------------------------
        // Input
        // ------------------------------------------------------------
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            Focus();

            if (e.Button != MouseButtons.Left)
                return;

            // The click that just closed the list must not reopen it.
            if (Math.Abs(Environment.TickCount - lastClosedTick) < 250)
                return;

            ShowList();
        }

        protected override bool IsInputKey(Keys keyData)
        {
            if (keyData == Keys.Up || keyData == Keys.Down)
                return true;

            return base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.KeyCode == Keys.Down && selected < items.Count - 1)
            {
                SelectedIndex = selected + 1;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Up && selected > 0)
            {
                SelectedIndex = selected - 1;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space ||
                     e.KeyCode == Keys.F4)
            {
                ShowList();
                e.Handled = true;
            }
        }

        // ------------------------------------------------------------
        // List
        // ------------------------------------------------------------
        private void BuildList()
        {
            drop = new ToolStripDropDown();
            drop.AutoClose = true;
            drop.Padding = Padding.Empty;
            drop.DropShadowEnabled = false;
            drop.BackColor = Color.White;

            list = new DropList(this);

            host = new ToolStripControlHost(list);
            host.AutoSize = false;
            host.Margin = Padding.Empty;
            host.Padding = Padding.Empty;

            drop.Items.Add(host);

            // Rounded corners for the list window.
            drop.Opened += (s, e) =>
            {
                using (GraphicsPath path = SoftShadow.RoundedPath(
                    new Rectangle(0, 0, drop.Width, drop.Height), 12))
                {
                    drop.Region = new Region(path);
                }
            };

            drop.Closed += (s, e) =>
            {
                open = false;
                lastClosedTick = Environment.TickCount;
                Invalidate();
            };
        }

        private void ShowList()
        {
            if (items.Count == 0 || open)
                return;

            if (drop == null)
                BuildList();

            list.Setup(items, selected, Width);
            host.Size = list.Size;

            open = true;
            Invalidate();

            drop.Show(this, new Point(0, Height + 4));
        }

        private void Choose(int index)
        {
            SelectedIndex = index;

            if (drop != null)
                drop.Close();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && drop != null)
                drop.Dispose();

            base.Dispose(disposing);
        }

        // ------------------------------------------------------------
        // The list itself
        // ------------------------------------------------------------
        private class DropList : Control
        {
            private const int MaxRows = 7;

            private readonly SoftDropDown owner;
            private List<string> source = new List<string>();
            private int selectedIndex;
            private int hover = -1;
            private int top;
            private int rowHeight;
            private int pad;
            private Font regular;
            private Font bold;

            public DropList(SoftDropDown owner)
            {
                this.owner = owner;

                SetStyle(
                    ControlStyles.UserPaint |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.OptimizedDoubleBuffer,
                    true);

                BackColor = Color.White;
                Cursor = Cursors.Hand;
            }

            public void Setup(List<string> items, int selected, int width)
            {
                source = items;
                selectedIndex = selected;
                hover = -1;

                regular = new Font(owner.Font, FontStyle.Regular);
                bold = new Font(owner.Font, FontStyle.Bold);

                rowHeight = Math.Max(regular.Height + 10,
                    (int)(owner.Height * 0.8));
                pad = Math.Max(5, owner.Height / 8);

                int rows = Math.Min(MaxRows, items.Count);

                top = 0;

                if (selected >= rows)
                    top = Math.Min(selected, items.Count - rows);

                Size = new Size(width, rows * rowHeight + pad * 2);
            }

            private int VisibleRows()
            {
                return Math.Min(MaxRows, source.Count);
            }

            private bool NeedsScroll()
            {
                return source.Count > MaxRows;
            }

            private int IndexAt(int y)
            {
                int k = (y - pad) / rowHeight;

                if (y < pad || k < 0 || k >= VisibleRows())
                    return -1;

                int index = top + k;

                return index < source.Count ? index : -1;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.Clear(Color.White);
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (GraphicsPath frame = SoftShadow.RoundedPath(
                    new Rectangle(0, 0, Width - 1, Height - 1), 12))
                using (Pen pen = new Pen(Color.FromArgb(214, 222, 238)))
                {
                    g.DrawPath(pen, frame);
                }

                int rightRoom = NeedsScroll() ? 10 : 0;

                for (int k = 0; k < VisibleRows(); k++)
                {
                    int i = top + k;

                    if (i >= source.Count)
                        break;

                    Rectangle row = new Rectangle(
                        pad, pad + k * rowHeight,
                        Width - pad * 2 - rightRoom, rowHeight);

                    bool isSelected = i == selectedIndex;
                    bool highlighted = i == hover || (hover < 0 && isSelected);

                    if (highlighted)
                    {
                        using (GraphicsPath path =
                            SoftShadow.RoundedPath(row, 9))
                        using (SolidBrush brush = new SolidBrush(
                            Color.FromArgb(232, 238, 248)))
                        {
                            g.FillPath(brush, path);
                        }
                    }

                    Rectangle textArea = new Rectangle(
                        row.X + 14, row.Y, row.Width - 20, row.Height);

                    TextRenderer.DrawText(
                        g, source[i], isSelected ? bold : regular,
                        textArea, UIStyler.Navy,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                        TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                }

                if (NeedsScroll())
                {
                    int trackHeight = Height - pad * 2;

                    int thumbHeight = Math.Max(20,
                        trackHeight * MaxRows / source.Count);

                    int range = source.Count - MaxRows;

                    int thumbTop = pad + (range == 0 ? 0
                        : (trackHeight - thumbHeight) * top / range);

                    Rectangle thumb = new Rectangle(
                        Width - 8 - 2, thumbTop, 5, thumbHeight);

                    using (GraphicsPath path =
                        SoftShadow.RoundedPath(thumb, 2))
                    using (SolidBrush brush = new SolidBrush(
                        Color.FromArgb(190, 200, 220)))
                    {
                        g.FillPath(brush, path);
                    }
                }
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);

                int index = IndexAt(e.Y);

                if (index != hover)
                {
                    hover = index;
                    Invalidate();
                }
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);

                hover = -1;
                Invalidate();
            }

            protected override void OnMouseClick(MouseEventArgs e)
            {
                base.OnMouseClick(e);

                int index = IndexAt(e.Y);

                if (index >= 0)
                    owner.Choose(index);
            }

            protected override void OnMouseWheel(MouseEventArgs e)
            {
                base.OnMouseWheel(e);

                if (!NeedsScroll())
                    return;

                int max = source.Count - MaxRows;
                top = Math.Max(0, Math.Min(max, top - Math.Sign(e.Delta)));

                hover = IndexAt(PointToClient(Cursor.Position).Y);
                Invalidate();
            }
        }
    }
}