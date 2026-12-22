namespace devdeer.CoffeeCupApiAccess.Tests.Logic.Core
{
    using System;
    using System.Linq;
    using System.Text;
    using System.Text.Json;

    using CoffeeCupApiAccess.Logic.Core;

    using Models;

    using NUnit.Framework;

    /// <summary>
    /// Contains tests for <see cref="JsonReaderExtensions" />.
    /// </summary>
    [TestFixture]
    public class JsonReaderExtensionsTests
    {
        #region methods

        /// <summary>
        /// Tests <see cref="JsonIntConverter" /> end-to-end via <see cref="JsonSerializer" />.
        /// </summary>
        [TestCase("""{"value":100.25}""", 100)]
        [TestCase("""{"value":null}""", 0)]
        [TestCase("""{"value":3e9}""", 0)]
        public void JsonIntConverter_Deserialize_ReturnsExpected(string json, int expected)
        {
            // Arrange
            // (input is provided by the test case)
            // Act
            var result = JsonSerializer.Deserialize<IntModel>(json);
            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Value, Is.EqualTo(expected));
        }

        /// <summary>
        /// Tests <see cref="JsonNullableIntConverter" /> end-to-end via <see cref="JsonSerializer" />.
        /// </summary>
        [TestCase("""{"value":100.25}""", 100)]
        [TestCase("""{"value":null}""", null)]
        [TestCase("""{"value":3e9}""", null)]
        public void JsonNullableIntConverter_Deserialize_ReturnsExpected(string json, int? expected)
        {
            // Arrange
            // (input is provided by the test case)
            // Act
            var result = JsonSerializer.Deserialize<NullableIntModel>(json);
            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Value, Is.EqualTo(expected));
        }

        /// <summary>
        /// Tests that non-number tokens are rejected without throwing.
        /// </summary>
        [TestCase("null")]
        [TestCase("\"100\"")]
        [TestCase("true")]
        public void TryGetRoundedInt32_NonNumberToken_ReturnsFalse(string json)
        {
            // Arrange
            var reader = CreateReader(json);
            // Act
            var success = reader.TryGetRoundedInt32(out var value);
            // Assert
            Assert.That(success, Is.False);
            Assert.That(value, Is.EqualTo(0));
        }

        /// <summary>
        /// Tests that numbers outside the int range are rejected instead of being cast.
        /// </summary>
        [TestCase("3e9")]
        [TestCase("-3e9")]
        [TestCase("2147483648")]
        [TestCase("2147483647.6")]
        public void TryGetRoundedInt32_OutOfRange_ReturnsFalse(string json)
        {
            // Arrange
            var reader = CreateReader(json);
            // Act
            var success = reader.TryGetRoundedInt32(out var value);
            // Assert
            Assert.That(success, Is.False);
            Assert.That(value, Is.EqualTo(0));
        }

        /// <summary>
        /// Tests that valid JSON numbers are read and rounded half away from zero.
        /// </summary>
        [TestCase("100", 100)]
        [TestCase("0", 0)]
        [TestCase("-5", -5)]
        [TestCase("100.25", 100)]
        [TestCase("100.5", 101)]
        [TestCase("100.75", 101)]
        [TestCase("-2.5", -3)]
        [TestCase("-2.4", -2)]
        [TestCase("2147483647.49", int.MaxValue)]
        [TestCase("-2147483648,49", int.MinValue)]
        [TestCase("1e2", 100)]
        public void TryGetRoundedInt32_ValidNumber_ReturnsRoundedValue(string json, int expected)
        {
            // Arrange
            var reader = CreateReader(json);
            // Act
            var success = reader.TryGetRoundedInt32(out var value);
            // Assert
            Assert.That(success, Is.True);
            Assert.That(value, Is.EqualTo(expected));
        }

        /// <summary>
        /// Creates a reader positioned on the first token of <paramref name="json" />.
        /// </summary>
        /// <param name="json">JSON-object as string.</param>
        /// <returns>JSON-reader of <paramref name="json" />.</returns>
        private static Utf8JsonReader CreateReader(string json)
        {
            var reader = new Utf8JsonReader(Encoding.UTF8.GetBytes(json));
            reader.Read();
            return reader;
        }

        #endregion
    }
}
