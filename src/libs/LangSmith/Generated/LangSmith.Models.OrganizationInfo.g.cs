
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Information about an organization.<br/>
    /// IMPORTANT: Keep in sync with Go OrganizationInfo in smith-go/orgs/handler.go<br/>
    /// while both implementations are in use (weighted routing rollout).
    /// </summary>
    public sealed partial class OrganizationInfo
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public global::System.Guid? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("display_name")]
        public string? DisplayName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("avatar_url")]
        public string? AvatarUrl { get; set; }

        /// <summary>
        /// Organization level configuration. May include any field that exists in tenant config and additional fields.<br/>
        /// Each field's type annotation drives how Metronome custom-field values are validated<br/>
        /// when resolving config (see smith-backend's ``_parse_metronome_value`` and smith-go's<br/>
        /// ``rejectInvalidMetronomeValue``): a value that doesn't fit the annotated type is<br/>
        /// dropped and the field keeps whatever value was already resolved for it, rather than<br/>
        /// raising. Changing a field's type here changes what Metronome values are accepted for it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("config")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.OrganizationConfig Config { get; set; }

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
        public string? EngineLcuSpendLimitMonthly { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_personal")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsPersonal { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tier")]
        public global::LangSmith.PaymentPlanTier? Tier { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reached_max_workspaces")]
        public bool? ReachedMaxWorkspaces { get; set; }

        /// <summary>
        /// Default Value: []
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("permissions")]
        public global::System.Collections.Generic.IList<string>? Permissions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("org_role_name")]
        public global::LangSmith.OrganizationRoles? OrgRoleName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("org_role_id")]
        public global::System.Guid? OrgRoleId { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disabled")]
        public bool? Disabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("member_disabled")]
        public bool? MemberDisabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_sso_user")]
        public bool? IsSsoUser { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sso_only")]
        public bool? SsoOnly { get; set; }

        /// <summary>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("jit_provisioning_enabled")]
        public bool? JitProvisioningEnabled { get; set; }

        /// <summary>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invites_enabled")]
        public bool? InvitesEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sso_login_slug")]
        public string? SsoLoginSlug { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("public_sharing_disabled")]
        public bool? PublicSharingDisabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pat_creation_disabled")]
        public bool? PatCreationDisabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_key_creation_from_api_keys_enabled")]
        public bool? ApiKeyCreationFromApiKeysEnabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_admin_can_invite_to_org")]
        public bool? WorkspaceAdminCanInviteToOrg { get; set; }

        /// <summary>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("byoc_create_saas_workspace_enabled")]
        public bool? ByocCreateSaasWorkspaceEnabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("marketplace_payouts_enabled")]
        public bool? MarketplacePayoutsEnabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_sso_provision")]
        public bool? DefaultSsoProvision { get; set; }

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
        /// Default Value: []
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
        /// Default Value: :
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scim_group_name_separator")]
        public string? ScimGroupNameSeparator { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_export_usage_backfill")]
        public bool? CanExportUsageBackfill { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_access_instance_admin")]
        public bool? CanAccessInstanceAdmin { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_manage_sandbox_clusters")]
        public bool? CanManageSandboxClusters { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("llm_auth_proxy_enabled")]
        public bool? LlmAuthProxyEnabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("oidc_login_enabled")]
        public bool? OidcLoginEnabled { get; set; }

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
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ip_allowlist_enabled")]
        public bool? IpAllowlistEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disabled_model_providers")]
        public global::System.Collections.Generic.IList<string>? DisabledModelProviders { get; set; }

        /// <summary>
        /// Default Value: false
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
        [global::System.Text.Json.Serialization.JsonPropertyName("llm_auth_proxy_allowed_urls")]
        public global::System.Collections.Generic.IList<string>? LlmAuthProxyAllowedUrls { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("oidc_sso_available")]
        public bool? OidcSsoAvailable { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managed_evals_enabled")]
        public bool? ManagedEvalsEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managed_eval_terms_accepted_at")]
        public string? ManagedEvalTermsAcceptedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationInfo" /> class.
        /// </summary>
        /// <param name="config">
        /// Organization level configuration. May include any field that exists in tenant config and additional fields.<br/>
        /// Each field's type annotation drives how Metronome custom-field values are validated<br/>
        /// when resolving config (see smith-backend's ``_parse_metronome_value`` and smith-go's<br/>
        /// ``rejectInvalidMetronomeValue``): a value that doesn't fit the annotated type is<br/>
        /// dropped and the field keeps whatever value was already resolved for it, rather than<br/>
        /// raising. Changing a field's type here changes what Metronome values are accepted for it.
        /// </param>
        /// <param name="isPersonal"></param>
        /// <param name="id"></param>
        /// <param name="displayName"></param>
        /// <param name="avatarUrl"></param>
        /// <param name="topicSearchEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="ravenEnabled">
        /// Whether the organization has opted in to raven-1, LangChain's hosted evaluator model. Off by default. raven-1 evaluators only run once an organization admin turns this on and accepts the raven-1 data terms.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="engineEnabled"></param>
        /// <param name="engineLcuSpendLimitMonthly"></param>
        /// <param name="tier"></param>
        /// <param name="reachedMaxWorkspaces">
        /// Default Value: false
        /// </param>
        /// <param name="permissions">
        /// Default Value: []
        /// </param>
        /// <param name="orgRoleName"></param>
        /// <param name="orgRoleId"></param>
        /// <param name="disabled">
        /// Default Value: false
        /// </param>
        /// <param name="memberDisabled">
        /// Default Value: false
        /// </param>
        /// <param name="isSsoUser">
        /// Default Value: false
        /// </param>
        /// <param name="ssoOnly">
        /// Default Value: false
        /// </param>
        /// <param name="jitProvisioningEnabled">
        /// Default Value: true
        /// </param>
        /// <param name="invitesEnabled">
        /// Default Value: true
        /// </param>
        /// <param name="ssoLoginSlug"></param>
        /// <param name="publicSharingDisabled">
        /// Default Value: false
        /// </param>
        /// <param name="patCreationDisabled">
        /// Default Value: false
        /// </param>
        /// <param name="apiKeyCreationFromApiKeysEnabled"></param>
        /// <param name="workspaceAdminCanInviteToOrg">
        /// Default Value: false
        /// </param>
        /// <param name="byocCreateSaasWorkspaceEnabled">
        /// Default Value: true
        /// </param>
        /// <param name="marketplacePayoutsEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="defaultSsoProvision">
        /// Default Value: false
        /// </param>
        /// <param name="maxApiKeyExpiryDays"></param>
        /// <param name="securityContact"></param>
        /// <param name="securityContacts">
        /// Default Value: []
        /// </param>
        /// <param name="maxPatExpiryDays"></param>
        /// <param name="maxServiceKeyExpiryDays"></param>
        /// <param name="maxTracingKeyExpiryDays"></param>
        /// <param name="scimGroupNameSeparator">
        /// Default Value: :
        /// </param>
        /// <param name="canExportUsageBackfill">
        /// Default Value: false
        /// </param>
        /// <param name="canAccessInstanceAdmin">
        /// Default Value: false
        /// </param>
        /// <param name="canManageSandboxClusters">
        /// Default Value: false
        /// </param>
        /// <param name="llmAuthProxyEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="oidcLoginEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="llmAuthProxyJwtAudience"></param>
        /// <param name="ipAllowlist"></param>
        /// <param name="ipAllowlistEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="disabledModelProviders"></param>
        /// <param name="restrictBrowserSecrets">
        /// Default Value: false
        /// </param>
        /// <param name="gatewayAutoModeApprovalEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="llmAuthProxyAllowedUrls"></param>
        /// <param name="oidcSsoAvailable">
        /// Default Value: false
        /// </param>
        /// <param name="managedEvalsEnabled"></param>
        /// <param name="managedEvalTermsAcceptedAt"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OrganizationInfo(
            global::LangSmith.OrganizationConfig config,
            bool isPersonal,
            global::System.Guid? id,
            string? displayName,
            string? avatarUrl,
            bool? topicSearchEnabled,
            bool? ravenEnabled,
            bool? engineEnabled,
            string? engineLcuSpendLimitMonthly,
            global::LangSmith.PaymentPlanTier? tier,
            bool? reachedMaxWorkspaces,
            global::System.Collections.Generic.IList<string>? permissions,
            global::LangSmith.OrganizationRoles? orgRoleName,
            global::System.Guid? orgRoleId,
            bool? disabled,
            bool? memberDisabled,
            bool? isSsoUser,
            bool? ssoOnly,
            bool? jitProvisioningEnabled,
            bool? invitesEnabled,
            string? ssoLoginSlug,
            bool? publicSharingDisabled,
            bool? patCreationDisabled,
            bool? apiKeyCreationFromApiKeysEnabled,
            bool? workspaceAdminCanInviteToOrg,
            bool? byocCreateSaasWorkspaceEnabled,
            bool? marketplacePayoutsEnabled,
            bool? defaultSsoProvision,
            int? maxApiKeyExpiryDays,
            string? securityContact,
            global::System.Collections.Generic.IList<string>? securityContacts,
            int? maxPatExpiryDays,
            int? maxServiceKeyExpiryDays,
            int? maxTracingKeyExpiryDays,
            string? scimGroupNameSeparator,
            bool? canExportUsageBackfill,
            bool? canAccessInstanceAdmin,
            bool? canManageSandboxClusters,
            bool? llmAuthProxyEnabled,
            bool? oidcLoginEnabled,
            string? llmAuthProxyJwtAudience,
            global::System.Collections.Generic.IList<string>? ipAllowlist,
            bool? ipAllowlistEnabled,
            global::System.Collections.Generic.IList<string>? disabledModelProviders,
            bool? restrictBrowserSecrets,
            bool? gatewayAutoModeApprovalEnabled,
            global::System.Collections.Generic.IList<string>? llmAuthProxyAllowedUrls,
            bool? oidcSsoAvailable,
            bool? managedEvalsEnabled,
            string? managedEvalTermsAcceptedAt)
        {
            this.Id = id;
            this.DisplayName = displayName;
            this.AvatarUrl = avatarUrl;
            this.Config = config ?? throw new global::System.ArgumentNullException(nameof(config));
            this.TopicSearchEnabled = topicSearchEnabled;
            this.RavenEnabled = ravenEnabled;
            this.EngineEnabled = engineEnabled;
            this.EngineLcuSpendLimitMonthly = engineLcuSpendLimitMonthly;
            this.IsPersonal = isPersonal;
            this.Tier = tier;
            this.ReachedMaxWorkspaces = reachedMaxWorkspaces;
            this.Permissions = permissions;
            this.OrgRoleName = orgRoleName;
            this.OrgRoleId = orgRoleId;
            this.Disabled = disabled;
            this.MemberDisabled = memberDisabled;
            this.IsSsoUser = isSsoUser;
            this.SsoOnly = ssoOnly;
            this.JitProvisioningEnabled = jitProvisioningEnabled;
            this.InvitesEnabled = invitesEnabled;
            this.SsoLoginSlug = ssoLoginSlug;
            this.PublicSharingDisabled = publicSharingDisabled;
            this.PatCreationDisabled = patCreationDisabled;
            this.ApiKeyCreationFromApiKeysEnabled = apiKeyCreationFromApiKeysEnabled;
            this.WorkspaceAdminCanInviteToOrg = workspaceAdminCanInviteToOrg;
            this.ByocCreateSaasWorkspaceEnabled = byocCreateSaasWorkspaceEnabled;
            this.MarketplacePayoutsEnabled = marketplacePayoutsEnabled;
            this.DefaultSsoProvision = defaultSsoProvision;
            this.MaxApiKeyExpiryDays = maxApiKeyExpiryDays;
            this.SecurityContact = securityContact;
            this.SecurityContacts = securityContacts;
            this.MaxPatExpiryDays = maxPatExpiryDays;
            this.MaxServiceKeyExpiryDays = maxServiceKeyExpiryDays;
            this.MaxTracingKeyExpiryDays = maxTracingKeyExpiryDays;
            this.ScimGroupNameSeparator = scimGroupNameSeparator;
            this.CanExportUsageBackfill = canExportUsageBackfill;
            this.CanAccessInstanceAdmin = canAccessInstanceAdmin;
            this.CanManageSandboxClusters = canManageSandboxClusters;
            this.LlmAuthProxyEnabled = llmAuthProxyEnabled;
            this.OidcLoginEnabled = oidcLoginEnabled;
            this.LlmAuthProxyJwtAudience = llmAuthProxyJwtAudience;
            this.IpAllowlist = ipAllowlist;
            this.IpAllowlistEnabled = ipAllowlistEnabled;
            this.DisabledModelProviders = disabledModelProviders;
            this.RestrictBrowserSecrets = restrictBrowserSecrets;
            this.GatewayAutoModeApprovalEnabled = gatewayAutoModeApprovalEnabled;
            this.LlmAuthProxyAllowedUrls = llmAuthProxyAllowedUrls;
            this.OidcSsoAvailable = oidcSsoAvailable;
            this.ManagedEvalsEnabled = managedEvalsEnabled;
            this.ManagedEvalTermsAcceptedAt = managedEvalTermsAcceptedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationInfo" /> class.
        /// </summary>
        public OrganizationInfo()
        {
        }

    }
}