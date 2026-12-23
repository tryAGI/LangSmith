
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentsAgentTracing
    {
        /// <summary>
        /// `dedicated` when the agent traces to its own project; `fleet` when it traces to the workspace's shared `fleet` project.<br/>
        /// Example: dedicated
        /// </summary>
        /// <example>dedicated</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AgentsAgentTracingModeJsonConverter))]
        public global::LangSmith.AgentsAgentTracingMode? Mode { get; set; }

        /// <summary>
        /// The tracing project's ID. Set only in `dedicated` mode.<br/>
        /// Example: 0193c1d2-7a4b-7c3d-9e8f-1a2b3c4d5e6f
        /// </summary>
        /// <example>0193c1d2-7a4b-7c3d-9e8f-1a2b3c4d5e6f</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_id")]
        public global::System.Guid? ProjectId { get; set; }

        /// <summary>
        /// The tracing project's name.<br/>
        /// Example: research-assistant
        /// </summary>
        /// <example>research-assistant</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_name")]
        public string? ProjectName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsAgentTracing" /> class.
        /// </summary>
        /// <param name="mode">
        /// `dedicated` when the agent traces to its own project; `fleet` when it traces to the workspace's shared `fleet` project.<br/>
        /// Example: dedicated
        /// </param>
        /// <param name="projectId">
        /// The tracing project's ID. Set only in `dedicated` mode.<br/>
        /// Example: 0193c1d2-7a4b-7c3d-9e8f-1a2b3c4d5e6f
        /// </param>
        /// <param name="projectName">
        /// The tracing project's name.<br/>
        /// Example: research-assistant
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsAgentTracing(
            global::LangSmith.AgentsAgentTracingMode? mode,
            global::System.Guid? projectId,
            string? projectName)
        {
            this.Mode = mode;
            this.ProjectId = projectId;
            this.ProjectName = projectName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsAgentTracing" /> class.
        /// </summary>
        public AgentsAgentTracing()
        {
        }

    }
}