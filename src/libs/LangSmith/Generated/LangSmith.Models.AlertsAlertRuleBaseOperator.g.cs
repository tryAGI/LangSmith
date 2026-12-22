
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Comparison with the threshold: gte, lte, gt or lt.
    /// </summary>
    public enum AlertsAlertRuleBaseOperator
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
    public static class AlertsAlertRuleBaseOperatorExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AlertsAlertRuleBaseOperator value)
        {
            return value switch
            {
                AlertsAlertRuleBaseOperator.Gt => "gt",
                AlertsAlertRuleBaseOperator.Gte => "gte",
                AlertsAlertRuleBaseOperator.Lt => "lt",
                AlertsAlertRuleBaseOperator.Lte => "lte",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AlertsAlertRuleBaseOperator? ToEnum(string value)
        {
            return value switch
            {
                "gt" => AlertsAlertRuleBaseOperator.Gt,
                "gte" => AlertsAlertRuleBaseOperator.Gte,
                "lt" => AlertsAlertRuleBaseOperator.Lt,
                "lte" => AlertsAlertRuleBaseOperator.Lte,
                _ => null,
            };
        }
    }
}