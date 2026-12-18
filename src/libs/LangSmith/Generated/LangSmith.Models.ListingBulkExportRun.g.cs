
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListingBulkExportRun
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bulk_export_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid BulkExportId { get; set; }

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
        [global::System.Text.Json.Serialization.JsonPropertyName("errors")]
        public object? Errors { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("finished_at")]
        public global::System.DateTime? FinishedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.ListingRunMetadata Metadata { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("retry_number")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int RetryNumber { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_id")]
        public global::System.Guid? SessionId { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.ListingBulkExportRunStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.ListingBulkExportRunStatus Status { get; set; }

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
        /// Initializes a new instance of the <see cref="ListingBulkExportRun" /> class.
        /// </summary>
        /// <param name="bulkExportId"></param>
        /// <param name="createdAt"></param>
        /// <param name="id"></param>
        /// <param name="metadata"></param>
        /// <param name="retryNumber"></param>
        /// <param name="startTime"></param>
        /// <param name="status"></param>
        /// <param name="updatedAt"></param>
        /// <param name="endTime"></param>
        /// <param name="errors"></param>
        /// <param name="finishedAt"></param>
        /// <param name="sessionId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListingBulkExportRun(
            global::System.Guid bulkExportId,
            global::System.DateTime createdAt,
            global::System.Guid id,
            global::LangSmith.ListingRunMetadata metadata,
            int retryNumber,
            global::System.DateTime startTime,
            global::LangSmith.ListingBulkExportRunStatus status,
            global::System.DateTime updatedAt,
            global::System.DateTime? endTime,
            object? errors,
            global::System.DateTime? finishedAt,
            global::System.Guid? sessionId)
        {
            this.BulkExportId = bulkExportId;
            this.CreatedAt = createdAt;
            this.EndTime = endTime;
            this.Errors = errors;
            this.FinishedAt = finishedAt;
            this.Id = id;
            this.Metadata = metadata ?? throw new global::System.ArgumentNullException(nameof(metadata));
            this.RetryNumber = retryNumber;
            this.SessionId = sessionId;
            this.StartTime = startTime;
            this.Status = status;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListingBulkExportRun" /> class.
        /// </summary>
        public ListingBulkExportRun()
        {
        }

    }
}