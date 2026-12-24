#nullable enable

namespace LangSmith
{
    public partial interface ICustomViewsClient
    {
        /// <summary>
        /// Delete a thread details view<br/>
        /// Deletes a tracing custom view from the workspace or agent that owns it.
        /// </summary>
        /// <param name="viewId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteAThreadDetailsViewAsync(
            global::System.Guid viewId,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a thread details view<br/>
        /// Deletes a tracing custom view from the workspace or agent that owns it.
        /// </summary>
        /// <param name="viewId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse> DeleteAThreadDetailsViewAsResponseAsync(
            global::System.Guid viewId,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}