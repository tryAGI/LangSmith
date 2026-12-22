
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// An organization in the user's list of organizations.
    /// </summary>
    public sealed partial class OrganizationListItem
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
        [global::System.Text.Json.Serialization.JsonPropertyName("display_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DisplayName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("avatar_url")]
        public string? AvatarUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tier")]
        public global::LangSmith.PaymentPlanTier? Tier { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by_user_id")]
        public global::System.Guid? CreatedByUserId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by_ls_user_id")]
        public global::System.Guid? CreatedByLsUserId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modified_at")]
        public global::System.DateTime? ModifiedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_personal")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsPersonal { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Disabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sso_login_slug")]
        public string? SsoLoginSlug { get; set; }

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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("byoc_create_saas_workspace_enabled")]
        public bool? ByocCreateSaasWorkspaceEnabled { get; set; }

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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("llm_auth_proxy_enabled")]
        public bool? LlmAuthProxyEnabled { get; set; }

        /// <summary>
        ///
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
        public string? EngineLcuSpendLimitMonthly { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managed_evals_enabled")]
        public bool? ManagedEvalsEnabled { get; set; }

        /// <summary>
        /// Whether the current sign-in cannot open this organization. The user belongs to it but must sign in again, with sign_in_method, before using it. Such an entry carries only the fields that identify the organization and how to sign in to it.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("needs_sign_in")]
        public bool? NeedsSignIn { get; set; }

        /// <summary>
        /// When needs_sign_in is true, the sign-in the organization needs: its own SSO, or a standard (email, password or social) login.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sign_in_method")]
        public global::LangSmith.OrganizationListItemSignInMethod? SignInMethod { get; set; }

        /// <summary>
        /// When needs_sign_in is true, the organization's SAML provider, for signing in to it when it has no SSO login slug.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sso_provider_id")]
        public global::System.Guid? SsoProviderId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationListItem" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="displayName"></param>
        /// <param name="isPersonal"></param>
        /// <param name="disabled"></param>
        /// <param name="avatarUrl"></param>
        /// <param name="tier"></param>
        /// <param name="createdAt"></param>
        /// <param name="createdByUserId"></param>
        /// <param name="createdByLsUserId"></param>
        /// <param name="modifiedAt"></param>
        /// <param name="ssoLoginSlug"></param>
        /// <param name="ssoOnly">
        /// Default Value: false
        /// </param>
        /// <param name="jitProvisioningEnabled">
        /// Default Value: true
        /// </param>
        /// <param name="invitesEnabled">
        /// Default Value: true
        /// </param>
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
        /// <param name="byocCreateSaasWorkspaceEnabled"></param>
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
        /// <param name="llmAuthProxyEnabled"></param>
        /// <param name="oidcLoginEnabled"></param>
        /// <param name="llmAuthProxyJwtAudience"></param>
        /// <param name="ipAllowlist"></param>
        /// <param name="disabledModelProviders"></param>
        /// <param name="restrictBrowserSecrets"></param>
        /// <param name="gatewayAutoModeApprovalEnabled">
        /// Default Value: false
        /// </param>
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
        /// <param name="managedEvalsEnabled"></param>
        /// <param name="needsSignIn">
        /// Whether the current sign-in cannot open this organization. The user belongs to it but must sign in again, with sign_in_method, before using it. Such an entry carries only the fields that identify the organization and how to sign in to it.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="signInMethod">
        /// When needs_sign_in is true, the sign-in the organization needs: its own SSO, or a standard (email, password or social) login.
        /// </param>
        /// <param name="ssoProviderId">
        /// When needs_sign_in is true, the organization's SAML provider, for signing in to it when it has no SSO login slug.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OrganizationListItem(
            global::System.Guid id,
            string displayName,
            bool isPersonal,
            bool disabled,
            string? avatarUrl,
            global::LangSmith.PaymentPlanTier? tier,
            global::System.DateTime? createdAt,
            global::System.Guid? createdByUserId,
            global::System.Guid? createdByLsUserId,
            global::System.DateTime? modifiedAt,
            string? ssoLoginSlug,
            bool? ssoOnly,
            bool? jitProvisioningEnabled,
            bool? invitesEnabled,
            bool? publicSharingDisabled,
            bool? patCreationDisabled,
            bool? apiKeyCreationFromApiKeysEnabled,
            bool? workspaceAdminCanInviteToOrg,
            bool? byocCreateSaasWorkspaceEnabled,
            bool? defaultSsoProvision,
            int? maxApiKeyExpiryDays,
            string? securityContact,
            global::System.Collections.Generic.IList<string>? securityContacts,
            int? maxPatExpiryDays,
            int? maxServiceKeyExpiryDays,
            int? maxTracingKeyExpiryDays,
            string? scimGroupNameSeparator,
            bool? llmAuthProxyEnabled,
            bool? oidcLoginEnabled,
            string? llmAuthProxyJwtAudience,
            global::System.Collections.Generic.IList<string>? ipAllowlist,
            global::System.Collections.Generic.IList<string>? disabledModelProviders,
            bool? restrictBrowserSecrets,
            bool? gatewayAutoModeApprovalEnabled,
            global::System.Collections.Generic.IList<string>? llmAuthProxyAllowedUrls,
            bool? topicSearchEnabled,
            bool? ravenEnabled,
            bool? engineEnabled,
            string? engineLcuSpendLimitMonthly,
            bool? managedEvalsEnabled,
            bool? needsSignIn,
            global::LangSmith.OrganizationListItemSignInMethod? signInMethod,
            global::System.Guid? ssoProviderId)
        {
            this.Id = id;
            this.DisplayName = displayName ?? throw new global::System.ArgumentNullException(nameof(displayName));
            this.AvatarUrl = avatarUrl;
            this.Tier = tier;
            this.CreatedAt = createdAt;
            this.CreatedByUserId = createdByUserId;
            this.CreatedByLsUserId = createdByLsUserId;
            this.ModifiedAt = modifiedAt;
            this.IsPersonal = isPersonal;
            this.Disabled = disabled;
            this.SsoLoginSlug = ssoLoginSlug;
            this.SsoOnly = ssoOnly;
            this.JitProvisioningEnabled = jitProvisioningEnabled;
            this.InvitesEnabled = invitesEnabled;
            this.PublicSharingDisabled = publicSharingDisabled;
            this.PatCreationDisabled = patCreationDisabled;
            this.ApiKeyCreationFromApiKeysEnabled = apiKeyCreationFromApiKeysEnabled;
            this.WorkspaceAdminCanInviteToOrg = workspaceAdminCanInviteToOrg;
            this.ByocCreateSaasWorkspaceEnabled = byocCreateSaasWorkspaceEnabled;
            this.DefaultSsoProvision = defaultSsoProvision;
            this.MaxApiKeyExpiryDays = maxApiKeyExpiryDays;
            this.SecurityContact = securityContact;
            this.SecurityContacts = securityContacts;
            this.MaxPatExpiryDays = maxPatExpiryDays;
            this.MaxServiceKeyExpiryDays = maxServiceKeyExpiryDays;
            this.MaxTracingKeyExpiryDays = maxTracingKeyExpiryDays;
            this.ScimGroupNameSeparator = scimGroupNameSeparator;
            this.LlmAuthProxyEnabled = llmAuthProxyEnabled;
            this.OidcLoginEnabled = oidcLoginEnabled;
            this.LlmAuthProxyJwtAudience = llmAuthProxyJwtAudience;
            this.IpAllowlist = ipAllowlist;
            this.DisabledModelProviders = disabledModelProviders;
            this.RestrictBrowserSecrets = restrictBrowserSecrets;
            this.GatewayAutoModeApprovalEnabled = gatewayAutoModeApprovalEnabled;
            this.LlmAuthProxyAllowedUrls = llmAuthProxyAllowedUrls;
            this.TopicSearchEnabled = topicSearchEnabled;
            this.RavenEnabled = ravenEnabled;
            this.EngineEnabled = engineEnabled;
            this.EngineLcuSpendLimitMonthly = engineLcuSpendLimitMonthly;
            this.ManagedEvalsEnabled = managedEvalsEnabled;
            this.NeedsSignIn = needsSignIn;
            this.SignInMethod = signInMethod;
            this.SsoProviderId = ssoProviderId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationListItem" /> class.
        /// </summary>
        public OrganizationListItem()
        {
        }

    }
}