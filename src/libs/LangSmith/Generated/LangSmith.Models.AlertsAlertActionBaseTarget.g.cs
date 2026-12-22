
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Where the notification goes: slack, webhook, pagerduty or dynatrace.
    /// </summary>
    public enum AlertsAlertActionBaseTarget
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
    public static class AlertsAlertActionBaseTargetExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AlertsAlertActionBaseTarget value)
        {
            return value switch
            {
                AlertsAlertActionBaseTarget.Dynatrace => "dynatrace",
                AlertsAlertActionBaseTarget.Pagerduty => "pagerduty",
                AlertsAlertActionBaseTarget.Slack => "slack",
                AlertsAlertActionBaseTarget.Webhook => "webhook",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AlertsAlertActionBaseTarget? ToEnum(string value)
        {
            return value switch
            {
                "dynatrace" => AlertsAlertActionBaseTarget.Dynatrace,
                "pagerduty" => AlertsAlertActionBaseTarget.Pagerduty,
                "slack" => AlertsAlertActionBaseTarget.Slack,
                "webhook" => AlertsAlertActionBaseTarget.Webhook,
                _ => null,
            };
        }
    }
}