#nullable enable

namespace LangSmith
{
    public partial interface ISandboxesClient
    {
        /// <summary>
        /// Kill a streamed sandbox command<br/>
        /// Send SIGKILL to the process group of a command started by the stream start endpoint, and answer with its exit code once it has exited. A command that already exited answers with its exit code.
        /// </summary>
        /// <param name="sandboxId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.SandboxesExecStreamExit> KillAStreamedSandboxCommandAsync(
            string sandboxId,

            global::LangSmith.SandboxesExecStreamKillRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Kill a streamed sandbox command<br/>
        /// Send SIGKILL to the process group of a command started by the stream start endpoint, and answer with its exit code once it has exited. A command that already exited answers with its exit code.
        /// </summary>
        /// <param name="sandboxId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.SandboxesExecStreamExit>> KillAStreamedSandboxCommandAsResponseAsync(
            string sandboxId,

            global::LangSmith.SandboxesExecStreamKillRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Kill a streamed sandbox command<br/>
        /// Send SIGKILL to the process group of a command started by the stream start endpoint, and answer with its exit code once it has exited. A command that already exited answers with its exit code.
        /// </summary>
        /// <param name="sandboxId"></param>
        /// <param name="commandId">
        /// CommandID names the command to kill.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.SandboxesExecStreamExit> KillAStreamedSandboxCommandAsync(
            string sandboxId,
            string? commandId = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}