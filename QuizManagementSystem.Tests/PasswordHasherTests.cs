using System;
using System.Linq;
using System.Security.Cryptography;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace QuizManagementSystem.Tests
{
    // Tests for PasswordHasher (PasswordHasher.cs).
    // Stored format: "<iterations>.<base64 salt>.<base64 hash>"
    // Rules in the code: 16-byte salt, 32-byte hash, 600,000 iterations,
    // verification accepts stored iteration counts from 100,000 to 1,000,000.
    [TestClass]
    public class PasswordHasherTests
    {
        private const string Password = "Secret#123";

        [TestMethod]
        public void HashPassword_ReturnsIterationsSaltHash_InThreeParts()
        {
            string stored = PasswordHasher.HashPassword(Password);

            string[] parts = stored.Split('.');

            Assert.AreEqual(3, parts.Length);
            Assert.AreEqual("600000", parts[0]);
        }

        [TestMethod]
        public void HashPassword_SaltIs16Bytes_AndHashIs32Bytes()
        {
            string[] parts = PasswordHasher.HashPassword(Password).Split('.');

            Assert.AreEqual(16, Convert.FromBase64String(parts[1]).Length);
            Assert.AreEqual(32, Convert.FromBase64String(parts[2]).Length);
        }

        [TestMethod]
        public void HashPassword_DoesNotContainThePlainPassword()
        {
            string stored = PasswordHasher.HashPassword(Password);

            Assert.IsFalse(stored.Contains(Password));
        }

        [TestMethod]
        public void HashPassword_SamePasswordTwice_GivesDifferentStoredValues()
        {
            // Different random salts must give different results.
            string first = PasswordHasher.HashPassword(Password);
            string second = PasswordHasher.HashPassword(Password);

            Assert.AreNotEqual(first, second);
            Assert.AreNotEqual(first.Split('.')[1], second.Split('.')[1]);
        }

        [TestMethod]
        public void VerifyPassword_CorrectPassword_ReturnsTrue()
        {
            string stored = PasswordHasher.HashPassword(Password);

            Assert.IsTrue(PasswordHasher.VerifyPassword(Password, stored));
        }

        [TestMethod]
        public void VerifyPassword_WrongPassword_ReturnsFalse()
        {
            string stored = PasswordHasher.HashPassword(Password);

            Assert.IsFalse(PasswordHasher.VerifyPassword("secret#123", stored));
            Assert.IsFalse(PasswordHasher.VerifyPassword("", stored));
        }

        [TestMethod]
        public void VerifyPassword_TamperedHash_ReturnsFalse()
        {
            string[] parts = PasswordHasher.HashPassword(Password).Split('.');

            byte[] hash = Convert.FromBase64String(parts[2]);
            hash[0] ^= 0xFF;

            string tampered = parts[0] + "." + parts[1] + "." +
                Convert.ToBase64String(hash);

            Assert.IsFalse(PasswordHasher.VerifyPassword(Password, tampered));
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("notahash")]
        [DataRow("600000.onlytwoparts")]
        [DataRow("a.b.c.d")]
        [DataRow("abc.AAAA.AAAA")]
        public void VerifyPassword_MalformedStoredValue_ReturnsFalse(string stored)
        {
            Assert.IsFalse(PasswordHasher.VerifyPassword(Password, stored));
        }

        [TestMethod]
        public void VerifyPassword_NullStoredValueOrNullPassword_ReturnsFalse()
        {
            string stored = PasswordHasher.HashPassword(Password);

            Assert.IsFalse(PasswordHasher.VerifyPassword(Password, null));
            Assert.IsFalse(PasswordHasher.VerifyPassword(null, stored));
        }

        [TestMethod]
        [DataRow("99999")]      // below the accepted minimum (100,000)
        [DataRow("1000001")]    // above the accepted maximum (1,000,000)
        public void VerifyPassword_IterationCountOutsideAllowedRange_ReturnsFalse(
            string iterations)
        {
            string[] parts = PasswordHasher.HashPassword(Password).Split('.');

            string changed = iterations + "." + parts[1] + "." + parts[2];

            Assert.IsFalse(PasswordHasher.VerifyPassword(Password, changed));
        }

        [TestMethod]
        public void VerifyPassword_WrongSaltOrHashLength_ReturnsFalse()
        {
            string[] parts = PasswordHasher.HashPassword(Password).Split('.');

            string shortSalt = parts[0] + "." +
                Convert.ToBase64String(new byte[8]) + "." + parts[2];

            string shortHash = parts[0] + "." + parts[1] + "." +
                Convert.ToBase64String(new byte[16]);

            Assert.IsFalse(PasswordHasher.VerifyPassword(Password, shortSalt));
            Assert.IsFalse(PasswordHasher.VerifyPassword(Password, shortHash));
        }

        [TestMethod]
        public void VerifyPassword_UsesTheIterationCountStoredWithTheHash()
        {
            // A hash created earlier with 100,000 iterations (the lowest
            // accepted value) must still verify: the stored count is used,
            // not the current 600,000.
            byte[] salt = Enumerable.Range(1, 16).Select(i => (byte)i).ToArray();
            byte[] hash;

            using (var pbkdf2 = new Rfc2898DeriveBytes(Password, salt, 100000))
            {
                hash = pbkdf2.GetBytes(32);
            }

            string stored = "100000." + Convert.ToBase64String(salt) + "." +
                Convert.ToBase64String(hash);

            Assert.IsTrue(PasswordHasher.VerifyPassword(Password, stored));
            Assert.IsFalse(PasswordHasher.VerifyPassword("other", stored));
        }
    }
}
