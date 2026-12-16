#nullable enable

namespace LangSmith
{
    public partial interface IServiceAccountsClient
    {
        /// <summary>
        /// Delete Service Account<br/>
        /// Delete a service account and every API key of it.<br/>
        /// Requires organization:service-key:manage, or the rights to manage the<br/>
        /// keys of a workspace account in all of its workspaces.
        /// </summary>
        /// <param name="serviceAccountId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.ServiceAccountDetail> DeleteServiceAccountAsync(
            global::System.Guid serviceAccountId,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Service Account<br/>
        /// Delete a service account and every API key of it.<br/>
        /// Requires organization:service-key:manage, or the rights to manage the<br/>
        /// keys of a workspace account in all of its workspaces.
        /// </summary>
        /// <param name="serviceAccountId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.ServiceAccountDetail>> DeleteServiceAccountAsResponseAsync(
            global::System.Guid serviceAccountId,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}