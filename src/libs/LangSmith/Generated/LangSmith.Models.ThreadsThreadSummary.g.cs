
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ThreadsThreadSummary
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        public global::LangSmith.ThreadsThreadAgent? Agent { get; set; }

        /// <summary>
        /// Example: 11111111-1111-1111-1111-111111111111
        /// </summary>
        /// <example>11111111-1111-1111-1111-111111111111</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        public global::System.Guid? AgentId { get; set; }

        /// <summary>
        /// Example: 2026-01-15T09:30:00Z
        /// </summary>
        /// <example>2026-01-15T09:30:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// True when the thread has interrupts awaiting resolution.<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_interrupts")]
        public bool? HasInterrupts { get; set; }

        /// <summary>
        /// Example: 22222222-2222-2222-2222-222222222222
        /// </summary>
        /// <example>22222222-2222-2222-2222-222222222222</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public global::System.Guid? Id { get; set; }

        /// <summary>
        /// Most recent AI message preview, sourced from<br/>
        /// metadata.last_message_preview (written by ThreadMetadataMiddleware at<br/>
        /// the end of each turn). Nil when no preview has been written yet.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_message")]
        public global::LangSmith.ThreadsThreadMessagePreview? LastMessage { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// Example: 2026-01-15T09:31:00Z
        /// </summary>
        /// <example>2026-01-15T09:31:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("state_updated_at")]
        public global::System.DateTime? StateUpdatedAt { get; set; }

        /// <summary>
        /// Example: idle
        /// </summary>
        /// <example>idle</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.ThreadsThreadSummaryStatusJsonConverter))]
        public global::LangSmith.ThreadsThreadSummaryStatus? Status { get; set; }

        /// <summary>
        /// Example: Quarterly report draft
        /// </summary>
        /// <example>Quarterly report draft</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        /// Example: 2026-01-15T09:30:00Z
        /// </summary>
        /// <example>2026-01-15T09:30:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        public global::System.DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ThreadsThreadSummary" /> class.
        /// </summary>
        /// <param name="agent"></param>
        /// <param name="agentId">
        /// Example: 11111111-1111-1111-1111-111111111111
        /// </param>
        /// <param name="createdAt">
        /// Example: 2026-01-15T09:30:00Z
        /// </param>
        /// <param name="hasInterrupts">
        /// True when the thread has interrupts awaiting resolution.<br/>
        /// Example: false
        /// </param>
        /// <param name="id">
        /// Example: 22222222-2222-2222-2222-222222222222
        /// </param>
        /// <param name="lastMessage">
        /// Most recent AI message preview, sourced from<br/>
        /// metadata.last_message_preview (written by ThreadMetadataMiddleware at<br/>
        /// the end of each turn). Nil when no preview has been written yet.
        /// </param>
        /// <param name="metadata"></param>
        /// <param name="stateUpdatedAt">
        /// Example: 2026-01-15T09:31:00Z
        /// </param>
        /// <param name="status">
        /// Example: idle
        /// </param>
        /// <param name="title">
        /// Example: Quarterly report draft
        /// </param>
        /// <param name="updatedAt">
        /// Example: 2026-01-15T09:30:00Z
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ThreadsThreadSummary(
            global::LangSmith.ThreadsThreadAgent? agent,
            global::System.Guid? agentId,
            global::System.DateTime? createdAt,
            bool? hasInterrupts,
            global::System.Guid? id,
            global::LangSmith.ThreadsThreadMessagePreview? lastMessage,
            object? metadata,
            global::System.DateTime? stateUpdatedAt,
            global::LangSmith.ThreadsThreadSummaryStatus? status,
            string? title,
            global::System.DateTime? updatedAt)
        {
            this.Agent = agent;
            this.AgentId = agentId;
            this.CreatedAt = createdAt;
            this.HasInterrupts = hasInterrupts;
            this.Id = id;
            this.LastMessage = lastMessage;
            this.Metadata = metadata;
            this.StateUpdatedAt = stateUpdatedAt;
            this.Status = status;
            this.Title = title;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ThreadsThreadSummary" /> class.
        /// </summary>
        public ThreadsThreadSummary()
        {
        }

    }
}