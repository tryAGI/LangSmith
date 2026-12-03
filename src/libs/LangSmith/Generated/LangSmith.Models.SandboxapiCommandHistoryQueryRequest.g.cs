
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxapiCommandHistoryQueryRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cursor")]
        public string? Cursor { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filters")]
        public global::LangSmith.SandboxapiCommandHistoryFilters? Filters { get; set; }

        /// <summary>
        /// Maximum commands per page.<br/>
        /// Default Value: 20
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("page_size")]
        public int? PageSize { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("since")]
        public string? Since { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiCommandHistoryQueryRequest" /> class.
        /// </summary>
        /// <param name="cursor"></param>
        /// <param name="filters"></param>
        /// <param name="pageSize">
        /// Maximum commands per page.<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="since"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxapiCommandHistoryQueryRequest(
            string? cursor,
            global::LangSmith.SandboxapiCommandHistoryFilters? filters,
            int? pageSize,
            string? since)
        {
            this.Cursor = cursor;
            this.Filters = filters;
            this.PageSize = pageSize;
            this.Since = since;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiCommandHistoryQueryRequest" /> class.
        /// </summary>
        public SandboxapiCommandHistoryQueryRequest()
        {
        }

    }
}