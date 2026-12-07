using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace QuizManagementSystem.Tests
{
    // Tests for StudentSession.BuildReview(...) (StudentSession.cs), the
    // marking routine used when a quiz is submitted.
    //
    // The code stores marks earned in Results.Score
    // (TeacherResultsForm.ScoreIsPercentage = false) and calculates the
    // percentage as earned marks / total marks x 100. These tests assume
    // that setting; the first test fails if the setting is changed.
    [TestClass]
    public class BuildReviewTests
    {
        private static readonly DateTime TakenAt = new DateTime(2026, 12, 6, 10, 30, 0);

        private static QuizQuestion Q(int id, string correct, double marks = 1,
            string a = "Alpha", string b = "Beta",
            string c = "Gamma", string d = "Delta")
        {
            QuizQuestion q = new QuizQuestion();
            q.Id = id;
            q.Text = "Question " + id;
            q.Options[0] = a;
            q.Options[1] = b;
            q.Options[2] = c;
            q.Options[3] = d;
            q.Correct = correct;
            q.Marks = marks;
            return q;
        }

        // Five one-mark questions whose correct answers are A, B, C, D, A.
        private static List<QuizQuestion> FiveQuestions()
        {
            return new List<QuizQuestion>
            {
                Q(1, "A"), Q(2, "B"), Q(3, "C"), Q(4, "D"), Q(5, "A")
            };
        }

        private static AttemptReview Review(
            List<QuizQuestion> questions, params string[] chosen)
        {
            return StudentSession.BuildReview(
                7, "Sample Quiz", questions, chosen, TakenAt);
        }

        [TestMethod]
        public void ScoreSetting_StoresMarksEarned_NotPercentage()
        {
            Assert.IsFalse(TeacherResultsForm.ScoreIsPercentage);
        }

        [TestMethod]
        public void BuildReview_AllCorrect_FullMarks()
        {
            AttemptReview r = Review(FiveQuestions(), "A", "B", "C", "D", "A");

            Assert.AreEqual(5, r.CorrectCount);
            Assert.AreEqual(0, r.WrongCount);
            Assert.AreEqual(5.0, r.Score, 0.0001);
            Assert.AreEqual(5.0, r.TotalMarks, 0.0001);
            Assert.AreEqual(100.0, r.Percent, 0.0001);
        }

        [TestMethod]
        public void BuildReview_ThreeOfFiveCorrect_Is60Percent()
        {
            // Questions 4 and 5 answered wrongly.
            AttemptReview r = Review(FiveQuestions(), "A", "B", "C", "A", "B");

            Assert.AreEqual(3, r.CorrectCount);
            Assert.AreEqual(2, r.WrongCount);
            Assert.AreEqual(3.0, r.Score, 0.0001);
            Assert.AreEqual(60.0, r.Percent, 0.0001);
        }

        [TestMethod]
        public void BuildReview_AllWrong_ScoresZero()
        {
            AttemptReview r = Review(FiveQuestions(), "B", "A", "D", "C", "D");

            Assert.AreEqual(0, r.CorrectCount);
            Assert.AreEqual(5, r.WrongCount);
            Assert.AreEqual(0.0, r.Score, 0.0001);
            Assert.AreEqual(0.0, r.Percent, 0.0001);
        }

        [TestMethod]
        public void BuildReview_UnansweredQuestion_CountsAsWrongAndIsLabelled()
        {
            AttemptReview r = Review(FiveQuestions(), "A", null, "C", "D", "A");

            Assert.AreEqual(4, r.CorrectCount);
            Assert.AreEqual(1, r.WrongCount);

            ReviewRow row = r.Rows[1];
            Assert.AreEqual("Not Answered", row.Status);
            Assert.AreEqual("(no answer)", row.YourAnswer);
            Assert.IsFalse(row.IsCorrect);
        }

        [TestMethod]
        public void BuildReview_NoAnswersAtAll_AllUnanswered()
        {
            AttemptReview r = StudentSession.BuildReview(
                7, "Sample Quiz", FiveQuestions(), null, TakenAt);

            Assert.AreEqual(0, r.CorrectCount);
            Assert.AreEqual(5, r.WrongCount);
            Assert.AreEqual(0.0, r.Percent, 0.0001);

            foreach (ReviewRow row in r.Rows)
                Assert.AreEqual("Not Answered", row.Status);
        }

        [TestMethod]
        public void BuildReview_FewerAnswersThanQuestions_RestAreUnanswered()
        {
            AttemptReview r = Review(FiveQuestions(), "A", "B");

            Assert.AreEqual(2, r.CorrectCount);
            Assert.AreEqual(3, r.WrongCount);
            Assert.AreEqual("Not Answered", r.Rows[4].Status);
        }

        [TestMethod]
        public void BuildReview_ReviewRows_ShowAnswersAndStatus()
        {
            AttemptReview r = Review(FiveQuestions(), "A", "A", "C", "D", "A");

            Assert.AreEqual(5, r.Rows.Count);
            Assert.AreEqual("Question 1", r.Rows[0].Question);

            Assert.AreEqual("Correct", r.Rows[0].Status);
            Assert.IsTrue(r.Rows[0].IsCorrect);
            Assert.AreEqual("A. Alpha", r.Rows[0].YourAnswer);

            // Question 2: chose A (Alpha), correct is B (Beta).
            Assert.AreEqual("Incorrect", r.Rows[1].Status);
            Assert.IsFalse(r.Rows[1].IsCorrect);
            Assert.AreEqual("A. Alpha", r.Rows[1].YourAnswer);
            Assert.AreEqual("B. Beta", r.Rows[1].CorrectAnswer);
        }

        [TestMethod]
        public void BuildReview_LowerCaseChosenLetter_IsAccepted()
        {
            AttemptReview r = Review(
                new List<QuizQuestion> { Q(1, "C") }, "c");

            Assert.AreEqual(1, r.CorrectCount);
            Assert.AreEqual(100.0, r.Percent, 0.0001);
        }

        [TestMethod]
        public void BuildReview_DifferentMarksPerQuestion_WeightsTheScore()
        {
            List<QuizQuestion> questions = new List<QuizQuestion>
            {
                Q(1, "A", marks: 2),
                Q(2, "B", marks: 3)
            };

            // Only the 3-mark question is correct.
            AttemptReview r = Review(questions, "C", "B");

            Assert.AreEqual(3.0, r.Score, 0.0001);
            Assert.AreEqual(5.0, r.TotalMarks, 0.0001);
            Assert.AreEqual(60.0, r.Percent, 0.0001);
            Assert.AreEqual(1, r.CorrectCount);
            Assert.AreEqual(1, r.WrongCount);
        }

        [TestMethod]
        public void BuildReview_TrueFalseQuestion_IsMarkedLikeMultipleChoice()
        {
            // As saved by AddQuestionForm: A = True, B = False, C/D empty.
            List<QuizQuestion> questions = new List<QuizQuestion>
            {
                Q(1, "B", a: "True", b: "False", c: "", d: "")
            };

            AttemptReview right = Review(questions, "B");
            AttemptReview wrong = Review(questions, "A");

            Assert.AreEqual(1, right.CorrectCount);
            Assert.AreEqual("B. False", right.Rows[0].YourAnswer);
            Assert.AreEqual("B. False", right.Rows[0].CorrectAnswer);

            Assert.AreEqual(0, wrong.CorrectCount);
            Assert.AreEqual("A. True", wrong.Rows[0].YourAnswer);
        }

        [TestMethod]
        public void BuildReview_CorrectAnswerCannotBeMatched_NeverScores()
        {
            // The stored answer "Z" matches nothing, so no choice is right
            // and the review shows the stored value as the correct answer.
            List<QuizQuestion> questions = new List<QuizQuestion> { Q(1, "Z") };

            AttemptReview r = Review(questions, "A");

            Assert.AreEqual(0, r.CorrectCount);
            Assert.AreEqual("Z", r.Rows[0].CorrectAnswer);
        }

        [TestMethod]
        public void BuildReview_NoQuestions_ReturnsZeroWithoutError()
        {
            AttemptReview r = StudentSession.BuildReview(
                7, "Empty", new List<QuizQuestion>(), new string[0], TakenAt);

            Assert.AreEqual(0, r.Rows.Count);
            Assert.AreEqual(0.0, r.TotalMarks, 0.0001);
            Assert.AreEqual(0.0, r.Percent, 0.0001);
        }

        [TestMethod]
        public void BuildReview_CopiesQuizDetailsAndTime()
        {
            AttemptReview r = Review(FiveQuestions(), "A", "B", "C", "D", "A");

            Assert.AreEqual(7, r.QuizId);
            Assert.AreEqual("Sample Quiz", r.QuizTitle);
            Assert.AreEqual(TakenAt, r.TakenAt);
        }
    }
}
