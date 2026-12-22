
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Where the notification goes: slack, webhook, pagerduty or dynatrace.
    /// </summary>
    public enum AlertsAlertActionTarget
    {
        /// <summary>
        /// slack, webhook, pagerduty or dynatrace.
        /// </summary>
        Dynatrace,
        /// <summary>
        /// slack, webhook, pagerduty or dynatrace.
        /// </summary>
        Pagerduty,
        /// <summary>
        /// slack, webhook, pagerduty or dynatrace.
        /// </summary>
        Slack,
        /// <summary>
        /// slack, webhook, pagerduty or dynatrace.
        /// </summary>
        Webhook,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AlertsAlertActionTargetExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AlertsAlertActionTarget value)
        {
            return value switch
            {
                AlertsAlertActionTarget.Dynatrace => "dynatrace",
                AlertsAlertActionTarget.Pagerduty => "pagerduty",
                AlertsAlertActionTarget.Slack => "slack",
                AlertsAlertActionTarget.Webhook => "webhook",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AlertsAlertActionTarget? ToEnum(string value)
        {
            return value switch
            {
                "dynatrace" => AlertsAlertActionTarget.Dynatrace,
                "pagerduty" => AlertsAlertActionTarget.Pagerduty,
                "slack" => AlertsAlertActionTarget.Slack,
                "webhook" => AlertsAlertActionTarget.Webhook,
                _ => null,
            };
        }
    }
}