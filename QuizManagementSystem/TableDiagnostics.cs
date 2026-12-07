using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    // Finds out what draws the thin grey lines around the Recent Quizzes
    // table by hiding controls one at a time and re-measuring the picture
    // of the dashboard. The report is shown, copied to the clipboard and
    // saved to dashboard_diagnostics.txt in the temp folder.
    // Press Ctrl+Shift+D on the dashboard to run it.
    public static class TableDiagnostics
    {
        // true = also runs once automatically when the dashboard opens.
        public static bool RunAutomatically = false;

        private static bool alreadyRan;

        public static void RunOnce(Form form, DataGridView grid)
        {
            if (!RunAutomatically || alreadyRan)
                return;

            alreadyRan = true;
            Show(form, grid);
        }

        public static void Show(Form form, DataGridView grid)
        {
            string report;

            try
            {
                report = Describe(form, grid);
            }
            catch (Exception ex)
            {
                report = "Diagnostics failed: " + ex;
            }

            try { Clipboard.SetText(report); }
            catch { }

            try
            {
                File.WriteAllText(
                    Path.Combine(Path.GetTempPath(),
                        "dashboard_diagnostics.txt"), report);
            }
            catch { }

            MessageBox.Show(
                report +
                "\r\n\r\n(Also copied to the clipboard and saved to " +
                "dashboard_diagnostics.txt in the temp folder.)",
                "Table diagnostics",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static string Describe(Form form, DataGridView grid)
        {
            StringBuilder sb = new StringBuilder();
            Control parent = grid.Parent;

            sb.AppendLine("TABLE DIAGNOSTICS");
            sb.AppendLine("Grid: " + grid.Name + " " + grid.Bounds +
                " parent=" + (parent == null ? "none" : parent.Name));

            sb.AppendLine("  BorderStyle=" + grid.BorderStyle +
                " CellBorderStyle=" + grid.CellBorderStyle +
                " ColHeaderBorder=" + grid.ColumnHeadersBorderStyle +
                " RowHeaderBorder=" + grid.RowHeadersBorderStyle);
            sb.AppendLine("  AdvCell T/B/L/R=" +
                grid.AdvancedCellBorderStyle.Top + "/" +
                grid.AdvancedCellBorderStyle.Bottom + "/" +
                grid.AdvancedCellBorderStyle.Left + "/" +
                grid.AdvancedCellBorderStyle.Right +
                "  AdvHeader T/B/L/R=" +
                grid.AdvancedColumnHeadersBorderStyle.Top + "/" +
                grid.AdvancedColumnHeadersBorderStyle.Bottom + "/" +
                grid.AdvancedColumnHeadersBorderStyle.Left + "/" +
                grid.AdvancedColumnHeadersBorderStyle.Right);
            sb.AppendLine("  GridColor=" + grid.GridColor +
                " Background=" + grid.BackgroundColor +
                " Region=" + (grid.Region != null) +
                " Dock=" + grid.Dock + " Anchor=" + grid.Anchor);
            sb.AppendLine("  Handlers on grid: " + Handlers(grid));

            sb.AppendLine();
            sb.AppendLine("Controls whose area overlaps the table:");

            foreach (Control c in Overlapping(grid))
            {
                sb.AppendLine("  " + c.GetType().Name + " '" + c.Name +
                    "' " + c.Bounds + " visible=" + c.Visible +
                    " border=" + BorderOf(c) +
                    " region=" + (c.Region != null) +
                    " handlers=" + Handlers(c));
            }

            foreach (Control c in grid.Controls)
            {
                sb.AppendLine("  (inside grid) " + c.GetType().Name +
                    " '" + c.Name + "' " + c.Bounds + " visible=" +
                    c.Visible);
            }

            sb.AppendLine();
            sb.AppendLine("Hide-and-measure test (grey line rows / " +
                "columns found inside the table area):");

            if (parent == null)
            {
                sb.AppendLine("  grid has no parent");
                return sb.ToString();
            }

            Rectangle area = grid.Bounds;

            Settle(parent);

            sb.AppendLine("  (bitmap method)     : " +
                Measure(parent, area, false));

            string baseline = Measure(parent, area, true);
            sb.AppendLine("  everything visible : " + baseline +
                "   <- real screen capture");

            List<string> culprits = new List<string>();

            Test(sb, culprits, "grid hidden", parent, area,
                new Control[] { grid });

            foreach (Control c in Overlapping(grid))
            {
                Test(sb, culprits,
                    c.GetType().Name + " '" + c.Name + "' hidden",
                    parent, area, new Control[] { c });
            }

            List<Control> inside = new List<Control>();
            foreach (Control c in grid.Controls)
                inside.Add(c);

            if (inside.Count > 0)
            {
                Test(sb, culprits, "controls inside the grid hidden",
                    parent, area, inside.ToArray());
            }

            List<Control> others = new List<Control>();
            foreach (Control c in Overlapping(grid))
                others.Add(c);

            Test(sb, culprits, "ALL other overlapping controls hidden",
                parent, area, others.ToArray());

            // Only the container's own background left: if lines remain,
            // they come from the container / form, not from the grid.
            List<Control> everything = new List<Control>(others);
            everything.Add(grid);

            Test(sb, culprits, "grid + ALL overlapping hidden (container only)",
                parent, area, everything.ToArray());

            try
            {
                PaintExperiments(sb, grid, parent, area);
            }
            catch (Exception ex)
            {
                sb.AppendLine("  (experiments failed: " + ex.Message + ")");
            }

            sb.AppendLine();

            if (IsClean(baseline))
            {
                sb.AppendLine("RESULT: no grey lines found in the real " +
                    "screen capture (check the 'header pixels seen' " +
                    "number: if it is 0 the capture missed the table).");
            }
            else if (culprits.Count == 0)
            {
                sb.AppendLine("RESULT: hiding single controls did not " +
                    "remove the lines.");
            }
            else
            {
                sb.AppendLine("RESULT: the lines disappear when hiding:");
                foreach (string s in culprits)
                    sb.AppendLine("   -> " + s);
            }

            return sb.ToString();
        }

        // ----- hide controls, take a picture, count grey lines -----
        private static void Test(
            StringBuilder sb, List<string> culprits, string label,
            Control parent, Rectangle area, Control[] hide)
        {
            bool[] was = new bool[hide.Length];

            for (int i = 0; i < hide.Length; i++)
            {
                was[i] = hide[i].Visible;
                hide[i].Visible = false;
            }

            string result;

            try
            {
                Settle(parent);
                result = Measure(parent, area, true);
            }
            finally
            {
                for (int i = 0; i < hide.Length; i++)
                    hide[i].Visible = was[i];
            }

            sb.AppendLine("  " + label + " : " + result);

            if (IsClean(result))
                culprits.Add(label);
        }

        // Switches painting steps and grid settings off one at a time
        // (each followed by a full repaint) to see which one draws the
        // stray lines.
        private static void PaintExperiments(
            StringBuilder sb, DataGridView grid, Control parent,
            Rectangle area)
        {
            sb.AppendLine();
            sb.AppendLine("Painting experiments (full repaint each):");

            string[] names =
            {
                "normal custom painting",
                "custom painting OFF (grid's own default painting)",
                "only the white fill, no cards",
                "cards without the soft shadow",
                "cards without text / status pill"
            };

            int oldMode = DashboardTableStyle.PaintMode;

            try
            {
                for (int m = 0; m < names.Length; m++)
                {
                    DashboardTableStyle.PaintMode = m;
                    grid.Invalidate();
                    Settle(parent);
                    sb.AppendLine("  " + names[m] + " : " +
                        Measure(parent, area, true));
                }
            }
            finally
            {
                DashboardTableStyle.PaintMode = oldMode;
                grid.Invalidate();
            }

            // Column header row off
            bool headersVisible = grid.ColumnHeadersVisible;

            try
            {
                grid.ColumnHeadersVisible = false;
                Settle(parent);
                sb.AppendLine("  column header row hidden : " +
                    Measure(parent, area, true));
            }
            finally
            {
                grid.ColumnHeadersVisible = headersVisible;
            }

            // Double buffering flipped
            PropertyInfo db = typeof(Control).GetProperty(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance);

            bool buffered = (bool)db.GetValue(grid, null);

            try
            {
                db.SetValue(grid, !buffered, null);
                grid.Invalidate();
                Settle(parent);
                sb.AppendLine("  double buffering " +
                    (!buffered ? "ON" : "OFF") + " (was " +
                    (buffered ? "ON" : "OFF") + ") : " +
                    Measure(parent, area, true));
            }
            finally
            {
                db.SetValue(grid, buffered, null);
                grid.Invalidate();
            }

            // Native window styles (a 3D / sunken edge would show here)
            sb.AppendLine("  window styles: " + NativeStyles(grid));
            sb.AppendLine("  grid focused: " + grid.Focused +
                ", form active: " + (Form.ActiveForm != null));
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int index);

        private static string NativeStyles(Control c)
        {
            if (!c.IsHandleCreated)
                return "(no handle)";

            int style = GetWindowLong(c.Handle, -16);
            int ex = GetWindowLong(c.Handle, -20);

            return "WS_BORDER=" + ((style & 0x00800000) != 0) +
                " WS_EX_CLIENTEDGE=" + ((ex & 0x200) != 0) +
                " WS_EX_STATICEDGE=" + ((ex & 0x20000) != 0) +
                " WS_EX_WINDOWEDGE=" + ((ex & 0x100) != 0) +
                " WS_EX_COMPOSITED=" + ((ex & 0x02000000) != 0);
        }

        private static bool IsClean(string result)
        {
            return result.StartsWith("0 rows") &&
                   result.Contains(", 0 cols");
        }

        // Lets the window repaint and the desktop compositor catch up.
        private static void Settle(Control parent)
        {
            parent.Refresh();
            Application.DoEvents();
            Thread.Sleep(150);
            Application.DoEvents();
        }

        private static string Measure(
            Control parent, Rectangle area, bool fromScreen)
        {
            using (Bitmap bmp = Capture(parent, fromScreen))
            {

                List<int> rows = new List<int>();
                List<int> cols = new List<int>();

                Rectangle r = Rectangle.Intersect(
                    area, new Rectangle(0, 0, bmp.Width, bmp.Height));

                for (int y = r.Top; y < r.Bottom; y++)
                {
                    int grey = 0;
                    for (int x = r.Left; x < r.Right; x++)
                    {
                        if (IsGrey(bmp.GetPixel(x, y)))
                            grey++;
                    }
                    if (grey >= r.Width * 0.8)
                        rows.Add(y - area.Top);
                }

                for (int x = r.Left; x < r.Right; x++)
                {
                    int grey = 0;
                    for (int y = r.Top; y < r.Bottom; y++)
                    {
                        if (IsGrey(bmp.GetPixel(x, y)))
                            grey++;
                    }
                    if (grey >= r.Height * 0.15)
                        cols.Add(x - area.Left);
                }

                int navy = 0;
                for (int y = r.Top; y < r.Bottom; y += 2)
                {
                    for (int x = r.Left; x < r.Right; x += 2)
                    {
                        Color c = bmp.GetPixel(x, y);
                        if (c.R == 30 && c.G == 52 && c.B == 91)
                            navy++;
                    }
                }

                return rows.Count + " rows " + Join(rows) + ", " +
                    cols.Count + " cols " + Join(cols) +
                    " (header pixels seen: " + navy + ")";
            }
        }

        // The picture is the size of 'parent' with its content at the same
        // coordinates, whether taken from the screen or by printing.
        private static Bitmap Capture(Control parent, bool fromScreen)
        {
            Bitmap bmp = new Bitmap(parent.Width, parent.Height);

            if (fromScreen)
            {
                Point origin = parent.PointToScreen(Point.Empty);

                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.CopyFromScreen(
                        origin, Point.Empty, parent.Size);
                }
            }
            else
            {
                parent.DrawToBitmap(
                    bmp, new Rectangle(0, 0, parent.Width, parent.Height));
            }

            return bmp;
        }

        // Neutral mid-grey (the colour of the lines: about 128,128,128).
        private static bool IsGrey(Color c)
        {
            return Math.Abs(c.R - c.G) <= 4 &&
                   Math.Abs(c.G - c.B) <= 4 &&
                   c.R >= 90 && c.R <= 175;
        }

        private static string Join(List<int> values)
        {
            if (values.Count == 0)
                return "";

            StringBuilder sb = new StringBuilder("[");
            for (int i = 0; i < values.Count && i < 8; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append(values[i]);
            }
            if (values.Count > 8) sb.Append(",...");
            sb.Append("]");
            return sb.ToString();
        }

        // ----- helpers -----
        private static List<Control> Overlapping(DataGridView grid)
        {
            List<Control> list = new List<Control>();

            if (grid.Parent == null)
                return list;

            foreach (Control c in grid.Parent.Controls)
            {
                if (c != grid && c.Bounds.IntersectsWith(grid.Bounds))
                    list.Add(c);
            }

            return list;
        }

        private static string BorderOf(Control c)
        {
            PropertyInfo p = c.GetType().GetProperty("BorderStyle");

            if (p == null)
                return "n/a";

            try { return Convert.ToString(p.GetValue(c, null)); }
            catch { return "?"; }
        }

        // Lists the methods subscribed to the control's events
        // (for example Paint or CellPainting handlers).
        private static string Handlers(Control c)
        {
            try
            {
                PropertyInfo eventsProp = typeof(Component).GetProperty(
                    "Events",
                    BindingFlags.NonPublic | BindingFlags.Instance);

                EventHandlerList list =
                    (EventHandlerList)eventsProp.GetValue(c, null);

                FieldInfo headField = typeof(EventHandlerList).GetField(
                    "head",
                    BindingFlags.NonPublic | BindingFlags.Instance);

                object entry = headField.GetValue(list);
                List<string> names = new List<string>();

                while (entry != null)
                {
                    Type t = entry.GetType();
                    BindingFlags f = BindingFlags.NonPublic |
                        BindingFlags.Instance;

                    Delegate d = t.GetField("handler", f)
                        .GetValue(entry) as Delegate;

                    if (d != null)
                    {
                        foreach (Delegate x in d.GetInvocationList())
                        {
                            names.Add(x.Method.DeclaringType.Name + "." +
                                x.Method.Name);
                        }
                    }

                    entry = t.GetField("next", f).GetValue(entry);
                }

                return names.Count == 0 ? "none" : string.Join(", ",
                    names.ToArray());
            }
            catch
            {
                return "(unreadable)";
            }
        }
    }
}