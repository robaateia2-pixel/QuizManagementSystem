using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    // Gives a DataGridView the Manage Quizzes look: a rounded navy header
    // row, pale rounded row "cards" with soft shadows, hover tint and a
    // status pill. Rows and columns are sized from the real text, and the
    // default tooltip is replaced. The grid stays where the Designer put
    // it (inside its original parent).
    public static class DashboardTableStyle
    {
        private const int MaxRows = 4;

        // Used only by TableDiagnostics to find which painting step draws
        // the stray lines. 0 = normal. Leave at 0.
        public static int PaintMode;

        private sealed class State
        {
            public int Hot = -1;
            public bool FitPending;
            public Label Tip;
        }

        private static readonly ConditionalWeakTable<DataGridView, State>
            States = new ConditionalWeakTable<DataGridView, State>();

        private static readonly Color RowHover =
            Color.FromArgb(236, 241, 250);

        // below: controls under the table (for example the
        // "View All Quizzes" button) that move down if the table grows.
        public static void Apply(
            DataGridView grid, int statusColumn, params Control[] below)
        {
            if (grid == null)
                return;

            State existing;

            if (States.TryGetValue(grid, out existing))
                return;

            State state = new State();
            States.Add(grid, state);

            UIStyler.SetDoubleBuffered(grid);

            // ----- No outlines, no scrollbars -----
            grid.BackgroundColor = UIStyler.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.None;
            grid.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;
            grid.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;
            grid.AdvancedCellBorderStyle.All =
                DataGridViewAdvancedCellBorderStyle.None;
            grid.AdvancedColumnHeadersBorderStyle.All =
                DataGridViewAdvancedCellBorderStyle.None;
            grid.AdvancedRowHeadersBorderStyle.All =
                DataGridViewAdvancedCellBorderStyle.None;
            grid.GridColor = UIStyler.White;
            foreach (DataGridViewAdvancedBorderStyle side in new[] {
                grid.AdvancedCellBorderStyle,
                grid.AdvancedColumnHeadersBorderStyle,
                grid.AdvancedRowHeadersBorderStyle })
            {
                side.Top = side.Bottom = side.Left = side.Right =
                    DataGridViewAdvancedCellBorderStyle.None;
            }
            grid.ScrollBars = ScrollBars.None;   // only 4 rows are shown
            grid.TabStop = false;                // no focus rectangle
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.AllowUserToResizeRows = false;
            grid.AllowUserToResizeColumns = false;

            // The default boxy tooltip is replaced by a custom one.
            grid.ShowCellToolTips = false;

            // Columns get explicit widths (no Fill mode, no scrolling).
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            for (int c = 0; c < grid.Columns.Count; c++)
            {
                DataGridViewColumn column = grid.Columns[c];

                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                column.Visible = true;
                column.Frozen = false;
                column.MinimumWidth = 10;
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
                column.DisplayIndex = c;
            }

            // ----- Typography and alignment -----
            grid.ColumnHeadersDefaultCellStyle.BackColor = UIStyler.Navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = UIStyler.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                UIStyler.Navy;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                UIStyler.White;
            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Century Gothic", 9F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(10, 0, 0, 0);

            grid.DefaultCellStyle.BackColor = UIStyler.White;
            grid.DefaultCellStyle.ForeColor = UIStyler.Navy;
            grid.DefaultCellStyle.SelectionBackColor = UIStyler.White;
            grid.DefaultCellStyle.SelectionForeColor = UIStyler.Navy;
            grid.DefaultCellStyle.Font =
                new Font("Century Gothic", 9F, FontStyle.Regular);
            grid.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            grid.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);

            grid.AlternatingRowsDefaultCellStyle.BackColor = UIStyler.White;

            if (grid.Columns.Count > 0)
            {
                grid.Columns[0].DefaultCellStyle.Padding =
                    new Padding(16, 0, 0, 0);

                grid.Columns[0].HeaderCell.Style.Padding =
                    new Padding(16, 0, 0, 0);
            }

            // ----- Row heights and layout -----
            ApplyRowSizes(grid, below);

            // ----- Behaviour -----
            // Hover is the highlight; rows are never "selected".
            grid.SelectionChanged += (s, e) => grid.ClearSelection();
            grid.DataBindingComplete += (s, e) => grid.ClearSelection();

            grid.CellMouseEnter += (s, e) =>
            {
                grid.Cursor = e.RowIndex >= 0
                    ? Cursors.Hand : Cursors.Default;

                if (e.RowIndex != state.Hot)
                {
                    int old = state.Hot;
                    state.Hot = e.RowIndex;
                    InvalidateRow(grid, old);
                    InvalidateRow(grid, state.Hot);
                }

                ShowTip(grid, state, e.RowIndex, e.ColumnIndex,
                    statusColumn);
            };

            grid.CellMouseLeave += (s, e) =>
            {
                grid.Cursor = Cursors.Default;
                HideTip(state);

                if (state.Hot == e.RowIndex)
                {
                    int old = state.Hot;
                    state.Hot = -1;
                    InvalidateRow(grid, old);
                }
            };

            grid.MouseLeave += (s, e) => HideTip(state);

            grid.CellPainting += (s, e) =>
                PaintCell(grid, state, statusColumn, e);

            // Runs after all cells are painted: clears the 1px top and
            // left edge strips of the grid itself.
            grid.Paint += (s, e) => ClearEdgeStrips(grid, e.Graphics);

            // Re-measure the columns whenever the data or size changes.
            grid.RowsAdded += (s, e) =>
                ScheduleFit(grid, state, statusColumn);
            grid.RowsRemoved += (s, e) =>
                ScheduleFit(grid, state, statusColumn);
            grid.SizeChanged += (s, e) =>
                ScheduleFit(grid, state, statusColumn);

            FitColumns(grid, statusColumn);
        }

        // --------------------------------------------------------------
        // The grid's first pixel row and first pixel column are never
        // part of a card. Painting them with the table background after
        // everything else keeps them clean.
        // --------------------------------------------------------------
        private static void ClearEdgeStrips(DataGridView grid, Graphics g)
        {
            if (PaintMode != 0)
                return;

            using (SolidBrush background =
                new SolidBrush(grid.BackgroundColor))
            {
                g.FillRectangle(
                    background, 0, 0, grid.ClientSize.Width, 1);
                g.FillRectangle(
                    background, 0, 0, 1, grid.ClientSize.Height);
            }
        }

        // --------------------------------------------------------------
        // Row sizing
        // --------------------------------------------------------------
        private static void ApplyRowSizes(
            DataGridView grid, Control[] below)
        {
            int fontHeight = grid.DefaultCellStyle.Font.Height;

            int rowHeight = (int)Math.Round(fontHeight * 1.8);
            int headerHeight = (int)Math.Round(fontHeight * 1.5);

            Control parent = grid.Parent;

            // The white shadow card that sits behind the table.
            ShadowPanel shadow = FindShadowBehind(grid);

            int delta = headerHeight + MaxRows * rowHeight + 8
                - grid.Height;

            if (delta > 0 && parent != null)
            {
                int lowest = grid.Bottom;

                if (below != null)
                {
                    foreach (Control c in below)
                    {
                        if (c != null)
                            lowest = Math.Max(lowest, c.Bottom);
                    }
                }

                int room = parent.ClientSize.Height - 16 - lowest;

                if (delta > room)
                    delta = Math.Max(0, room);
            }
            else
            {
                delta = Math.Max(0, delta);
            }

            int newHeight = grid.Height + delta;

            // If space ran out, shrink the rows so all four always fit
            // (there are no scrollbars to hide the overflow).
            rowHeight = Math.Max(
                fontHeight + 8,
                Math.Min(rowHeight,
                    (newHeight - headerHeight - 4) / MaxRows));

            grid.ColumnHeadersHeight = headerHeight;
            grid.RowTemplate.Height = rowHeight;

            foreach (DataGridViewRow row in grid.Rows)
                row.Height = rowHeight;

            grid.RowsAdded += (s, e) =>
            {
                for (int i = e.RowIndex;
                     i < e.RowIndex + e.RowCount && i < grid.RowCount; i++)
                {
                    grid.Rows[i].Height = rowHeight;
                }
            };

            if (delta > 0)
            {
                grid.Height += delta;

                if (shadow != null)
                    shadow.Height += delta;

                if (below != null)
                {
                    foreach (Control c in below)
                    {
                        if (c != null)
                            c.Top += delta;
                    }
                }
            }

            // The empty-state label covers the table body.
            if (parent != null)
            {
                Control[] empty = parent.Controls.Find(
                    "lblRecentEmpty", false);

                if (empty.Length > 0)
                {
                    empty[0].Bounds = new Rectangle(
                        grid.Left,
                        grid.Top + headerHeight,
                        grid.Width,
                        grid.Height - headerHeight);
                }
            }

            // The earlier rounded clip left a hard edge; the card behind
            // the table already provides the rounded shape.
            UIStyler.RemoveRounding(grid);
        }

        private static ShadowPanel FindShadowBehind(DataGridView grid)
        {
            if (grid.Parent == null)
                return null;

            ShadowPanel best = null;

            foreach (Control c in grid.Parent.Controls)
            {
                ShadowPanel panel = c as ShadowPanel;

                if (panel == null ||
                    !panel.Bounds.Contains(grid.Bounds))
                    continue;

                if (best == null ||
                    panel.Width * panel.Height <
                    best.Width * best.Height)
                    best = panel;
            }

            return best;
        }

        // --------------------------------------------------------------
        // Column widths: explicit, from the real text, always adding up
        // to the width of the table so nothing is pushed out of view.
        // --------------------------------------------------------------
        private static void ScheduleFit(
            DataGridView grid, State state, int statusColumn)
        {
            if (state.FitPending || !grid.IsHandleCreated)
                return;

            state.FitPending = true;

            grid.BeginInvoke(new Action(() =>
            {
                state.FitPending = false;

                if (!grid.IsDisposed)
                    FitColumns(grid, statusColumn);
            }));
        }

        private static void FitColumns(DataGridView grid, int statusColumn)
        {
            int count = grid.Columns.Count;

            if (count == 0)
                return;

            int available = grid.ClientSize.Width;

            if (available <= count * 10)
                return;

            double[] need = new double[count];

            Font body = grid.DefaultCellStyle.Font;
            Font head = grid.ColumnHeadersDefaultCellStyle.Font;

            using (Font pillFont =
                new Font("Century Gothic", 8.5F, FontStyle.Bold))
            {
                for (int c = 0; c < count; c++)
                {
                    int padLeft = c == 0 ? 16 : 10;

                    need[c] = MeasureWidth(
                        grid.Columns[c].HeaderText, head) + padLeft + 22;

                    foreach (DataGridViewRow row in grid.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        string text = Convert.ToString(row.Cells[c].Value);

                        double width = c == statusColumn
                            ? MeasureWidth(text, pillFont) + 26 +
                              padLeft + 8
                            : MeasureWidth(text, body) + padLeft + 22;

                        need[c] = Math.Max(need[c], width);
                    }
                }
            }

            double total = 0;

            foreach (double n in need)
                total += n;

            double[] weight = new double[count];

            if (total < available)
            {
                // Spare width goes mostly to Quiz Name and Subject.
                double extra = available - total;
                int others = Math.Max(1, count - 2);

                for (int c = 0; c < count; c++)
                {
                    double share = c < 2 ? 0.35 : 0.30 / others;
                    weight[c] = need[c] + extra * share;
                }
            }
            else
            {
                // Not enough room: shrink all columns in proportion.
                for (int c = 0; c < count; c++)
                    weight[c] = need[c];
            }

            double weightTotal = 0;

            foreach (double w in weight)
                weightTotal += w;

            // Whole-pixel widths that add up exactly to the table width.
            int used = 0;

            for (int c = 0; c < count; c++)
            {
                int width = c == count - 1
                    ? available - used
                    : (int)Math.Floor(weight[c] / weightTotal * available);

                width = Math.Max(10, width);
                used += width;

                grid.Columns[c].Width = width;
            }

            grid.HorizontalScrollingOffset = 0;
        }

        private static int MeasureWidth(string text, Font font)
        {
            if (string.IsNullOrEmpty(text))
                return 0;

            return TextRenderer.MeasureText(
                text, font, Size.Empty,
                TextFormatFlags.NoPadding |
                TextFormatFlags.SingleLine).Width;
        }

        // --------------------------------------------------------------
        // Tooltip: only when text is really cut off, and styled.
        // --------------------------------------------------------------
        private static void ShowTip(
            DataGridView grid, State state,
            int row, int column, int statusColumn)
        {
            HideTip(state);

            if (row < 0 || column < 0 || column == statusColumn ||
                grid.Parent == null)
                return;

            string text = Convert.ToString(grid.Rows[row].Cells[column].Value);

            if (string.IsNullOrEmpty(text))
                return;

            Rectangle cell = grid.GetCellDisplayRectangle(column, row, false);
            int padLeft = column == 0 ? 16 : 10;

            Font font = grid.DefaultCellStyle.Font;

            if (MeasureWidth(text, font) <= cell.Width - padLeft - 10)
                return;     // fully visible: no tooltip needed

            if (state.Tip == null)
            {
                Label tip = new Label();
                tip.AutoSize = false;
                tip.BackColor = UIStyler.Navy;
                tip.ForeColor = UIStyler.OffWhite;
                tip.Font = new Font("Century Gothic", 8.5F);
                tip.Padding = new Padding(12, 7, 12, 7);
                tip.TextAlign = ContentAlignment.MiddleLeft;
                tip.Enabled = false;
                tip.Visible = false;

                grid.Parent.Controls.Add(tip);
                state.Tip = tip;
            }

            Label label = state.Tip;
            label.Text = text;

            Size measured = TextRenderer.MeasureText(
                text, label.Font, new Size(396, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);

            label.Size = new Size(
                measured.Width + label.Padding.Horizontal + 4,
                measured.Height + label.Padding.Vertical);

            Point screen = grid.PointToScreen(
                new Point(cell.Left, cell.Bottom));
            Point at = grid.Parent.PointToClient(screen);

            at.Y += 4;
            at.X = Math.Max(8, Math.Min(
                at.X, grid.Parent.ClientSize.Width - label.Width - 8));

            label.Location = at;

            UIStyler.RoundControl(label, 8);

            label.Visible = true;
            label.BringToFront();
        }

        private static void HideTip(State state)
        {
            if (state.Tip != null)
                state.Tip.Visible = false;
        }

        // --------------------------------------------------------------
        // Painting
        // --------------------------------------------------------------
        private static void InvalidateRow(DataGridView grid, int row)
        {
            if (row >= 0 && row < grid.RowCount)
                grid.InvalidateRow(row);
        }

        private static void PaintCell(
            DataGridView grid, State state, int statusColumn,
            DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex < 0 || PaintMode == 1)
                return;

            bool header = e.RowIndex < 0;
            Rectangle cell = e.CellBounds;

            int left = -grid.HorizontalScrollingOffset;
            int width = 0;

            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (column.Visible)
                    width += column.Width;
            }

            // The cards start one pixel in, so the one-pixel strip at the
            // edge of the grid stays plain background.
            Rectangle card = header
                ? new Rectangle(left + 1, cell.Y + 2, width - 2, cell.Height - 6)
                : new Rectangle(left + 1, cell.Y + 3, width - 2, cell.Height - 7);

            Graphics g = e.Graphics;
            System.Drawing.Drawing2D.GraphicsState saved = g.Save();

            // The grid is double-buffered and leaves the one-pixel strip
            // above and left of each cell unpainted when the cells are drawn
            // by hand, so that strip showed the grey of the paint buffer.
            // Fill it with the table background as part of every cell. The
            // grid's own clip rectangle is NOT used here: it excludes that
            // strip, which is why the earlier fix did not work.
            Rectangle paintArea = new Rectangle(
                cell.X - 1, cell.Y - 1, cell.Width + 2, cell.Height + 2);
            paintArea.Intersect(grid.ClientRectangle);

            Rectangle cellOnly = cell;
            cellOnly.Intersect(grid.ClientRectangle);

            g.SetClip(paintArea);
            g.SmoothingMode =
                System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (SolidBrush background =
                new SolidBrush(grid.BackgroundColor))
            {
                g.FillRectangle(background, paintArea);
            }

            if (PaintMode == 2)
            {
                g.Restore(saved);
                e.Handled = true;
                return;
            }

            Color fill = header
                ? UIStyler.Navy
                : (e.RowIndex == state.Hot ? RowHover : UIStyler.LightGrey);

            // The shadow stays inside the cell's own area so neighbouring
            // cells do not draw it twice.
            if (PaintMode != 3)
            {
                g.SetClip(cellOnly);
                SoftShadow.Draw(g, card, 8, 2, 1, 10);
                g.SetClip(paintArea);
            }

            using (System.Drawing.Drawing2D.GraphicsPath path =
                SoftShadow.RoundedPath(card, 8))
            using (SolidBrush brush = new SolidBrush(fill))
            {
                g.FillPath(brush, path);
            }

            if (PaintMode == 4)
            {
                // no text, no pill
            }
            else if (!header && e.ColumnIndex == statusColumn &&
                e.FormattedValue != null &&
                e.FormattedValue.ToString().Length > 0)
            {
                DrawPill(g, e, card, cell);
            }
            else
            {
                e.PaintContent(cell);
            }

            g.Restore(saved);
            e.Handled = true;
        }

        // Status shown as a soft coloured pill, like Manage Quizzes.
        private static void DrawPill(
            Graphics g, DataGridViewCellPaintingEventArgs e,
            Rectangle card, Rectangle cell)
        {
            string text = e.FormattedValue.ToString();
            Color color = e.CellStyle.ForeColor;

            using (Font font = new Font(
                "Century Gothic", 8.5F, FontStyle.Bold))
            {
                Size size = TextRenderer.MeasureText(
                    g, text, font, Size.Empty,
                    TextFormatFlags.NoPadding);

                int height = Math.Min(card.Height - 8, size.Height + 10);
                int left = cell.X + e.CellStyle.Padding.Left;

                int pillWidth = Math.Min(
                    size.Width + 26,
                    Math.Max(20, cell.Right - left - 6));

                Rectangle pill = new Rectangle(
                    left,
                    card.Y + (card.Height - height) / 2,
                    pillWidth,
                    height);

                using (System.Drawing.Drawing2D.GraphicsPath path =
                    SoftShadow.RoundedPath(pill, height / 2))
                using (SolidBrush brush = new SolidBrush(
                    Color.FromArgb(42, color)))
                {
                    g.FillPath(brush, path);
                }

                TextRenderer.DrawText(
                    g, text, font, pill, color,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.NoPadding |
                    TextFormatFlags.EndEllipsis);
            }
        }
    }
}