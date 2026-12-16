
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Create a service account with the access a service key would get.<br/>
    /// workspaces: Workspaces the account can use, with role_id in each. null<br/>
    ///     makes the account org-wide (every workspace, including future ones),<br/>
    ///     which requires the Organization Admin role. An empty list creates the<br/>
    ///     account without workspace access, to add with PATCH later.<br/>
    /// role_id: Workspace role in each workspace. Defaults as for a service key.<br/>
    /// org_role_id: Organization role. Workspace accounts accept only the<br/>
    ///     built-in Organization Viewer or Organization Restricted role, and<br/>
    ///     default to Organization Viewer; org-wide accounts default to<br/>
    ///     Organization User.<br/>
    /// For compatibility, workspaces also accepts a list of<br/>
    /// {"workspace_id", "role_id"} objects that share one role.
    /// </summary>
    public sealed partial class ServiceAccountCreateRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspaces")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AnyOfJsonConverter<global::System.Collections.Generic.IList<global::System.Guid>, global::System.Collections.Generic.IList<global::LangSmith.ServiceAccountCreateRequestWorkspacesVariant2Item>>))]
        public global::LangSmith.AnyOf<global::System.Collections.Generic.IList<global::System.Guid>, global::System.Collections.Generic.IList<global::LangSmith.ServiceAccountCreateRequestWorkspacesVariant2Item>>? Workspaces { get; set; }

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
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceAccountCreateRequest" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="workspaces"></param>
        /// <param name="roleId"></param>
        /// <param name="orgRoleId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ServiceAccountCreateRequest(
            string name,
            global::LangSmith.AnyOf<global::System.Collections.Generic.IList<global::System.Guid>, global::System.Collections.Generic.IList<global::LangSmith.ServiceAccountCreateRequestWorkspacesVariant2Item>>? workspaces,
            global::System.Guid? roleId,
            global::System.Guid? orgRoleId)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Workspaces = workspaces;
            this.RoleId = roleId;
            this.OrgRoleId = orgRoleId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceAccountCreateRequest" /> class.
        /// </summary>
        public ServiceAccountCreateRequest()
        {
        }

    }
}