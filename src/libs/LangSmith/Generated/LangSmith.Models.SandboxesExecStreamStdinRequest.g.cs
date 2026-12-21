
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxesExecStreamStdinRequest
    {
        /// <summary>
        /// Close closes stdin once Data is written, so the process reads EOF.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("close")]
        public bool? Close { get; set; }

        /// <summary>
        /// CommandID names the command to write to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("command_id")]
        public string? CommandId { get; set; }

        /// <summary>
        /// Data is written to the command's stdin, base64 on the wire.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public byte[]? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesExecStreamStdinRequest" /> class.
        /// </summary>
        /// <param name="close">
        /// Close closes stdin once Data is written, so the process reads EOF.
        /// </param>
        /// <param name="commandId">
        /// CommandID names the command to write to.
        /// </param>
        /// <param name="data">
        /// Data is written to the command's stdin, base64 on the wire.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxesExecStreamStdinRequest(
            bool? close,
            string? commandId,
            byte[]? data)
        {
            this.Close = close;
            this.CommandId = commandId;
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesExecStreamStdinRequest" /> class.
        /// </summary>
        public SandboxesExecStreamStdinRequest()
        {
        }

    }
}