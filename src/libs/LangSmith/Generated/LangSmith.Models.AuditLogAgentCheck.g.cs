
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Agent a request was refused or flagged for, or ran as, and how the request named it.
    /// </summary>
    public sealed partial class AuditLogAgentCheck
    {
        /// <summary>
        /// agent_disabled: a workspace admin disabled the agent. agent_mismatch: the request's agent access token names another agent than its API key. agent_found: the request ran as the agent its agent service account belongs to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcome")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Outcome { get; set; }

        /// <summary>
        /// How the request named the agent: key (an API key bound to the agent), agent_service_account (a federated login as the agent's service account), access_token, or fleet_agent. For a refused token request, how the agent proved itself, as in ls_proof.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("found_by")]
        public string? FoundBy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ls_agent_id")]
        public string? LsAgentId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ls_agent_uuid")]
        public string? LsAgentUuid { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ls_environment_id")]
        public string? LsEnvironmentId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ls_env")]
        public string? LsEnv { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ls_service_account_id")]
        public string? LsServiceAccountId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ls_federation_rule_id")]
        public string? LsFederationRuleId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ls_user_id")]
        public string? LsUserId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogAgentCheck" /> class.
        /// </summary>
        /// <param name="outcome">
        /// agent_disabled: a workspace admin disabled the agent. agent_mismatch: the request's agent access token names another agent than its API key. agent_found: the request ran as the agent its agent service account belongs to.
        /// </param>
        /// <param name="foundBy">
        /// How the request named the agent: key (an API key bound to the agent), agent_service_account (a federated login as the agent's service account), access_token, or fleet_agent. For a refused token request, how the agent proved itself, as in ls_proof.
        /// </param>
        /// <param name="lsAgentId"></param>
        /// <param name="lsAgentUuid"></param>
        /// <param name="lsEnvironmentId"></param>
        /// <param name="lsEnv"></param>
        /// <param name="lsServiceAccountId"></param>
        /// <param name="lsFederationRuleId"></param>
        /// <param name="lsUserId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogAgentCheck(
            string outcome,
            string? foundBy,
            string? lsAgentId,
            string? lsAgentUuid,
            string? lsEnvironmentId,
            string? lsEnv,
            string? lsServiceAccountId,
            string? lsFederationRuleId,
            string? lsUserId)
        {
            this.Outcome = outcome ?? throw new global::System.ArgumentNullException(nameof(outcome));
            this.FoundBy = foundBy;
            this.LsAgentId = lsAgentId;
            this.LsAgentUuid = lsAgentUuid;
            this.LsEnvironmentId = lsEnvironmentId;
            this.LsEnv = lsEnv;
            this.LsServiceAccountId = lsServiceAccountId;
            this.LsFederationRuleId = lsFederationRuleId;
            this.LsUserId = lsUserId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogAgentCheck" /> class.
        /// </summary>
        public AuditLogAgentCheck()
        {
        }

    }
}