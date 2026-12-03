#nullable enable

namespace LangSmith
{
    public partial interface ISandboxesClient
    {
        /// <summary>
        /// Query sandbox network logs (beta)<br/>
        /// GET with body payload — no resources created. Returns the network activities matching the query passed as the request payload. Beta: these log reads may change in incompatible ways before general availability. Search retained network metadata using bounded structured filters and a snapshot cursor, newest first by start. Even a short or empty page may return next_cursor; continue until next_cursor is null. Every response carries a tail_cursor; a request with since set to it returns the activities that started or changed since, with tail_overflow when more changed than page_size; reload the first page when tail_overflow is true. Readable while the sandbox is stopped. Only retained traffic metadata is returned, not request or response bodies, headers, URL paths, or query strings. Capture may be incomplete; an empty result does not prove that no traffic occurred. Access requires the sandbox creator or sandboxes:exec.
        /// </summary>
        /// <param name="sandboxId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
#if NET8_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.Experimental(diagnosticId: "LANGSMITH_BETA_001")]
#endif
        global::System.Threading.Tasks.Task<global::LangSmith.SandboxapiNetworkHistoryQueryResponse> QuerySandboxNetworkLogsBetaAsync(
            string sandboxId,

            global::LangSmith.SandboxapiNetworkHistoryQuery request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Query sandbox network logs (beta)<br/>
        /// GET with body payload — no resources created. Returns the network activities matching the query passed as the request payload. Beta: these log reads may change in incompatible ways before general availability. Search retained network metadata using bounded structured filters and a snapshot cursor, newest first by start. Even a short or empty page may return next_cursor; continue until next_cursor is null. Every response carries a tail_cursor; a request with since set to it returns the activities that started or changed since, with tail_overflow when more changed than page_size; reload the first page when tail_overflow is true. Readable while the sandbox is stopped. Only retained traffic metadata is returned, not request or response bodies, headers, URL paths, or query strings. Capture may be incomplete; an empty result does not prove that no traffic occurred. Access requires the sandbox creator or sandboxes:exec.
        /// </summary>
        /// <param name="sandboxId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
#if NET8_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.Experimental(diagnosticId: "LANGSMITH_BETA_001")]
#endif
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.SandboxapiNetworkHistoryQueryResponse>> QuerySandboxNetworkLogsBetaAsResponseAsync(
            string sandboxId,

            global::LangSmith.SandboxapiNetworkHistoryQuery request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Query sandbox network logs (beta)<br/>
        /// GET with body payload — no resources created. Returns the network activities matching the query passed as the request payload. Beta: these log reads may change in incompatible ways before general availability. Search retained network metadata using bounded structured filters and a snapshot cursor, newest first by start. Even a short or empty page may return next_cursor; continue until next_cursor is null. Every response carries a tail_cursor; a request with since set to it returns the activities that started or changed since, with tail_overflow when more changed than page_size; reload the first page when tail_overflow is true. Readable while the sandbox is stopped. Only retained traffic metadata is returned, not request or response bodies, headers, URL paths, or query strings. Capture may be incomplete; an empty result does not prove that no traffic occurred. Access requires the sandbox creator or sandboxes:exec.
        /// </summary>
        /// <param name="sandboxId"></param>
        /// <param name="authVerdicts"></param>
        /// <param name="cursor"></param>
        /// <param name="destination"></param>
        /// <param name="destinationPorts"></param>
        /// <param name="directions"></param>
        /// <param name="from"></param>
        /// <param name="httpStatuses"></param>
        /// <param name="methods"></param>
        /// <param name="outcomes"></param>
        /// <param name="pageSize">
        /// Maximum activities per page.<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="parentActivityId"></param>
        /// <param name="policyVerdicts"></param>
        /// <param name="protocols"></param>
        /// <param name="search"></param>
        /// <param name="servicePorts"></param>
        /// <param name="since"></param>
        /// <param name="sources"></param>
        /// <param name="to"></param>
        /// <param name="visibility"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
#if NET8_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.Experimental(diagnosticId: "LANGSMITH_BETA_001")]
#endif
        global::System.Threading.Tasks.Task<global::LangSmith.SandboxapiNetworkHistoryQueryResponse> QuerySandboxNetworkLogsBetaAsync(
            string sandboxId,
            global::System.Collections.Generic.IList<string>? authVerdicts = default,
            string? cursor = default,
            string? destination = default,
            global::System.Collections.Generic.IList<int>? destinationPorts = default,
            global::System.Collections.Generic.IList<string>? directions = default,
            global::System.DateTime? from = default,
            global::System.Collections.Generic.IList<int>? httpStatuses = default,
            global::System.Collections.Generic.IList<string>? methods = default,
            global::System.Collections.Generic.IList<string>? outcomes = default,
            int? pageSize = default,
            string? parentActivityId = default,
            global::System.Collections.Generic.IList<string>? policyVerdicts = default,
            global::System.Collections.Generic.IList<string>? protocols = default,
            string? search = default,
            global::System.Collections.Generic.IList<int>? servicePorts = default,
            string? since = default,
            global::System.Collections.Generic.IList<string>? sources = default,
            global::System.DateTime? to = default,
            global::System.Collections.Generic.IList<string>? visibility = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}