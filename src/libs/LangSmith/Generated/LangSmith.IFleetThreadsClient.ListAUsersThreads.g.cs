#nullable enable

namespace LangSmith
{
    public partial interface IFleetThreadsClient
    {
        /// <summary>
        /// List a user's threads<br/>
        /// Returns one page of the caller's recent non-test threads, ordered<br/>
        /// by latest conversation activity. Omit `agent_id` to list across<br/>
        /// all of the caller's agents (an inbox); pass it to scope to a<br/>
        /// single agent. Results are always limited to threads owned by the<br/>
        /// caller. Returns a slim summary per thread without full LangGraph<br/>
        /// thread state.<br/>
        /// Sort order is fixed to recency descending — `state_updated_at`<br/>
        /// desc nulls last, then `updated_at` desc nulls last, then<br/>
        /// `created_at` desc. By default only non-test threads are<br/>
        /// returned (`test_run=false`); pass `test_run=true` to list<br/>
        /// test-run threads instead. Pagination is cursor-based; pass<br/>
        /// `next_cursor` from the previous response to fetch the next page.<br/>
        /// Each thread's `title` is sourced from `metadata.thread_title`<br/>
        /// (fallback `metadata.first_message_preview`) and `last_message`<br/>
        /// from `metadata.last_message_preview`, both written by the agent<br/>
        /// runtime at the end of each turn and lazily backfilled on thread<br/>
        /// open. Neither requires reading `values`, keeping the list query<br/>
        /// cheap.<br/>
        /// Note: `is_pinned` is supported as a temporary filter while<br/>
        /// pinning lives in metadata; it will be removed once pinning<br/>
        /// becomes a first-class field.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="pageSize"></param>
        /// <param name="cursor"></param>
        /// <param name="status"></param>
        /// <param name="isPinned"></param>
        /// <param name="testRun"></param>
        /// <param name="include"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.ThreadsListThreadsResponse> ListAUsersThreadsAsync(
            global::System.Guid? agentId = default,
            int? pageSize = default,
            string? cursor = default,
            global::LangSmith.GetFleetThreadsStatus? status = default,
            bool? isPinned = default,
            bool? testRun = default,
            global::System.Collections.Generic.IList<global::LangSmith.GetFleetThreadsIncludeItem>? include = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List a user's threads<br/>
        /// Returns one page of the caller's recent non-test threads, ordered<br/>
        /// by latest conversation activity. Omit `agent_id` to list across<br/>
        /// all of the caller's agents (an inbox); pass it to scope to a<br/>
        /// single agent. Results are always limited to threads owned by the<br/>
        /// caller. Returns a slim summary per thread without full LangGraph<br/>
        /// thread state.<br/>
        /// Sort order is fixed to recency descending — `state_updated_at`<br/>
        /// desc nulls last, then `updated_at` desc nulls last, then<br/>
        /// `created_at` desc. By default only non-test threads are<br/>
        /// returned (`test_run=false`); pass `test_run=true` to list<br/>
        /// test-run threads instead. Pagination is cursor-based; pass<br/>
        /// `next_cursor` from the previous response to fetch the next page.<br/>
        /// Each thread's `title` is sourced from `metadata.thread_title`<br/>
        /// (fallback `metadata.first_message_preview`) and `last_message`<br/>
        /// from `metadata.last_message_preview`, both written by the agent<br/>
        /// runtime at the end of each turn and lazily backfilled on thread<br/>
        /// open. Neither requires reading `values`, keeping the list query<br/>
        /// cheap.<br/>
        /// Note: `is_pinned` is supported as a temporary filter while<br/>
        /// pinning lives in metadata; it will be removed once pinning<br/>
        /// becomes a first-class field.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="pageSize"></param>
        /// <param name="cursor"></param>
        /// <param name="status"></param>
        /// <param name="isPinned"></param>
        /// <param name="testRun"></param>
        /// <param name="include"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.ThreadsListThreadsResponse>> ListAUsersThreadsAsResponseAsync(
            global::System.Guid? agentId = default,
            int? pageSize = default,
            string? cursor = default,
            global::LangSmith.GetFleetThreadsStatus? status = default,
            bool? isPinned = default,
            bool? testRun = default,
            global::System.Collections.Generic.IList<global::LangSmith.GetFleetThreadsIncludeItem>? include = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}