
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AlertsUpdateAlertRuleRequest
    {
        /// <summary>
        /// The rule's actions. Replaces every current action; resend an action with its ID to keep it. At least one. Required unless the request only sets status.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("actions")]
        public global::System.Collections.Generic.IList<global::LangSmith.AlertsAlertActionBase>? Actions { get; set; }

        /// <summary>
        /// For a timed mute, when the mute ends. Must be in the future; omit for an indefinite mute.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("muted_until")]
        public string? MutedUntil { get; set; }

        /// <summary>
        /// The full rule. Required unless the request only sets status.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rule")]
        public global::LangSmith.AlertsAlertRuleBase? Rule { get; set; }

        /// <summary>
        /// Set to muted or active to mute or unmute the rule without changing it or its actions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AlertsUpdateAlertRuleRequestStatusJsonConverter))]
        public global::LangSmith.AlertsUpdateAlertRuleRequestStatus? Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertsUpdateAlertRuleRequest" /> class.
        /// </summary>
        /// <param name="actions">
        /// The rule's actions. Replaces every current action; resend an action with its ID to keep it. At least one. Required unless the request only sets status.
        /// </param>
        /// <param name="mutedUntil">
        /// For a timed mute, when the mute ends. Must be in the future; omit for an indefinite mute.
        /// </param>
        /// <param name="rule">
        /// The full rule. Required unless the request only sets status.
        /// </param>
        /// <param name="status">
        /// Set to muted or active to mute or unmute the rule without changing it or its actions.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AlertsUpdateAlertRuleRequest(
            global::System.Collections.Generic.IList<global::LangSmith.AlertsAlertActionBase>? actions,
            string? mutedUntil,
            global::LangSmith.AlertsAlertRuleBase? rule,
            global::LangSmith.AlertsUpdateAlertRuleRequestStatus? status)
        {
            this.Actions = actions;
            this.MutedUntil = mutedUntil;
            this.Rule = rule;
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertsUpdateAlertRuleRequest" /> class.
        /// </summary>
        public AlertsUpdateAlertRuleRequest()
        {
        }

    }
}