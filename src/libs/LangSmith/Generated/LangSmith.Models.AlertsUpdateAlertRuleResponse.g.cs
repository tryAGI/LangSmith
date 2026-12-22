
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AlertsUpdateAlertRuleResponse
    {
        /// <summary>
        /// Notifications the rule sends when it fires.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("actions")]
        public global::System.Collections.Generic.IList<global::LangSmith.AlertsAlertAction>? Actions { get; set; }

        /// <summary>
        /// Always "alert rule updated". Deprecated: read rule and actions instead.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public string? Message { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rule")]
        public global::LangSmith.AlertsAlertRule? Rule { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertsUpdateAlertRuleResponse" /> class.
        /// </summary>
        /// <param name="actions">
        /// Notifications the rule sends when it fires.
        /// </param>
        /// <param name="rule"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AlertsUpdateAlertRuleResponse(
            global::System.Collections.Generic.IList<global::LangSmith.AlertsAlertAction>? actions,
            global::LangSmith.AlertsAlertRule? rule)
        {
            this.Actions = actions;
            this.Rule = rule;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertsUpdateAlertRuleResponse" /> class.
        /// </summary>
        public AlertsUpdateAlertRuleResponse()
        {
        }

    }
}