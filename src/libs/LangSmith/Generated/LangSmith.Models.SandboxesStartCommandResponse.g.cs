
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxesStartCommandResponse
    {
        /// <summary>
        /// CommandID uniquely identifies the command within the sandbox.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("command_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CommandId { get; set; }

        /// <summary>
        /// Created is true when a new process was started and false when an existing<br/>
        /// command_id was matched.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Created { get; set; }

        /// <summary>
        /// ExitCode is set when the command has already exited.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("exit_code")]
        public int? ExitCode { get; set; }

        /// <summary>
        /// PID is the process ID inside the sandbox.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pid")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Pid { get; set; }

        /// <summary>
        /// StartedAt is when the command started.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("started_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime StartedAt { get; set; }

        /// <summary>
        /// Status is RUNNING, SUCCEEDED, or FAILED.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.SandboxapiCommandHistoryStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.SandboxapiCommandHistoryStatus Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesStartCommandResponse" /> class.
        /// </summary>
        /// <param name="commandId">
        /// CommandID uniquely identifies the command within the sandbox.
        /// </param>
        /// <param name="created">
        /// Created is true when a new process was started and false when an existing<br/>
        /// command_id was matched.
        /// </param>
        /// <param name="pid">
        /// PID is the process ID inside the sandbox.
        /// </param>
        /// <param name="startedAt">
        /// StartedAt is when the command started.
        /// </param>
        /// <param name="status">
        /// Status is RUNNING, SUCCEEDED, or FAILED.
        /// </param>
        /// <param name="exitCode">
        /// ExitCode is set when the command has already exited.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxesStartCommandResponse(
            string commandId,
            bool created,
            int pid,
            global::System.DateTime startedAt,
            global::LangSmith.SandboxapiCommandHistoryStatus status,
            int? exitCode)
        {
            this.CommandId = commandId ?? throw new global::System.ArgumentNullException(nameof(commandId));
            this.Created = created;
            this.ExitCode = exitCode;
            this.Pid = pid;
            this.StartedAt = startedAt;
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesStartCommandResponse" /> class.
        /// </summary>
        public SandboxesStartCommandResponse()
        {
        }

    }
}