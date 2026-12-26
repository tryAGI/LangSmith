#nullable enable

namespace LangSmith
{
    public partial interface ICommitsClient
    {
        /// <summary>
        /// List commits<br/>
        /// List commits for a repository, newest first, with pagination support.<br/>
        /// Page with page_size and cursor: pass next_cursor from the previous response as cursor, until next_cursor is null.<br/>
        /// The limit and offset parameters are still accepted but cannot be combined with page_size or cursor.<br/>
        /// This endpoint supports both authenticated and unauthenticated access.<br/>
        /// Authenticated users can access private repositories; unauthenticated users can only access public repositories.<br/>
        /// The include_stats parameter controls whether download and view statistics are computed (defaults to true).
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="repo"></param>
        /// <param name="cursor"></param>
        /// <param name="includeStats">
        /// Default Value: true
        /// </param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="offset">
        /// Default Value: 0
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="tag"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.CommitsListCommitsResponse> ListCommitsAsync(
            string owner,
            string repo,
            string? cursor = default,
            bool? includeStats = default,
            int? limit = default,
            int? offset = default,
            int? pageSize = default,
            string? tag = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List commits<br/>
        /// List commits for a repository, newest first, with pagination support.<br/>
        /// Page with page_size and cursor: pass next_cursor from the previous response as cursor, until next_cursor is null.<br/>
        /// The limit and offset parameters are still accepted but cannot be combined with page_size or cursor.<br/>
        /// This endpoint supports both authenticated and unauthenticated access.<br/>
        /// Authenticated users can access private repositories; unauthenticated users can only access public repositories.<br/>
        /// The include_stats parameter controls whether download and view statistics are computed (defaults to true).
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="repo"></param>
        /// <param name="cursor"></param>
        /// <param name="includeStats">
        /// Default Value: true
        /// </param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="offset">
        /// Default Value: 0
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="tag"></param>
        /// <param name="destination">The buffer writer the declared base64 payload is decoded into incrementally, without materializing the response model or a payload array. Array payloads concatenate in document order; a missing or null payload writes nothing. If the call fails after some payload was decoded, the destination may already contain a partial payload.</param>
        /// <returns>The number of payload bytes written to <paramref name="destination"/>.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> ListCommitsWriteToAsync(
            string owner,
            string repo,
            global::System.Buffers.IBufferWriter<byte> destination,
            string? cursor = default,
            bool? includeStats = default,
            int? limit = default,
            int? offset = default,
            int? pageSize = default,
            string? tag = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List commits<br/>
        /// List commits for a repository, newest first, with pagination support.<br/>
        /// Page with page_size and cursor: pass next_cursor from the previous response as cursor, until next_cursor is null.<br/>
        /// The limit and offset parameters are still accepted but cannot be combined with page_size or cursor.<br/>
        /// This endpoint supports both authenticated and unauthenticated access.<br/>
        /// Authenticated users can access private repositories; unauthenticated users can only access public repositories.<br/>
        /// The include_stats parameter controls whether download and view statistics are computed (defaults to true).
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="repo"></param>
        /// <param name="cursor"></param>
        /// <param name="includeStats">
        /// Default Value: true
        /// </param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="offset">
        /// Default Value: 0
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="tag"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.CommitsListCommitsResponse>> ListCommitsAsResponseAsync(
            string owner,
            string repo,
            string? cursor = default,
            bool? includeStats = default,
            int? limit = default,
            int? offset = default,
            int? pageSize = default,
            string? tag = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}