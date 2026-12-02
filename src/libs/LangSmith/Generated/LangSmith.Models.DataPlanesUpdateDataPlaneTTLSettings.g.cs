
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DataPlanesUpdateDataPlaneTTLSettings
    {
        /// <summary>
        /// Enabled turns blob retention on or off. Keeps its value when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// LongDays is the long blob retention period in days. Must be greater than zero. Keeps its value when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("long_days")]
        public int? LongDays { get; set; }

        /// <summary>
        /// ShortDays is the short retention in days, greater than zero and at most long_days (the stored value when long_days is omitted). Keeps its value when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("short_days")]
        public int? ShortDays { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesUpdateDataPlaneTTLSettings" /> class.
        /// </summary>
        /// <param name="enabled">
        /// Enabled turns blob retention on or off. Keeps its value when omitted.
        /// </param>
        /// <param name="longDays">
        /// LongDays is the long blob retention period in days. Must be greater than zero. Keeps its value when omitted.
        /// </param>
        /// <param name="shortDays">
        /// ShortDays is the short retention in days, greater than zero and at most long_days (the stored value when long_days is omitted). Keeps its value when omitted.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DataPlanesUpdateDataPlaneTTLSettings(
            bool? enabled,
            int? longDays,
            int? shortDays)
        {
            this.Enabled = enabled;
            this.LongDays = longDays;
            this.ShortDays = shortDays;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesUpdateDataPlaneTTLSettings" /> class.
        /// </summary>
        public DataPlanesUpdateDataPlaneTTLSettings()
        {
        }

    }
}