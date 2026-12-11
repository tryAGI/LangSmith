
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryQueryTraceResponseBody
    {
        /// <summary>
        /// `items` lists runs in the trace for the requested time window. Their order is unspecified; build the tree from `parent_run_id` and `dotted_order`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::LangSmith.QueryRunResponse>? Items { get; set; }

        /// <summary>
        /// `next_cursor` is the opaque cursor for the next page, or null when no runs remain. A page can hold fewer than `page_size` runs while `next_cursor` is set, so stop only when `next_cursor` is null. An empty page always has a null `next_cursor`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_cursor")]
        public string? NextCursor { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryQueryTraceResponseBody" /> class.
        /// </summary>
        /// <param name="items">
        /// `items` lists runs in the trace for the requested time window. Their order is unspecified; build the tree from `parent_run_id` and `dotted_order`.
        /// </param>
        /// <param name="nextCursor">
        /// `next_cursor` is the opaque cursor for the next page, or null when no runs remain. A page can hold fewer than `page_size` runs while `next_cursor` is set, so stop only when `next_cursor` is null. An empty page always has a null `next_cursor`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryQueryTraceResponseBody(
            global::System.Collections.Generic.IList<global::LangSmith.QueryRunResponse>? items,
            string? nextCursor)
        {
            this.Items = items;
            this.NextCursor = nextCursor;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryQueryTraceResponseBody" /> class.
        /// </summary>
        public QueryQueryTraceResponseBody()
        {
        }

    }
}