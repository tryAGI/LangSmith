
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentsAgentBackend
    {
        /// <summary>
        /// Only for computer_environment. Omit on create to inherit the workspace default.<br/>
        /// On PATCH, null inherits the default and omitting it keeps the selection.<br/>
        /// Reads omit it when inheriting the workspace default.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("computer_environment")]
        public global::LangSmith.AgentsComputerEnvironmentReference? ComputerEnvironment { get; set; }

        /// <summary>
        /// Required for both computer backends; computer_environment accepts only scope.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandbox_config")]
        public global::LangSmith.AgentsSandboxConfig? SandboxConfig { get; set; }

        /// <summary>
        /// Defaults to state: no computer, files scoped to a thread. sandbox uses an<br/>
        /// isolated computer; computer_environment uses a workspace-managed environment.<br/>
        /// Example: sandbox
        /// </summary>
        /// <example>sandbox</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AgentsAgentBackendTypeJsonConverter))]
        public global::LangSmith.AgentsAgentBackendType? Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsAgentBackend" /> class.
        /// </summary>
        /// <param name="computerEnvironment">
        /// Only for computer_environment. Omit on create to inherit the workspace default.<br/>
        /// On PATCH, null inherits the default and omitting it keeps the selection.<br/>
        /// Reads omit it when inheriting the workspace default.
        /// </param>
        /// <param name="sandboxConfig">
        /// Required for both computer backends; computer_environment accepts only scope.
        /// </param>
        /// <param name="type">
        /// Defaults to state: no computer, files scoped to a thread. sandbox uses an<br/>
        /// isolated computer; computer_environment uses a workspace-managed environment.<br/>
        /// Example: sandbox
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsAgentBackend(
            global::LangSmith.AgentsComputerEnvironmentReference? computerEnvironment,
            global::LangSmith.AgentsSandboxConfig? sandboxConfig,
            global::LangSmith.AgentsAgentBackendType? type)
        {
            this.ComputerEnvironment = computerEnvironment;
            this.SandboxConfig = sandboxConfig;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsAgentBackend" /> class.
        /// </summary>
        public AgentsAgentBackend()
        {
        }

    }
}