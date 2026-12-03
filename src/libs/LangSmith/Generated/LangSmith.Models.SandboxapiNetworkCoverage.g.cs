
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxapiNetworkCoverage
    {
        /// <summary>
        /// This is persisted loss disposition only, not every missing observation.<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("acknowledged_dropped")]
        public string? AcknowledgedDropped { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// Registration does not establish that a source is healthy or complete.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("registered_sources")]
        public global::System.Collections.Generic.IList<string>? RegisteredSources { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("retention_truncated")]
        public bool? RetentionTruncated { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state")]
        public string? State { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiNetworkCoverage" /> class.
        /// </summary>
        /// <param name="acknowledgedDropped">
        /// This is persisted loss disposition only, not every missing observation.<br/>
        /// Example: 0
        /// </param>
        /// <param name="reason"></param>
        /// <param name="registeredSources">
        /// Registration does not establish that a source is healthy or complete.
        /// </param>
        /// <param name="retentionTruncated"></param>
        /// <param name="state"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxapiNetworkCoverage(
            string? acknowledgedDropped,
            string? reason,
            global::System.Collections.Generic.IList<string>? registeredSources,
            bool? retentionTruncated,
            string? state)
        {
            this.AcknowledgedDropped = acknowledgedDropped;
            this.Reason = reason;
            this.RegisteredSources = registeredSources;
            this.RetentionTruncated = retentionTruncated;
            this.State = state;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiNetworkCoverage" /> class.
        /// </summary>
        public SandboxapiNetworkCoverage()
        {
        }

    }
}