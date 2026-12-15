
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum GetPlatformGatewayPoliciesPolicyType
    {
        /// <summary>
        ///
        /// </summary>
        DefaultRateLimit,
        /// <summary>
        ///
        /// </summary>
        DefaultSpendCap,
        /// <summary>
        ///
        /// </summary>
        Guard,
        /// <summary>
        ///
        /// </summary>
        ModelFallback,
        /// <summary>
        ///
        /// </summary>
        RateLimit,
        /// <summary>
        ///
        /// </summary>
        RouteConfig,
        /// <summary>
        ///
        /// </summary>
        SpendCap,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetPlatformGatewayPoliciesPolicyTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetPlatformGatewayPoliciesPolicyType value)
        {
            return value switch
            {
                GetPlatformGatewayPoliciesPolicyType.DefaultRateLimit => "default_rate_limit",
                GetPlatformGatewayPoliciesPolicyType.DefaultSpendCap => "default_spend_cap",
                GetPlatformGatewayPoliciesPolicyType.Guard => "guard",
                GetPlatformGatewayPoliciesPolicyType.ModelFallback => "model_fallback",
                GetPlatformGatewayPoliciesPolicyType.RateLimit => "rate_limit",
                GetPlatformGatewayPoliciesPolicyType.RouteConfig => "route_config",
                GetPlatformGatewayPoliciesPolicyType.SpendCap => "spend_cap",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetPlatformGatewayPoliciesPolicyType? ToEnum(string value)
        {
            return value switch
            {
                "default_rate_limit" => GetPlatformGatewayPoliciesPolicyType.DefaultRateLimit,
                "default_spend_cap" => GetPlatformGatewayPoliciesPolicyType.DefaultSpendCap,
                "guard" => GetPlatformGatewayPoliciesPolicyType.Guard,
                "model_fallback" => GetPlatformGatewayPoliciesPolicyType.ModelFallback,
                "rate_limit" => GetPlatformGatewayPoliciesPolicyType.RateLimit,
                "route_config" => GetPlatformGatewayPoliciesPolicyType.RouteConfig,
                "spend_cap" => GetPlatformGatewayPoliciesPolicyType.SpendCap,
                _ => null,
            };
        }
    }
}