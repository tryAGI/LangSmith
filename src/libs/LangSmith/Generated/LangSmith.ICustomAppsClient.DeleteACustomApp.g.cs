#nullable enable

namespace LangSmith
{
    public partial interface ICustomAppsClient
    {
        /// <summary>
        /// Delete a custom app<br/>
        /// Deletes a custom app and its files, and removes it from any annotation queue that uses it. Deleting is idempotent: an app that is already deleted, or doesn't exist in this workspace, also returns 204.
        /// </summary>
        /// <param name="customAppId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteACustomAppAsync(
            global::System.Guid customAppId,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a custom app<br/>
        /// Deletes a custom app and its files, and removes it from any annotation queue that uses it. Deleting is idempotent: an app that is already deleted, or doesn't exist in this workspace, also returns 204.
        /// </summary>
        /// <param name="customAppId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse> DeleteACustomAppAsResponseAsync(
            global::System.Guid customAppId,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}