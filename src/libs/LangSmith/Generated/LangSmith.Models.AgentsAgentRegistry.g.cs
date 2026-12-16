
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentsAgentRegistry
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("environments")]
        public global::System.Collections.Generic.IList<global::LangSmith.AgentsAgentRegistryEnvironment>? Environments { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AgentsAgentRegistrySourceTypeJsonConverter))]
        public global::LangSmith.AgentsAgentRegistrySourceType? SourceType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tag_key_id")]
        public string? TagKeyId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tag_value_id")]
        public string? TagValueId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsAgentRegistry" /> class.
        /// </summary>
        /// <param name="environments"></param>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="sourceType"></param>
        /// <param name="tagKeyId"></param>
        /// <param name="tagValueId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsAgentRegistry(
            global::System.Collections.Generic.IList<global::LangSmith.AgentsAgentRegistryEnvironment>? environments,
            string? id,
            string? name,
            global::LangSmith.AgentsAgentRegistrySourceType? sourceType,
            string? tagKeyId,
            string? tagValueId)
        {
            this.Environments = environments;
            this.Id = id;
            this.Name = name;
            this.SourceType = sourceType;
            this.TagKeyId = tagKeyId;
            this.TagValueId = tagValueId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsAgentRegistry" /> class.
        /// </summary>
        public AgentsAgentRegistry()
        {
        }

    }
}