
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Comparison with the threshold: gte, lte, gt or lt.
    /// </summary>
    public enum AlertsAlertRuleOperator
    {
        /// <summary>
        /// gte, lte, gt or lt.
        /// </summary>
        Gt,
        /// <summary>
        /// gte, lte, gt or lt.
        /// </summary>
        Gte,
        /// <summary>
        /// gte, lte, gt or lt.
        /// </summary>
        Lt,
        /// <summary>
        /// gte, lte, gt or lt.
        /// </summary>
        Lte,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AlertsAlertRuleOperatorExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AlertsAlertRuleOperator value)
        {
            return value switch
            {
                AlertsAlertRuleOperator.Gt => "gt",
                AlertsAlertRuleOperator.Gte => "gte",
                AlertsAlertRuleOperator.Lt => "lt",
                AlertsAlertRuleOperator.Lte => "lte",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AlertsAlertRuleOperator? ToEnum(string value)
        {
            return value switch
            {
                "gt" => AlertsAlertRuleOperator.Gt,
                "gte" => AlertsAlertRuleOperator.Gte,
                "lt" => AlertsAlertRuleOperator.Lt,
                "lte" => AlertsAlertRuleOperator.Lte,
                _ => null,
            };
        }
    }
}