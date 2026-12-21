
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxesExecStreamStdinResponse
    {
        /// <summary>
        /// StdinReceived is the cumulative stdin bytes written to the process.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stdin_received")]
        public long? StdinReceived { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesExecStreamStdinResponse" /> class.
        /// </summary>
        /// <param name="stdinReceived">
        /// StdinReceived is the cumulative stdin bytes written to the process.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxesExecStreamStdinResponse(
            long? stdinReceived)
        {
            this.StdinReceived = stdinReceived;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesExecStreamStdinResponse" /> class.
        /// </summary>
        public SandboxesExecStreamStdinResponse()
        {
        }

    }
}