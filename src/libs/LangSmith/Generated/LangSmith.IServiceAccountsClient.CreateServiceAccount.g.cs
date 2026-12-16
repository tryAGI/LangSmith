#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace LangSmith
{
    public partial interface IServiceAccountsClient
    {
        /// <summary>
        /// Create Service Account<br/>
        /// Create a service account.<br/>
        /// The account gets the access a service key with the same fields would get,<br/>
        /// and requires the same permissions. Add keys to it with<br/>
        /// POST /service-accounts/{service_account_id}/api-keys.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.ServiceAccountDetail> CreateServiceAccountAsync(

            global::LangSmith.ServiceAccountCreateRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Service Account<br/>
        /// Create a service account.<br/>
        /// The account gets the access a service key with the same fields would get,<br/>
        /// and requires the same permissions. Add keys to it with<br/>
        /// POST /service-accounts/{service_account_id}/api-keys.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.ServiceAccountDetail>> CreateServiceAccountAsResponseAsync(

            global::LangSmith.ServiceAccountCreateRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Service Account<br/>
        /// Create a service account.<br/>
        /// The account gets the access a service key with the same fields would get,<br/>
        /// and requires the same permissions. Add keys to it with<br/>
        /// POST /service-accounts/{service_account_id}/api-keys.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="workspaces"></param>
        /// <param name="roleId"></param>
        /// <param name="orgRoleId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.ServiceAccountDetail> CreateServiceAccountAsync(
            string name,
#pragma warning disable CS0618 // Type or member is obsolete
            global::LangSmith.AnyOf<global::System.Collections.Generic.IList<global::System.Guid>, global::System.Collections.Generic.IList<global::LangSmith.ServiceAccountCreateRequestWorkspacesVariant2Item>>? workspaces = default,
#pragma warning disable CS0618 // Type or member is obsolete
            global::System.Guid? roleId = default,
            global::System.Guid? orgRoleId = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}