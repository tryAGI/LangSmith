#nullable enable

namespace LangSmith
{
    public partial interface IServiceAccountsClient
    {
        /// <summary>
        /// Update Service Account<br/>
        /// Rename a service account or change its roles and workspaces.<br/>
        /// Changes apply to every credential of the account. Requires permission to<br/>
        /// manage the account's keys, and, for access changes, permission to create a<br/>
        /// service key with the resulting access. A credential cannot change its own<br/>
        /// account.
        /// </summary>
        /// <param name="serviceAccountId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.ServiceAccountDetail> UpdateServiceAccountAsync(
            global::System.Guid serviceAccountId,

            global::LangSmith.ServiceAccountUpdateRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Service Account<br/>
        /// Rename a service account or change its roles and workspaces.<br/>
        /// Changes apply to every credential of the account. Requires permission to<br/>
        /// manage the account's keys, and, for access changes, permission to create a<br/>
        /// service key with the resulting access. A credential cannot change its own<br/>
        /// account.
        /// </summary>
        /// <param name="serviceAccountId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.ServiceAccountDetail>> UpdateServiceAccountAsResponseAsync(
            global::System.Guid serviceAccountId,

            global::LangSmith.ServiceAccountUpdateRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Service Account<br/>
        /// Rename a service account or change its roles and workspaces.<br/>
        /// Changes apply to every credential of the account. Requires permission to<br/>
        /// manage the account's keys, and, for access changes, permission to create a<br/>
        /// service key with the resulting access. A credential cannot change its own<br/>
        /// account.
        /// </summary>
        /// <param name="serviceAccountId"></param>
        /// <param name="name"></param>
        /// <param name="roleId"></param>
        /// <param name="orgRoleId"></param>
        /// <param name="workspaces"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.ServiceAccountDetail> UpdateServiceAccountAsync(
            global::System.Guid serviceAccountId,
            string? name = default,
            global::System.Guid? roleId = default,
            global::System.Guid? orgRoleId = default,
            global::System.Collections.Generic.IList<global::System.Guid>? workspaces = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}