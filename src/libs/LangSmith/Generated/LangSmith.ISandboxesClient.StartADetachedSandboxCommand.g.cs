#nullable enable

namespace LangSmith
{
    public partial interface ISandboxesClient
    {
        /// <summary>
        /// Start a detached sandbox command<br/>
        /// Start a non-blocking detached command inside a sandbox and return immediately with its command ID and PID. Output is captured to command history without pausing when no stream client is attached. Set keep_alive=true (with timeout_seconds between 1 and 86400) to hold the sandbox's idle timeout while the command runs; keep_alive defaults to false. When on_exit is provided, LangSmith POSTs a signed command.exited webhook (with X-LangSmith-Signature-JWT, verifiable via SandboxTokenVerifier) when the command finishes or if the sandbox stops before completion. Inspect status and output with GET /commands/{command_id} and GET /commands/{command_id}/output, or terminate with POST /execute/stream/kill.
        /// </summary>
        /// <param name="sandboxId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.SandboxesStartCommandResponse> StartADetachedSandboxCommandAsync(
            string sandboxId,

            global::LangSmith.SandboxesStartCommandRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Start a detached sandbox command<br/>
        /// Start a non-blocking detached command inside a sandbox and return immediately with its command ID and PID. Output is captured to command history without pausing when no stream client is attached. Set keep_alive=true (with timeout_seconds between 1 and 86400) to hold the sandbox's idle timeout while the command runs; keep_alive defaults to false. When on_exit is provided, LangSmith POSTs a signed command.exited webhook (with X-LangSmith-Signature-JWT, verifiable via SandboxTokenVerifier) when the command finishes or if the sandbox stops before completion. Inspect status and output with GET /commands/{command_id} and GET /commands/{command_id}/output, or terminate with POST /execute/stream/kill.
        /// </summary>
        /// <param name="sandboxId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.SandboxesStartCommandResponse>> StartADetachedSandboxCommandAsResponseAsync(
            string sandboxId,

            global::LangSmith.SandboxesStartCommandRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Start a detached sandbox command<br/>
        /// Start a non-blocking detached command inside a sandbox and return immediately with its command ID and PID. Output is captured to command history without pausing when no stream client is attached. Set keep_alive=true (with timeout_seconds between 1 and 86400) to hold the sandbox's idle timeout while the command runs; keep_alive defaults to false. When on_exit is provided, LangSmith POSTs a signed command.exited webhook (with X-LangSmith-Signature-JWT, verifiable via SandboxTokenVerifier) when the command finishes or if the sandbox stops before completion. Inspect status and output with GET /commands/{command_id} and GET /commands/{command_id}/output, or terminate with POST /execute/stream/kill.
        /// </summary>
        /// <param name="sandboxId"></param>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.SandboxesStartCommandResponse> StartADetachedSandboxCommandAsync(
            string sandboxId,
            global::System.Collections.Generic.IList<string> command,
            string? commandId = default,
            bool? keepAlive = default,
            global::LangSmith.SandboxesCommandExitWebhook? onExit = default,
            global::LangSmith.SandboxapiRunConfig? runConfig = default,
            string? shell = default,
            byte[]? stdin = default,
            int? timeoutSeconds = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}