#nullable enable

namespace LangSmith
{
    public partial interface IGatewayPoliciesClient
    {
        /// <summary>
        /// List gateway policies<br/>
        /// Lists the gateway policies in the current organization, ordered by priority, then newest first.<br/>
        /// The list includes runtime-materialized children of default_spend_cap and default_rate_limit<br/>
        /// policies, which carry parent_policy_id. Each spend cap policy carries current_spend_usd, the<br/>
        /// spend in its active window.<br/>
        /// Page with page_size and cursor: pass next_cursor from the previous response as cursor, until<br/>
        /// next_cursor is null. Policies created or deleted between requests can shift what later pages hold.
        /// </summary>
        /// <param name="policyType"></param>
        /// <param name="subjectMatcherKey"></param>
        /// <param name="subjectMatcherValue"></param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.GatewayPoliciesListGatewayPoliciesResponse> ListGatewayPolicies2Async(
            global::LangSmith.GetPlatformGatewayPoliciesPolicyType? policyType = default,
            string? subjectMatcherKey = default,
            string? subjectMatcherValue = default,
            int? pageSize = default,
            string? cursor = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List gateway policies<br/>
        /// Lists the gateway policies in the current organization, ordered by priority, then newest first.<br/>
        /// The list includes runtime-materialized children of default_spend_cap and default_rate_limit<br/>
        /// policies, which carry parent_policy_id. Each spend cap policy carries current_spend_usd, the<br/>
        /// spend in its active window.<br/>
        /// Page with page_size and cursor: pass next_cursor from the previous response as cursor, until<br/>
        /// next_cursor is null. Policies created or deleted between requests can shift what later pages hold.
        /// </summary>
        /// <param name="policyType"></param>
        /// <param name="subjectMatcherKey"></param>
        /// <param name="subjectMatcherValue"></param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.GatewayPoliciesListGatewayPoliciesResponse>> ListGatewayPolicies2AsResponseAsync(
            global::LangSmith.GetPlatformGatewayPoliciesPolicyType? policyType = default,
            string? subjectMatcherKey = default,
            string? subjectMatcherValue = default,
            int? pageSize = default,
            string? cursor = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}