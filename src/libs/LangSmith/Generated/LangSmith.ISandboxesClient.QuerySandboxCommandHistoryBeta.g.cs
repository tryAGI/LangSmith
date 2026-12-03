#nullable enable

namespace LangSmith
{
    public partial interface ISandboxesClient
    {
        /// <summary>
        /// Query sandbox command history (beta)<br/>
        /// GET with body payload — no resources created. Returns the commands matching the query passed as the request payload: retained Execute API commands, newest first. Beta: these log reads may change in incompatible ways before general availability. A cursor continues the first page's listing; even a short or empty page may return next_cursor. Continue until next_cursor is null. cursor and since are mutually exclusive. Every response carries a tail_cursor; a request with since set to it returns the commands that started or changed since, with tail_overflow when more changed than page_size; reload the first page when tail_overflow is true. History remains readable while the sandbox is stopped. Access requires the sandbox creator or sandboxes:exec. Capture and retention may be incomplete; UNKNOWN status has no known exit result.
        /// </summary>
        /// <param name="sandboxId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
#if NET8_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.Experimental(diagnosticId: "LANGSMITH_BETA_001")]
#endif
        global::System.Threading.Tasks.Task<global::LangSmith.SandboxapiCommandHistoryQueryResponse> QuerySandboxCommandHistoryBetaAsync(
            string sandboxId,

            global::LangSmith.SandboxapiCommandHistoryQueryRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Query sandbox command history (beta)<br/>
        /// GET with body payload — no resources created. Returns the commands matching the query passed as the request payload: retained Execute API commands, newest first. Beta: these log reads may change in incompatible ways before general availability. A cursor continues the first page's listing; even a short or empty page may return next_cursor. Continue until next_cursor is null. cursor and since are mutually exclusive. Every response carries a tail_cursor; a request with since set to it returns the commands that started or changed since, with tail_overflow when more changed than page_size; reload the first page when tail_overflow is true. History remains readable while the sandbox is stopped. Access requires the sandbox creator or sandboxes:exec. Capture and retention may be incomplete; UNKNOWN status has no known exit result.
        /// </summary>
        /// <param name="sandboxId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
#if NET8_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.Experimental(diagnosticId: "LANGSMITH_BETA_001")]
#endif
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.SandboxapiCommandHistoryQueryResponse>> QuerySandboxCommandHistoryBetaAsResponseAsync(
            string sandboxId,

            global::LangSmith.SandboxapiCommandHistoryQueryRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Query sandbox command history (beta)<br/>
        /// GET with body payload — no resources created. Returns the commands matching the query passed as the request payload: retained Execute API commands, newest first. Beta: these log reads may change in incompatible ways before general availability. A cursor continues the first page's listing; even a short or empty page may return next_cursor. Continue until next_cursor is null. cursor and since are mutually exclusive. Every response carries a tail_cursor; a request with since set to it returns the commands that started or changed since, with tail_overflow when more changed than page_size; reload the first page when tail_overflow is true. History remains readable while the sandbox is stopped. Access requires the sandbox creator or sandboxes:exec. Capture and retention may be incomplete; UNKNOWN status has no known exit result.
        /// </summary>
        /// <param name="sandboxId"></param>
        /// <param name="cursor"></param>
        /// <param name="filters"></param>
        /// <param name="pageSize">
        /// Maximum commands per page.<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="since"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
#if NET8_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.Experimental(diagnosticId: "LANGSMITH_BETA_001")]
#endif
        global::System.Threading.Tasks.Task<global::LangSmith.SandboxapiCommandHistoryQueryResponse> QuerySandboxCommandHistoryBetaAsync(
            string sandboxId,
            string? cursor = default,
            global::LangSmith.SandboxapiCommandHistoryFilters? filters = default,
            int? pageSize = default,
            string? since = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}