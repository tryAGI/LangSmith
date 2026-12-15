
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Memberships SSO just-in-time provisioning created at the user's sign-in.
    /// </summary>
    public sealed partial class AuditLogSSOProvisioning
    {
        /// <summary>
        /// How the user signed in: SAML SSO, an organization's OIDC SSO, or a self-hosted instance's OIDC SSO.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("method")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AuditLogSSOProvisioningMethodJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.AuditLogSSOProvisioningMethod Method { get; set; }

        /// <summary>
        /// Role of the created organization membership, set when the user was not already a member.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organization_role_id")]
        public string? OrganizationRoleId { get; set; }

        /// <summary>
        /// Role of the created workspace memberships.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_role_id")]
        public string? WorkspaceRoleId { get; set; }

        /// <summary>
        /// Workspaces the user was added to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_ids")]
        public global::System.Collections.Generic.IList<string>? WorkspaceIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogSSOProvisioning" /> class.
        /// </summary>
        /// <param name="method">
        /// How the user signed in: SAML SSO, an organization's OIDC SSO, or a self-hosted instance's OIDC SSO.
        /// </param>
        /// <param name="organizationRoleId">
        /// Role of the created organization membership, set when the user was not already a member.
        /// </param>
        /// <param name="workspaceRoleId">
        /// Role of the created workspace memberships.
        /// </param>
        /// <param name="workspaceIds">
        /// Workspaces the user was added to.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogSSOProvisioning(
            global::LangSmith.AuditLogSSOProvisioningMethod method,
            string? organizationRoleId,
            string? workspaceRoleId,
            global::System.Collections.Generic.IList<string>? workspaceIds)
        {
            this.Method = method;
            this.OrganizationRoleId = organizationRoleId;
            this.WorkspaceRoleId = workspaceRoleId;
            this.WorkspaceIds = workspaceIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogSSOProvisioning" /> class.
        /// </summary>
        public AuditLogSSOProvisioning()
        {
        }

    }
}