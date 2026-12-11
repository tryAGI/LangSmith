
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Update organization schema.
    /// </summary>
    public sealed partial class OrganizationUpdate
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("display_name")]
        public string? DisplayName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("public_sharing_disabled")]
        public bool? PublicSharingDisabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pat_creation_disabled")]
        public bool? PatCreationDisabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_key_creation_from_api_keys_enabled")]
        public bool? ApiKeyCreationFromApiKeysEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unshare_all")]
        public bool? UnshareAll { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("jit_provisioning_enabled")]
        public bool? JitProvisioningEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_admin_can_invite_to_org")]
        public bool? WorkspaceAdminCanInviteToOrg { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invites_enabled")]
        public bool? InvitesEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_api_key_expiry_days")]
        public int? MaxApiKeyExpiryDays { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("security_contact")]
        public string? SecurityContact { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("security_contacts")]
        public global::System.Collections.Generic.IList<string>? SecurityContacts { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_pat_expiry_days")]
        public int? MaxPatExpiryDays { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_service_key_expiry_days")]
        public int? MaxServiceKeyExpiryDays { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_tracing_key_expiry_days")]
        public int? MaxTracingKeyExpiryDays { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scim_group_name_separator")]
        public string? ScimGroupNameSeparator { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("llm_auth_proxy_enabled")]
        public bool? LlmAuthProxyEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("llm_auth_proxy_jwt_audience")]
        public string? LlmAuthProxyJwtAudience { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ip_allowlist")]
        public global::System.Collections.Generic.IList<string>? IpAllowlist { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disabled_model_providers")]
        public global::System.Collections.Generic.IList<string>? DisabledModelProviders { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("restrict_browser_secrets")]
        public bool? RestrictBrowserSecrets { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gateway_auto_mode_approval_enabled")]
        public bool? GatewayAutoModeApprovalEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("byoc_create_saas_workspace_enabled")]
        public bool? ByocCreateSaasWorkspaceEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("llm_auth_proxy_allowed_urls")]
        public global::System.Collections.Generic.IList<string>? LlmAuthProxyAllowedUrls { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("topic_search_enabled")]
        public bool? TopicSearchEnabled { get; set; }

        /// <summary>
        /// Whether the organization has opted in to raven-1, LangChain's hosted evaluator model. Off by default. raven-1 evaluators only run once an organization admin turns this on and accepts the raven-1 data terms.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("raven_enabled")]
        public bool? RavenEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("engine_enabled")]
        public bool? EngineEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("engine_lcu_spend_limit_monthly")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AnyOfJsonConverter<double?, string>))]
        public global::LangSmith.AnyOf<double?, string>? EngineLcuSpendLimitMonthly { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationUpdate" /> class.
        /// </summary>
        /// <param name="displayName"></param>
        /// <param name="publicSharingDisabled"></param>
        /// <param name="patCreationDisabled"></param>
        /// <param name="apiKeyCreationFromApiKeysEnabled"></param>
        /// <param name="unshareAll"></param>
        /// <param name="jitProvisioningEnabled"></param>
        /// <param name="workspaceAdminCanInviteToOrg"></param>
        /// <param name="invitesEnabled"></param>
        /// <param name="maxApiKeyExpiryDays"></param>
        /// <param name="securityContact"></param>
        /// <param name="securityContacts"></param>
        /// <param name="maxPatExpiryDays"></param>
        /// <param name="maxServiceKeyExpiryDays"></param>
        /// <param name="maxTracingKeyExpiryDays"></param>
        /// <param name="scimGroupNameSeparator"></param>
        /// <param name="llmAuthProxyEnabled"></param>
        /// <param name="llmAuthProxyJwtAudience"></param>
        /// <param name="ipAllowlist"></param>
        /// <param name="disabledModelProviders"></param>
        /// <param name="restrictBrowserSecrets"></param>
        /// <param name="gatewayAutoModeApprovalEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="byocCreateSaasWorkspaceEnabled"></param>
        /// <param name="llmAuthProxyAllowedUrls"></param>
        /// <param name="topicSearchEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="ravenEnabled">
        /// Whether the organization has opted in to raven-1, LangChain's hosted evaluator model. Off by default. raven-1 evaluators only run once an organization admin turns this on and accepts the raven-1 data terms.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="engineEnabled"></param>
        /// <param name="engineLcuSpendLimitMonthly"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OrganizationUpdate(
            string? displayName,
            bool? publicSharingDisabled,
            bool? patCreationDisabled,
            bool? apiKeyCreationFromApiKeysEnabled,
            bool? unshareAll,
            bool? jitProvisioningEnabled,
            bool? workspaceAdminCanInviteToOrg,
            bool? invitesEnabled,
            int? maxApiKeyExpiryDays,
            string? securityContact,
            global::System.Collections.Generic.IList<string>? securityContacts,
            int? maxPatExpiryDays,
            int? maxServiceKeyExpiryDays,
            int? maxTracingKeyExpiryDays,
            string? scimGroupNameSeparator,
            bool? llmAuthProxyEnabled,
            string? llmAuthProxyJwtAudience,
            global::System.Collections.Generic.IList<string>? ipAllowlist,
            global::System.Collections.Generic.IList<string>? disabledModelProviders,
            bool? restrictBrowserSecrets,
            bool? gatewayAutoModeApprovalEnabled,
            bool? byocCreateSaasWorkspaceEnabled,
            global::System.Collections.Generic.IList<string>? llmAuthProxyAllowedUrls,
            bool? topicSearchEnabled,
            bool? ravenEnabled,
            bool? engineEnabled,
            global::LangSmith.AnyOf<double?, string>? engineLcuSpendLimitMonthly)
        {
            this.DisplayName = displayName;
            this.PublicSharingDisabled = publicSharingDisabled;
            this.PatCreationDisabled = patCreationDisabled;
            this.ApiKeyCreationFromApiKeysEnabled = apiKeyCreationFromApiKeysEnabled;
            this.UnshareAll = unshareAll;
            this.JitProvisioningEnabled = jitProvisioningEnabled;
            this.WorkspaceAdminCanInviteToOrg = workspaceAdminCanInviteToOrg;
            this.InvitesEnabled = invitesEnabled;
            this.MaxApiKeyExpiryDays = maxApiKeyExpiryDays;
            this.SecurityContact = securityContact;
            this.SecurityContacts = securityContacts;
            this.MaxPatExpiryDays = maxPatExpiryDays;
            this.MaxServiceKeyExpiryDays = maxServiceKeyExpiryDays;
            this.MaxTracingKeyExpiryDays = maxTracingKeyExpiryDays;
            this.ScimGroupNameSeparator = scimGroupNameSeparator;
            this.LlmAuthProxyEnabled = llmAuthProxyEnabled;
            this.LlmAuthProxyJwtAudience = llmAuthProxyJwtAudience;
            this.IpAllowlist = ipAllowlist;
            this.DisabledModelProviders = disabledModelProviders;
            this.RestrictBrowserSecrets = restrictBrowserSecrets;
            this.GatewayAutoModeApprovalEnabled = gatewayAutoModeApprovalEnabled;
            this.ByocCreateSaasWorkspaceEnabled = byocCreateSaasWorkspaceEnabled;
            this.LlmAuthProxyAllowedUrls = llmAuthProxyAllowedUrls;
            this.TopicSearchEnabled = topicSearchEnabled;
            this.RavenEnabled = ravenEnabled;
            this.EngineEnabled = engineEnabled;
            this.EngineLcuSpendLimitMonthly = engineLcuSpendLimitMonthly;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationUpdate" /> class.
        /// </summary>
        public OrganizationUpdate()
        {
        }

    }
}