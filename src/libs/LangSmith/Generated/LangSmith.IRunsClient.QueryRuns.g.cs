#nullable enable

namespace LangSmith
{
    public partial interface IRunsClient
    {
        /// <summary>
        /// Query runs<br/>
        /// GET with body payload — no resources created. Returns the runs matching the query passed as the request payload.<br/>
        /// Returns a paginated list of runs for the given projects within min/max start_time. Supports filters, cursor pagination, and `selects` to select fields to return.<br/>
        /// Use `filter` to match each returned run, `trace_filter` to match its trace root, and `tree_filter` to require a matching run anywhere in its trace. The supplied filters are combined with AND.<br/>
        /// Use v2 filter syntax, such as `run_type:llm AND latency:&gt;5`.<br/>
        /// For fields that support literal equality, `field:value` matches exactly (for example, `name:agent`). Input and output values use token matching: `input.text:hello` can match `hello world`. Use `&gt;`, `&gt;=`, `&lt;`, or `&lt;=` after the colon for comparisons, and `AND`, `OR`, `NOT`, and parentheses to combine conditions. Quote values containing spaces or colons, as in `name:"My agent"`. Use dotted paths for metadata, as in `metadata.env:prod`.<br/>
        /// **Self-hosted LangSmith.** If your deployment uses the legacy query backend, use [legacy function-style filters](https://docs.langchain.com/langsmith/trace-query-syntax#filter-query-language), such as `eq(run_type, "llm")`. V2 filters return HTTP 501 on these deployments.<br/>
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
        global::System.Threading.Tasks.Task<global::LangSmith.QueryQueryRunsResponseBody> QueryRunsAsync(

            global::LangSmith.QueryQueryRunsRequestBody request,
            string? accept = default,
            string? contentType = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Query runs<br/>
        /// GET with body payload — no resources created. Returns the runs matching the query passed as the request payload.<br/>
        /// Returns a paginated list of runs for the given projects within min/max start_time. Supports filters, cursor pagination, and `selects` to select fields to return.<br/>
        /// Use `filter` to match each returned run, `trace_filter` to match its trace root, and `tree_filter` to require a matching run anywhere in its trace. The supplied filters are combined with AND.<br/>
        /// Use v2 filter syntax, such as `run_type:llm AND latency:&gt;5`.<br/>
        /// For fields that support literal equality, `field:value` matches exactly (for example, `name:agent`). Input and output values use token matching: `input.text:hello` can match `hello world`. Use `&gt;`, `&gt;=`, `&lt;`, or `&lt;=` after the colon for comparisons, and `AND`, `OR`, `NOT`, and parentheses to combine conditions. Quote values containing spaces or colons, as in `name:"My agent"`. Use dotted paths for metadata, as in `metadata.env:prod`.<br/>
        /// **Self-hosted LangSmith.** If your deployment uses the legacy query backend, use [legacy function-style filters](https://docs.langchain.com/langsmith/trace-query-syntax#filter-query-language), such as `eq(run_type, "llm")`. V2 filters return HTTP 501 on these deployments.<br/>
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
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.QueryQueryRunsResponseBody>> QueryRunsAsResponseAsync(

            global::LangSmith.QueryQueryRunsRequestBody request,
            string? accept = default,
            string? contentType = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Query runs<br/>
        /// GET with body payload — no resources created. Returns the runs matching the query passed as the request payload.<br/>
        /// Returns a paginated list of runs for the given projects within min/max start_time. Supports filters, cursor pagination, and `selects` to select fields to return.<br/>
        /// Use `filter` to match each returned run, `trace_filter` to match its trace root, and `tree_filter` to require a matching run anywhere in its trace. The supplied filters are combined with AND.<br/>
        /// Use v2 filter syntax, such as `run_type:llm AND latency:&gt;5`.<br/>
        /// For fields that support literal equality, `field:value` matches exactly (for example, `name:agent`). Input and output values use token matching: `input.text:hello` can match `hello world`. Use `&gt;`, `&gt;=`, `&lt;`, or `&lt;=` after the colon for comparisons, and `AND`, `OR`, `NOT`, and parentheses to combine conditions. Quote values containing spaces or colons, as in `name:"My agent"`. Use dotted paths for metadata, as in `metadata.env:prod`.<br/>
        /// **Self-hosted LangSmith.** If your deployment uses the legacy query backend, use [legacy function-style filters](https://docs.langchain.com/langsmith/trace-query-syntax#filter-query-language), such as `eq(run_type, "llm")`. V2 filters return HTTP 501 on these deployments.<br/>
        /// `ai_search` cannot be combined with `sem_filter`. With full AI search enabled, `ai_search` translates natural language into query filters and time bounds and cannot be combined with explicit filter expressions. Otherwise, `ai_search` retains legacy semantic-only behavior. Use `sem_filter` for semantic-only matching combined with structured filters. AI search requires organization consent.<br/>
        /// When semantic matching is needed, `Accept: text/event-stream` is required; requests without it return 406. AI search is unavailable on deployments that route queries to the v1 backend and returns 501 there.<br/>
        /// Self-hosted deployments require LangSmith `v0.16` or later.
        /// </summary>
        /// <param name="accept"></param>
        /// <param name="contentType"></param>
        /// <param name="aiSearch">
        /// `ai_search` translates natural language into structured filters, semantic criteria and time bounds.<br/>
        /// Cannot be combined with sem_filter. With full AI search enabled, also cannot be combined with explicit filter expressions; otherwise retains legacy semantic-only behavior.<br/>
        /// Must contain nonempty text of at most 2000 UTF-8 bytes. Not supported on public dataset queries.<br/>
        /// Example: The customer was charged twice
        /// </param>
        /// <param name="cursor">
        /// `cursor` is the opaque string from a previous response's `next_cursor`. Treat it as opaque and pass it back unmodified.<br/>
        /// Example: eyJ2IjoxLCJhIjoicnVucy5xdWVyeSIsImsiOiJwYXNzIiwiYiI6InNkYiIsInQiOiJsdChjdXJzb3IsICcyMDI1LTEyLTEyIDE5OjAzOjI4LjQ4MTI1NTAxOWIxM2YyJykifQ
        /// </param>
        /// <param name="filter">
        /// `filter` narrows results to runs matching this LangSmith filter expression, evaluated against each individual run.<br/>
        /// For example: run_type:llm AND latency:&gt;5 or status:error.<br/>
        /// See https://docs.langchain.com/langsmith/filter-traces#query-syntax for syntax.<br/>
        /// Example: run_type:llm AND latency:&gt;5
        /// </param>
        /// <param name="hasError">
        /// `has_error` filters to runs that errored (true) or completed without error (false).<br/>
        /// Example: false
        /// </param>
        /// <param name="ids">
        /// `ids` optionally limits the request to these run UUIDs.<br/>
        /// Example: [018e4c7e-a9fb-7ef0-a5b6-6ea3a82e9327, f47ac10b-58cc-4372-a567-0e02b2c3d479]
        /// </param>
        /// <param name="includeSubtreeUsage">
        /// `include_subtree_usage` enriches selected token and cost fields on root and intermediate runs with subtree totals, and selected `first_token_time` with the earliest observed subtree timestamp.<br/>
        /// Descendants contribute regardless of this request's filters or time bounds. Runs without observed descendants retain their original values. Defaults to false.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="isRoot">
        /// `is_root` returns only root runs (true) or only non-root runs (false).<br/>
        /// Example: true
        /// </param>
        /// <param name="maxFeedbackModifiedAt">
        /// `max_feedback_modified_at` is the exclusive upper bound (RFC3339) on feedback `modified_at`, applied to the feedback conditions in `filter`, `trace_filter`, or `tree_filter` (for example feedback.correctness:*).<br/>
        /// Requires at least one feedback condition. Runs must still fall within the `start_time` window.<br/>
        /// Example: 2024-12-31T23:59:59Z
        /// </param>
        /// <param name="maxStartTime">
        /// `max_start_time` is the exclusive upper bound for run `start_time` (RFC3339). Defaults to now.<br/>
        /// Example: 2024-12-31T23:59:59Z
        /// </param>
        /// <param name="minFeedbackModifiedAt">
        /// `min_feedback_modified_at` is the inclusive lower bound (RFC3339) on feedback `modified_at`, applied to the feedback conditions in `filter`, `trace_filter`, or `tree_filter` (for example feedback.correctness:*).<br/>
        /// Requires at least one feedback condition. Runs must still fall within the `start_time` window.<br/>
        /// Example: 2024-01-01T00:00:00Z
        /// </param>
        /// <param name="minStartTime">
        /// `min_start_time` is the inclusive lower bound for run `start_time` (RFC3339). Defaults to 1 day ago.<br/>
        /// The window from `min_start_time` to `max_start_time` can span at most 401 days.<br/>
        /// Example: 2024-01-01T00:00:00Z
        /// </param>
        /// <param name="pageSize">
        /// `page_size` is the maximum number of runs to return in this response. Defaults to 100 when omitted; must be between 1 and 1000 inclusive when set.<br/>
        /// Default Value: 100<br/>
        /// Example: 100
        /// </param>
        /// <param name="projectIds">
        /// `project_ids` lists tracing project UUIDs to query.<br/>
        /// Required unless `reference_dataset_id` is set. Mutually exclusive with `reference_dataset_id` — set exactly one of them.<br/>
        /// Example: [018e4c7e-a9fb-7ef0-a5b6-6ea3a82e9327, 0190a1b2-c3d4-7ef0-a5b6-6ea3a82e9328]
        /// </param>
        /// <param name="referenceDatasetId">
        /// `reference_dataset_id` resolves session IDs server-side from the dataset.<br/>
        /// Required unless `project_ids` is set. Mutually exclusive with `project_ids` — set exactly one of them.<br/>
        /// When provided and `min_start_time` is omitted, the server derives it from the earliest session creation date.<br/>
        /// Example: 018e4c7e-a9fb-7ef0-a5b6-6ea3a82e9327
        /// </param>
        /// <param name="referenceExamples">
        /// `reference_examples` optionally limits to runs linked to these dataset example UUIDs.<br/>
        /// Example: [b2c3d4e5-f6a7-4b5c-9d0e-1f2a3b4c5d6e, c3d4e5f6-a7b8-4c5d-0e1f-2a3b4c5d6e7f]
        /// </param>
        /// <param name="runType">
        /// `run_type`, when set, restricts results to runs whose `run_type` equals this value.<br/>
        /// Example: LLM
        /// </param>
        /// <param name="selects">
        /// `selects` lists which properties to include on each returned run. If omitted, only `id` is returned. Properties not listed are omitted from each run object.<br/>
        /// Example: [ID, NAME, PROJECT_ID, START_TIME, RUN_TYPE, STATUS]
        /// </param>
        /// <param name="semFilter">
        /// SemFilter evaluates a plain-language criterion against trajectory messages, AND-ed with structured filters.
        /// </param>
        /// <param name="traceFilter">
        /// `trace_filter` narrows results to runs whose root trace matches this LangSmith filter expression.<br/>
        /// Use this to filter by properties of the trace's root run — for example status:success to include only traces that completed without error.<br/>
        /// See https://docs.langchain.com/langsmith/filter-traces#query-syntax for syntax.<br/>
        /// Example: status:success
        /// </param>
        /// <param name="traceId">
        /// `trace_id` optionally limits results to runs belonging to this trace UUID.<br/>
        /// Example: f47ac10b-58cc-4372-a567-0e02b2c3d479
        /// </param>
        /// <param name="treeFilter">
        /// `tree_filter` narrows results to runs that belong to a trace containing at least one run matching this LangSmith filter expression anywhere in the run tree (not just the root).<br/>
        /// Use this to find runs inside traces that involved a specific tool, tag, or model — for example tags:production or name:my_tool.<br/>
        /// See https://docs.langchain.com/langsmith/filter-traces#query-syntax for syntax.<br/>
        /// Example: tags:production
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.QueryQueryRunsResponseBody> QueryRunsAsync(
            string? accept = default,
            string? contentType = default,
            string? aiSearch = default,
            string? cursor = default,
            string? filter = default,
            bool? hasError = default,
            global::System.Collections.Generic.IList<global::System.Guid>? ids = default,
            bool? includeSubtreeUsage = default,
            bool? isRoot = default,
            global::System.DateTime? maxFeedbackModifiedAt = default,
            global::System.DateTime? maxStartTime = default,
            global::System.DateTime? minFeedbackModifiedAt = default,
            global::System.DateTime? minStartTime = default,
            int? pageSize = default,
            global::System.Collections.Generic.IList<global::System.Guid>? projectIds = default,
            global::System.Guid? referenceDatasetId = default,
            global::System.Collections.Generic.IList<global::System.Guid>? referenceExamples = default,
            global::LangSmith.QueryRunType? runType = default,
            global::System.Collections.Generic.IList<global::LangSmith.QueryRunSelectField>? selects = default,
            string? semFilter = default,
            string? traceFilter = default,
            global::System.Guid? traceId = default,
            string? treeFilter = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}