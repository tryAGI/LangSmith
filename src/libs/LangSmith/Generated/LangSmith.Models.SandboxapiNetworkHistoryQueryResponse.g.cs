
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxapiNetworkHistoryQueryResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("coverage")]
        public global::LangSmith.SandboxapiNetworkCoverage? Coverage { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::LangSmith.SandboxapiNetworkActivity>? Items { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_cursor")]
        public string? NextCursor { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("snapshot_at")]
        public global::System.DateTime? SnapshotAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tail_cursor")]
        public string? TailCursor { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tail_overflow")]
        public bool? TailOverflow { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiNetworkHistoryQueryResponse" /> class.
        /// </summary>
        /// <param name="coverage"></param>
        /// <param name="items"></param>
        /// <param name="nextCursor"></param>
        /// <param name="snapshotAt"></param>
        /// <param name="tailCursor"></param>
        /// <param name="tailOverflow"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxapiNetworkHistoryQueryResponse(
            global::LangSmith.SandboxapiNetworkCoverage? coverage,
            global::System.Collections.Generic.IList<global::LangSmith.SandboxapiNetworkActivity>? items,
            string? nextCursor,
            global::System.DateTime? snapshotAt,
            string? tailCursor,
            bool? tailOverflow)
        {
            this.Coverage = coverage;
            this.Items = items;
            this.NextCursor = nextCursor;
            this.SnapshotAt = snapshotAt;
            this.TailCursor = tailCursor;
            this.TailOverflow = tailOverflow;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiNetworkHistoryQueryResponse" /> class.
        /// </summary>
        public SandboxapiNetworkHistoryQueryResponse()
        {
        }

    }
}