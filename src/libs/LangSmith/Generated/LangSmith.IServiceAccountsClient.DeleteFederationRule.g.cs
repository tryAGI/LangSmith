#nullable enable

namespace LangSmith
{
    public partial interface IServiceAccountsClient
    {
        /// <summary>
        /// Delete Federation Rule<br/>
        /// Delete a federation rule. Its tokens stop working within about 30<br/>
        /// seconds. Requires the rights to manage the account's keys.
        /// </summary>
        /// <param name="serviceAccountId"></param>
        /// <param name="ruleId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteFederationRuleAsync(
            global::System.Guid serviceAccountId,
            global::System.Guid ruleId,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Federation Rule<br/>
        /// Delete a federation rule. Its tokens stop working within about 30<br/>
        /// seconds. Requires the rights to manage the account's keys.
        /// </summary>
        /// <param name="serviceAccountId"></param>
        /// <param name="ruleId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse> DeleteFederationRuleAsResponseAsync(
            global::System.Guid serviceAccountId,
            global::System.Guid ruleId,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}