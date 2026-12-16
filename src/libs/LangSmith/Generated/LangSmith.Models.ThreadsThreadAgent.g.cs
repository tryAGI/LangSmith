
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ThreadsThreadAgent
    {
        /// <summary>
        /// Example: 11111111-1111-1111-1111-111111111111
        /// </summary>
        /// <example>11111111-1111-1111-1111-111111111111</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public global::System.Guid? Id { get; set; }

        /// <summary>
        /// Example: Research Assistant
        /// </summary>
        /// <example>Research Assistant</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ThreadsThreadAgent" /> class.
        /// </summary>
        /// <param name="id">
        /// Example: 11111111-1111-1111-1111-111111111111
        /// </param>
        /// <param name="name">
        /// Example: Research Assistant
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ThreadsThreadAgent(
            global::System.Guid? id,
            string? name)
        {
            this.Id = id;
            this.Name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ThreadsThreadAgent" /> class.
        /// </summary>
        public ThreadsThreadAgent()
        {
        }

    }
}