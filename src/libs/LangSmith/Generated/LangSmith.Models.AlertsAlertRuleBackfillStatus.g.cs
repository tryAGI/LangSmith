
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Status of the history backfill for this rule. A completed backfill may still leave the rule waiting for history.
    /// </summary>
    public enum AlertsAlertRuleBackfillStatus
    {
        /// <summary>
        ///
        /// </summary>
        Completed,
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        Pending,
        /// <summary>
        ///
        /// </summary>
        Running,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AlertsAlertRuleBackfillStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AlertsAlertRuleBackfillStatus value)
        {
            return value switch
            {
                AlertsAlertRuleBackfillStatus.Completed => "completed",
                AlertsAlertRuleBackfillStatus.Failed => "failed",
                AlertsAlertRuleBackfillStatus.Pending => "pending",
                AlertsAlertRuleBackfillStatus.Running => "running",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AlertsAlertRuleBackfillStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => AlertsAlertRuleBackfillStatus.Completed,
                "failed" => AlertsAlertRuleBackfillStatus.Failed,
                "pending" => AlertsAlertRuleBackfillStatus.Pending,
                "running" => AlertsAlertRuleBackfillStatus.Running,
                _ => null,
            };
        }
    }
}