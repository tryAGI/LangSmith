
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListingRunProgress
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("export_path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ExportPath { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("exported_files")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> ExportedFiles { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("latest_cursor")]
        public string? LatestCursor { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pending_upload")]
        public global::LangSmith.ListingPendingUpload? PendingUpload { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rows_written")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int RowsWritten { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListingRunProgress" /> class.
        /// </summary>
        /// <param name="exportPath"></param>
        /// <param name="exportedFiles"></param>
        /// <param name="rowsWritten"></param>
        /// <param name="latestCursor"></param>
        /// <param name="pendingUpload"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListingRunProgress(
            string exportPath,
            global::System.Collections.Generic.IList<string> exportedFiles,
            int rowsWritten,
            string? latestCursor,
            global::LangSmith.ListingPendingUpload? pendingUpload)
        {
            this.ExportPath = exportPath ?? throw new global::System.ArgumentNullException(nameof(exportPath));
            this.ExportedFiles = exportedFiles ?? throw new global::System.ArgumentNullException(nameof(exportedFiles));
            this.LatestCursor = latestCursor;
            this.PendingUpload = pendingUpload;
            this.RowsWritten = rowsWritten;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListingRunProgress" /> class.
        /// </summary>
        public ListingRunProgress()
        {
        }

    }
}