#nullable enable

namespace LangSmith
{
    public partial interface IServiceAccountsClient
    {
        /// <summary>
        /// Update Federation Rule<br/>
        /// Rename a federation rule or switch it on or off.<br/>
        /// Renaming or switching a rule off requires the rights to manage the<br/>
        /// account's keys; switching it off stops its tokens within about 30 seconds.<br/>
        /// Switching it on requires the rights to create a key with the account's<br/>
        /// access, as creating a rule does.
        /// </summary>
        /// <param name="serviceAccountId"></param>
        /// <param name="ruleId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.FederationRule> UpdateFederationRuleAsync(
            global::System.Guid serviceAccountId,
            global::System.Guid ruleId,

            global::LangSmith.FederationRuleUpdateRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Federation Rule<br/>
        /// Rename a federation rule or switch it on or off.<br/>
        /// Renaming or switching a rule off requires the rights to manage the<br/>
        /// account's keys; switching it off stops its tokens within about 30 seconds.<br/>
        /// Switching it on requires the rights to create a key with the account's<br/>
        /// access, as creating a rule does.
        /// </summary>
        /// <param name="serviceAccountId"></param>
        /// <param name="ruleId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.FederationRule>> UpdateFederationRuleAsResponseAsync(
            global::System.Guid serviceAccountId,
            global::System.Guid ruleId,

            global::LangSmith.FederationRuleUpdateRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Federation Rule<br/>
        /// Rename a federation rule or switch it on or off.<br/>
        /// Renaming or switching a rule off requires the rights to manage the<br/>
        /// account's keys; switching it off stops its tokens within about 30 seconds.<br/>
        /// Switching it on requires the rights to create a key with the account's<br/>
        /// access, as creating a rule does.
        /// </summary>
        /// <param name="serviceAccountId"></param>
        /// <param name="ruleId"></param>
        /// <param name="displayName"></param>
        /// <param name="isEnabled"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.FederationRule> UpdateFederationRuleAsync(
            global::System.Guid serviceAccountId,
            global::System.Guid ruleId,
            string? displayName = default,
            bool? isEnabled = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}