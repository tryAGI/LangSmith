
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxesExecStreamKillRequest
    {
        /// <summary>
        /// CommandID names the command to kill.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("command_id")]
        public string? CommandId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesExecStreamKillRequest" /> class.
        /// </summary>
        /// <param name="commandId">
        /// CommandID names the command to kill.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxesExecStreamKillRequest(
            string? commandId)
        {
            this.CommandId = commandId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesExecStreamKillRequest" /> class.
        /// </summary>
        public SandboxesExecStreamKillRequest()
        {
        }

    }
}