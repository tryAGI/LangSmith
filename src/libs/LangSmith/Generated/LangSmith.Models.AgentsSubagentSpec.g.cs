
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentsSubagentSpec
    {
        /// <summary>
        /// Short human-readable description.<br/>
        /// Example: Researches a topic and summarises findings.
        /// </summary>
        /// <example>Researches a topic and summarises findings.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Deprecated: use `system_prompt`. Accepted for backwards compatibility;<br/>
        /// `system_prompt` takes precedence when both are set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        /// Model for this subagent. Inherits the parent agent's model when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public global::LangSmith.AgentsAgentModel? Model { get; set; }

        /// <summary>
        /// Subagent slug. Becomes `subagents/&lt;name&gt;/AGENTS.md`.<br/>
        /// Example: researcher
        /// </summary>
        /// <example>researcher</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Subagent system prompt. Written to `subagents/&lt;name&gt;/AGENTS.md`.<br/>
        /// Example: You are a research assistant. Use the available tools to gather information.
        /// </summary>
        /// <example>You are a research assistant. Use the available tools to gather information.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("system_prompt")]
        public string? SystemPrompt { get; set; }

        /// <summary>
        /// Subagent tool config. Written to `subagents/&lt;name&gt;/tools.json`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        public global::LangSmith.AgentsToolsConfig? Tools { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsSubagentSpec" /> class.
        /// </summary>
        /// <param name="description">
        /// Short human-readable description.<br/>
        /// Example: Researches a topic and summarises findings.
        /// </param>
        /// <param name="instructions">
        /// Deprecated: use `system_prompt`. Accepted for backwards compatibility;<br/>
        /// `system_prompt` takes precedence when both are set.
        /// </param>
        /// <param name="model">
        /// Model for this subagent. Inherits the parent agent's model when omitted.
        /// </param>
        /// <param name="name">
        /// Subagent slug. Becomes `subagents/&lt;name&gt;/AGENTS.md`.<br/>
        /// Example: researcher
        /// </param>
        /// <param name="systemPrompt">
        /// Subagent system prompt. Written to `subagents/&lt;name&gt;/AGENTS.md`.<br/>
        /// Example: You are a research assistant. Use the available tools to gather information.
        /// </param>
        /// <param name="tools">
        /// Subagent tool config. Written to `subagents/&lt;name&gt;/tools.json`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsSubagentSpec(
            string? description,
            string? instructions,
            global::LangSmith.AgentsAgentModel? model,
            string? name,
            string? systemPrompt,
            global::LangSmith.AgentsToolsConfig? tools)
        {
            this.Description = description;
            this.Instructions = instructions;
            this.Model = model;
            this.Name = name;
            this.SystemPrompt = systemPrompt;
            this.Tools = tools;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsSubagentSpec" /> class.
        /// </summary>
        public AgentsSubagentSpec()
        {
        }

    }
}