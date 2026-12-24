#nullable enable

namespace LangSmith
{
    public partial interface ICustomViewsClient
    {
        /// <summary>
        /// Update a thread details view<br/>
        /// Updates a tracing custom view in the workspace or agent that owns it. Omitted fields keep their current values. When editing the component, send the new source and its compiled JavaScript together.
        /// </summary>
        /// <param name="viewId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.CustomviewsTracingView> UpdateAThreadDetailsViewAsync(
            global::System.Guid viewId,

            global::LangSmith.CustomviewsUpdateCustomViewRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a thread details view<br/>
        /// Updates a tracing custom view in the workspace or agent that owns it. Omitted fields keep their current values. When editing the component, send the new source and its compiled JavaScript together.
        /// </summary>
        /// <param name="viewId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.CustomviewsTracingView>> UpdateAThreadDetailsViewAsResponseAsync(
            global::System.Guid viewId,

            global::LangSmith.CustomviewsUpdateCustomViewRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a thread details view<br/>
        /// Updates a tracing custom view in the workspace or agent that owns it. Omitted fields keep their current values. When editing the component, send the new source and its compiled JavaScript together.
        /// </summary>
        /// <param name="viewId"></param>
        /// <param name="compiled">
        /// CommonJS JavaScript produced by the custom view compiler.
        /// </param>
        /// <param name="name">
        /// Display name for the view.
        /// </param>
        /// <param name="runtimeVersion">
        /// Sandbox runtime version. Use 1 for Preact or 2 for React with Macaw. Send compiled JavaScript when changing the runtime.
        /// </param>
        /// <param name="source">
        /// Editable JSX or TSX component source.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.CustomviewsTracingView> UpdateAThreadDetailsViewAsync(
            global::System.Guid viewId,
            string? compiled = default,
            string? name = default,
            int? runtimeVersion = default,
            string? source = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}