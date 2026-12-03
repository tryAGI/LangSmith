
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxapiCommandHistoryQueryResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::LangSmith.SandboxapiCommandHistory>? Items { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_cursor")]
        public string? NextCursor { get; set; }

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
        /// Initializes a new instance of the <see cref="SandboxapiCommandHistoryQueryResponse" /> class.
        /// </summary>
        /// <param name="items"></param>
        /// <param name="nextCursor"></param>
        /// <param name="tailCursor"></param>
        /// <param name="tailOverflow"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxapiCommandHistoryQueryResponse(
            global::System.Collections.Generic.IList<global::LangSmith.SandboxapiCommandHistory>? items,
            string? nextCursor,
            string? tailCursor,
            bool? tailOverflow)
        {
            this.Items = items;
            this.NextCursor = nextCursor;
            this.TailCursor = tailCursor;
            this.TailOverflow = tailOverflow;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiCommandHistoryQueryResponse" /> class.
        /// </summary>
        public SandboxapiCommandHistoryQueryResponse()
        {
        }

    }
}