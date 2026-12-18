
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListingListBulkExportRunsResponse
    {
        /// <summary>
        /// Runs on this page, oldest first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::LangSmith.ListingBulkExportRun> Items { get; set; }

        /// <summary>
        /// The cursor for the next page, or null after the last page.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_cursor")]
        public string? NextCursor { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListingListBulkExportRunsResponse" /> class.
        /// </summary>
        /// <param name="items">
        /// Runs on this page, oldest first.
        /// </param>
        /// <param name="nextCursor">
        /// The cursor for the next page, or null after the last page.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListingListBulkExportRunsResponse(
            global::System.Collections.Generic.IList<global::LangSmith.ListingBulkExportRun> items,
            string? nextCursor)
        {
            this.Items = items ?? throw new global::System.ArgumentNullException(nameof(items));
            this.NextCursor = nextCursor;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListingListBulkExportRunsResponse" /> class.
        /// </summary>
        public ListingListBulkExportRunsResponse()
        {
        }

    }
}