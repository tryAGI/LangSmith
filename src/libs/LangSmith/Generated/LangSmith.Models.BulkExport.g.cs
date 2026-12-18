
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BulkExport
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bulk_export_destination_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid BulkExportDestinationId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_id")]
        public global::System.Guid? SessionId { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("all_experiments")]
        public bool? AllExperiments { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_time")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime StartTime { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_time")]
        public global::System.DateTime? EndTime { get; set; }

        /// <summary>
        /// LangSmith filter expression that selects the runs to export. On LangSmith Cloud and supported self-hosted installations, use v2 syntax, for example run_type:llm. See https://docs.langchain.com/langsmith/filter-traces#query-syntax. On self-hosted installations without v2 export filters, use function-style syntax, for example eq(run_type, "llm"). See https://docs.langchain.com/langsmith/trace-query-syntax#filter-query-language.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filter")]
        public string? Filter { get; set; }

        /// <summary>
        /// Default Value: Parquet
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.BulkExportFormatJsonConverter))]
        public global::LangSmith.BulkExportFormat? Format { get; set; }

        /// <summary>
        /// Enum for bulk export format versions.<br/>
        /// Default Value: v1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("format_version")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.BulkExportFormatVersionJsonConverter))]
        public global::LangSmith.BulkExportFormatVersion? FormatVersion { get; set; }

        /// <summary>
        /// Default Value: zstandard
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("compression")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.BulkExportCompressionJsonConverter))]
        public global::LangSmith.BulkExportCompression? Compression { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_rollup_disabled")]
        public bool? IsRollupDisabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("interval_hours")]
        public int? IntervalHours { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("export_fields")]
        public global::System.Collections.Generic.IList<string>? ExportFields { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tenant_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid TenantId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.BulkExportStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.BulkExportStatus Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("finished_at")]
        public global::System.DateTime? FinishedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_bulk_export_id")]
        public global::System.Guid? SourceBulkExportId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BulkExport" /> class.
        /// </summary>
        /// <param name="bulkExportDestinationId"></param>
        /// <param name="startTime"></param>
        /// <param name="id"></param>
        /// <param name="tenantId"></param>
        /// <param name="status"></param>
        /// <param name="createdAt"></param>
        /// <param name="updatedAt"></param>
        /// <param name="sessionId"></param>
        /// <param name="allExperiments">
        /// Default Value: false
        /// </param>
        /// <param name="endTime"></param>
        /// <param name="filter">
        /// LangSmith filter expression that selects the runs to export. On LangSmith Cloud and supported self-hosted installations, use v2 syntax, for example run_type:llm. See https://docs.langchain.com/langsmith/filter-traces#query-syntax. On self-hosted installations without v2 export filters, use function-style syntax, for example eq(run_type, "llm"). See https://docs.langchain.com/langsmith/trace-query-syntax#filter-query-language.
        /// </param>
        /// <param name="format">
        /// Default Value: Parquet
        /// </param>
        /// <param name="formatVersion">
        /// Enum for bulk export format versions.<br/>
        /// Default Value: v1
        /// </param>
        /// <param name="compression">
        /// Default Value: zstandard
        /// </param>
        /// <param name="isRollupDisabled">
        /// Default Value: false
        /// </param>
        /// <param name="intervalHours"></param>
        /// <param name="exportFields"></param>
        /// <param name="finishedAt"></param>
        /// <param name="sourceBulkExportId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BulkExport(
            global::System.Guid bulkExportDestinationId,
            global::System.DateTime startTime,
            global::System.Guid id,
            global::System.Guid tenantId,
            global::LangSmith.BulkExportStatus status,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            global::System.Guid? sessionId,
            bool? allExperiments,
            global::System.DateTime? endTime,
            string? filter,
            global::LangSmith.BulkExportFormat? format,
            global::LangSmith.BulkExportFormatVersion? formatVersion,
            global::LangSmith.BulkExportCompression? compression,
            bool? isRollupDisabled,
            int? intervalHours,
            global::System.Collections.Generic.IList<string>? exportFields,
            global::System.DateTime? finishedAt,
            global::System.Guid? sourceBulkExportId)
        {
            this.BulkExportDestinationId = bulkExportDestinationId;
            this.SessionId = sessionId;
            this.AllExperiments = allExperiments;
            this.StartTime = startTime;
            this.EndTime = endTime;
            this.Filter = filter;
            this.Format = format;
            this.FormatVersion = formatVersion;
            this.Compression = compression;
            this.IsRollupDisabled = isRollupDisabled;
            this.IntervalHours = intervalHours;
            this.ExportFields = exportFields;
            this.Id = id;
            this.TenantId = tenantId;
            this.Status = status;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.FinishedAt = finishedAt;
            this.SourceBulkExportId = sourceBulkExportId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BulkExport" /> class.
        /// </summary>
        public BulkExport()
        {
        }

    }
}