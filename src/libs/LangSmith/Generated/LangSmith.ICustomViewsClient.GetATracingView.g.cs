#nullable enable

namespace LangSmith
{
    public partial interface ICustomViewsClient
    {
        /// <summary>
        /// Get a tracing view<br/>
        /// Gets a saved workspace or agent view by ID.
        /// </summary>
        /// <param name="viewId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.CustomviewsTracingView> GetATracingViewAsync(
            global::System.Guid viewId,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a tracing view<br/>
        /// Gets a saved workspace or agent view by ID.
        /// </summary>
        /// <param name="viewId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.CustomviewsTracingView>> GetATracingViewAsResponseAsync(
            global::System.Guid viewId,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}