#nullable enable

namespace LangSmith
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Update Sso Settings<br/>
        /// Update SSO provider settings defaults for the current organization.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.SSOProvider> UpdateSsoSettingsAsync(
            global::System.Guid id,

            global::LangSmith.SSOSettingsUpdate request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Sso Settings<br/>
        /// Update SSO provider settings defaults for the current organization.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.SSOProvider>> UpdateSsoSettingsAsResponseAsync(
            global::System.Guid id,

            global::LangSmith.SSOSettingsUpdate request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Sso Settings<br/>
        /// Update SSO provider settings defaults for the current organization.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="defaultWorkspaceRoleId"></param>
        /// <param name="defaultWorkspaceIds"></param>
        /// <param name="defaultOrganizationRoleId">
        /// Organization role JIT provisioning gives new members: a built-in or custom organization role other than Organization Admin or Organization Operator. Null resets it to Organization User.
        /// </param>
        /// <param name="metadataUrl"></param>
        /// <param name="metadataXml"></param>
        /// <param name="ssoGroupsEnabled"></param>
        /// <param name="ssoGroupsClaimField"></param>
        /// <param name="ssoGroupsRequired"></param>
        /// <param name="ssoGroupsRoleSyncEnabled"></param>
        /// <param name="attributeMapping"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.SSOProvider> UpdateSsoSettingsAsync(
            global::System.Guid id,
            global::System.Guid? defaultWorkspaceRoleId = default,
            global::System.Collections.Generic.IList<global::System.Guid>? defaultWorkspaceIds = default,
            global::System.Guid? defaultOrganizationRoleId = default,
            string? metadataUrl = default,
            string? metadataXml = default,
            bool? ssoGroupsEnabled = default,
            string? ssoGroupsClaimField = default,
            bool? ssoGroupsRequired = default,
            bool? ssoGroupsRoleSyncEnabled = default,
            global::LangSmith.SupabaseAttributeMapping? attributeMapping = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}