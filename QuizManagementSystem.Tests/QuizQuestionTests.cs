using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace QuizManagementSystem.Tests
{
    // Tests for QuizQuestion.CorrectIndex() (StudentSession.cs).
    // Returns 0..3 for options A..D, or -1 when the stored answer cannot be
    // matched. Accepted forms in the code: a letter, "OPTION X" / "OPTIONX",
    // or the text of one of the options.
    [TestClass]
    public class QuizQuestionTests
    {
        private static QuizQuestion Make(string correct,
            string a = "Alpha", string b = "Beta",
            string c = "Gamma", string d = "Delta")
        {
            QuizQuestion q = new QuizQuestion();
            q.Text = "Question?";
            q.Options[0] = a;
            q.Options[1] = b;
            q.Options[2] = c;
            q.Options[3] = d;
            q.Correct = correct;
            return q;
        }

        [TestMethod]
        [DataRow("A", 0)]
        [DataRow("B", 1)]
        [DataRow("C", 2)]
        [DataRow("D", 3)]
        public void CorrectIndex_UpperCaseLetter_ReturnsPosition(
            string stored, int expected)
        {
            Assert.AreEqual(expected, Make(stored).CorrectIndex());
        }

        [TestMethod]
        [DataRow("a", 0)]
        [DataRow("c", 2)]
        [DataRow(" b ", 1)]
        [DataRow("\td\n", 3)]
        public void CorrectIndex_LowerCaseOrPaddedLetter_ReturnsPosition(
            string stored, int expected)
        {
            Assert.AreEqual(expected, Make(stored).CorrectIndex());
        }

        [TestMethod]
        [DataRow("Option A", 0)]
        [DataRow("option b", 1)]
        [DataRow("OptionC", 2)]
        [DataRow("OPTION D", 3)]
        public void CorrectIndex_OptionLabel_ReturnsPosition(
            string stored, int expected)
        {
            Assert.AreEqual(expected, Make(stored).CorrectIndex());
        }

        [TestMethod]
        public void CorrectIndex_StoredAsOptionText_MatchesIgnoringCase()
        {
            Assert.AreEqual(1, Make("beta").CorrectIndex());
            Assert.AreEqual(3, Make("  DELTA ").CorrectIndex());
        }

        [TestMethod]
        public void CorrectIndex_TrueFalseQuestion_LetterAIsTrueAndBIsFalse()
        {
            // How AddQuestionForm saves True/False: A = True, B = False.
            Assert.AreEqual(0, Make("A", "True", "False", "", "").CorrectIndex());
            Assert.AreEqual(1, Make("B", "True", "False", "", "").CorrectIndex());
        }

        [TestMethod]
        public void CorrectIndex_TrueFalseStoredAsText_MatchesTheOption()
        {
            Assert.AreEqual(0, Make("True", "True", "False", "", "").CorrectIndex());
            Assert.AreEqual(1, Make("false", "True", "False", "", "").CorrectIndex());
        }

        [TestMethod]
        public void CorrectIndex_LetterTakesPriorityOverMatchingText()
        {
            // "B" is a valid letter, so it is read as option B even though
            // option A's text happens to be "B".
            QuizQuestion q = Make("B", a: "B");

            Assert.AreEqual(1, q.CorrectIndex());
        }

        [TestMethod]
        public void CorrectIndex_EmptyOrNull_ReturnsMinusOne()
        {
            Assert.AreEqual(-1, Make("").CorrectIndex());
            Assert.AreEqual(-1, Make("   ").CorrectIndex());
            Assert.AreEqual(-1, Make(null).CorrectIndex());
        }

        [TestMethod]
        [DataRow("E")]
        [DataRow("Z")]
        [DataRow("AB")]
        [DataRow("OPTION")]
        [DataRow("Option E")]
        [DataRow("Something else")]
        public void CorrectIndex_UnmatchableValue_ReturnsMinusOne(string stored)
        {
            Assert.AreEqual(-1, Make(stored).CorrectIndex());
        }

        [TestMethod]
        public void CorrectIndex_OptionsNotSet_DoesNotThrow()
        {
            // A new QuizQuestion has four null options.
            QuizQuestion q = new QuizQuestion();
            q.Correct = "something";

            Assert.AreEqual(-1, q.CorrectIndex());
        }
    }
}
