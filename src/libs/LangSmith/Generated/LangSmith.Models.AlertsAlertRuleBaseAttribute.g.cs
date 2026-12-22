
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Metric to watch: run_count (matching runs), error_count (matching runs with status error), run_latency (seconds), feedback_score (score of the feedback key named in filter), or total_cost (cost of every LLM run in the project; filter is ignored). latency is a legacy value that is never evaluated; use run_latency.
    /// </summary>
    public enum AlertsAlertRuleBaseAttribute
    {
        /// <summary>
        /// run_count (matching runs), error_count (matching runs with status error), run_latency (seconds), feedback_score (score of the feedback key named in filter), or total_cost (cost of every LLM run in the project; filter is ignored). latency is a legacy value that is never evaluated; use run_latency.
        /// </summary>
        ErrorCount,
        /// <summary>
        /// run_count (matching runs), error_count (matching runs with status error), run_latency (seconds), feedback_score (score of the feedback key named in filter), or total_cost (cost of every LLM run in the project; filter is ignored). latency is a legacy value that is never evaluated; use run_latency.
        /// </summary>
        FeedbackScore,
        /// <summary>
        /// run_count (matching runs), error_count (matching runs with status error), run_latency (seconds), feedback_score (score of the feedback key named in filter), or total_cost (cost of every LLM run in the project; filter is ignored). latency is a legacy value that is never evaluated; use run_latency.
        /// </summary>
        Latency,
        /// <summary>
        /// run_count (matching runs), error_count (matching runs with status error), run_latency (seconds), feedback_score (score of the feedback key named in filter), or total_cost (cost of every LLM run in the project; filter is ignored). latency is a legacy value that is never evaluated; use run_latency.
        /// </summary>
        RunCount,
        /// <summary>
        /// run_count (matching runs), error_count (matching runs with status error), run_latency (seconds), feedback_score (score of the feedback key named in filter), or total_cost (cost of every LLM run in the project; filter is ignored). latency is a legacy value that is never evaluated; use run_latency.
        /// </summary>
        RunLatency,
        /// <summary>
        /// run_count (matching runs), error_count (matching runs with status error), run_latency (seconds), feedback_score (score of the feedback key named in filter), or total_cost (cost of every LLM run in the project; filter is ignored). latency is a legacy value that is never evaluated; use run_latency.
        /// </summary>
        TotalCost,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AlertsAlertRuleBaseAttributeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AlertsAlertRuleBaseAttribute value)
        {
            return value switch
            {
                AlertsAlertRuleBaseAttribute.ErrorCount => "error_count",
                AlertsAlertRuleBaseAttribute.FeedbackScore => "feedback_score",
                AlertsAlertRuleBaseAttribute.Latency => "latency",
                AlertsAlertRuleBaseAttribute.RunCount => "run_count",
                AlertsAlertRuleBaseAttribute.RunLatency => "run_latency",
                AlertsAlertRuleBaseAttribute.TotalCost => "total_cost",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AlertsAlertRuleBaseAttribute? ToEnum(string value)
        {
            return value switch
            {
                "error_count" => AlertsAlertRuleBaseAttribute.ErrorCount,
                "feedback_score" => AlertsAlertRuleBaseAttribute.FeedbackScore,
                "latency" => AlertsAlertRuleBaseAttribute.Latency,
                "run_count" => AlertsAlertRuleBaseAttribute.RunCount,
                "run_latency" => AlertsAlertRuleBaseAttribute.RunLatency,
                "total_cost" => AlertsAlertRuleBaseAttribute.TotalCost,
                _ => null,
            };
        }
    }
}