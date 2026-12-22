namespace devdeer.CoffeeCupApiAccess.Tests.Logic.Core.Models
{
    using System;
    using System.Linq;
    using System.Text.Json.Serialization;

    using CoffeeCupApiAccess.Logic.Core;

    /// <summary>
    /// Represents a test type for integer values.
    /// </summary>
    internal class IntModel
    {
        #region properties

        /// <summary>
        /// Represents an integer value.
        /// </summary>
        [JsonPropertyName("value")]
        [JsonConverter(typeof(JsonIntConverter))]
        public int Value { get; set; }

        #endregion
    }
}
