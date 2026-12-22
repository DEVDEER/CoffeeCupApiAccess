namespace devdeer.CoffeeCupApiAccess.Tests.Logic.Core.Models
{
    using System;
    using System.Linq;
    using System.Text.Json.Serialization;

    using CoffeeCupApiAccess.Logic.Core;

    /// <summary>
    /// Represents a test type for nullable integer values.
    /// </summary>
    internal class NullableIntModel
    {
        #region properties

        /// <summary>
        /// Represents a nullable integer value.
        /// </summary>
        [JsonPropertyName("value")]
        [JsonConverter(typeof(JsonNullableIntConverter))]
        public int? Value { get; set; }

        #endregion
    }
}
