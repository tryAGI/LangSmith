
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListingListBulkExportDestinationsResponse
    {
        /// <summary>
        /// Destinations on this page, newest first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::LangSmith.ListingBulkExportDestination> Items { get; set; }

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
        /// Initializes a new instance of the <see cref="ListingListBulkExportDestinationsResponse" /> class.
        /// </summary>
        /// <param name="items">
        /// Destinations on this page, newest first.
        /// </param>
        /// <param name="nextCursor">
        /// The cursor for the next page, or null after the last page.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListingListBulkExportDestinationsResponse(
            global::System.Collections.Generic.IList<global::LangSmith.ListingBulkExportDestination> items,
            string? nextCursor)
        {
            this.Items = items ?? throw new global::System.ArgumentNullException(nameof(items));
            this.NextCursor = nextCursor;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListingListBulkExportDestinationsResponse" /> class.
        /// </summary>
        public ListingListBulkExportDestinationsResponse()
        {
        }

    }
}