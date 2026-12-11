using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace QuizManagementSystem.Tests
{
    [TestClass]
    public class PasswordRulesTests
    {
        [TestMethod]
        [DataRow("short", false)]
        [DataRow("1234567", false)]
        [DataRow("", false)]
        [DataRow(null, false)]
        [DataRow("12345678", true)]
        [DataRow("longenough1", true)]
        public void IsAcceptable_ChecksMinimumLength(string password, bool expected)
        {
            Assert.AreEqual(expected, PasswordRules.IsAcceptable(password));
        }
    }
}