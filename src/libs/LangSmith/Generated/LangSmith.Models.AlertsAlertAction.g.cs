
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AlertsAlertAction
    {
        /// <summary>
        /// ID of the alert rule the action belongs to. Ignored on create and update.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alert_rule_id")]
        public string? AlertRuleId { get; set; }

        /// <summary>
        /// Settings for the target, as a JSON-encoded string such as "{\"url\": \"https://example.com\"}". slack: team_id and channel_id; the organization needs the LangSmith Slack app installed, and private channels need the app invited. webhook: url, optional headers and body (JSON objects merged into the request) and project_name. pagerduty: integration_key or secret_name (a workspace secret), and severity (info, warning, error or critical). dynatrace: deployment_type (cloud or managed), environment_url, api_token or secret_name, and payload (a JSON string with eventType and title).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("config")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Config { get; set; }

        /// <summary>
        /// When the action was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public string? CreatedAt { get; set; }

        /// <summary>
        /// ID of the action. On update, resend an existing action's ID to keep it; actions without an ID are created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// Whether sending is paused because the destination rejected a delivery or a secret's allowed hosts don't match. Saving the rule clears it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_suspended")]
        public bool? IsSuspended { get; set; }

        /// <summary>
        /// When the action was suspended.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("suspended_at")]
        public string? SuspendedAt { get; set; }

        /// <summary>
        /// Why the action was suspended.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("suspended_reason")]
        public string? SuspendedReason { get; set; }

        /// <summary>
        /// HTTP status the destination returned when the action was suspended.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("suspended_status_code")]
        public int? SuspendedStatusCode { get; set; }

        /// <summary>
        /// Where the notification goes: slack, webhook, pagerduty or dynatrace.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("target")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AlertsAlertActionTargetJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.AlertsAlertActionTarget Target { get; set; }

        /// <summary>
        /// When the action was last changed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        public string? UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertsAlertAction" /> class.
        /// </summary>
        /// <param name="config">
        /// Settings for the target, as a JSON-encoded string such as "{\"url\": \"https://example.com\"}". slack: team_id and channel_id; the organization needs the LangSmith Slack app installed, and private channels need the app invited. webhook: url, optional headers and body (JSON objects merged into the request) and project_name. pagerduty: integration_key or secret_name (a workspace secret), and severity (info, warning, error or critical). dynatrace: deployment_type (cloud or managed), environment_url, api_token or secret_name, and payload (a JSON string with eventType and title).
        /// </param>
        /// <param name="target">
        /// Where the notification goes: slack, webhook, pagerduty or dynatrace.
        /// </param>
        /// <param name="alertRuleId">
        /// ID of the alert rule the action belongs to. Ignored on create and update.
        /// </param>
        /// <param name="createdAt">
        /// When the action was created.
        /// </param>
        /// <param name="id">
        /// ID of the action. On update, resend an existing action's ID to keep it; actions without an ID are created.
        /// </param>
        /// <param name="isSuspended">
        /// Whether sending is paused because the destination rejected a delivery or a secret's allowed hosts don't match. Saving the rule clears it.
        /// </param>
        /// <param name="suspendedAt">
        /// When the action was suspended.
        /// </param>
        /// <param name="suspendedReason">
        /// Why the action was suspended.
        /// </param>
        /// <param name="suspendedStatusCode">
        /// HTTP status the destination returned when the action was suspended.
        /// </param>
        /// <param name="updatedAt">
        /// When the action was last changed.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AlertsAlertAction(
            string config,
            global::LangSmith.AlertsAlertActionTarget target,
            string? alertRuleId,
            string? createdAt,
            string? id,
            bool? isSuspended,
            string? suspendedAt,
            string? suspendedReason,
            int? suspendedStatusCode,
            string? updatedAt)
        {
            this.AlertRuleId = alertRuleId;
            this.Config = config ?? throw new global::System.ArgumentNullException(nameof(config));
            this.CreatedAt = createdAt;
            this.Id = id;
            this.IsSuspended = isSuspended;
            this.SuspendedAt = suspendedAt;
            this.SuspendedReason = suspendedReason;
            this.SuspendedStatusCode = suspendedStatusCode;
            this.Target = target;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertsAlertAction" /> class.
        /// </summary>
        public AlertsAlertAction()
        {
        }

    }
}