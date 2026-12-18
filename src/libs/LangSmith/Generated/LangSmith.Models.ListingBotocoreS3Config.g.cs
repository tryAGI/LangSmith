
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListingBotocoreS3Config
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("addressing_style")]
        public global::LangSmith.ListingBotocoreS3ConfigAddressingStyle? AddressingStyle { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("payload_signing_enabled")]
        public bool? PayloadSigningEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("us_east_1_regional_endpoint")]
        public global::LangSmith.ListingBotocoreS3ConfigUsEast1RegionalEndpoint? UsEast1RegionalEndpoint { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("use_accelerate_endpoint")]
        public bool? UseAccelerateEndpoint { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListingBotocoreS3Config" /> class.
        /// </summary>
        /// <param name="addressingStyle"></param>
        /// <param name="payloadSigningEnabled"></param>
        /// <param name="usEast1RegionalEndpoint"></param>
        /// <param name="useAccelerateEndpoint"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListingBotocoreS3Config(
            global::LangSmith.ListingBotocoreS3ConfigAddressingStyle? addressingStyle,
            bool? payloadSigningEnabled,
            global::LangSmith.ListingBotocoreS3ConfigUsEast1RegionalEndpoint? usEast1RegionalEndpoint,
            bool? useAccelerateEndpoint)
        {
            this.AddressingStyle = addressingStyle;
            this.PayloadSigningEnabled = payloadSigningEnabled;
            this.UsEast1RegionalEndpoint = usEast1RegionalEndpoint;
            this.UseAccelerateEndpoint = useAccelerateEndpoint;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListingBotocoreS3Config" /> class.
        /// </summary>
        public ListingBotocoreS3Config()
        {
        }

    }
}