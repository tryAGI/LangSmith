
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Workload that acted as a service account under a federation rule.
    /// </summary>
    public sealed partial class AuditLogFederatedWorkload
    {
        /// <summary>
        /// Workload identity federation rule it acted under.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("federation_rule_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FederationRuleId { get; set; }

        /// <summary>
        /// Service account the rule lets it act as.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("service_account_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ServiceAccountId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogFederatedWorkload" /> class.
        /// </summary>
        /// <param name="federationRuleId">
        /// Workload identity federation rule it acted under.
        /// </param>
        /// <param name="serviceAccountId">
        /// Service account the rule lets it act as.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogFederatedWorkload(
            string federationRuleId,
            string serviceAccountId)
        {
            this.FederationRuleId = federationRuleId ?? throw new global::System.ArgumentNullException(nameof(federationRuleId));
            this.ServiceAccountId = serviceAccountId ?? throw new global::System.ArgumentNullException(nameof(serviceAccountId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogFederatedWorkload" /> class.
        /// </summary>
        public AuditLogFederatedWorkload()
        {
        }

    }
}