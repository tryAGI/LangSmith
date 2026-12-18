
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Tokens from this issuer, with this subject and claims, act as the service account.
    /// </summary>
    public sealed partial class FederationRule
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
        [global::System.Text.Json.Serialization.JsonPropertyName("service_account_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid ServiceAccountId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("oidc_integration_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid OidcIntegrationId { get; set; }

        /// <summary>
        /// The identity provider's issuer when the rule was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("issuer")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Issuer { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("display_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DisplayName { get; set; }

        /// <summary>
        /// Exact subject, or a prefix when it ends in *.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Subject { get; set; }

        /// <summary>
        /// Other top-level token claims the rule requires. Each must be a string claim with exactly this value.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("claims")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> Claims { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="FederationRule" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="oidcIntegrationId"></param>
        /// <param name="issuer">
        /// The identity provider's issuer when the rule was created.
        /// </param>
        /// <param name="displayName"></param>
        /// <param name="subject">
        /// Exact subject, or a prefix when it ends in *.
        /// </param>
        /// <param name="claims">
        /// Other top-level token claims the rule requires. Each must be a string claim with exactly this value.
        /// </param>
        /// <param name="isEnabled"></param>
        /// <param name="createdAt"></param>
        /// <param name="updatedAt"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public FederationRule(
            global::System.Guid id,
            global::System.Guid serviceAccountId,
            global::System.Guid oidcIntegrationId,
            string issuer,
            string displayName,
            string subject,
            global::System.Collections.Generic.Dictionary<string, string> claims,
            bool isEnabled,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt)
        {
            this.Id = id;
            this.ServiceAccountId = serviceAccountId;
            this.OidcIntegrationId = oidcIntegrationId;
            this.Issuer = issuer ?? throw new global::System.ArgumentNullException(nameof(issuer));
            this.DisplayName = displayName ?? throw new global::System.ArgumentNullException(nameof(displayName));
            this.Subject = subject ?? throw new global::System.ArgumentNullException(nameof(subject));
            this.Claims = claims ?? throw new global::System.ArgumentNullException(nameof(claims));
            this.IsEnabled = isEnabled;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FederationRule" /> class.
        /// </summary>
        public FederationRule()
        {
        }

    }
}