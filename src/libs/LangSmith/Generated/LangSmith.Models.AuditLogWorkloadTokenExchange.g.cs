
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// A workload's swap under a federation rule. Never either token.
    /// </summary>
    public sealed partial class AuditLogWorkloadTokenExchange
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("federation_rule_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FederationRuleId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("service_account_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ServiceAccountId { get; set; }

        /// <summary>
        /// The rule's issuer.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("issuer")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Issuer { get; set; }

        /// <summary>
        /// The workload token's subject, once its signature checked out.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject")]
        public string? Subject { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("refusal_reason")]
        public string? RefusalReason { get; set; }

        /// <summary>
        /// ID of the access token issued.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("jti")]
        public string? Jti { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("exp")]
        public global::System.DateTime? Exp { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogWorkloadTokenExchange" /> class.
        /// </summary>
        /// <param name="federationRuleId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="issuer">
        /// The rule's issuer.
        /// </param>
        /// <param name="subject">
        /// The workload token's subject, once its signature checked out.
        /// </param>
        /// <param name="refusalReason"></param>
        /// <param name="jti">
        /// ID of the access token issued.
        /// </param>
        /// <param name="exp"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogWorkloadTokenExchange(
            string federationRuleId,
            string serviceAccountId,
            string issuer,
            string? subject,
            string? refusalReason,
            string? jti,
            global::System.DateTime? exp)
        {
            this.FederationRuleId = federationRuleId ?? throw new global::System.ArgumentNullException(nameof(federationRuleId));
            this.ServiceAccountId = serviceAccountId ?? throw new global::System.ArgumentNullException(nameof(serviceAccountId));
            this.Issuer = issuer ?? throw new global::System.ArgumentNullException(nameof(issuer));
            this.Subject = subject;
            this.RefusalReason = refusalReason;
            this.Jti = jti;
            this.Exp = exp;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogWorkloadTokenExchange" /> class.
        /// </summary>
        public AuditLogWorkloadTokenExchange()
        {
        }

    }
}