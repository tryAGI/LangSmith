
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentsAgentPermissions
    {
        /// <summary>
        /// Whose credentials the agent runs with. `personal` (the default) uses the<br/>
        /// calling user's own credentials; `shared` uses a fixed, shared set of<br/>
        /// credentials, so every caller runs the agent as the same account.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("identity")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AgentsAgentPermissionsIdentityJsonConverter))]
        public global::LangSmith.AgentsAgentPermissionsIdentity? Identity { get; set; }

        /// <summary>
        /// Per-user access grants, applied on top of `visibility`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("shared_users")]
        public global::LangSmith.AgentsSharedUsers? SharedUsers { get; set; }

        /// <summary>
        /// Access level every workspace member gets when `visibility` is `tenant`.<br/>
        /// `read` (the default) allows viewing, `run` adds running, and `write` adds<br/>
        /// editing; each level includes the ones before it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tenant_access_level")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AgentsAgentPermissionsTenantAccessLevelJsonConverter))]
        public global::LangSmith.AgentsAgentPermissionsTenantAccessLevel? TenantAccessLevel { get; set; }

        /// <summary>
        /// Where the agent is published. `user` (the default) keeps it private to its<br/>
        /// owner; `tenant` publishes it to the whole workspace, where every member<br/>
        /// gets `tenant_access_level`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("visibility")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AgentsAgentPermissionsVisibilityJsonConverter))]
        public global::LangSmith.AgentsAgentPermissionsVisibility? Visibility { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsAgentPermissions" /> class.
        /// </summary>
        /// <param name="identity">
        /// Whose credentials the agent runs with. `personal` (the default) uses the<br/>
        /// calling user's own credentials; `shared` uses a fixed, shared set of<br/>
        /// credentials, so every caller runs the agent as the same account.
        /// </param>
        /// <param name="sharedUsers">
        /// Per-user access grants, applied on top of `visibility`.
        /// </param>
        /// <param name="tenantAccessLevel">
        /// Access level every workspace member gets when `visibility` is `tenant`.<br/>
        /// `read` (the default) allows viewing, `run` adds running, and `write` adds<br/>
        /// editing; each level includes the ones before it.
        /// </param>
        /// <param name="visibility">
        /// Where the agent is published. `user` (the default) keeps it private to its<br/>
        /// owner; `tenant` publishes it to the whole workspace, where every member<br/>
        /// gets `tenant_access_level`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsAgentPermissions(
            global::LangSmith.AgentsAgentPermissionsIdentity? identity,
            global::LangSmith.AgentsSharedUsers? sharedUsers,
            global::LangSmith.AgentsAgentPermissionsTenantAccessLevel? tenantAccessLevel,
            global::LangSmith.AgentsAgentPermissionsVisibility? visibility)
        {
            this.Identity = identity;
            this.SharedUsers = sharedUsers;
            this.TenantAccessLevel = tenantAccessLevel;
            this.Visibility = visibility;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsAgentPermissions" /> class.
        /// </summary>
        public AgentsAgentPermissions()
        {
        }

    }
}