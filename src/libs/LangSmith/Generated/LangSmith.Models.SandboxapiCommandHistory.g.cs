
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxapiCommandHistory
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("command")]
        public string? Command { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duration_ms")]
        public int? DurationMs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("exit_code")]
        public int? ExitCode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("finished_at")]
        public global::System.DateTime? FinishedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_command_truncated")]
        public bool? IsCommandTruncated { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_pty")]
        public bool? IsPty { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("match_sources")]
        public global::System.Collections.Generic.IList<global::LangSmith.SandboxapiCommandHistoryMatchSource>? MatchSources { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_capture")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.SandboxapiCommandHistoryOutputCaptureJsonConverter))]
        public global::LangSmith.SandboxapiCommandHistoryOutputCapture? OutputCapture { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("started_at")]
        public global::System.DateTime? StartedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.SandboxapiCommandHistoryStatusJsonConverter))]
        public global::LangSmith.SandboxapiCommandHistoryStatus? Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stderr_size_bytes")]
        public long? StderrSizeBytes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stderr_truncated_bytes")]
        public long? StderrTruncatedBytes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stdout_size_bytes")]
        public long? StdoutSizeBytes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stdout_truncated_bytes")]
        public long? StdoutTruncatedBytes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transport")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.SandboxapiCommandHistoryTransportJsonConverter))]
        public global::LangSmith.SandboxapiCommandHistoryTransport? Transport { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiCommandHistory" /> class.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="durationMs"></param>
        /// <param name="exitCode"></param>
        /// <param name="finishedAt"></param>
        /// <param name="id"></param>
        /// <param name="isCommandTruncated"></param>
        /// <param name="isPty"></param>
        /// <param name="matchSources"></param>
        /// <param name="outputCapture"></param>
        /// <param name="startedAt"></param>
        /// <param name="status"></param>
        /// <param name="stderrSizeBytes"></param>
        /// <param name="stderrTruncatedBytes"></param>
        /// <param name="stdoutSizeBytes"></param>
        /// <param name="stdoutTruncatedBytes"></param>
        /// <param name="transport"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxapiCommandHistory(
            string? command,
            int? durationMs,
            int? exitCode,
            global::System.DateTime? finishedAt,
            string? id,
            bool? isCommandTruncated,
            bool? isPty,
            global::System.Collections.Generic.IList<global::LangSmith.SandboxapiCommandHistoryMatchSource>? matchSources,
            global::LangSmith.SandboxapiCommandHistoryOutputCapture? outputCapture,
            global::System.DateTime? startedAt,
            global::LangSmith.SandboxapiCommandHistoryStatus? status,
            long? stderrSizeBytes,
            long? stderrTruncatedBytes,
            long? stdoutSizeBytes,
            long? stdoutTruncatedBytes,
            global::LangSmith.SandboxapiCommandHistoryTransport? transport)
        {
            this.Command = command;
            this.DurationMs = durationMs;
            this.ExitCode = exitCode;
            this.FinishedAt = finishedAt;
            this.Id = id;
            this.IsCommandTruncated = isCommandTruncated;
            this.IsPty = isPty;
            this.MatchSources = matchSources;
            this.OutputCapture = outputCapture;
            this.StartedAt = startedAt;
            this.Status = status;
            this.StderrSizeBytes = stderrSizeBytes;
            this.StderrTruncatedBytes = stderrTruncatedBytes;
            this.StdoutSizeBytes = stdoutSizeBytes;
            this.StdoutTruncatedBytes = stdoutTruncatedBytes;
            this.Transport = transport;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiCommandHistory" /> class.
        /// </summary>
        public SandboxapiCommandHistory()
        {
        }

    }
}