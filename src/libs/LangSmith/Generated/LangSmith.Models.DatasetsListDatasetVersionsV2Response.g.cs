
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DatasetsListDatasetVersionsV2Response
    {
        /// <summary>
        /// Versions on this page, newest first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::LangSmith.DatasetVersion> Items { get; set; }

        /// <summary>
        /// Cursor for the next page. Null when this is the last page.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_cursor")]
        public string? NextCursor { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DatasetsListDatasetVersionsV2Response" /> class.
        /// </summary>
        /// <param name="items">
        /// Versions on this page, newest first.
        /// </param>
        /// <param name="nextCursor">
        /// Cursor for the next page. Null when this is the last page.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DatasetsListDatasetVersionsV2Response(
            global::System.Collections.Generic.IList<global::LangSmith.DatasetVersion> items,
            string? nextCursor)
        {
            this.Items = items ?? throw new global::System.ArgumentNullException(nameof(items));
            this.NextCursor = nextCursor;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DatasetsListDatasetVersionsV2Response" /> class.
        /// </summary>
        public DatasetsListDatasetVersionsV2Response()
        {
        }

    }
}