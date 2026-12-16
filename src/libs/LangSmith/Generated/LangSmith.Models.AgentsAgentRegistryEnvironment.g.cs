
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentsAgentRegistryEnvironment
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        public string? AgentId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("environment")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AgentsAgentRegistryEnvironmentEnvironmentJsonConverter))]
        public global::LangSmith.AgentsAgentRegistryEnvironmentEnvironment? Environment { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tracer_session_id")]
        public string? TracerSessionId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tracer_session_name")]
        public string? TracerSessionName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsAgentRegistryEnvironment" /> class.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="environment"></param>
        /// <param name="id"></param>
        /// <param name="tracerSessionId"></param>
        /// <param name="tracerSessionName"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsAgentRegistryEnvironment(
            string? agentId,
            global::LangSmith.AgentsAgentRegistryEnvironmentEnvironment? environment,
            string? id,
            string? tracerSessionId,
            string? tracerSessionName)
        {
            this.AgentId = agentId;
            this.Environment = environment;
            this.Id = id;
            this.TracerSessionId = tracerSessionId;
            this.TracerSessionName = tracerSessionName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsAgentRegistryEnvironment" /> class.
        /// </summary>
        public AgentsAgentRegistryEnvironment()
        {
        }

    }
}