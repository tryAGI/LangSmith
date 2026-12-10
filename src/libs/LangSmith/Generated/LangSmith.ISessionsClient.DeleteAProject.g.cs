#nullable enable

namespace LangSmith
{
    public partial interface ISessionsClient
    {
        /// <summary>
        /// Delete a project<br/>
        /// Deletes a tracing project or experiment. The project is removed before the response; its runs, feedback and stored files are cleaned up in the background shortly after.<br/>
        /// Deleting a project that does not exist, including one already deleted, also returns 204, so the request is safe to retry.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteAProjectAsync(
            global::System.Guid sessionId,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a project<br/>
        /// Deletes a tracing project or experiment. The project is removed before the response; its runs, feedback and stored files are cleaned up in the background shortly after.<br/>
        /// Deleting a project that does not exist, including one already deleted, also returns 204, so the request is safe to retry.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse> DeleteAProjectAsResponseAsync(
            global::System.Guid sessionId,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}