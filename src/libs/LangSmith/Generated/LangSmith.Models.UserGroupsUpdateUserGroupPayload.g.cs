
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UserGroupsUpdateUserGroupPayload
    {
        /// <summary>
        /// Description is cleared by null.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// IdpGroupName is cleared by null. Workspace scoped user groups cannot have one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("idp_group_name")]
        public string? IdpGroupName { get; set; }

        /// <summary>
        /// IdpSyncEnabled can be true only while the user group has an IdpGroupName.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("idp_sync_enabled")]
        public bool? IdpSyncEnabled { get; set; }

        /// <summary>
        /// Name is the new name. It must be unique among the organization's organization-wide user groups.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UserGroupsUpdateUserGroupPayload" /> class.
        /// </summary>
        /// <param name="description">
        /// Description is cleared by null.
        /// </param>
        /// <param name="idpGroupName">
        /// IdpGroupName is cleared by null. Workspace scoped user groups cannot have one.
        /// </param>
        /// <param name="idpSyncEnabled">
        /// IdpSyncEnabled can be true only while the user group has an IdpGroupName.
        /// </param>
        /// <param name="name">
        /// Name is the new name. It must be unique among the organization's organization-wide user groups.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UserGroupsUpdateUserGroupPayload(
            string? description,
            string? idpGroupName,
            bool? idpSyncEnabled,
            string? name)
        {
            this.Description = description;
            this.IdpGroupName = idpGroupName;
            this.IdpSyncEnabled = idpSyncEnabled;
            this.Name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserGroupsUpdateUserGroupPayload" /> class.
        /// </summary>
        public UserGroupsUpdateUserGroupPayload()
        {
        }

    }
}