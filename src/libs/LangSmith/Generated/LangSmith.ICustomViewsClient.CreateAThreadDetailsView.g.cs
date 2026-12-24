#nullable enable

namespace LangSmith
{
    public partial interface ICustomViewsClient
    {
        /// <summary>
        /// Create a thread details view<br/>
        /// Creates a tracing custom view in the workspace or in the agent selected by agent_id. The request contains the editable component and the JavaScript compiled for the selected runtime.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.CustomviewsTracingView> CreateAThreadDetailsViewAsync(

            global::LangSmith.CustomviewsCreateTracingViewRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a thread details view<br/>
        /// Creates a tracing custom view in the workspace or in the agent selected by agent_id. The request contains the editable component and the JavaScript compiled for the selected runtime.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.CustomviewsTracingView>> CreateAThreadDetailsViewAsResponseAsync(

            global::LangSmith.CustomviewsCreateTracingViewRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a thread details view<br/>
        /// Creates a tracing custom view in the workspace or in the agent selected by agent_id. The request contains the editable component and the JavaScript compiled for the selected runtime.
        /// </summary>
        /// <param name="agentId">
        /// Owning agent ID. Omit to create a workspace view.
        /// </param>
        /// <param name="compiled">
        /// CommonJS JavaScript produced by the custom view compiler.
        /// </param>
        /// <param name="name">
        /// Display name for the view.
        /// </param>
        /// <param name="runtimeVersion">
        /// Sandbox runtime version. Use 1 for Preact or 2 for React with Macaw. Defaults to 1.
        /// </param>
        /// <param name="source">
        /// Editable JSX or TSX component source.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.CustomviewsTracingView> CreateAThreadDetailsViewAsync(
            string compiled,
            string name,
            string source,
            string? agentId = default,
            int? runtimeVersion = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}