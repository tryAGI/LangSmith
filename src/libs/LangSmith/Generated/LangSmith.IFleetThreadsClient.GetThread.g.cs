#nullable enable

namespace LangSmith
{
    public partial interface IFleetThreadsClient
    {
        /// <summary>
        /// Get thread<br/>
        /// Returns thread metadata, status, and runtime state for the given thread id.<br/>
        /// A thread whose state grew past the size other endpoints will relay is still<br/>
        /// returned in full, with `state_too_large` set — writes to it will fail, so<br/>
        /// treat it as read-only. Past 32 MiB the state cannot be relayed at all and<br/>
        /// the request returns 422.<br/>
        /// When present, `sandbox.status` reflects the sandbox's current status.
        /// </summary>
        /// <param name="threadId"></param>
        /// <param name="include"></param>
        /// <param name="select"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.ThreadsThreadDetail> GetThreadAsync(
            string threadId,
            global::System.Collections.Generic.IList<global::LangSmith.GetFleetThreadsIncludeItem2>? include = default,
            global::System.Collections.Generic.IList<string>? select = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get thread<br/>
        /// Returns thread metadata, status, and runtime state for the given thread id.<br/>
        /// A thread whose state grew past the size other endpoints will relay is still<br/>
        /// returned in full, with `state_too_large` set — writes to it will fail, so<br/>
        /// treat it as read-only. Past 32 MiB the state cannot be relayed at all and<br/>
        /// the request returns 422.<br/>
        /// When present, `sandbox.status` reflects the sandbox's current status.
        /// </summary>
        /// <param name="threadId"></param>
        /// <param name="include"></param>
        /// <param name="select"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.ThreadsThreadDetail>> GetThreadAsResponseAsync(
            string threadId,
            global::System.Collections.Generic.IList<global::LangSmith.GetFleetThreadsIncludeItem2>? include = default,
            global::System.Collections.Generic.IList<string>? select = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}