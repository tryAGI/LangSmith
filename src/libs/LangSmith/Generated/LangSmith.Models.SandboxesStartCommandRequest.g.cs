
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxesStartCommandRequest
    {
        /// <summary>
        /// Command accepts either a shell command string or an argv string array.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("command")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Command { get; set; }

        /// <summary>
        /// CommandID optionally sets a client-chosen command identifier. Passing an<br/>
        /// already-running or recently finished command_id returns that command<br/>
        /// without starting a second process. A UUIDv7 is generated when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("command_id")]
        public string? CommandId { get; set; }

        /// <summary>
        /// KeepAlive prevents the sandbox from idle-stopping while this command is<br/>
        /// running. Defaults to false (opt-in) and requires timeout_seconds between<br/>
        /// 1 and 86400 (24 hours) so a hung command cannot keep a sandbox awake<br/>
        /// indefinitely.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("keep_alive")]
        public bool? KeepAlive { get; set; }

        /// <summary>
        /// OnExit configures an HTTPS webhook notified when this command exits or<br/>
        /// when the sandbox stops before an exit code is observed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("on_exit")]
        public global::LangSmith.SandboxesCommandExitWebhook? OnExit { get; set; }

        /// <summary>
        /// RunConfig overrides user, working directory, and environment variables<br/>
        /// for this command only.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("run_config")]
        public global::LangSmith.SandboxapiRunConfig? RunConfig { get; set; }

        /// <summary>
        /// Shell overrides the default shell when command is a shell string.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("shell")]
        public string? Shell { get; set; }

        /// <summary>
        /// Stdin is written to the process as it spawns (base64-encoded on the wire),<br/>
        /// after which stdin is closed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stdin")]
        public byte[]? Stdin { get; set; }

        /// <summary>
        /// TimeoutSeconds bounds wall-clock execution time in seconds (0 means no<br/>
        /// timeout). Required (1-86400 seconds) when keep_alive is true.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeout_seconds")]
        public int? TimeoutSeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesStartCommandRequest" /> class.
        /// </summary>
        /// <param name="command">
        /// Command accepts either a shell command string or an argv string array.
        /// </param>
        /// <param name="commandId">
        /// CommandID optionally sets a client-chosen command identifier. Passing an<br/>
        /// already-running or recently finished command_id returns that command<br/>
        /// without starting a second process. A UUIDv7 is generated when omitted.
        /// </param>
        /// <param name="keepAlive">
        /// KeepAlive prevents the sandbox from idle-stopping while this command is<br/>
        /// running. Defaults to false (opt-in) and requires timeout_seconds between<br/>
        /// 1 and 86400 (24 hours) so a hung command cannot keep a sandbox awake<br/>
        /// indefinitely.
        /// </param>
        /// <param name="onExit">
        /// OnExit configures an HTTPS webhook notified when this command exits or<br/>
        /// when the sandbox stops before an exit code is observed.
        /// </param>
        /// <param name="runConfig">
        /// RunConfig overrides user, working directory, and environment variables<br/>
        /// for this command only.
        /// </param>
        /// <param name="shell">
        /// Shell overrides the default shell when command is a shell string.
        /// </param>
        /// <param name="stdin">
        /// Stdin is written to the process as it spawns (base64-encoded on the wire),<br/>
        /// after which stdin is closed.
        /// </param>
        /// <param name="timeoutSeconds">
        /// TimeoutSeconds bounds wall-clock execution time in seconds (0 means no<br/>
        /// timeout). Required (1-86400 seconds) when keep_alive is true.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxesStartCommandRequest(
            global::System.Collections.Generic.IList<string> command,
            string? commandId,
            bool? keepAlive,
            global::LangSmith.SandboxesCommandExitWebhook? onExit,
            global::LangSmith.SandboxapiRunConfig? runConfig,
            string? shell,
            byte[]? stdin,
            int? timeoutSeconds)
        {
            this.Command = command ?? throw new global::System.ArgumentNullException(nameof(command));
            this.CommandId = commandId;
            this.KeepAlive = keepAlive;
            this.OnExit = onExit;
            this.RunConfig = runConfig;
            this.Shell = shell;
            this.Stdin = stdin;
            this.TimeoutSeconds = timeoutSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesStartCommandRequest" /> class.
        /// </summary>
        public SandboxesStartCommandRequest()
        {
        }

    }
}