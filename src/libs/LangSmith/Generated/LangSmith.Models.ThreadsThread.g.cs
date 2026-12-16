
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ThreadsThread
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
        public object? Metadata { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandbox")]
        public global::LangSmith.ThreadsSandboxRef? Sandbox { get; set; }

        /// <summary>
        /// Example: idle
        /// </summary>
        /// <example>idle</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.ThreadsThreadStatusJsonConverter))]
        public global::LangSmith.ThreadsThreadStatus? Status { get; set; }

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
        /// Initializes a new instance of the <see cref="ThreadsThread" /> class.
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
        /// <param name="sandbox"></param>
        /// <param name="status">
        /// Example: idle
        /// </param>
        /// <param name="updatedAt">
        /// Example: 2026-01-15T09:30:00Z
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ThreadsThread(
            global::System.Guid? agentId,
            global::System.DateTime? createdAt,
            global::System.Guid? id,
            object? metadata,
            global::LangSmith.ThreadsSandboxRef? sandbox,
            global::LangSmith.ThreadsThreadStatus? status,
            global::System.DateTime? updatedAt)
        {
            this.AgentId = agentId;
            this.CreatedAt = createdAt;
            this.Id = id;
            this.Metadata = metadata;
            this.Sandbox = sandbox;
            this.Status = status;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ThreadsThread" /> class.
        /// </summary>
        public ThreadsThread()
        {
        }

    }
}