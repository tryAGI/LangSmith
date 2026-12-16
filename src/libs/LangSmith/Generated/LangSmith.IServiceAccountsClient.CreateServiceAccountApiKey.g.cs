#nullable enable

namespace LangSmith
{
    public partial interface IServiceAccountsClient
    {
        /// <summary>
        /// Create Service Account Api Key<br/>
        /// Add an API key to a service account.<br/>
        /// The key acts as the account, with its access. The account then stays<br/>
        /// until it is deleted, even after its last key is removed. Requires the<br/>
        /// permissions to create a service key with the account's access.
        /// </summary>
        /// <param name="serviceAccountId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.APIKeyCreateResponse> CreateServiceAccountApiKeyAsync(
            global::System.Guid serviceAccountId,

            global::LangSmith.ServiceAccountAPIKeyCreateRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Service Account Api Key<br/>
        /// Add an API key to a service account.<br/>
        /// The key acts as the account, with its access. The account then stays<br/>
        /// until it is deleted, even after its last key is removed. Requires the<br/>
        /// permissions to create a service key with the account's access.
        /// </summary>
        /// <param name="serviceAccountId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.APIKeyCreateResponse>> CreateServiceAccountApiKeyAsResponseAsync(
            global::System.Guid serviceAccountId,

            global::LangSmith.ServiceAccountAPIKeyCreateRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Service Account Api Key<br/>
        /// Add an API key to a service account.<br/>
        /// The key acts as the account, with its access. The account then stays<br/>
        /// until it is deleted, even after its last key is removed. Requires the<br/>
        /// permissions to create a service key with the account's access.
        /// </summary>
        /// <param name="serviceAccountId"></param>
        /// <param name="description">
        /// Default Value: Default API key
        /// </param>
        /// <param name="expiresAt"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.APIKeyCreateResponse> CreateServiceAccountApiKeyAsync(
            global::System.Guid serviceAccountId,
            string? description = default,
            global::System.DateTime? expiresAt = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}