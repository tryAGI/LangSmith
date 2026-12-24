
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomviewsCreateTracingViewRequest
    {
        /// <summary>
        /// Owning agent ID. Omit to create a workspace view.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        public string? AgentId { get; set; }

        /// <summary>
        /// CommonJS JavaScript produced by the custom view compiler.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("compiled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Compiled { get; set; }

        /// <summary>
        /// Display name for the view.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Sandbox runtime version. Use 1 for Preact or 2 for React with Macaw. Defaults to 1.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("runtime_version")]
        public int? RuntimeVersion { get; set; }

        /// <summary>
        /// Editable JSX or TSX component source.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Source { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomviewsCreateTracingViewRequest" /> class.
        /// </summary>
        /// <param name="compiled">
        /// CommonJS JavaScript produced by the custom view compiler.
        /// </param>
        /// <param name="name">
        /// Display name for the view.
        /// </param>
        /// <param name="source">
        /// Editable JSX or TSX component source.
        /// </param>
        /// <param name="agentId">
        /// Owning agent ID. Omit to create a workspace view.
        /// </param>
        /// <param name="runtimeVersion">
        /// Sandbox runtime version. Use 1 for Preact or 2 for React with Macaw. Defaults to 1.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomviewsCreateTracingViewRequest(
            string compiled,
            string name,
            string source,
            string? agentId,
            int? runtimeVersion)
        {
            this.AgentId = agentId;
            this.Compiled = compiled ?? throw new global::System.ArgumentNullException(nameof(compiled));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.RuntimeVersion = runtimeVersion;
            this.Source = source ?? throw new global::System.ArgumentNullException(nameof(source));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomviewsCreateTracingViewRequest" /> class.
        /// </summary>
        public CustomviewsCreateTracingViewRequest()
        {
        }

    }
}