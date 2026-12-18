#nullable enable

namespace LangSmith
{
    public partial interface IServiceAccountsClient
    {
        /// <summary>
        /// Create Federation Rule<br/>
        /// Let tokens from an identity provider, with this subject and claims, act<br/>
        /// as the service account.<br/>
        /// Requires the permissions to create a service key with the account's<br/>
        /// access. The account then stays until it is deleted, even after its last<br/>
        /// key is removed. A service account can have at most 20 rules.
        /// </summary>
        /// <param name="serviceAccountId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.FederationRule> CreateFederationRuleAsync(
            global::System.Guid serviceAccountId,

            global::LangSmith.FederationRuleCreateRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Federation Rule<br/>
        /// Let tokens from an identity provider, with this subject and claims, act<br/>
        /// as the service account.<br/>
        /// Requires the permissions to create a service key with the account's<br/>
        /// access. The account then stays until it is deleted, even after its last<br/>
        /// key is removed. A service account can have at most 20 rules.
        /// </summary>
        /// <param name="serviceAccountId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.FederationRule>> CreateFederationRuleAsResponseAsync(
            global::System.Guid serviceAccountId,

            global::LangSmith.FederationRuleCreateRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Federation Rule<br/>
        /// Let tokens from an identity provider, with this subject and claims, act<br/>
        /// as the service account.<br/>
        /// Requires the permissions to create a service key with the account's<br/>
        /// access. The account then stays until it is deleted, even after its last<br/>
        /// key is removed. A service account can have at most 20 rules.
        /// </summary>
        /// <param name="serviceAccountId"></param>
        /// <param name="displayName"></param>
        /// <param name="oidcIntegrationId">
        /// An identity provider registered by the organization.
        /// </param>
        /// <param name="subject"></param>
        /// <param name="claims"></param>
        /// <param name="isEnabled">
        /// Default Value: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.FederationRule> CreateFederationRuleAsync(
            global::System.Guid serviceAccountId,
            string displayName,
            global::System.Guid oidcIntegrationId,
            string subject,
            global::System.Collections.Generic.Dictionary<string, string>? claims = default,
            bool? isEnabled = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}