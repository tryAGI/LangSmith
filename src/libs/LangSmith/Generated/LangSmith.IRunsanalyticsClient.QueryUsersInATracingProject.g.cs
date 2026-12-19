#nullable enable

namespace LangSmith
{
    public partial interface IRunsanalyticsClient
    {
        /// <summary>
        /// Query users in a tracing project<br/>
        /// GET with body payload — no resources created. Returns users ordered by their most recent matching finished root run, with cursor pagination. Costs and token usage aggregate the window's runs that carry the user's metadata.user_id. The activity window defaults to seven days and must not exceed 31 days. Continuation keeps a fixed activity window but does not provide a snapshot; concurrent activity changes can cause skipped or repeated users.<br/>
        /// Users whose statistics are not yet available have stats_status=pending and null trace_count and error_count. Query again with the same project_id, filters, min_start_time and max_start_time (set max_start_time explicitly, because it otherwise defaults to the current time) to retrieve statistics; stats_status=ready means statistics were returned, but they may still lag recent activity. Other unavailable metrics are omitted. Backend query failures still return an error.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.RunsanalyticsQueryUsersResponse> QueryUsersInATracingProjectAsync(

            global::LangSmith.RunsanalyticsQueryUsersRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Query users in a tracing project<br/>
        /// GET with body payload — no resources created. Returns users ordered by their most recent matching finished root run, with cursor pagination. Costs and token usage aggregate the window's runs that carry the user's metadata.user_id. The activity window defaults to seven days and must not exceed 31 days. Continuation keeps a fixed activity window but does not provide a snapshot; concurrent activity changes can cause skipped or repeated users.<br/>
        /// Users whose statistics are not yet available have stats_status=pending and null trace_count and error_count. Query again with the same project_id, filters, min_start_time and max_start_time (set max_start_time explicitly, because it otherwise defaults to the current time) to retrieve statistics; stats_status=ready means statistics were returned, but they may still lag recent activity. Other unavailable metrics are omitted. Backend query failures still return an error.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.RunsanalyticsQueryUsersResponse>> QueryUsersInATracingProjectAsResponseAsync(

            global::LangSmith.RunsanalyticsQueryUsersRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Query users in a tracing project<br/>
        /// GET with body payload — no resources created. Returns users ordered by their most recent matching finished root run, with cursor pagination. Costs and token usage aggregate the window's runs that carry the user's metadata.user_id. The activity window defaults to seven days and must not exceed 31 days. Continuation keeps a fixed activity window but does not provide a snapshot; concurrent activity changes can cause skipped or repeated users.<br/>
        /// Users whose statistics are not yet available have stats_status=pending and null trace_count and error_count. Query again with the same project_id, filters, min_start_time and max_start_time (set max_start_time explicitly, because it otherwise defaults to the current time) to retrieve statistics; stats_status=ready means statistics were returned, but they may still lag recent activity. Other unavailable metrics are omitted. Backend query failures still return an error.
        /// </summary>
        /// <param name="cursor">
        /// Opaque cursor from a previous response's next_cursor; omit for the first page.<br/>
        /// The activity window stays fixed, but activity that changes between pages can cause skipped or repeated users.<br/>
        /// Maximum encoded length is 65536 bytes.
        /// </param>
        /// <param name="filter">
        /// LangSmith filter expression evaluated against each finished root run; only matching root runs count toward a user,<br/>
        /// and users with no matching root run are not returned. For example: status:error.<br/>
        /// See https://docs.langchain.com/langsmith/filter-traces#query-syntax for syntax.<br/>
        /// Example: status:error
        /// </param>
        /// <param name="maxStartTime">
        /// Exclusive upper bound on root run start time, in RFC 3339 format. Defaults to the current time on the first page; continuation pages keep the original window.
        /// </param>
        /// <param name="minStartTime">
        /// Inclusive lower bound on root run start time, in RFC 3339 format. Defaults to seven days before max_start_time. The window must not exceed 31 days.
        /// </param>
        /// <param name="pageSize">
        /// Number of users per page, from 1 to 100. Defaults to 20. Changing it between pages keeps the cursor's position and activity window.<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="projectId">
        /// ID of the tracing project whose users to query.
        /// </param>
        /// <param name="statsWaitMs">
        /// Milliseconds to wait for user statistics, from 1 to 60000. When the limit passes, users are returned<br/>
        /// with stats_status=pending and null statistics. To get them, query again with the same project_id,<br/>
        /// filters, min_start_time and max_start_time; set max_start_time explicitly, because it otherwise<br/>
        /// defaults to the current time and the window moves. Omit to wait for statistics until the request deadline.
        /// </param>
        /// <param name="traceFilter">
        /// LangSmith filter expression that restricts the traces used to find users and compute their statistics. Project and trace access restrictions always apply.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.RunsanalyticsQueryUsersResponse> QueryUsersInATracingProjectAsync(
            global::System.Guid projectId,
            string? cursor = default,
            string? filter = default,
            global::System.DateTime? maxStartTime = default,
            global::System.DateTime? minStartTime = default,
            int? pageSize = default,
            int? statsWaitMs = default,
            string? traceFilter = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}