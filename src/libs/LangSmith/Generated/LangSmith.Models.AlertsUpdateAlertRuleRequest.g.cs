
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AlertsUpdateAlertRuleRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("actions")]
        public global::System.Collections.Generic.IList<global::LangSmith.AlertsAlertActionBase>? Actions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("muted_until")]
        public string? MutedUntil { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rule")]
        public global::LangSmith.AlertsAlertRuleBase? Rule { get; set; }

        /// <summary>
        ///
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
        /// <param name="actions"></param>
        /// <param name="mutedUntil"></param>
        /// <param name="rule"></param>
        /// <param name="status"></param>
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