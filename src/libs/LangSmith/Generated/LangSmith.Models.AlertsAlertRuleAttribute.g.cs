
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Metric to watch: run_count (matching runs), error_count (matching runs with status error), run_latency (seconds), feedback_score (score of the feedback key named in filter), or total_cost (cost of every LLM run in the project; filter is ignored). latency is a legacy value that is never evaluated; use run_latency.
    /// </summary>
    public enum AlertsAlertRuleAttribute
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
    public static class AlertsAlertRuleAttributeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AlertsAlertRuleAttribute value)
        {
            return value switch
            {
                AlertsAlertRuleAttribute.ErrorCount => "error_count",
                AlertsAlertRuleAttribute.FeedbackScore => "feedback_score",
                AlertsAlertRuleAttribute.Latency => "latency",
                AlertsAlertRuleAttribute.RunCount => "run_count",
                AlertsAlertRuleAttribute.RunLatency => "run_latency",
                AlertsAlertRuleAttribute.TotalCost => "total_cost",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AlertsAlertRuleAttribute? ToEnum(string value)
        {
            return value switch
            {
                "error_count" => AlertsAlertRuleAttribute.ErrorCount,
                "feedback_score" => AlertsAlertRuleAttribute.FeedbackScore,
                "latency" => AlertsAlertRuleAttribute.Latency,
                "run_count" => AlertsAlertRuleAttribute.RunCount,
                "run_latency" => AlertsAlertRuleAttribute.RunLatency,
                "total_cost" => AlertsAlertRuleAttribute.TotalCost,
                _ => null,
            };
        }
    }
}