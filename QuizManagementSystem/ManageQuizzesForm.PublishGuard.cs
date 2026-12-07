using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    // Stops a quiz with no questions from being published.
    //
    // The status pill in each row opens the Draft / Published / Closed /
    // Archived list. For a quiz without a complete question, "Published"
    // is dimmed in that list and a short explanation appears next to the
    // pill. QuizStatus.Publish still checks the database as well, so this
    // is a second line of defence, not the only one.
    public partial class ManageQuizzesForm
    {
        private readonly ToolTip publishHint = new ToolTip();

        // Called once from OnLoad (see ManageQuizzesForm.Polish.cs).
        private void InstallPublishGuard()
        {
            publishHint.IsBalloon = false;
            publishHint.ToolTipIcon = ToolTipIcon.None;

            // Rows that exist now, and rows created later (paging,
            // refreshes, status changes).
            foreach (Control row in quizContainer.Controls)
                GuardRow(row);

            quizContainer.ControlAdded +=
                (sender, args) => GuardRow(args.Control);
        }

        // Swaps the pill's click handler for the guarded one.
        private void GuardRow(Control row)
        {
            foreach (Control child in row.Controls)
            {
                StatusPill pill = child as StatusPill;

                if (pill == null)
                    continue;

                pill.Click -= StatusPill_Click;
                pill.Click -= GuardedStatusPill_Click;
                pill.Click += GuardedStatusPill_Click;
            }
        }

        // Same as StatusPill_Click, except that Published is not
        // selectable when the quiz has no complete question.
        private void GuardedStatusPill_Click(object sender, EventArgs e)
        {
            StatusPill pill = (StatusPill)sender;
            QuizActionInfo info = pill.Tag as QuizActionInfo;

            if (info == null)
                return;

            // Ignore the click that just closed the dropdown.
            if (Math.Abs(Environment.TickCount - pill.LastClosedTick) < 250)
                return;

            string current = null;

            foreach (string status in StatusOrder)
            {
                if (QuizStatus.Is(info.Status, status))
                    current = status;
            }

            if (current == null)
                return;

            HashSet<string> allowed = GetAllowedTargets(current);

            bool blockedForNoQuestions = false;

            if (allowed.Contains(QuizStatus.Active))
            {
                int validQuestions = 1;

                try
                {
                    validQuestions =
                        QuizReadiness.ValidQuestionCount(info.QuizID);
                }
                catch
                {
                    // If the count can't be read, don't block here:
                    // QuizStatus.Publish still validates on the database.
                    validQuestions = 1;
                }

                if (validQuestions < 1)
                {
                    allowed.Remove(QuizStatus.Active);
                    blockedForNoQuestions = true;
                }
            }

            StatusPopup popup = new StatusPopup(current, allowed);

            // Directly below the pill, or above it near the screen edge.
            Rectangle area = Screen.FromControl(pill).WorkingArea;

            Point location = pill.PointToScreen(
                new Point(-6, pill.Height + 4));

            if (location.Y + popup.Height > area.Bottom)
            {
                location.Y = pill.PointToScreen(Point.Empty).Y
                    - popup.Height - 4;
            }

            if (location.X + popup.Width > area.Right)
                location.X = area.Right - popup.Width;

            popup.Location = location;

            popup.FormClosed += (s, args) =>
            {
                string chosen = popup.Selected;

                if (!pill.IsDisposed)
                {
                    pill.IsOpen = false;
                    pill.LastClosedTick = Environment.TickCount;
                    pill.RefreshHover();
                }

                publishHint.Hide(pill);
                popup.Dispose();

                if (chosen != null)
                {
                    string action = ActionFor(current, chosen);
                    QuizActionInfo captured = info;

                    // Run after the dropdown has fully closed.
                    BeginInvoke(new Action(() =>
                    {
                        if (action != null)
                            HandleAction(captured, action);
                    }));
                }
            };

            pill.IsOpen = true;
            popup.Show(this);

            if (blockedForNoQuestions)
            {
                // To the right of the pill, so it does not sit under the
                // dropdown list.
                publishHint.Show(
                    QuizReadiness.NeedQuestionMessage,
                    pill,
                    pill.Width + 10,
                    Math.Max(0, (pill.Height - 24) / 2),
                    4000);
            }
        }
    }
}