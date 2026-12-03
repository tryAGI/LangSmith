#nullable enable

namespace LangSmith
{
    public partial interface IRunsClient
    {
        /// <summary>
        /// Query traces<br/>
        /// GET with body payload — no resources created. Returns the traces matching the query passed as the request payload.<br/>
        /// Returns a paginated list of traces (root runs) for a single tracing project. Each item carries the trace's root run plus optional trace-wide aggregates (`total_tokens`, `total_cost`, `first_token_time`) under `trace_aggregates`, so clients never have to merge by `trace_id`.<br/>
        /// Traces are scanned within a `start_time` window: `min_start_time` defaults to 24 hours before the request, `max_start_time` defaults to the request time. Set either explicitly to widen or narrow the window.<br/>
        /// Supports filters (`trace_filter`, `tree_filter`), cursor pagination (`cursor`), and field projection (`selects`).<br/>
        /// Use `trace_filter` to match root-run fields and supported trace-wide aggregates. For example, `total_tokens:&gt;100` uses the token total for the entire trace, not just the root run. Use `tree_filter` to require a matching run anywhere in the trace, including the root. If you supply both, both must match. On deployments that support v2 filter syntax, for example, use `status:error` in `trace_filter` and `run_type:tool` in `tree_filter` to find failed traces that contain a tool run.<br/>
        /// On deployments that route queries to the legacy backend, v2 filter expressions return HTTP 501. Use [legacy function-style filters](https://docs.langchain.com/langsmith/trace-query-syntax#filter-query-language) instead.<br/>
        /// `ai_search` cannot be combined with `sem_filter`. With full AI search enabled, `ai_search` translates natural language into query filters and time bounds and cannot be combined with explicit filter expressions. Otherwise, `ai_search` retains legacy semantic-only behavior. Use `sem_filter` for semantic-only matching combined with structured filters. AI search requires organization consent.<br/>
        /// When semantic matching is needed, `Accept: text/event-stream` is required; requests without it return 406. AI search is unavailable on deployments that route queries to the v1 backend and returns 501 there.<br/>
        /// Self-hosted deployments require LangSmith `v0.16` or later.
        /// </summary>
        /// <param name="accept"></param>
        /// <param name="contentType"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.QueryQueryTracesResponseBody> QueryTracesAsync(

            global::LangSmith.QueryQueryTracesRequestBody request,
            string? accept = default,
            string? contentType = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Query traces<br/>
        /// GET with body payload — no resources created. Returns the traces matching the query passed as the request payload.<br/>
        /// Returns a paginated list of traces (root runs) for a single tracing project. Each item carries the trace's root run plus optional trace-wide aggregates (`total_tokens`, `total_cost`, `first_token_time`) under `trace_aggregates`, so clients never have to merge by `trace_id`.<br/>
        /// Traces are scanned within a `start_time` window: `min_start_time` defaults to 24 hours before the request, `max_start_time` defaults to the request time. Set either explicitly to widen or narrow the window.<br/>
        /// Supports filters (`trace_filter`, `tree_filter`), cursor pagination (`cursor`), and field projection (`selects`).<br/>
        /// Use `trace_filter` to match root-run fields and supported trace-wide aggregates. For example, `total_tokens:&gt;100` uses the token total for the entire trace, not just the root run. Use `tree_filter` to require a matching run anywhere in the trace, including the root. If you supply both, both must match. On deployments that support v2 filter syntax, for example, use `status:error` in `trace_filter` and `run_type:tool` in `tree_filter` to find failed traces that contain a tool run.<br/>
        /// On deployments that route queries to the legacy backend, v2 filter expressions return HTTP 501. Use [legacy function-style filters](https://docs.langchain.com/langsmith/trace-query-syntax#filter-query-language) instead.<br/>
        /// `ai_search` cannot be combined with `sem_filter`. With full AI search enabled, `ai_search` translates natural language into query filters and time bounds and cannot be combined with explicit filter expressions. Otherwise, `ai_search` retains legacy semantic-only behavior. Use `sem_filter` for semantic-only matching combined with structured filters. AI search requires organization consent.<br/>
        /// When semantic matching is needed, `Accept: text/event-stream` is required; requests without it return 406. AI search is unavailable on deployments that route queries to the v1 backend and returns 501 there.<br/>
        /// Self-hosted deployments require LangSmith `v0.16` or later.
        /// </summary>
        /// <param name="accept"></param>
        /// <param name="contentType"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.QueryQueryTracesResponseBody>> QueryTracesAsResponseAsync(

            global::LangSmith.QueryQueryTracesRequestBody request,
            string? accept = default,
            string? contentType = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Query traces<br/>
        /// GET with body payload — no resources created. Returns the traces matching the query passed as the request payload.<br/>
        /// Returns a paginated list of traces (root runs) for a single tracing project. Each item carries the trace's root run plus optional trace-wide aggregates (`total_tokens`, `total_cost`, `first_token_time`) under `trace_aggregates`, so clients never have to merge by `trace_id`.<br/>
        /// Traces are scanned within a `start_time` window: `min_start_time` defaults to 24 hours before the request, `max_start_time` defaults to the request time. Set either explicitly to widen or narrow the window.<br/>
        /// Supports filters (`trace_filter`, `tree_filter`), cursor pagination (`cursor`), and field projection (`selects`).<br/>
        /// Use `trace_filter` to match root-run fields and supported trace-wide aggregates. For example, `total_tokens:&gt;100` uses the token total for the entire trace, not just the root run. Use `tree_filter` to require a matching run anywhere in the trace, including the root. If you supply both, both must match. On deployments that support v2 filter syntax, for example, use `status:error` in `trace_filter` and `run_type:tool` in `tree_filter` to find failed traces that contain a tool run.<br/>
        /// On deployments that route queries to the legacy backend, v2 filter expressions return HTTP 501. Use [legacy function-style filters](https://docs.langchain.com/langsmith/trace-query-syntax#filter-query-language) instead.<br/>
        /// `ai_search` cannot be combined with `sem_filter`. With full AI search enabled, `ai_search` translates natural language into query filters and time bounds and cannot be combined with explicit filter expressions. Otherwise, `ai_search` retains legacy semantic-only behavior. Use `sem_filter` for semantic-only matching combined with structured filters. AI search requires organization consent.<br/>
        /// When semantic matching is needed, `Accept: text/event-stream` is required; requests without it return 406. AI search is unavailable on deployments that route queries to the v1 backend and returns 501 there.<br/>
        /// Self-hosted deployments require LangSmith `v0.16` or later.
        /// </summary>
        /// <param name="accept"></param>
        /// <param name="contentType"></param>
        /// <param name="aiSearch">
        /// `ai_search` translates natural language into structured filters, semantic criteria and time bounds.<br/>
        /// Cannot be combined with sem_filter. With full AI search enabled, also cannot be combined with explicit filter expressions; otherwise retains legacy semantic-only behavior.<br/>
        /// Must contain nonempty text of at most 2000 UTF-8 bytes.<br/>
        /// Example: A run that contains a billing dispute
        /// </param>
        /// <param name="cursor">
        /// `cursor` is the opaque string returned in a previous response's `next_cursor`.
        /// </param>
        /// <param name="maxFeedbackModifiedAt">
        /// `max_feedback_modified_at` is the exclusive upper bound (RFC3339) on feedback `modified_at`, applied to the feedback conditions in `trace_filter` or `tree_filter` (for example eq(feedback_key, "correctness")).<br/>
        /// Requires at least one feedback condition. Root runs must still fall within the `start_time` window.<br/>
        /// Example: 2024-12-31T23:59:59Z
        /// </param>
        /// <param name="maxStartTime">
        /// `max_start_time` is the exclusive upper bound for the root-run start time scan (RFC3339). Defaults to the request time when omitted.<br/>
        /// Example: 2024-12-31T23:59:59Z
        /// </param>
        /// <param name="minFeedbackModifiedAt">
        /// `min_feedback_modified_at` is the inclusive lower bound (RFC3339) on feedback `modified_at`, applied to the feedback conditions in `trace_filter` or `tree_filter` (for example eq(feedback_key, "correctness")).<br/>
        /// Requires at least one feedback condition. Root runs must still fall within the `start_time` window.<br/>
        /// Example: 2024-01-01T00:00:00Z
        /// </param>
        /// <param name="minStartTime">
        /// `min_start_time` is the inclusive lower bound for the root-run start time scan (RFC3339). Defaults to 24 hours before the request when omitted.<br/>
        /// Example: 2024-01-01T00:00:00Z
        /// </param>
        /// <param name="pageSize">
        /// `page_size` is the maximum number of traces to return per page. Defaults to 20; must be between 1 and 100 when set.<br/>
        /// Default Value: 20<br/>
        /// Example: 20
        /// </param>
        /// <param name="projectId">
        /// `project_id` is the UUID of the tracing project that owns the traces. Required.<br/>
        /// Example: 018e4c7e-a9fb-7ef0-a5b6-6ea3a82e9327
        /// </param>
        /// <param name="selects">
        /// `selects` lists which properties to include on each returned trace. Properties listed here are routed to the appropriate sub-object on each item: `total_tokens`, `total_cost`, and `first_token_time` appear under `trace_aggregates`; everything else appears under `root_run`. If omitted, only `id` is returned on `root_run`.<br/>
        /// Example: [ID, NAME, START_TIME, STATUS, TOTAL_TOKENS, TOTAL_COST, FIRST_TOKEN_TIME]
        /// </param>
        /// <param name="semFilter">
        /// SemFilter evaluates a plain-language criterion against trajectory messages, AND-ed with structured filters.
        /// </param>
        /// <param name="traceFilter">
        /// `trace_filter` narrows results to traces whose root run matches this LangSmith filter expression. This filter targets root runs only — `is_root = true` is implied.<br/>
        /// See https://docs.langchain.com/langsmith/trace-query-syntax#filter-query-language for syntax.<br/>
        /// Example: eq(status, "error")
        /// </param>
        /// <param name="traceIds">
        /// `trace_ids` is an optional fast-path restriction to a known set of trace UUIDs. Equivalent in result to including each UUID in a `trace_filter`, but more efficient at scale.
        /// </param>
        /// <param name="treeFilter">
        /// `tree_filter` narrows results to traces containing at least one run anywhere in the run tree (root or descendant) that matches this LangSmith filter expression.<br/>
        /// Example: has(tags, "production")
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.QueryQueryTracesResponseBody> QueryTracesAsync(
            string? accept = default,
            string? contentType = default,
            string? aiSearch = default,
            string? cursor = default,
            global::System.DateTime? maxFeedbackModifiedAt = default,
            global::System.DateTime? maxStartTime = default,
            global::System.DateTime? minFeedbackModifiedAt = default,
            global::System.DateTime? minStartTime = default,
            int? pageSize = default,
            global::System.Guid? projectId = default,
            global::System.Collections.Generic.IList<global::LangSmith.QueryRunSelectField>? selects = default,
            string? semFilter = default,
            string? traceFilter = default,
            global::System.Collections.Generic.IList<global::System.Guid>? traceIds = default,
            string? treeFilter = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}