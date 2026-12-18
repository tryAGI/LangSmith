
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// A rule's issuer, subject and claims can't change after it is created.
    /// </summary>
    public sealed partial class FederationRuleCreateRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("display_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DisplayName { get; set; }

        /// <summary>
        /// An identity provider registered by the organization.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("oidc_integration_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid OidcIntegrationId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Subject { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("claims")]
        public global::System.Collections.Generic.Dictionary<string, string>? Claims { get; set; }

        /// <summary>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_enabled")]
        public bool? IsEnabled { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="FederationRuleCreateRequest" /> class.
        /// </summary>
        /// <param name="displayName"></param>
        /// <param name="oidcIntegrationId">
        /// An identity provider registered by the organization.
        /// </param>
        /// <param name="subject"></param>
        /// <param name="claims"></param>
        /// <param name="isEnabled">
        /// Default Value: true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public FederationRuleCreateRequest(
            string displayName,
            global::System.Guid oidcIntegrationId,
            string subject,
            global::System.Collections.Generic.Dictionary<string, string>? claims,
            bool? isEnabled)
        {
            this.DisplayName = displayName ?? throw new global::System.ArgumentNullException(nameof(displayName));
            this.OidcIntegrationId = oidcIntegrationId;
            this.Subject = subject ?? throw new global::System.ArgumentNullException(nameof(subject));
            this.Claims = claims;
            this.IsEnabled = isEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FederationRuleCreateRequest" /> class.
        /// </summary>
        public FederationRuleCreateRequest()
        {
        }

    }
}