
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ThreadsThreadDetail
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
        /// Run configuration captured on the thread's latest checkpoint.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("config")]
        public object? Config { get; set; }

        /// <summary>
        /// Example: 2026-01-15T09:30:00Z
        /// </summary>
        /// <example>2026-01-15T09:30:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Details of the last run's failure, if any.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        public object? Error { get; set; }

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
        /// Pending interrupts, keyed by interrupt ID (each ID maps to an array of<br/>
        /// Interrupt). Each Interrupt.value is agent-defined and polymorphic — branch on<br/>
        /// its shape: the built-in agents emit InterruptToolApproval or InterruptAuth<br/>
        /// (the latter may also arrive as an array), custom graphs may emit any JSON.<br/>
        /// Resume with a run carrying `command.resume`. See the Interrupts section of the<br/>
        /// API overview. Typed as an open object because the value shape is agent-defined.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("interrupts")]
        public object? Interrupts { get; set; }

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
        /// True when the thread's stored state exceeded the size this API relays in a<br/>
        /// single response. The thread itself is still complete; other calls on it —<br/>
        /// update, bulk-modify — will fail, so treat the thread as read-only.<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("state_too_large")]
        public bool? StateTooLarge { get; set; }

        /// <summary>
        /// When the thread's state last changed; null until the thread has run.<br/>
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.ThreadsThreadDetailStatusJsonConverter))]
        public global::LangSmith.ThreadsThreadDetailStatus? Status { get; set; }

        /// <summary>
        /// Example: 22222222-2222-2222-2222-222222222222
        /// </summary>
        /// <example>22222222-2222-2222-2222-222222222222</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("thread_id")]
        public global::System.Guid? ThreadId { get; set; }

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
        /// Current thread state. For chat agents this holds `messages`; the agent's<br/>
        /// latest reply is the last entry. Shape mirrors RunOutput.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("values")]
        public object? Values { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ThreadsThreadDetail" /> class.
        /// </summary>
        /// <param name="agent"></param>
        /// <param name="agentId">
        /// Example: 11111111-1111-1111-1111-111111111111
        /// </param>
        /// <param name="config">
        /// Run configuration captured on the thread's latest checkpoint.
        /// </param>
        /// <param name="createdAt">
        /// Example: 2026-01-15T09:30:00Z
        /// </param>
        /// <param name="error">
        /// Details of the last run's failure, if any.
        /// </param>
        /// <param name="hasInterrupts">
        /// True when the thread has interrupts awaiting resolution.<br/>
        /// Example: false
        /// </param>
        /// <param name="id">
        /// Example: 22222222-2222-2222-2222-222222222222
        /// </param>
        /// <param name="interrupts">
        /// Pending interrupts, keyed by interrupt ID (each ID maps to an array of<br/>
        /// Interrupt). Each Interrupt.value is agent-defined and polymorphic — branch on<br/>
        /// its shape: the built-in agents emit InterruptToolApproval or InterruptAuth<br/>
        /// (the latter may also arrive as an array), custom graphs may emit any JSON.<br/>
        /// Resume with a run carrying `command.resume`. See the Interrupts section of the<br/>
        /// API overview. Typed as an open object because the value shape is agent-defined.
        /// </param>
        /// <param name="metadata"></param>
        /// <param name="sandbox"></param>
        /// <param name="stateTooLarge">
        /// True when the thread's stored state exceeded the size this API relays in a<br/>
        /// single response. The thread itself is still complete; other calls on it —<br/>
        /// update, bulk-modify — will fail, so treat the thread as read-only.<br/>
        /// Example: false
        /// </param>
        /// <param name="stateUpdatedAt">
        /// When the thread's state last changed; null until the thread has run.<br/>
        /// Example: 2026-01-15T09:31:00Z
        /// </param>
        /// <param name="status">
        /// Example: idle
        /// </param>
        /// <param name="threadId">
        /// Example: 22222222-2222-2222-2222-222222222222
        /// </param>
        /// <param name="title">
        /// Example: Quarterly report draft
        /// </param>
        /// <param name="updatedAt">
        /// Example: 2026-01-15T09:30:00Z
        /// </param>
        /// <param name="values">
        /// Current thread state. For chat agents this holds `messages`; the agent's<br/>
        /// latest reply is the last entry. Shape mirrors RunOutput.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ThreadsThreadDetail(
            global::LangSmith.ThreadsThreadAgent? agent,
            global::System.Guid? agentId,
            object? config,
            global::System.DateTime? createdAt,
            object? error,
            bool? hasInterrupts,
            global::System.Guid? id,
            object? interrupts,
            object? metadata,
            global::LangSmith.ThreadsSandboxRef? sandbox,
            bool? stateTooLarge,
            global::System.DateTime? stateUpdatedAt,
            global::LangSmith.ThreadsThreadDetailStatus? status,
            global::System.Guid? threadId,
            string? title,
            global::System.DateTime? updatedAt,
            object? values)
        {
            this.Agent = agent;
            this.AgentId = agentId;
            this.Config = config;
            this.CreatedAt = createdAt;
            this.Error = error;
            this.HasInterrupts = hasInterrupts;
            this.Id = id;
            this.Interrupts = interrupts;
            this.Metadata = metadata;
            this.Sandbox = sandbox;
            this.StateTooLarge = stateTooLarge;
            this.StateUpdatedAt = stateUpdatedAt;
            this.Status = status;
            this.ThreadId = threadId;
            this.Title = title;
            this.UpdatedAt = updatedAt;
            this.Values = values;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ThreadsThreadDetail" /> class.
        /// </summary>
        public ThreadsThreadDetail()
        {
        }

    }
}