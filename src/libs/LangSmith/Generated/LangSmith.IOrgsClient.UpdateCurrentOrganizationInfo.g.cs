#nullable enable

namespace LangSmith
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Update Current Organization Info
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.OrganizationInfo> UpdateCurrentOrganizationInfoAsync(

            global::LangSmith.OrganizationUpdate request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Current Organization Info
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.OrganizationInfo>> UpdateCurrentOrganizationInfoAsResponseAsync(

            global::LangSmith.OrganizationUpdate request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Current Organization Info
        /// </summary>
        /// <param name="displayName"></param>
        /// <param name="publicSharingDisabled"></param>
        /// <param name="patCreationDisabled"></param>
        /// <param name="apiKeyCreationFromApiKeysEnabled"></param>
        /// <param name="unshareAll"></param>
        /// <param name="jitProvisioningEnabled"></param>
        /// <param name="workspaceAdminCanInviteToOrg"></param>
        /// <param name="invitesEnabled"></param>
        /// <param name="maxApiKeyExpiryDays"></param>
        /// <param name="securityContact"></param>
        /// <param name="securityContacts"></param>
        /// <param name="maxPatExpiryDays"></param>
        /// <param name="maxServiceKeyExpiryDays"></param>
        /// <param name="maxTracingKeyExpiryDays"></param>
        /// <param name="scimGroupNameSeparator"></param>
        /// <param name="llmAuthProxyEnabled"></param>
        /// <param name="llmAuthProxyJwtAudience"></param>
        /// <param name="ipAllowlist"></param>
        /// <param name="disabledModelProviders"></param>
        /// <param name="restrictBrowserSecrets"></param>
        /// <param name="gatewayAutoModeApprovalEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="byocCreateSaasWorkspaceEnabled"></param>
        /// <param name="llmAuthProxyAllowedUrls"></param>
        /// <param name="topicSearchEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="ravenEnabled">
        /// Whether the organization has opted in to raven-1, LangChain's hosted evaluator model. Off by default. raven-1 evaluators only run once an organization admin turns this on and accepts the raven-1 data terms.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="engineEnabled"></param>
        /// <param name="engineLcuSpendLimitMonthly"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.OrganizationInfo> UpdateCurrentOrganizationInfoAsync(
            string? displayName = default,
            bool? publicSharingDisabled = default,
            bool? patCreationDisabled = default,
            bool? apiKeyCreationFromApiKeysEnabled = default,
            bool? unshareAll = default,
            bool? jitProvisioningEnabled = default,
            bool? workspaceAdminCanInviteToOrg = default,
            bool? invitesEnabled = default,
            int? maxApiKeyExpiryDays = default,
            string? securityContact = default,
            global::System.Collections.Generic.IList<string>? securityContacts = default,
            int? maxPatExpiryDays = default,
            int? maxServiceKeyExpiryDays = default,
            int? maxTracingKeyExpiryDays = default,
            string? scimGroupNameSeparator = default,
            bool? llmAuthProxyEnabled = default,
            string? llmAuthProxyJwtAudience = default,
            global::System.Collections.Generic.IList<string>? ipAllowlist = default,
            global::System.Collections.Generic.IList<string>? disabledModelProviders = default,
            bool? restrictBrowserSecrets = default,
            bool? gatewayAutoModeApprovalEnabled = default,
            bool? byocCreateSaasWorkspaceEnabled = default,
            global::System.Collections.Generic.IList<string>? llmAuthProxyAllowedUrls = default,
            bool? topicSearchEnabled = default,
            bool? ravenEnabled = default,
            bool? engineEnabled = default,
            global::LangSmith.AnyOf<double?, string>? engineLcuSpendLimitMonthly = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}