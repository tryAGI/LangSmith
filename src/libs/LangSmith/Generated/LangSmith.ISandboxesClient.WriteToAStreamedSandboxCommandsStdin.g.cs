#nullable enable

namespace LangSmith
{
    public partial interface ISandboxesClient
    {
        /// <summary>
        /// Write to a streamed sandbox command's stdin<br/>
        /// Write data to the stdin of a command started by the stream start endpoint with stdin_open, and optionally close stdin after it. Send either a JSON body with base64 data, or an application/octet-stream body of the raw data (at most 6 MiB) with command_id and close as query parameters. Writes are applied in the order they arrive and are not deduplicated: retrying a failed write may write its data twice, and a write that failed may have written part of its data. A process that does not read the data within 30 seconds fails the write with 503.
        /// </summary>
        /// <param name="sandboxId"></param>
        /// <param name="commandId"></param>
        /// <param name="close"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.SandboxesExecStreamStdinResponse> WriteToAStreamedSandboxCommandsStdinAsync(
            string sandboxId,

            global::LangSmith.SandboxesExecStreamStdinRequest request,
            string? commandId = default,
            bool? close = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Write to a streamed sandbox command's stdin<br/>
        /// Write data to the stdin of a command started by the stream start endpoint with stdin_open, and optionally close stdin after it. Send either a JSON body with base64 data, or an application/octet-stream body of the raw data (at most 6 MiB) with command_id and close as query parameters. Writes are applied in the order they arrive and are not deduplicated: retrying a failed write may write its data twice, and a write that failed may have written part of its data. A process that does not read the data within 30 seconds fails the write with 503.
        /// </summary>
        /// <param name="sandboxId"></param>
        /// <param name="commandId"></param>
        /// <param name="close"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.SandboxesExecStreamStdinResponse>> WriteToAStreamedSandboxCommandsStdinAsResponseAsync(
            string sandboxId,

            global::LangSmith.SandboxesExecStreamStdinRequest request,
            string? commandId = default,
            bool? close = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Write to a streamed sandbox command's stdin<br/>
        /// Write data to the stdin of a command started by the stream start endpoint with stdin_open, and optionally close stdin after it. Send either a JSON body with base64 data, or an application/octet-stream body of the raw data (at most 6 MiB) with command_id and close as query parameters. Writes are applied in the order they arrive and are not deduplicated: retrying a failed write may write its data twice, and a write that failed may have written part of its data. A process that does not read the data within 30 seconds fails the write with 503.
        /// </summary>
        /// <param name="sandboxId"></param>
        /// <param name="commandId"></param>
        /// <param name="close"></param>
        /// <param name="requestClose">
        /// Close closes stdin once Data is written, so the process reads EOF.
        /// </param>
        /// <param name="requestCommandId">
        /// CommandID names the command to write to.
        /// </param>
        /// <param name="data">
        /// Data is written to the command's stdin, base64 on the wire.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.SandboxesExecStreamStdinResponse> WriteToAStreamedSandboxCommandsStdinAsync(
            string sandboxId,
            string? commandId = default,
            bool? close = default,
            bool? requestClose = default,
            string? requestCommandId = default,
            byte[]? data = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}