#nullable enable

namespace LangSmith
{
    public partial interface ITracerSessionsClient
    {
        /// <summary>
        /// List saved views<br/>
        /// Lists a project's saved views, newest first, a page at a time. Pass next_cursor from a response as cursor to get the next page; it is null on the last page. Returns 404 if the project is not in the workspace. Requires projects:read on the project.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="type"></param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.ListFilterViewsResponse> ListSavedViewsAsync(
            global::System.Guid sessionId,
            global::LangSmith.ListSavedViewsV2Type? type = default,
            int? pageSize = default,
            string? cursor = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List saved views<br/>
        /// Lists a project's saved views, newest first, a page at a time. Pass next_cursor from a response as cursor to get the next page; it is null on the last page. Returns 404 if the project is not in the workspace. Requires projects:read on the project.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="type"></param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.ListFilterViewsResponse>> ListSavedViewsAsResponseAsync(
            global::System.Guid sessionId,
            global::LangSmith.ListSavedViewsV2Type? type = default,
            int? pageSize = default,
            string? cursor = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}