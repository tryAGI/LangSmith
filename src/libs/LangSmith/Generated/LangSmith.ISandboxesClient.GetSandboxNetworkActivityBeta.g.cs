#nullable enable

namespace LangSmith
{
    public partial interface ISandboxesClient
    {
        /// <summary>
        /// Get sandbox network activity (beta)<br/>
        /// Beta: these log reads may change in incompatible ways before general availability. Return retained metadata for one network activity. Readable while the sandbox is stopped. Only retained traffic metadata is returned, not request or response bodies, headers, URL paths, or query strings. Capture may be incomplete; an empty result does not prove that no traffic occurred. Access requires the sandbox creator or sandboxes:exec.
        /// </summary>
        /// <param name="sandboxId"></param>
        /// <param name="activityId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
#if NET8_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.Experimental(diagnosticId: "LANGSMITH_BETA_001")]
#endif
        global::System.Threading.Tasks.Task<global::LangSmith.SandboxapiNetworkActivity> GetSandboxNetworkActivityBetaAsync(
            string sandboxId,
            string activityId,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get sandbox network activity (beta)<br/>
        /// Beta: these log reads may change in incompatible ways before general availability. Return retained metadata for one network activity. Readable while the sandbox is stopped. Only retained traffic metadata is returned, not request or response bodies, headers, URL paths, or query strings. Capture may be incomplete; an empty result does not prove that no traffic occurred. Access requires the sandbox creator or sandboxes:exec.
        /// </summary>
        /// <param name="sandboxId"></param>
        /// <param name="activityId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
#if NET8_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.Experimental(diagnosticId: "LANGSMITH_BETA_001")]
#endif
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.SandboxapiNetworkActivity>> GetSandboxNetworkActivityBetaAsResponseAsync(
            string sandboxId,
            string activityId,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}