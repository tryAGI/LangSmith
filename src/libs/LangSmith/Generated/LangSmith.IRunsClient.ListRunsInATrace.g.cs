#nullable enable

namespace LangSmith
{
    public partial interface IRunsClient
    {
        /// <summary>
        /// List runs in a trace<br/>
        /// Returns runs for a trace ID within min/max start time. Optional `filter`; repeatable `selects` to select fields to return.<br/>
        /// Without `page_size` or `cursor`, every run in the trace is returned in one response. Set `page_size` to get pages of runs, then pass each response's `next_cursor` as `cursor` until it is null.<br/>
        /// Self-hosted deployments require LangSmith `v0.16` or later.
        /// </summary>
        /// <param name="accept"></param>
        /// <param name="traceId"></param>
        /// <param name="cursor"></param>
        /// <param name="filter"></param>
        /// <param name="maxStartTime"></param>
        /// <param name="minStartTime"></param>
        /// <param name="pageSize"></param>
        /// <param name="projectId"></param>
        /// <param name="selects"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.QueryQueryTraceResponseBody> ListRunsInATraceAsync(
            global::System.Guid traceId,
            global::System.Guid projectId,
            string? accept = default,
            string? cursor = default,
            string? filter = default,
            global::System.DateTime? maxStartTime = default,
            global::System.DateTime? minStartTime = default,
            int? pageSize = default,
            global::System.Collections.Generic.IList<global::LangSmith.GetTracesRunsSelect>? selects = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List runs in a trace<br/>
        /// Returns runs for a trace ID within min/max start time. Optional `filter`; repeatable `selects` to select fields to return.<br/>
        /// Without `page_size` or `cursor`, every run in the trace is returned in one response. Set `page_size` to get pages of runs, then pass each response's `next_cursor` as `cursor` until it is null.<br/>
        /// Self-hosted deployments require LangSmith `v0.16` or later.
        /// </summary>
        /// <param name="accept"></param>
        /// <param name="traceId"></param>
        /// <param name="cursor"></param>
        /// <param name="filter"></param>
        /// <param name="maxStartTime"></param>
        /// <param name="minStartTime"></param>
        /// <param name="pageSize"></param>
        /// <param name="projectId"></param>
        /// <param name="selects"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.QueryQueryTraceResponseBody>> ListRunsInATraceAsResponseAsync(
            global::System.Guid traceId,
            global::System.Guid projectId,
            string? accept = default,
            string? cursor = default,
            string? filter = default,
            global::System.DateTime? maxStartTime = default,
            global::System.DateTime? minStartTime = default,
            int? pageSize = default,
            global::System.Collections.Generic.IList<global::LangSmith.GetTracesRunsSelect>? selects = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}