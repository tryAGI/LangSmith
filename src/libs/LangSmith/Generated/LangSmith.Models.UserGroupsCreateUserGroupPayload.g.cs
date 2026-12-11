
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UserGroupsCreateUserGroupPayload
    {
        /// <summary>
        /// Description of the user group. Defaults to empty.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Name of the user group. It must be unique among the organization's organization-wide user groups.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Rejected with 400 for the same reason as workspace_id.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parent_user_group_id")]
        public global::System.Guid? ParentUserGroupId { get; set; }

        /// <summary>
        /// Rejected with 400, so a request for a workspace user group does not create an<br/>
        /// organization-wide user group. Granting a user group a workspace creates its workspace user group.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_id")]
        public global::System.Guid? WorkspaceId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UserGroupsCreateUserGroupPayload" /> class.
        /// </summary>
        /// <param name="name">
        /// Name of the user group. It must be unique among the organization's organization-wide user groups.
        /// </param>
        /// <param name="description">
        /// Description of the user group. Defaults to empty.
        /// </param>
        /// <param name="parentUserGroupId">
        /// Rejected with 400 for the same reason as workspace_id.
        /// </param>
        /// <param name="workspaceId">
        /// Rejected with 400, so a request for a workspace user group does not create an<br/>
        /// organization-wide user group. Granting a user group a workspace creates its workspace user group.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UserGroupsCreateUserGroupPayload(
            string name,
            string? description,
            global::System.Guid? parentUserGroupId,
            global::System.Guid? workspaceId)
        {
            this.Description = description;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.ParentUserGroupId = parentUserGroupId;
            this.WorkspaceId = workspaceId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserGroupsCreateUserGroupPayload" /> class.
        /// </summary>
        public UserGroupsCreateUserGroupPayload()
        {
        }

    }
}