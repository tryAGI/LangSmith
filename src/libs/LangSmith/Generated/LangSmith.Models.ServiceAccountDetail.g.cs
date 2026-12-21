
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// A service account, its access and its credentials.<br/>
    /// workspace_ids lists only workspaces you can read.
    /// </summary>
    public sealed partial class ServiceAccountDetail
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organization_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid OrganizationId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_workspace_id")]
        public global::System.Guid? DefaultWorkspaceId { get; set; }

        /// <summary>
        /// What ends the account's life.<br/>
        /// key_managed: the account is deleted with its key.<br/>
        /// independent: the account is kept until it is deleted itself.<br/>
        /// agent_managed: the account belongs to one agent environment, holds no<br/>
        /// keys, and is changed and deleted only through that agent.<br/>
        /// Default Value: KEY_MANAGED
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lifecycle")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.ServiceAccountLifecycleJsonConverter))]
        public global::LangSmith.ServiceAccountLifecycle? Lifecycle { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.ServiceAccountDetailKindJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.ServiceAccountDetailKind Kind { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("access_scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AccessScopeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.AccessScope AccessScope { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organization_identity_id")]
        public global::System.Guid? OrganizationIdentityId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role_id")]
        public global::System.Guid? RoleId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("org_role_id")]
        public global::System.Guid? OrgRoleId { get; set; }

        /// <summary>
        /// Default Value: []
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_ids")]
        public global::System.Collections.Generic.IList<global::System.Guid>? WorkspaceIds { get; set; }

        /// <summary>
        /// Default Value: []
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_keys")]
        public global::System.Collections.Generic.IList<global::LangSmith.APIKeyGetResponse>? ApiKeys { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_used_at")]
        public global::System.DateTime? LastUsedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceAccountDetail" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="createdAt"></param>
        /// <param name="updatedAt"></param>
        /// <param name="name"></param>
        /// <param name="organizationId"></param>
        /// <param name="kind"></param>
        /// <param name="accessScope"></param>
        /// <param name="defaultWorkspaceId"></param>
        /// <param name="lifecycle">
        /// What ends the account's life.<br/>
        /// key_managed: the account is deleted with its key.<br/>
        /// independent: the account is kept until it is deleted itself.<br/>
        /// agent_managed: the account belongs to one agent environment, holds no<br/>
        /// keys, and is changed and deleted only through that agent.<br/>
        /// Default Value: KEY_MANAGED
        /// </param>
        /// <param name="organizationIdentityId"></param>
        /// <param name="roleId"></param>
        /// <param name="orgRoleId"></param>
        /// <param name="workspaceIds">
        /// Default Value: []
        /// </param>
        /// <param name="apiKeys">
        /// Default Value: []
        /// </param>
        /// <param name="lastUsedAt"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ServiceAccountDetail(
            global::System.Guid id,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            string name,
            global::System.Guid organizationId,
            global::LangSmith.ServiceAccountDetailKind kind,
            global::LangSmith.AccessScope accessScope,
            global::System.Guid? defaultWorkspaceId,
            global::LangSmith.ServiceAccountLifecycle? lifecycle,
            global::System.Guid? organizationIdentityId,
            global::System.Guid? roleId,
            global::System.Guid? orgRoleId,
            global::System.Collections.Generic.IList<global::System.Guid>? workspaceIds,
            global::System.Collections.Generic.IList<global::LangSmith.APIKeyGetResponse>? apiKeys,
            global::System.DateTime? lastUsedAt)
        {
            this.Id = id;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.OrganizationId = organizationId;
            this.DefaultWorkspaceId = defaultWorkspaceId;
            this.Lifecycle = lifecycle;
            this.Kind = kind;
            this.AccessScope = accessScope;
            this.OrganizationIdentityId = organizationIdentityId;
            this.RoleId = roleId;
            this.OrgRoleId = orgRoleId;
            this.WorkspaceIds = workspaceIds;
            this.ApiKeys = apiKeys;
            this.LastUsedAt = lastUsedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceAccountDetail" /> class.
        /// </summary>
        public ServiceAccountDetail()
        {
        }

    }
}