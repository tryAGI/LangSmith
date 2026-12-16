
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentsSandboxConfig
    {
        /// <summary>
        /// Time after a sandbox is stopped before it is deleted, in seconds. Omit it<br/>
        /// to use the platform default. Set it to 0 to disable automatic deletion.<br/>
        /// Example: 1200
        /// </summary>
        /// <example>1200</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("delete_after_stop_seconds")]
        public int? DeleteAfterStopSeconds { get; set; }

        /// <summary>
        /// Idle timeout after which an unused sandbox is paused, in seconds.<br/>
        /// Example: 600
        /// </summary>
        /// <example>600</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("idle_ttl_seconds")]
        public int? IdleTtlSeconds { get; set; }

        /// <summary>
        /// Sandbox policies governing tool execution.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("policy_ids")]
        public global::System.Collections.Generic.IList<string>? PolicyIds { get; set; }

        /// <summary>
        /// Pinned sandbox instance the agent reuses across runs. When omitted for an<br/>
        /// agent-scoped sandbox, the server provisions one before returning the agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandbox_id")]
        public string? SandboxId { get; set; }

        /// <summary>
        /// Server-generated slug used to address a provisioned agent-scoped sandbox.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandbox_slug")]
        public string? SandboxSlug { get; set; }

        /// <summary>
        /// Required for sandbox and computer_environment: thread isolates each thread;<br/>
        /// agent shares one computer across threads.<br/>
        /// Example: thread
        /// </summary>
        /// <example>thread</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AgentsSandboxConfigScopeJsonConverter))]
        public global::LangSmith.AgentsSandboxConfigScope? Scope { get; set; }

        /// <summary>
        /// Snapshot used when creating new sandbox-backed computers.<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </summary>
        /// <example>550e8400-e29b-41d4-a716-446655440000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("snapshot_id")]
        public string? SnapshotId { get; set; }

        /// <summary>
        /// Current state of a server-provisioned agent-scoped sandbox.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public string? Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsSandboxConfig" /> class.
        /// </summary>
        /// <param name="deleteAfterStopSeconds">
        /// Time after a sandbox is stopped before it is deleted, in seconds. Omit it<br/>
        /// to use the platform default. Set it to 0 to disable automatic deletion.<br/>
        /// Example: 1200
        /// </param>
        /// <param name="idleTtlSeconds">
        /// Idle timeout after which an unused sandbox is paused, in seconds.<br/>
        /// Example: 600
        /// </param>
        /// <param name="policyIds">
        /// Sandbox policies governing tool execution.
        /// </param>
        /// <param name="sandboxId">
        /// Pinned sandbox instance the agent reuses across runs. When omitted for an<br/>
        /// agent-scoped sandbox, the server provisions one before returning the agent.
        /// </param>
        /// <param name="sandboxSlug">
        /// Server-generated slug used to address a provisioned agent-scoped sandbox.
        /// </param>
        /// <param name="scope">
        /// Required for sandbox and computer_environment: thread isolates each thread;<br/>
        /// agent shares one computer across threads.<br/>
        /// Example: thread
        /// </param>
        /// <param name="snapshotId">
        /// Snapshot used when creating new sandbox-backed computers.<br/>
        /// Example: 550e8400-e29b-41d4-a716-446655440000
        /// </param>
        /// <param name="status">
        /// Current state of a server-provisioned agent-scoped sandbox.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsSandboxConfig(
            int? deleteAfterStopSeconds,
            int? idleTtlSeconds,
            global::System.Collections.Generic.IList<string>? policyIds,
            string? sandboxId,
            string? sandboxSlug,
            global::LangSmith.AgentsSandboxConfigScope? scope,
            string? snapshotId,
            string? status)
        {
            this.DeleteAfterStopSeconds = deleteAfterStopSeconds;
            this.IdleTtlSeconds = idleTtlSeconds;
            this.PolicyIds = policyIds;
            this.SandboxId = sandboxId;
            this.SandboxSlug = sandboxSlug;
            this.Scope = scope;
            this.SnapshotId = snapshotId;
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsSandboxConfig" /> class.
        /// </summary>
        public AgentsSandboxConfig()
        {
        }

    }
}