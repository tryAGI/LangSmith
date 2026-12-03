
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxapiCommandHistoryFilters
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("search_contains")]
        public string? SearchContains { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("started_after")]
        public global::System.DateTime? StartedAfter { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("started_before")]
        public global::System.DateTime? StartedBefore { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public global::System.Collections.Generic.IList<global::LangSmith.SandboxapiCommandHistoryStatus>? Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transport")]
        public global::System.Collections.Generic.IList<global::LangSmith.SandboxapiCommandHistoryFiltersTransportItem>? Transport { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiCommandHistoryFilters" /> class.
        /// </summary>
        /// <param name="searchContains"></param>
        /// <param name="startedAfter"></param>
        /// <param name="startedBefore"></param>
        /// <param name="status"></param>
        /// <param name="transport"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxapiCommandHistoryFilters(
            string? searchContains,
            global::System.DateTime? startedAfter,
            global::System.DateTime? startedBefore,
            global::System.Collections.Generic.IList<global::LangSmith.SandboxapiCommandHistoryStatus>? status,
            global::System.Collections.Generic.IList<global::LangSmith.SandboxapiCommandHistoryFiltersTransportItem>? transport)
        {
            this.SearchContains = searchContains;
            this.StartedAfter = startedAfter;
            this.StartedBefore = startedBefore;
            this.Status = status;
            this.Transport = transport;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiCommandHistoryFilters" /> class.
        /// </summary>
        public SandboxapiCommandHistoryFilters()
        {
        }

    }
}