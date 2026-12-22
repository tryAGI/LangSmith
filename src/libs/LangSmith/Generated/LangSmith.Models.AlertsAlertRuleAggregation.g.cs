
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// How runs in the window are combined: avg (run_latency, feedback_score), sum (counts), or pct (counts as a percentage of the runs matching denominator_filter).
    /// </summary>
    public enum AlertsAlertRuleAggregation
    {
        /// <summary>
        /// avg (run_latency, feedback_score), sum (counts), or pct (counts as a percentage of the runs matching denominator_filter).
        /// </summary>
        Avg,
        /// <summary>
        /// avg (run_latency, feedback_score), sum (counts), or pct (counts as a percentage of the runs matching denominator_filter).
        /// </summary>
        Pct,
        /// <summary>
        /// avg (run_latency, feedback_score), sum (counts), or pct (counts as a percentage of the runs matching denominator_filter).
        /// </summary>
        Sum,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AlertsAlertRuleAggregationExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AlertsAlertRuleAggregation value)
        {
            return value switch
            {
                AlertsAlertRuleAggregation.Avg => "avg",
                AlertsAlertRuleAggregation.Pct => "pct",
                AlertsAlertRuleAggregation.Sum => "sum",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AlertsAlertRuleAggregation? ToEnum(string value)
        {
            return value switch
            {
                "avg" => AlertsAlertRuleAggregation.Avg,
                "pct" => AlertsAlertRuleAggregation.Pct,
                "sum" => AlertsAlertRuleAggregation.Sum,
                _ => null,
            };
        }
    }
}