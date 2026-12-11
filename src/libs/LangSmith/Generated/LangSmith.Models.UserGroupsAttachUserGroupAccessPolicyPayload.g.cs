
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UserGroupsAttachUserGroupAccessPolicyPayload
    {
        /// <summary>
        /// AccessPolicyID is an existing access policy in this organization. Attaching one that is already attached returns it with 200.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("access_policy_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid AccessPolicyId { get; set; }

        /// <summary>
        /// WorkspaceID limits an organization-wide user group's policy to one workspace. Omit it to apply<br/>
        /// the policy in every workspace the user group has access to. A workspace user group's policy always<br/>
        /// applies in the user group's workspace, so this must be omitted or match it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_id")]
        public global::System.Guid? WorkspaceId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UserGroupsAttachUserGroupAccessPolicyPayload" /> class.
        /// </summary>
        /// <param name="accessPolicyId">
        /// AccessPolicyID is an existing access policy in this organization. Attaching one that is already attached returns it with 200.
        /// </param>
        /// <param name="workspaceId">
        /// WorkspaceID limits an organization-wide user group's policy to one workspace. Omit it to apply<br/>
        /// the policy in every workspace the user group has access to. A workspace user group's policy always<br/>
        /// applies in the user group's workspace, so this must be omitted or match it.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UserGroupsAttachUserGroupAccessPolicyPayload(
            global::System.Guid accessPolicyId,
            global::System.Guid? workspaceId)
        {
            this.AccessPolicyId = accessPolicyId;
            this.WorkspaceId = workspaceId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserGroupsAttachUserGroupAccessPolicyPayload" /> class.
        /// </summary>
        public UserGroupsAttachUserGroupAccessPolicyPayload()
        {
        }

    }
}