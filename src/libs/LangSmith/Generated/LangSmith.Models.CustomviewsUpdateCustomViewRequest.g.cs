
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomviewsUpdateCustomViewRequest
    {
        /// <summary>
        /// CommonJS JavaScript produced by the custom view compiler.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("compiled")]
        public string? Compiled { get; set; }

        /// <summary>
        /// Display name for the view.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Sandbox runtime version. Use 1 for Preact or 2 for React with Macaw. Send compiled JavaScript when changing the runtime.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("runtime_version")]
        public int? RuntimeVersion { get; set; }

        /// <summary>
        /// Editable JSX or TSX component source.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        public string? Source { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomviewsUpdateCustomViewRequest" /> class.
        /// </summary>
        /// <param name="compiled">
        /// CommonJS JavaScript produced by the custom view compiler.
        /// </param>
        /// <param name="name">
        /// Display name for the view.
        /// </param>
        /// <param name="runtimeVersion">
        /// Sandbox runtime version. Use 1 for Preact or 2 for React with Macaw. Send compiled JavaScript when changing the runtime.
        /// </param>
        /// <param name="source">
        /// Editable JSX or TSX component source.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomviewsUpdateCustomViewRequest(
            string? compiled,
            string? name,
            int? runtimeVersion,
            string? source)
        {
            this.Compiled = compiled;
            this.Name = name;
            this.RuntimeVersion = runtimeVersion;
            this.Source = source;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomviewsUpdateCustomViewRequest" /> class.
        /// </summary>
        public CustomviewsUpdateCustomViewRequest()
        {
        }

    }
}