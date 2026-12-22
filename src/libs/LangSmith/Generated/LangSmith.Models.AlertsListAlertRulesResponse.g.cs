
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AlertsListAlertRulesResponse
    {
        /// <summary>
        /// Alert rules on this page, newest first, each with its actions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::LangSmith.AlertsAlertRuleResponse> Items { get; set; }

        /// <summary>
        /// The cursor for the next page, or null after the last page.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_cursor")]
        public string? NextCursor { get; set; }

        /// <summary>
        /// The same rules as items. Deprecated: use items.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_alert_rules")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public global::System.Collections.Generic.IList<global::LangSmith.AlertsAlertRuleResponse>? SessionAlertRules { get; set; }

        /// <summary>
        /// Number of rules matching the filters across all pages. Deprecated: page with next_cursor instead.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public int? Total { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertsListAlertRulesResponse" /> class.
        /// </summary>
        /// <param name="items">
        /// Alert rules on this page, newest first, each with its actions.
        /// </param>
        /// <param name="nextCursor">
        /// The cursor for the next page, or null after the last page.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AlertsListAlertRulesResponse(
            global::System.Collections.Generic.IList<global::LangSmith.AlertsAlertRuleResponse> items,
            string? nextCursor)
        {
            this.Items = items ?? throw new global::System.ArgumentNullException(nameof(items));
            this.NextCursor = nextCursor;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertsListAlertRulesResponse" /> class.
        /// </summary>
        public AlertsListAlertRulesResponse()
        {
        }

    }
}