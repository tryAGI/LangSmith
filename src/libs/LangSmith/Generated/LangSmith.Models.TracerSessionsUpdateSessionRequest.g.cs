
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class TracerSessionsUpdateSessionRequest
    {
        /// <summary>
        /// The project's default dataset, used when adding its runs to a dataset. Null clears it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_dataset_id")]
        public global::System.Guid? DefaultDatasetId { get; set; }

        /// <summary>
        /// Project description. Null clears it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// When the project ended, as an ISO 8601 timestamp. Null clears it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_time")]
        public global::System.DateTime? EndTime { get; set; }

        /// <summary>
        /// Project metadata. Its top-level keys are merged into the existing value; a key set to null is removed. Null clears all of it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extra")]
        public object? Extra { get; set; }

        /// <summary>
        /// Retention in days for traces while trace_tier is LONG_LIVED. One of the deployment's allowed values (allowed_longlived_ttl_days in /info). The value is kept while trace_tier is SHORT_LIVED. Null means the project uses the workspace retention.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("longlived_ttl_days")]
        public int? LonglivedTtlDays { get; set; }

        /// <summary>
        /// New project name. Cannot be null.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Retention tier for new traces: LONG_LIVED or SHORT_LIVED. Changing it requires the permission to increase or decrease the project's trace tier.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trace_tier")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.TracerSessionsUpdateSessionRequestTraceTierJsonConverter))]
        public global::LangSmith.TracerSessionsUpdateSessionRequestTraceTier? TraceTier { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TracerSessionsUpdateSessionRequest" /> class.
        /// </summary>
        /// <param name="defaultDatasetId">
        /// The project's default dataset, used when adding its runs to a dataset. Null clears it.
        /// </param>
        /// <param name="description">
        /// Project description. Null clears it.
        /// </param>
        /// <param name="endTime">
        /// When the project ended, as an ISO 8601 timestamp. Null clears it.
        /// </param>
        /// <param name="extra">
        /// Project metadata. Its top-level keys are merged into the existing value; a key set to null is removed. Null clears all of it.
        /// </param>
        /// <param name="longlivedTtlDays">
        /// Retention in days for traces while trace_tier is LONG_LIVED. One of the deployment's allowed values (allowed_longlived_ttl_days in /info). The value is kept while trace_tier is SHORT_LIVED. Null means the project uses the workspace retention.
        /// </param>
        /// <param name="name">
        /// New project name. Cannot be null.
        /// </param>
        /// <param name="traceTier">
        /// Retention tier for new traces: LONG_LIVED or SHORT_LIVED. Changing it requires the permission to increase or decrease the project's trace tier.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TracerSessionsUpdateSessionRequest(
            global::System.Guid? defaultDatasetId,
            string? description,
            global::System.DateTime? endTime,
            object? extra,
            int? longlivedTtlDays,
            string? name,
            global::LangSmith.TracerSessionsUpdateSessionRequestTraceTier? traceTier)
        {
            this.DefaultDatasetId = defaultDatasetId;
            this.Description = description;
            this.EndTime = endTime;
            this.Extra = extra;
            this.LonglivedTtlDays = longlivedTtlDays;
            this.Name = name;
            this.TraceTier = traceTier;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TracerSessionsUpdateSessionRequest" /> class.
        /// </summary>
        public TracerSessionsUpdateSessionRequest()
        {
        }

    }
}