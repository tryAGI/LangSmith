#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace LangSmith
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Get Current Active Org Members
        /// </summary>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="offset">
        /// Default Value: 0
        /// </param>
        /// <param name="emails">
        /// Default Value: []
        /// </param>
        /// <param name="q">
        /// Search query for email or name
        /// </param>
        /// <param name="sortByDesc">
        /// Sort in descending order<br/>
        /// Default Value: true
        /// </param>
        /// <param name="lsUserIds">
        /// Default Value: []
        /// </param>
        /// <param name="userIds"></param>
        /// <param name="isDisabled"></param>
        /// <param name="sortBy">
        /// Field to sort by<br/>
        /// Default Value: created_at
        /// </param>
        /// <param name="needsOidcSsoSignIn">
        /// Default Value: false
        /// </param>
        /// <param name="provisioningMethod">
        /// Match any selected organization provisioning method. SCIM also matches a linked SCIM login.
        /// </param>
        /// <param name="groupLike">
        /// Match any SCIM group or visible organization User Group by name, including synced IdP names. Case-insensitive; use * as a wildcard.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.IList<global::LangSmith.OrgMemberIdentity>> GetCurrentActiveOrgMembersAsync(
            int? limit = default,
            int? offset = default,
            global::System.Collections.Generic.IList<string>? emails = default,
            string? q = default,
            bool? sortByDesc = default,
            global::System.Collections.Generic.IList<global::System.Guid>? lsUserIds = default,
            global::System.Collections.Generic.IList<global::System.Guid>? userIds = default,
            bool? isDisabled = default,
            global::LangSmith.MemberSortField? sortBy = default,
            bool? needsOidcSsoSignIn = default,
            global::System.Collections.Generic.IList<global::LangSmith.GetCurrentActiveOrgMembersApiV1OrgsCurrentMembersActiveGetProvisioningMethodItem>? provisioningMethod = default,
            global::System.Collections.Generic.IList<string>? groupLike = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Current Active Org Members
        /// </summary>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="offset">
        /// Default Value: 0
        /// </param>
        /// <param name="emails">
        /// Default Value: []
        /// </param>
        /// <param name="q">
        /// Search query for email or name
        /// </param>
        /// <param name="sortByDesc">
        /// Sort in descending order<br/>
        /// Default Value: true
        /// </param>
        /// <param name="lsUserIds">
        /// Default Value: []
        /// </param>
        /// <param name="userIds"></param>
        /// <param name="isDisabled"></param>
        /// <param name="sortBy">
        /// Field to sort by<br/>
        /// Default Value: created_at
        /// </param>
        /// <param name="needsOidcSsoSignIn">
        /// Default Value: false
        /// </param>
        /// <param name="provisioningMethod">
        /// Match any selected organization provisioning method. SCIM also matches a linked SCIM login.
        /// </param>
        /// <param name="groupLike">
        /// Match any SCIM group or visible organization User Group by name, including synced IdP names. Case-insensitive; use * as a wildcard.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::System.Collections.Generic.IList<global::LangSmith.OrgMemberIdentity>>> GetCurrentActiveOrgMembersAsResponseAsync(
            int? limit = default,
            int? offset = default,
            global::System.Collections.Generic.IList<string>? emails = default,
            string? q = default,
            bool? sortByDesc = default,
            global::System.Collections.Generic.IList<global::System.Guid>? lsUserIds = default,
            global::System.Collections.Generic.IList<global::System.Guid>? userIds = default,
            bool? isDisabled = default,
            global::LangSmith.MemberSortField? sortBy = default,
            bool? needsOidcSsoSignIn = default,
            global::System.Collections.Generic.IList<global::LangSmith.GetCurrentActiveOrgMembersApiV1OrgsCurrentMembersActiveGetProvisioningMethodItem>? provisioningMethod = default,
            global::System.Collections.Generic.IList<string>? groupLike = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}