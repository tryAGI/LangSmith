
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AlertsAlertRuleBase
    {
        /// <summary>
        /// How runs in the window are combined: avg (run_latency, feedback_score), sum (counts), or pct (counts as a percentage of the runs matching denominator_filter).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aggregation")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AlertsAlertRuleBaseAggregationJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.AlertsAlertRuleBaseAggregation Aggregation { get; set; }

        /// <summary>
        /// Metric to watch: run_count (matching runs), error_count (matching runs with status error), run_latency (seconds), feedback_score (score of the feedback key named in filter), or total_cost (cost of every LLM run in the project; filter is ignored). latency is a legacy value that is never evaluated; use run_latency.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attribute")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AlertsAlertRuleBaseAttributeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.AlertsAlertRuleBaseAttribute Attribute { get; set; }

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
        /// ID of the alert rule. Ignored on create. On update it must match the alert_rule_id in the path.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AlertsAlertRuleBaseOperatorJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.AlertsAlertRuleBaseOperator Operator { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AlertsAlertRuleBaseTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.AlertsAlertRuleBaseType Type { get; set; }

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
        /// Initializes a new instance of the <see cref="AlertsAlertRuleBase" /> class.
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
        /// <param name="denominatorFilter">
        /// For pct aggregation, the filter for the runs the metric is divided by, for example eq(is_root, true). Not scoped to errors.
        /// </param>
        /// <param name="filter">
        /// Run filter in LangSmith filter syntax, for example eq(is_root, true). error_count rules always add status error to it. For feedback_score, name the key with eq(feedback_key, "correctness"). Empty matches every run in the project.
        /// </param>
        /// <param name="id">
        /// ID of the alert rule. Ignored on create. On update it must match the alert_rule_id in the path.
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AlertsAlertRuleBase(
            global::LangSmith.AlertsAlertRuleBaseAggregation aggregation,
            global::LangSmith.AlertsAlertRuleBaseAttribute attribute,
            string description,
            string name,
            global::LangSmith.AlertsAlertRuleBaseOperator @operator,
            global::LangSmith.AlertsAlertRuleBaseType type,
            int windowMinutes,
            string? denominatorFilter,
            string? filter,
            string? id,
            double? threshold,
            double? thresholdMultiplier,
            int? thresholdWindowMinutes)
        {
            this.Aggregation = aggregation;
            this.Attribute = attribute;
            this.DenominatorFilter = denominatorFilter;
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.Filter = filter;
            this.Id = id;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Operator = @operator;
            this.Threshold = threshold;
            this.ThresholdMultiplier = thresholdMultiplier;
            this.ThresholdWindowMinutes = thresholdWindowMinutes;
            this.Type = type;
            this.WindowMinutes = windowMinutes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertsAlertRuleBase" /> class.
        /// </summary>
        public AlertsAlertRuleBase()
        {
        }

    }
}