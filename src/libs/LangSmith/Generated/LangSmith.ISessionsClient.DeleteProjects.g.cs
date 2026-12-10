#nullable enable

namespace LangSmith
{
    public partial interface ISessionsClient
    {
        /// <summary>
        /// Delete projects<br/>
        /// Deletes up to 100 tracing projects or experiments, each independently: a project that cannot be deleted is kept and reported as FAILED without stopping the others.<br/>
        /// Returns one status per distinct ID, in request order. A project that does not exist, including one already deleted, is reported as DELETED, so the request is safe to retry.<br/>
        /// Deleted projects are removed before the response; their runs, feedback and stored files are cleaned up in the background shortly after.
        /// </summary>
        /// <param name="sessionIds"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.TracerSessionsDeleteSessionsResponse> DeleteProjectsAsync(
            global::System.Collections.Generic.IList<global::System.Guid> sessionIds,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete projects<br/>
        /// Deletes up to 100 tracing projects or experiments, each independently: a project that cannot be deleted is kept and reported as FAILED without stopping the others.<br/>
        /// Returns one status per distinct ID, in request order. A project that does not exist, including one already deleted, is reported as DELETED, so the request is safe to retry.<br/>
        /// Deleted projects are removed before the response; their runs, feedback and stored files are cleaned up in the background shortly after.
        /// </summary>
        /// <param name="sessionIds"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.TracerSessionsDeleteSessionsResponse>> DeleteProjectsAsResponseAsync(
            global::System.Collections.Generic.IList<global::System.Guid> sessionIds,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}