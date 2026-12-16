
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentsAgentModel
    {
        /// <summary>
        /// Model id from GET /v1/fleet/models. Built-in ids are `provider:model`<br/>
        /// (e.g. anthropic:claude-sonnet-4-6); workspace (custom) models use the<br/>
        /// workspace model id.<br/>
        /// Example: anthropic:claude-sonnet-4-6
        /// </summary>
        /// <example>anthropic:claude-sonnet-4-6</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsAgentModel" /> class.
        /// </summary>
        /// <param name="id">
        /// Model id from GET /v1/fleet/models. Built-in ids are `provider:model`<br/>
        /// (e.g. anthropic:claude-sonnet-4-6); workspace (custom) models use the<br/>
        /// workspace model id.<br/>
        /// Example: anthropic:claude-sonnet-4-6
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsAgentModel(
            string? id)
        {
            this.Id = id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsAgentModel" /> class.
        /// </summary>
        public AgentsAgentModel()
        {
        }

    }
}