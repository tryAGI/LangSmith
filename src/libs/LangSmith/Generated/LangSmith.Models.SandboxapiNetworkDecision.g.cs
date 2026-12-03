
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxapiNetworkDecision
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("layer")]
        public string? Layer { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("revision")]
        public string? Revision { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("verdict")]
        public string? Verdict { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiNetworkDecision" /> class.
        /// </summary>
        /// <param name="layer"></param>
        /// <param name="reason"></param>
        /// <param name="revision"></param>
        /// <param name="verdict"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxapiNetworkDecision(
            string? layer,
            string? reason,
            string? revision,
            string? verdict)
        {
            this.Layer = layer;
            this.Reason = reason;
            this.Revision = revision;
            this.Verdict = verdict;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiNetworkDecision" /> class.
        /// </summary>
        public SandboxapiNetworkDecision()
        {
        }

    }
}