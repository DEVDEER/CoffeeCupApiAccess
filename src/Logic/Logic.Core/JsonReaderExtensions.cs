namespace devdeer.CoffeeCupApiAccess.Logic.Core
{
    using System;
    using System.Linq;
    using System.Text.Json;

    /// <summary>
    /// Provides extensions for <see cref="Utf8JsonReader" /> for values parsing.
    /// </summary>
    internal static class JsonReaderExtensions
    {
        #region methods

        /// <summary>
        /// Tries to parse the current JSON token value from the source as <see cref="Int32" /> (rounded if applicable)
        /// and returns a value that indicates whether the operation succeeded.
        /// </summary>
        /// <param name="reader">The UTF-8 JSON reader positioned on the token to parse.</param>
        /// <param name="value">
        /// When this method returns, contains a half-away from zero rounded value equivalent to the current
        /// JSON number if the conversion succeeded, or 0 if the conversion failed.
        /// </param>
        /// <returns>
        /// <c>true</c> if value can be casted to <see cref="Int32" />, <c>false</c> for non-number tokens and out-of-range
        /// values.
        /// </returns>
        internal static bool TryGetRoundedInt32(ref this Utf8JsonReader reader, out int value)
        {
            value = 0;
            if (reader.TokenType != JsonTokenType.Number)
            {
                return false;
            }
            if (reader.TryGetInt32(out value))
            {
                return true;
            }
            if (!reader.TryGetDouble(out var doubleValue))
            {
                return false;
            }
            var rounded = Math.Round(doubleValue, MidpointRounding.AwayFromZero);
            if (rounded < int.MinValue || rounded > int.MaxValue)
            {
                // Calue is out of range, so it cannot be casted to int
                return false;
            }
            value = (int)rounded;
            return true;
        }

        #endregion
    }
}
