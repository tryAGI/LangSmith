
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Change a service account. Omitted fields are left unchanged.<br/>
    /// Role and workspace changes apply to every credential of the account and<br/>
    /// require permission to create a service key with the resulting access.<br/>
    /// workspaces replaces the account's workspaces; it cannot make a workspace<br/>
    /// account org-wide or an org-wide account workspace-scoped.
    /// </summary>
    public sealed partial class ServiceAccountUpdateRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspaces")]
        public global::System.Collections.Generic.IList<global::System.Guid>? Workspaces { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceAccountUpdateRequest" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="roleId"></param>
        /// <param name="orgRoleId"></param>
        /// <param name="workspaces"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ServiceAccountUpdateRequest(
            string? name,
            global::System.Guid? roleId,
            global::System.Guid? orgRoleId,
            global::System.Collections.Generic.IList<global::System.Guid>? workspaces)
        {
            this.Name = name;
            this.RoleId = roleId;
            this.OrgRoleId = orgRoleId;
            this.Workspaces = workspaces;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceAccountUpdateRequest" /> class.
        /// </summary>
        public ServiceAccountUpdateRequest()
        {
        }

    }
}