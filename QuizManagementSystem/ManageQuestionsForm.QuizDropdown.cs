using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    // Taller, easier-to-read quiz dropdown on the Manage Questions page.
    // Called once from OnLoad (see ManageQuestionsForm.AllQuestions.cs),
    // after the constructor has finished its own styling.
    public partial class ManageQuestionsForm
    {
        private const int QuizDropdownItemHeight = 36;
        private const int QuizDropdownTextPadding = 14;

        private readonly ToolTip quizDropdownToolTip = new ToolTip();

        private void StyleQuizDropdown()
        {
            int oldHeight = cmbQuizFilter.Height;

            cmbQuizFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbQuizFilter.FlatStyle = FlatStyle.Flat;
            cmbQuizFilter.BackColor = Color.White;
            cmbQuizFilter.ForeColor = UIStyler.Navy;

            // Font first, then the row height, because changing the font
            // can reset the height.
            cmbQuizFilter.Font = new Font("Century Gothic", 10.5F);

            cmbQuizFilter.DrawMode = DrawMode.OwnerDrawFixed;
            cmbQuizFilter.ItemHeight = QuizDropdownItemHeight;

            cmbQuizFilter.DrawItem -= cmbQuizFilter_DrawItem;
            cmbQuizFilter.DrawItem -= QuizDropdown_DrawItem;
            cmbQuizFilter.DrawItem += QuizDropdown_DrawItem;

            // The list opens wide enough for the longest quiz name.
            cmbQuizFilter.DropDown -= QuizDropdown_DropDown;
            cmbQuizFilter.DropDown += QuizDropdown_DropDown;
            cmbQuizFilter.MaxDropDownItems = 8;

            // The closed box may still cut a very long name, so the full
            // name is also shown as a tooltip.
            cmbQuizFilter.SelectedIndexChanged -= QuizDropdown_UpdateToolTip;
            cmbQuizFilter.SelectedIndexChanged += QuizDropdown_UpdateToolTip;
            QuizDropdown_UpdateToolTip(cmbQuizFilter, EventArgs.Empty);

            // Keep the taller box lined up with the search box beside it.
            int growth = cmbQuizFilter.Height - oldHeight;

            if (growth > 0)
            {
                bool sameRow =
                    txtSearchQuestion != null &&
                    Math.Abs(txtSearchQuestion.Top - cmbQuizFilter.Top) < 40;

                if (sameRow)
                {
                    cmbQuizFilter.Top = txtSearchQuestion.Top +
                        (txtSearchQuestion.Height - cmbQuizFilter.Height) / 2;
                }
                else
                {
                    cmbQuizFilter.Top -= growth / 2;
                }
            }

            // Rounded corners again, now that the size has changed.
            UIStyler.RoundControl(cmbQuizFilter, 10);
            cmbQuizFilter.SizeChanged += (s, e) =>
                UIStyler.RoundControl(cmbQuizFilter, 10);
        }

        private string QuizDropdownText(object item)
        {
            DataRowView row = item as DataRowView;

            if (row != null)
                return Convert.ToString(row["QuizTitle"]);

            return item == null ? "" : item.ToString();
        }

        private void QuizDropdown_DrawItem(
            object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
                return;

            bool isListRow =
                (e.State & DrawItemState.ComboBoxEdit) == 0;

            bool highlighted =
                isListRow && (e.State & DrawItemState.Selected) != 0;

            Color back = highlighted
                ? Color.FromArgb(236, 241, 250)
                : Color.White;

            using (SolidBrush brush = new SolidBrush(back))
                e.Graphics.FillRectangle(brush, e.Bounds);

            Rectangle textBounds = new Rectangle(
                e.Bounds.Left + QuizDropdownTextPadding,
                e.Bounds.Top,
                Math.Max(10, e.Bounds.Width - QuizDropdownTextPadding * 2),
                e.Bounds.Height);

            TextRenderer.DrawText(
                e.Graphics,
                QuizDropdownText(cmbQuizFilter.Items[e.Index]),
                cmbQuizFilter.Font,
                textBounds,
                UIStyler.Navy,
                TextFormatFlags.Left |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPadding);
        }

        private void QuizDropdown_DropDown(object sender, EventArgs e)
        {
            int widest = cmbQuizFilter.Width;

            foreach (object item in cmbQuizFilter.Items)
            {
                int width = TextRenderer.MeasureText(
                    QuizDropdownText(item),
                    cmbQuizFilter.Font,
                    Size.Empty,
                    TextFormatFlags.NoPadding).Width
                    + QuizDropdownTextPadding * 2
                    + SystemInformation.VerticalScrollBarWidth;

                if (width > widest)
                    widest = width;
            }

            int limit = Screen.FromControl(cmbQuizFilter)
                .WorkingArea.Width - 80;

            cmbQuizFilter.DropDownWidth = Math.Min(widest, limit);
        }

        private void QuizDropdown_UpdateToolTip(object sender, EventArgs e)
        {
            string text = cmbQuizFilter.SelectedItem == null
                ? ""
                : QuizDropdownText(cmbQuizFilter.SelectedItem);

            quizDropdownToolTip.SetToolTip(cmbQuizFilter, text);
        }
    }
}