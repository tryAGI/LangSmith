
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Whether the rule is active or muted. A muted rule is evaluated but sends no notifications.
    /// </summary>
    public enum AlertsAlertRuleStatus
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Muted,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AlertsAlertRuleStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AlertsAlertRuleStatus value)
        {
            return value switch
            {
                AlertsAlertRuleStatus.Active => "active",
                AlertsAlertRuleStatus.Muted => "muted",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AlertsAlertRuleStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => AlertsAlertRuleStatus.Active,
                "muted" => AlertsAlertRuleStatus.Muted,
                _ => null,
            };
        }
    }
}