
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AlertsAlertActionBase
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
        /// ID of the action. On update, resend an existing action's ID to keep it; actions without an ID are created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// Where the notification goes: slack, webhook, pagerduty or dynatrace.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("target")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AlertsAlertActionBaseTargetJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.AlertsAlertActionBaseTarget Target { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertsAlertActionBase" /> class.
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
        /// <param name="id">
        /// ID of the action. On update, resend an existing action's ID to keep it; actions without an ID are created.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AlertsAlertActionBase(
            string config,
            global::LangSmith.AlertsAlertActionBaseTarget target,
            string? alertRuleId,
            string? id)
        {
            this.AlertRuleId = alertRuleId;
            this.Config = config ?? throw new global::System.ArgumentNullException(nameof(config));
            this.Id = id;
            this.Target = target;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertsAlertActionBase" /> class.
        /// </summary>
        public AlertsAlertActionBase()
        {
        }

    }
}