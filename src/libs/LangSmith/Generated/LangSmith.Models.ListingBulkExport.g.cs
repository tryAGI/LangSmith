
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListingBulkExport
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("all_experiments")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool AllExperiments { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bulk_export_destination_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid BulkExportDestinationId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("compression")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.ListingBulkExportCompressionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.ListingBulkExportCompression Compression { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_time")]
        public global::System.DateTime? EndTime { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("export_fields")]
        public global::System.Collections.Generic.IList<string>? ExportFields { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filter")]
        public string? Filter { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("finished_at")]
        public global::System.DateTime? FinishedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.ListingBulkExportFormatJsonConverter))]
        public global::LangSmith.ListingBulkExportFormat Format { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("format_version")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.ListingBulkExportFormatVersionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.ListingBulkExportFormatVersion FormatVersion { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("interval_hours")]
        public int? IntervalHours { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_rollup_disabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsRollupDisabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_id")]
        public global::System.Guid? SessionId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_bulk_export_id")]
        public global::System.Guid? SourceBulkExportId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_time")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime StartTime { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.ListingBulkExportStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.ListingBulkExportStatus Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tenant_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid TenantId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListingBulkExport" /> class.
        /// </summary>
        /// <param name="allExperiments"></param>
        /// <param name="bulkExportDestinationId"></param>
        /// <param name="compression"></param>
        /// <param name="createdAt"></param>
        /// <param name="formatVersion"></param>
        /// <param name="id"></param>
        /// <param name="isRollupDisabled"></param>
        /// <param name="startTime"></param>
        /// <param name="status"></param>
        /// <param name="tenantId"></param>
        /// <param name="updatedAt"></param>
        /// <param name="endTime"></param>
        /// <param name="exportFields"></param>
        /// <param name="filter"></param>
        /// <param name="finishedAt"></param>
        /// <param name="format"></param>
        /// <param name="intervalHours"></param>
        /// <param name="sessionId"></param>
        /// <param name="sourceBulkExportId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListingBulkExport(
            bool allExperiments,
            global::System.Guid bulkExportDestinationId,
            global::LangSmith.ListingBulkExportCompression compression,
            global::System.DateTime createdAt,
            global::LangSmith.ListingBulkExportFormatVersion formatVersion,
            global::System.Guid id,
            bool isRollupDisabled,
            global::System.DateTime startTime,
            global::LangSmith.ListingBulkExportStatus status,
            global::System.Guid tenantId,
            global::System.DateTime updatedAt,
            global::System.DateTime? endTime,
            global::System.Collections.Generic.IList<string>? exportFields,
            string? filter,
            global::System.DateTime? finishedAt,
            global::LangSmith.ListingBulkExportFormat format,
            int? intervalHours,
            global::System.Guid? sessionId,
            global::System.Guid? sourceBulkExportId)
        {
            this.AllExperiments = allExperiments;
            this.BulkExportDestinationId = bulkExportDestinationId;
            this.Compression = compression;
            this.CreatedAt = createdAt;
            this.EndTime = endTime;
            this.ExportFields = exportFields;
            this.Filter = filter;
            this.FinishedAt = finishedAt;
            this.Format = format;
            this.FormatVersion = formatVersion;
            this.Id = id;
            this.IntervalHours = intervalHours;
            this.IsRollupDisabled = isRollupDisabled;
            this.SessionId = sessionId;
            this.SourceBulkExportId = sourceBulkExportId;
            this.StartTime = startTime;
            this.Status = status;
            this.TenantId = tenantId;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListingBulkExport" /> class.
        /// </summary>
        public ListingBulkExport()
        {
        }

    }
}