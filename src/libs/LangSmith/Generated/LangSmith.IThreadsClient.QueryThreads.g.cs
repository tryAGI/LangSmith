#nullable enable

namespace LangSmith
{
    public partial interface IThreadsClient
    {
        /// <summary>
        /// Query Threads<br/>
        /// GET with body payload — no resources created. Returns the threads in a tracing project matching the query passed as the request payload.<br/>
        /// Results are filtered by the given time range and optional filters, with cursor-based pagination.<br/>
        /// On deployments that support v2 filter syntax, use `trace_filter` to require a matching trace in the thread. It evaluates root-run fields (for example, `status:error`) and supported trace-wide aggregates. For example, `total_tokens:&gt;100` uses the token total for that trace, not just its root run. Use `tree_filter` (for example, `run_type:tool`) to require a matching run anywhere in the thread. These filters can match in different traces within the same thread. Use `thread_filter` for conditions on the complete thread summary, such as `turn_count:&gt;2`. All supplied filters must match.<br/>
        /// On deployments that route queries to the legacy backend, v2 filter expressions return HTTP 501. Use [legacy function-style filters](https://docs.langchain.com/langsmith/trace-query-syntax#filter-query-language) instead and omit `trace_filter`, `tree_filter`, and `thread_filter`.<br/>
        /// `ai_search` cannot be combined with `sem_filter`. With full AI search enabled, `ai_search` translates natural language into query filters and time bounds and cannot be combined with explicit filter expressions. Otherwise, `ai_search` retains legacy semantic-only behavior. Use `sem_filter` for semantic-only matching combined with structured filters. AI search requires organization consent.<br/>
        /// When semantic matching is needed, `Accept: text/event-stream` is required; requests without it return 406. AI search is unavailable on deployments that route queries to the v1 backend and returns 501 there.<br/>
        /// Self-hosted deployments require LangSmith `v0.16` or later.
        /// </summary>
        /// <param name="accept"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.ThreadsQueryThreadsResponseBody> QueryThreadsAsync(

            global::LangSmith.ThreadsQueryThreadsRequestBody request,
            string? accept = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Query Threads<br/>
        /// GET with body payload — no resources created. Returns the threads in a tracing project matching the query passed as the request payload.<br/>
        /// Results are filtered by the given time range and optional filters, with cursor-based pagination.<br/>
        /// On deployments that support v2 filter syntax, use `trace_filter` to require a matching trace in the thread. It evaluates root-run fields (for example, `status:error`) and supported trace-wide aggregates. For example, `total_tokens:&gt;100` uses the token total for that trace, not just its root run. Use `tree_filter` (for example, `run_type:tool`) to require a matching run anywhere in the thread. These filters can match in different traces within the same thread. Use `thread_filter` for conditions on the complete thread summary, such as `turn_count:&gt;2`. All supplied filters must match.<br/>
        /// On deployments that route queries to the legacy backend, v2 filter expressions return HTTP 501. Use [legacy function-style filters](https://docs.langchain.com/langsmith/trace-query-syntax#filter-query-language) instead and omit `trace_filter`, `tree_filter`, and `thread_filter`.<br/>
        /// `ai_search` cannot be combined with `sem_filter`. With full AI search enabled, `ai_search` translates natural language into query filters and time bounds and cannot be combined with explicit filter expressions. Otherwise, `ai_search` retains legacy semantic-only behavior. Use `sem_filter` for semantic-only matching combined with structured filters. AI search requires organization consent.<br/>
        /// When semantic matching is needed, `Accept: text/event-stream` is required; requests without it return 406. AI search is unavailable on deployments that route queries to the v1 backend and returns 501 there.<br/>
        /// Self-hosted deployments require LangSmith `v0.16` or later.
        /// </summary>
        /// <param name="accept"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.ThreadsQueryThreadsResponseBody>> QueryThreadsAsResponseAsync(

            global::LangSmith.ThreadsQueryThreadsRequestBody request,
            string? accept = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Query Threads<br/>
        /// GET with body payload — no resources created. Returns the threads in a tracing project matching the query passed as the request payload.<br/>
        /// Results are filtered by the given time range and optional filters, with cursor-based pagination.<br/>
        /// On deployments that support v2 filter syntax, use `trace_filter` to require a matching trace in the thread. It evaluates root-run fields (for example, `status:error`) and supported trace-wide aggregates. For example, `total_tokens:&gt;100` uses the token total for that trace, not just its root run. Use `tree_filter` (for example, `run_type:tool`) to require a matching run anywhere in the thread. These filters can match in different traces within the same thread. Use `thread_filter` for conditions on the complete thread summary, such as `turn_count:&gt;2`. All supplied filters must match.<br/>
        /// On deployments that route queries to the legacy backend, v2 filter expressions return HTTP 501. Use [legacy function-style filters](https://docs.langchain.com/langsmith/trace-query-syntax#filter-query-language) instead and omit `trace_filter`, `tree_filter`, and `thread_filter`.<br/>
        /// `ai_search` cannot be combined with `sem_filter`. With full AI search enabled, `ai_search` translates natural language into query filters and time bounds and cannot be combined with explicit filter expressions. Otherwise, `ai_search` retains legacy semantic-only behavior. Use `sem_filter` for semantic-only matching combined with structured filters. AI search requires organization consent.<br/>
        /// When semantic matching is needed, `Accept: text/event-stream` is required; requests without it return 406. AI search is unavailable on deployments that route queries to the v1 backend and returns 501 there.<br/>
        /// Self-hosted deployments require LangSmith `v0.16` or later.
        /// </summary>
        /// <param name="accept"></param>
        /// <param name="aiSearch">
        /// `ai_search` translates natural language into structured filters, semantic criteria and time bounds.<br/>
        /// Cannot be combined with sem_filter. With full AI search enabled, also cannot be combined with explicit filter expressions; otherwise retains legacy semantic-only behavior.<br/>
        /// Must contain nonempty text of at most 2000 UTF-8 bytes.<br/>
        /// Example: A conversation about a refund request
        /// </param>
        /// <param name="cursor">
        /// `cursor` is the opaque string from a previous response's `next_cursor`. Omit on the first request; pass the returned cursor to fetch the next page.
        /// </param>
        /// <param name="filter">
        /// `filter` narrows which threads are returned, using a LangSmith filter expression evaluated against each thread's root run.<br/>
        /// For example: has(tags, "production") or eq(status, "error").<br/>
        /// See https://docs.langchain.com/langsmith/trace-query-syntax#filter-query-language for syntax.
        /// </param>
        /// <param name="maxStartTime">
        /// `max_start_time` is the exclusive upper bound on thread activity (RFC3339 date-time). Defaults to now (UTC) when omitted.
        /// </param>
        /// <param name="minStartTime">
        /// `min_start_time` is the inclusive lower bound on thread activity (RFC3339 date-time). Defaults to 1 day before now (UTC) when omitted.
        /// </param>
        /// <param name="pageSize">
        /// `page_size` is the maximum number of threads to return in this response. Defaults to 20 when omitted; must be between 1 and 100 inclusive when set. The response may contain fewer threads than `page_size` even when `next_cursor` is non-null.<br/>
        /// Default Value: 20<br/>
        /// Example: 20
        /// </param>
        /// <param name="projectId">
        /// `project_id` is the tracing project UUID.<br/>
        /// Example: 0190a1b2-c3d4-7ef0-a5b6-6ea3a82e9328
        /// </param>
        /// <param name="semFilter">
        /// SemFilter evaluates a plain-language criterion against trajectory messages, AND-ed with structured filters.
        /// </param>
        /// <param name="threadFilter">
        /// `thread_filter` narrows results using a LangSmith filter expression evaluated against each complete thread summary.<br/>
        /// Self-hosted deployments require LangSmith v0.17 or later; unsupported deployments return 501.<br/>
        /// See https://docs.langchain.com/langsmith/trace-query-syntax#filter-query-language for syntax.<br/>
        /// Example: gte(turn_count, 3)
        /// </param>
        /// <param name="traceFilter">
        /// `trace_filter` narrows results to threads containing at least one trace whose root run matches this LangSmith filter expression.<br/>
        /// Trace-level aggregate fields are evaluated using the complete trace summary.<br/>
        /// Self-hosted deployments require LangSmith v0.17 or later; unsupported deployments return 501.<br/>
        /// See https://docs.langchain.com/langsmith/trace-query-syntax#filter-query-language for syntax.<br/>
        /// Example: eq(status, "error")
        /// </param>
        /// <param name="treeFilter">
        /// `tree_filter` narrows results to threads containing at least one trace with a matching run anywhere in its run tree.<br/>
        /// Self-hosted deployments require LangSmith v0.17 or later; unsupported deployments return 501.<br/>
        /// See https://docs.langchain.com/langsmith/trace-query-syntax#filter-query-language for syntax.<br/>
        /// Example: has(tags, "production")
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.ThreadsQueryThreadsResponseBody> QueryThreadsAsync(
            string? accept = default,
            string? aiSearch = default,
            string? cursor = default,
            string? filter = default,
            global::System.DateTime? maxStartTime = default,
            global::System.DateTime? minStartTime = default,
            int? pageSize = default,
            global::System.Guid? projectId = default,
            string? semFilter = default,
            string? threadFilter = default,
            string? traceFilter = default,
            string? treeFilter = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}