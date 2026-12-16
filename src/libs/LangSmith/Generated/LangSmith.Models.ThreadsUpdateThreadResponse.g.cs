
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ThreadsUpdateThreadResponse
    {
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
        /// Example: 22222222-2222-2222-2222-222222222222
        /// </summary>
        /// <example>22222222-2222-2222-2222-222222222222</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public global::System.Guid? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public global::LangSmith.ThreadsUpdateThreadMetadata? Metadata { get; set; }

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
        /// Initializes a new instance of the <see cref="ThreadsUpdateThreadResponse" /> class.
        /// </summary>
        /// <param name="agentId">
        /// Example: 11111111-1111-1111-1111-111111111111
        /// </param>
        /// <param name="createdAt">
        /// Example: 2026-01-15T09:30:00Z
        /// </param>
        /// <param name="id">
        /// Example: 22222222-2222-2222-2222-222222222222
        /// </param>
        /// <param name="metadata"></param>
        /// <param name="title">
        /// Example: Quarterly report draft
        /// </param>
        /// <param name="updatedAt">
        /// Example: 2026-01-15T09:30:00Z
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ThreadsUpdateThreadResponse(
            global::System.Guid? agentId,
            global::System.DateTime? createdAt,
            global::System.Guid? id,
            global::LangSmith.ThreadsUpdateThreadMetadata? metadata,
            string? title,
            global::System.DateTime? updatedAt)
        {
            this.AgentId = agentId;
            this.CreatedAt = createdAt;
            this.Id = id;
            this.Metadata = metadata;
            this.Title = title;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ThreadsUpdateThreadResponse" /> class.
        /// </summary>
        public ThreadsUpdateThreadResponse()
        {
        }

    }
}