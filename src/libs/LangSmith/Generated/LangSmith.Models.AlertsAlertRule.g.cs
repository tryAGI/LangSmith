
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AlertsAlertRule
    {
        /// <summary>
        /// How runs in the window are combined: avg (run_latency, feedback_score), sum (counts), or pct (counts as a percentage of the runs matching denominator_filter).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aggregation")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AlertsAlertRuleAggregationJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.AlertsAlertRuleAggregation Aggregation { get; set; }

        /// <summary>
        /// Metric to watch: run_count (matching runs), error_count (matching runs with status error), run_latency (seconds), feedback_score (score of the feedback key named in filter), or total_cost (cost of every LLM run in the project; filter is ignored). latency is a legacy value that is never evaluated; use run_latency.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attribute")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AlertsAlertRuleAttributeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.AlertsAlertRuleAttribute Attribute { get; set; }

        /// <summary>
        /// Status of the history backfill for this rule. A completed backfill may still leave the rule waiting for history.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("backfill_status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AlertsAlertRuleBackfillStatusJsonConverter))]
        public global::LangSmith.AlertsAlertRuleBackfillStatus? BackfillStatus { get; set; }

        /// <summary>
        /// When the rule was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public string? CreatedAt { get; set; }

        /// <summary>
        /// For pct aggregation, the filter for the runs the metric is divided by, for example eq(is_root, true). Not scoped to errors.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("denominator_filter")]
        public string? DenominatorFilter { get; set; }

        /// <summary>
        /// Description of the alert rule. Required. Slack notifications show it below the metric details.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Description { get; set; }

        /// <summary>
        /// Run filter in LangSmith filter syntax, for example eq(is_root, true). error_count rules always add status error to it. For feedback_score, name the key with eq(feedback_key, "correctness"). Empty matches every run in the project.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filter")]
        public string? Filter { get; set; }

        /// <summary>
        /// First scheduled time at which a change rule has enough history to evaluate.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("history_ready_at")]
        public string? HistoryReadyAt { get; set; }

        /// <summary>
        /// When the rule began collecting the data it is evaluated on. Edits that<br/>
        /// change what is counted move it forward.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("history_started_at")]
        public string? HistoryStartedAt { get; set; }

        /// <summary>
        /// ID of the alert rule. Ignored on create. On update it must match the alert_rule_id in the path.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// When a timed mute ends. Absent for an indefinite mute or an active rule.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("muted_until")]
        public string? MutedUntil { get; set; }

        /// <summary>
        /// Name of the alert rule, shown in notifications.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Comparison with the threshold: gte, lte, gt or lt.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("operator")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AlertsAlertRuleOperatorJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.AlertsAlertRuleOperator Operator { get; set; }

        /// <summary>
        /// ID of the tracing project the rule watches.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_id")]
        public string? SessionId { get; set; }

        /// <summary>
        /// Name of the tracing project the rule watches.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_name")]
        public string? SessionName { get; set; }

        /// <summary>
        /// Whether the rule is active or muted. A muted rule is evaluated but sends no notifications.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AlertsAlertRuleStatusJsonConverter))]
        public global::LangSmith.AlertsAlertRuleStatus? Status { get; set; }

        /// <summary>
        /// Value the aggregated metric is compared with. Required for threshold rules.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("threshold")]
        public double? Threshold { get; set; }

        /// <summary>
        /// For change rules, the ratio of the current window to the baseline window that fires the rule. Must be greater than 0.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("threshold_multiplier")]
        public double? ThresholdMultiplier { get; set; }

        /// <summary>
        /// For change rules, how many minutes earlier the baseline window ends, from 1 to 10080. A change rule fires only after it has collected data for window_minutes plus this value.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("threshold_window_minutes")]
        public int? ThresholdWindowMinutes { get; set; }

        /// <summary>
        /// Type of rule: threshold fires when the metric crosses threshold; change fires when the metric moves by threshold_multiplier compared with an earlier window.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AlertsAlertRuleTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.AlertsAlertRuleType Type { get; set; }

        /// <summary>
        /// When the rule was last changed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        public string? UpdatedAt { get; set; }

        /// <summary>
        /// Length of the evaluation window in minutes: 1 to 60 for threshold rules. For change rules, 1 to 1440, or 10080 when threshold_window_minutes is also 10080.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("window_minutes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int WindowMinutes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertsAlertRule" /> class.
        /// </summary>
        /// <param name="aggregation">
        /// How runs in the window are combined: avg (run_latency, feedback_score), sum (counts), or pct (counts as a percentage of the runs matching denominator_filter).
        /// </param>
        /// <param name="attribute">
        /// Metric to watch: run_count (matching runs), error_count (matching runs with status error), run_latency (seconds), feedback_score (score of the feedback key named in filter), or total_cost (cost of every LLM run in the project; filter is ignored). latency is a legacy value that is never evaluated; use run_latency.
        /// </param>
        /// <param name="description">
        /// Description of the alert rule. Required. Slack notifications show it below the metric details.
        /// </param>
        /// <param name="name">
        /// Name of the alert rule, shown in notifications.
        /// </param>
        /// <param name="operator">
        /// Comparison with the threshold: gte, lte, gt or lt.
        /// </param>
        /// <param name="type">
        /// Type of rule: threshold fires when the metric crosses threshold; change fires when the metric moves by threshold_multiplier compared with an earlier window.
        /// </param>
        /// <param name="windowMinutes">
        /// Length of the evaluation window in minutes: 1 to 60 for threshold rules. For change rules, 1 to 1440, or 10080 when threshold_window_minutes is also 10080.
        /// </param>
        /// <param name="backfillStatus">
        /// Status of the history backfill for this rule. A completed backfill may still leave the rule waiting for history.
        /// </param>
        /// <param name="createdAt">
        /// When the rule was created.
        /// </param>
        /// <param name="denominatorFilter">
        /// For pct aggregation, the filter for the runs the metric is divided by, for example eq(is_root, true). Not scoped to errors.
        /// </param>
        /// <param name="filter">
        /// Run filter in LangSmith filter syntax, for example eq(is_root, true). error_count rules always add status error to it. For feedback_score, name the key with eq(feedback_key, "correctness"). Empty matches every run in the project.
        /// </param>
        /// <param name="historyReadyAt">
        /// First scheduled time at which a change rule has enough history to evaluate.
        /// </param>
        /// <param name="historyStartedAt">
        /// When the rule began collecting the data it is evaluated on. Edits that<br/>
        /// change what is counted move it forward.
        /// </param>
        /// <param name="id">
        /// ID of the alert rule. Ignored on create. On update it must match the alert_rule_id in the path.
        /// </param>
        /// <param name="mutedUntil">
        /// When a timed mute ends. Absent for an indefinite mute or an active rule.
        /// </param>
        /// <param name="sessionId">
        /// ID of the tracing project the rule watches.
        /// </param>
        /// <param name="sessionName">
        /// Name of the tracing project the rule watches.
        /// </param>
        /// <param name="status">
        /// Whether the rule is active or muted. A muted rule is evaluated but sends no notifications.
        /// </param>
        /// <param name="threshold">
        /// Value the aggregated metric is compared with. Required for threshold rules.
        /// </param>
        /// <param name="thresholdMultiplier">
        /// For change rules, the ratio of the current window to the baseline window that fires the rule. Must be greater than 0.
        /// </param>
        /// <param name="thresholdWindowMinutes">
        /// For change rules, how many minutes earlier the baseline window ends, from 1 to 10080. A change rule fires only after it has collected data for window_minutes plus this value.
        /// </param>
        /// <param name="updatedAt">
        /// When the rule was last changed.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AlertsAlertRule(
            global::LangSmith.AlertsAlertRuleAggregation aggregation,
            global::LangSmith.AlertsAlertRuleAttribute attribute,
            string description,
            string name,
            global::LangSmith.AlertsAlertRuleOperator @operator,
            global::LangSmith.AlertsAlertRuleType type,
            int windowMinutes,
            global::LangSmith.AlertsAlertRuleBackfillStatus? backfillStatus,
            string? createdAt,
            string? denominatorFilter,
            string? filter,
            string? historyReadyAt,
            string? historyStartedAt,
            string? id,
            string? mutedUntil,
            string? sessionId,
            string? sessionName,
            global::LangSmith.AlertsAlertRuleStatus? status,
            double? threshold,
            double? thresholdMultiplier,
            int? thresholdWindowMinutes,
            string? updatedAt)
        {
            this.Aggregation = aggregation;
            this.Attribute = attribute;
            this.BackfillStatus = backfillStatus;
            this.CreatedAt = createdAt;
            this.DenominatorFilter = denominatorFilter;
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.Filter = filter;
            this.HistoryReadyAt = historyReadyAt;
            this.HistoryStartedAt = historyStartedAt;
            this.Id = id;
            this.MutedUntil = mutedUntil;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Operator = @operator;
            this.SessionId = sessionId;
            this.SessionName = sessionName;
            this.Status = status;
            this.Threshold = threshold;
            this.ThresholdMultiplier = thresholdMultiplier;
            this.ThresholdWindowMinutes = thresholdWindowMinutes;
            this.Type = type;
            this.UpdatedAt = updatedAt;
            this.WindowMinutes = windowMinutes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertsAlertRule" /> class.
        /// </summary>
        public AlertsAlertRule()
        {
        }

    }
}