
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxapiCommandHistoryOutputResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("command_id")]
        public string? CommandId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cursor")]
        public string? Cursor { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stderr")]
        public global::LangSmith.SandboxapiCommandHistoryOutputChunk? Stderr { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stdout")]
        public global::LangSmith.SandboxapiCommandHistoryOutputChunk? Stdout { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiCommandHistoryOutputResponse" /> class.
        /// </summary>
        /// <param name="commandId"></param>
        /// <param name="cursor"></param>
        /// <param name="stderr"></param>
        /// <param name="stdout"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxapiCommandHistoryOutputResponse(
            string? commandId,
            string? cursor,
            global::LangSmith.SandboxapiCommandHistoryOutputChunk? stderr,
            global::LangSmith.SandboxapiCommandHistoryOutputChunk? stdout)
        {
            this.CommandId = commandId;
            this.Cursor = cursor;
            this.Stderr = stderr;
            this.Stdout = stdout;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiCommandHistoryOutputResponse" /> class.
        /// </summary>
        public SandboxapiCommandHistoryOutputResponse()
        {
        }

    }
}