
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Feedback ingest token create schema.
    /// </summary>
    public sealed partial class FeedbackIngestTokenCreateSchema
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_in")]
        public global::LangSmith.TimedeltaInput? ExpiresIn { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        public global::System.DateTime? ExpiresAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("run_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid RunId { get; set; }

        /// <summary>
        /// The ID of the tracing project (session) that contains run_id. If omitted, submitting feedback with the token can fail for older runs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_id")]
        public global::System.Guid? SessionId { get; set; }

        /// <summary>
        /// The start time of run_id, as an ISO 8601 timestamp. Used with session_id to find the run faster.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_time")]
        public global::System.DateTime? StartTime { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("feedback_key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FeedbackKey { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("feedback_config")]
        public global::LangSmith.FeedbackConfig? FeedbackConfig { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="FeedbackIngestTokenCreateSchema" /> class.
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="feedbackKey"></param>
        /// <param name="expiresIn"></param>
        /// <param name="expiresAt"></param>
        /// <param name="sessionId">
        /// The ID of the tracing project (session) that contains run_id. If omitted, submitting feedback with the token can fail for older runs.
        /// </param>
        /// <param name="startTime">
        /// The start time of run_id, as an ISO 8601 timestamp. Used with session_id to find the run faster.
        /// </param>
        /// <param name="feedbackConfig"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public FeedbackIngestTokenCreateSchema(
            global::System.Guid runId,
            string feedbackKey,
            global::LangSmith.TimedeltaInput? expiresIn,
            global::System.DateTime? expiresAt,
            global::System.Guid? sessionId,
            global::System.DateTime? startTime,
            global::LangSmith.FeedbackConfig? feedbackConfig)
        {
            this.ExpiresIn = expiresIn;
            this.ExpiresAt = expiresAt;
            this.RunId = runId;
            this.SessionId = sessionId;
            this.StartTime = startTime;
            this.FeedbackKey = feedbackKey ?? throw new global::System.ArgumentNullException(nameof(feedbackKey));
            this.FeedbackConfig = feedbackConfig;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FeedbackIngestTokenCreateSchema" /> class.
        /// </summary>
        public FeedbackIngestTokenCreateSchema()
        {
        }

    }
}