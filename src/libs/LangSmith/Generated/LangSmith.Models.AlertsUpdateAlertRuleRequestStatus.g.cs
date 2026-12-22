
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Set to muted or active to mute or unmute the rule without changing it or its actions.
    /// </summary>
    public enum AlertsUpdateAlertRuleRequestStatus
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
    public static class AlertsUpdateAlertRuleRequestStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AlertsUpdateAlertRuleRequestStatus value)
        {
            return value switch
            {
                AlertsUpdateAlertRuleRequestStatus.Active => "active",
                AlertsUpdateAlertRuleRequestStatus.Muted => "muted",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AlertsUpdateAlertRuleRequestStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => AlertsUpdateAlertRuleRequestStatus.Active,
                "muted" => AlertsUpdateAlertRuleRequestStatus.Muted,
                _ => null,
            };
        }
    }
}