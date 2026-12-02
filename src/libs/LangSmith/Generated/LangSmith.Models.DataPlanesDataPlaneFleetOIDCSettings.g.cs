
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DataPlanesDataPlaneFleetOIDCSettings
    {
        /// <summary>
        /// Audience is the audience that tokens must carry. Required when enabled.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audience")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Audience { get; set; }

        /// <summary>
        /// EmailClaim is the token claim that holds the user email. Defaults to email.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email_claim")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EmailClaim { get; set; }

        /// <summary>
        /// GroupsClaim is the token claim that holds the user groups. Defaults to groups.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("groups_claim")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string GroupsClaim { get; set; }

        /// <summary>
        /// Enabled is whether Fleet accepts tokens from the OIDC provider.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsEnabled { get; set; }

        /// <summary>
        /// IssuerURL is the provider's HTTPS issuer URL, without credentials, query or fragment. Required when enabled.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("issuer_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string IssuerUrl { get; set; }

        /// <summary>
        /// Provider is a label for the identity provider. Defaults to custom-oidc.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Provider { get; set; }

        /// <summary>
        /// SubjectClaim is the token claim that identifies the user. Defaults to sub.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject_claim")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SubjectClaim { get; set; }

        /// <summary>
        /// TenantClaim is the claim that selects a workspace through tenant_mappings. Required when enabled with mappings.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tenant_claim")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TenantClaim { get; set; }

        /// <summary>
        /// TenantMappings maps tenant claim values to workspace UUIDs. At most 500 mappings.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tenant_mappings")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> TenantMappings { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesDataPlaneFleetOIDCSettings" /> class.
        /// </summary>
        /// <param name="audience">
        /// Audience is the audience that tokens must carry. Required when enabled.
        /// </param>
        /// <param name="emailClaim">
        /// EmailClaim is the token claim that holds the user email. Defaults to email.
        /// </param>
        /// <param name="groupsClaim">
        /// GroupsClaim is the token claim that holds the user groups. Defaults to groups.
        /// </param>
        /// <param name="isEnabled">
        /// Enabled is whether Fleet accepts tokens from the OIDC provider.
        /// </param>
        /// <param name="issuerUrl">
        /// IssuerURL is the provider's HTTPS issuer URL, without credentials, query or fragment. Required when enabled.
        /// </param>
        /// <param name="provider">
        /// Provider is a label for the identity provider. Defaults to custom-oidc.
        /// </param>
        /// <param name="subjectClaim">
        /// SubjectClaim is the token claim that identifies the user. Defaults to sub.
        /// </param>
        /// <param name="tenantClaim">
        /// TenantClaim is the claim that selects a workspace through tenant_mappings. Required when enabled with mappings.
        /// </param>
        /// <param name="tenantMappings">
        /// TenantMappings maps tenant claim values to workspace UUIDs. At most 500 mappings.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DataPlanesDataPlaneFleetOIDCSettings(
            string audience,
            string emailClaim,
            string groupsClaim,
            bool isEnabled,
            string issuerUrl,
            string provider,
            string subjectClaim,
            string tenantClaim,
            global::System.Collections.Generic.Dictionary<string, string> tenantMappings)
        {
            this.Audience = audience ?? throw new global::System.ArgumentNullException(nameof(audience));
            this.EmailClaim = emailClaim ?? throw new global::System.ArgumentNullException(nameof(emailClaim));
            this.GroupsClaim = groupsClaim ?? throw new global::System.ArgumentNullException(nameof(groupsClaim));
            this.IsEnabled = isEnabled;
            this.IssuerUrl = issuerUrl ?? throw new global::System.ArgumentNullException(nameof(issuerUrl));
            this.Provider = provider ?? throw new global::System.ArgumentNullException(nameof(provider));
            this.SubjectClaim = subjectClaim ?? throw new global::System.ArgumentNullException(nameof(subjectClaim));
            this.TenantClaim = tenantClaim ?? throw new global::System.ArgumentNullException(nameof(tenantClaim));
            this.TenantMappings = tenantMappings ?? throw new global::System.ArgumentNullException(nameof(tenantMappings));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesDataPlaneFleetOIDCSettings" /> class.
        /// </summary>
        public DataPlanesDataPlaneFleetOIDCSettings()
        {
        }

    }
}