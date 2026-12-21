namespace devdeer.CoffeeCupApiAccess.Logic.Core
{
    using System;
    using System.Linq;
    using System.Text.Json;

    internal static class NumberHelper
    {
        #region methods

        /// <summary>
        /// Reads the current JSON number as <see cref="int" />. Fractional values are rounded half away from zero.
        /// </summary>
        /// <returns><c>true</c> if value can be casted to int, <c>false</c> for non-number tokens and out-of-range values.</returns>
        internal static bool TryReadInt32(ref Utf8JsonReader reader, out int value)
        {
            value = 0;
            if (reader.TokenType != JsonTokenType.Number)
            {
                // Value is not a number
                return false;
            }
            if (reader.TryGetInt32(out value))
            {
                // Values is a valid int
                return true;
            }
            if (!reader.TryGetDouble(out var doubleValue))
            {
                // Value is not a double
                return false;
            }
            // Rounding half away from zero
            var rounded = Math.Round(doubleValue, MidpointRounding.AwayFromZero);
            if (rounded < int.MinValue || rounded > int.MaxValue)
            {
                // value is out of range, so it cannot be casted to int
                return false;
            }
            // Casting rounded double to int and returning
            value = (int)rounded;
            return true;
        }

        #endregion
    }
}
