
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SSOProvider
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
        [global::System.Text.Json.Serialization.JsonPropertyName("organization_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid OrganizationId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid ProviderId { get; set; }

        /// <summary>
        /// Default Value: saml
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.SSOProviderTypeJsonConverter))]
        public global::LangSmith.SSOProviderType? ProviderType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_workspace_role_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid DefaultWorkspaceRoleId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_workspace_ids")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::System.Guid> DefaultWorkspaceIds { get; set; }

        /// <summary>
        /// Organization role JIT provisioning gives new members. Null means Organization User.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_organization_role_id")]
        public global::System.Guid? DefaultOrganizationRoleId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata_url")]
        public string? MetadataUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata_xml")]
        public string? MetadataXml { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("oidc_issuer_url")]
        public string? OidcIssuerUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("oidc_client_id")]
        public string? OidcClientId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("oidc_scopes")]
        public global::System.Collections.Generic.IList<string>? OidcScopes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("oidc_claim_mapping")]
        public global::System.Collections.Generic.Dictionary<string, string>? OidcClaimMapping { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sso_groups_enabled")]
        public bool? SsoGroupsEnabled { get; set; }

        /// <summary>
        /// Default Value: groups
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sso_groups_claim_field")]
        public string? SsoGroupsClaimField { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sso_groups_required")]
        public bool? SsoGroupsRequired { get; set; }

        /// <summary>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sso_groups_role_sync_enabled")]
        public bool? SsoGroupsRoleSyncEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attribute_mapping")]
        public global::LangSmith.SupabaseAttributeMapping? AttributeMapping { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attribute_mapping_load_error")]
        public string? AttributeMappingLoadError { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SSOProvider" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="organizationId"></param>
        /// <param name="providerId"></param>
        /// <param name="defaultWorkspaceRoleId"></param>
        /// <param name="defaultWorkspaceIds"></param>
        /// <param name="providerType">
        /// Default Value: saml
        /// </param>
        /// <param name="defaultOrganizationRoleId">
        /// Organization role JIT provisioning gives new members. Null means Organization User.
        /// </param>
        /// <param name="metadataUrl"></param>
        /// <param name="metadataXml"></param>
        /// <param name="oidcIssuerUrl"></param>
        /// <param name="oidcClientId"></param>
        /// <param name="oidcScopes"></param>
        /// <param name="oidcClaimMapping"></param>
        /// <param name="ssoGroupsEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="ssoGroupsClaimField">
        /// Default Value: groups
        /// </param>
        /// <param name="ssoGroupsRequired">
        /// Default Value: false
        /// </param>
        /// <param name="ssoGroupsRoleSyncEnabled">
        /// Default Value: true
        /// </param>
        /// <param name="attributeMapping"></param>
        /// <param name="attributeMappingLoadError"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SSOProvider(
            global::System.Guid id,
            global::System.Guid organizationId,
            global::System.Guid providerId,
            global::System.Guid defaultWorkspaceRoleId,
            global::System.Collections.Generic.IList<global::System.Guid> defaultWorkspaceIds,
            global::LangSmith.SSOProviderType? providerType,
            global::System.Guid? defaultOrganizationRoleId,
            string? metadataUrl,
            string? metadataXml,
            string? oidcIssuerUrl,
            string? oidcClientId,
            global::System.Collections.Generic.IList<string>? oidcScopes,
            global::System.Collections.Generic.Dictionary<string, string>? oidcClaimMapping,
            bool? ssoGroupsEnabled,
            string? ssoGroupsClaimField,
            bool? ssoGroupsRequired,
            bool? ssoGroupsRoleSyncEnabled,
            global::LangSmith.SupabaseAttributeMapping? attributeMapping,
            string? attributeMappingLoadError)
        {
            this.Id = id;
            this.OrganizationId = organizationId;
            this.ProviderId = providerId;
            this.ProviderType = providerType;
            this.DefaultWorkspaceRoleId = defaultWorkspaceRoleId;
            this.DefaultWorkspaceIds = defaultWorkspaceIds ?? throw new global::System.ArgumentNullException(nameof(defaultWorkspaceIds));
            this.DefaultOrganizationRoleId = defaultOrganizationRoleId;
            this.MetadataUrl = metadataUrl;
            this.MetadataXml = metadataXml;
            this.OidcIssuerUrl = oidcIssuerUrl;
            this.OidcClientId = oidcClientId;
            this.OidcScopes = oidcScopes;
            this.OidcClaimMapping = oidcClaimMapping;
            this.SsoGroupsEnabled = ssoGroupsEnabled;
            this.SsoGroupsClaimField = ssoGroupsClaimField;
            this.SsoGroupsRequired = ssoGroupsRequired;
            this.SsoGroupsRoleSyncEnabled = ssoGroupsRoleSyncEnabled;
            this.AttributeMapping = attributeMapping;
            this.AttributeMappingLoadError = attributeMappingLoadError;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SSOProvider" /> class.
        /// </summary>
        public SSOProvider()
        {
        }

    }
}