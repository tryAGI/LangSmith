#nullable enable

namespace LangSmith
{
    public partial interface ICustomViewsClient
    {
        /// <summary>
        /// List workspace or agent tracing views<br/>
        /// Lists workspace tracing views. With agent_id, includes views owned by that agent and workspace views the caller can read.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.CustomviewsListTracingViewsResponse> ListWorkspaceOrAgentTracingViewsAsync(
            string? agentId = default,
            int? pageSize = default,
            string? cursor = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List workspace or agent tracing views<br/>
        /// Lists workspace tracing views. With agent_id, includes views owned by that agent and workspace views the caller can read.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.CustomviewsListTracingViewsResponse>> ListWorkspaceOrAgentTracingViewsAsResponseAsync(
            string? agentId = default,
            int? pageSize = default,
            string? cursor = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}