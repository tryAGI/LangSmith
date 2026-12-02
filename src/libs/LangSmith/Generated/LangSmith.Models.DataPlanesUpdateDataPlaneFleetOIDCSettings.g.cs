
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DataPlanesUpdateDataPlaneFleetOIDCSettings
    {
        /// <summary>
        /// Audience is the audience that tokens must carry. Keeps its value when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audience")]
        public string? Audience { get; set; }

        /// <summary>
        /// EmailClaim is the token claim that holds the user email. Keeps its value when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email_claim")]
        public string? EmailClaim { get; set; }

        /// <summary>
        /// GroupsClaim is the token claim that holds the user groups. Keeps its value when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("groups_claim")]
        public string? GroupsClaim { get; set; }

        /// <summary>
        /// Enabled turns Fleet OIDC on or off. Enabling requires issuer_url and audience, already set or sent here. Keeps its value when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_enabled")]
        public bool? IsEnabled { get; set; }

        /// <summary>
        /// IssuerURL is the provider's HTTPS issuer URL, without credentials, query or fragment. Keeps its value when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("issuer_url")]
        public string? IssuerUrl { get; set; }

        /// <summary>
        /// Provider is a label for the identity provider. Keeps its value when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public string? Provider { get; set; }

        /// <summary>
        /// SubjectClaim is the token claim that identifies the user. Keeps its value when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject_claim")]
        public string? SubjectClaim { get; set; }

        /// <summary>
        /// TenantClaim is the claim that selects a workspace through tenant_mappings. Required when enabled with mappings. Keeps its value when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tenant_claim")]
        public string? TenantClaim { get; set; }

        /// <summary>
        /// TenantMappings maps tenant claim values to workspace UUIDs, at most 500. Replaces the whole map; an empty object clears it. Keeps its value when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tenant_mappings")]
        public global::System.Collections.Generic.Dictionary<string, string>? TenantMappings { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesUpdateDataPlaneFleetOIDCSettings" /> class.
        /// </summary>
        /// <param name="audience">
        /// Audience is the audience that tokens must carry. Keeps its value when omitted.
        /// </param>
        /// <param name="emailClaim">
        /// EmailClaim is the token claim that holds the user email. Keeps its value when omitted.
        /// </param>
        /// <param name="groupsClaim">
        /// GroupsClaim is the token claim that holds the user groups. Keeps its value when omitted.
        /// </param>
        /// <param name="isEnabled">
        /// Enabled turns Fleet OIDC on or off. Enabling requires issuer_url and audience, already set or sent here. Keeps its value when omitted.
        /// </param>
        /// <param name="issuerUrl">
        /// IssuerURL is the provider's HTTPS issuer URL, without credentials, query or fragment. Keeps its value when omitted.
        /// </param>
        /// <param name="provider">
        /// Provider is a label for the identity provider. Keeps its value when omitted.
        /// </param>
        /// <param name="subjectClaim">
        /// SubjectClaim is the token claim that identifies the user. Keeps its value when omitted.
        /// </param>
        /// <param name="tenantClaim">
        /// TenantClaim is the claim that selects a workspace through tenant_mappings. Required when enabled with mappings. Keeps its value when omitted.
        /// </param>
        /// <param name="tenantMappings">
        /// TenantMappings maps tenant claim values to workspace UUIDs, at most 500. Replaces the whole map; an empty object clears it. Keeps its value when omitted.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DataPlanesUpdateDataPlaneFleetOIDCSettings(
            string? audience,
            string? emailClaim,
            string? groupsClaim,
            bool? isEnabled,
            string? issuerUrl,
            string? provider,
            string? subjectClaim,
            string? tenantClaim,
            global::System.Collections.Generic.Dictionary<string, string>? tenantMappings)
        {
            this.Audience = audience;
            this.EmailClaim = emailClaim;
            this.GroupsClaim = groupsClaim;
            this.IsEnabled = isEnabled;
            this.IssuerUrl = issuerUrl;
            this.Provider = provider;
            this.SubjectClaim = subjectClaim;
            this.TenantClaim = tenantClaim;
            this.TenantMappings = tenantMappings;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesUpdateDataPlaneFleetOIDCSettings" /> class.
        /// </summary>
        public DataPlanesUpdateDataPlaneFleetOIDCSettings()
        {
        }

    }
}