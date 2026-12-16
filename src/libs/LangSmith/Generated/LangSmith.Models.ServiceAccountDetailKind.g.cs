
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum ServiceAccountDetailKind
    {
        /// <summary>
        ///
        /// </summary>
        Service,
        /// <summary>
        ///
        /// </summary>
        Tracing,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ServiceAccountDetailKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ServiceAccountDetailKind value)
        {
            return value switch
            {
                ServiceAccountDetailKind.Service => "SERVICE",
                ServiceAccountDetailKind.Tracing => "TRACING",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ServiceAccountDetailKind? ToEnum(string value)
        {
            return value switch
            {
                "SERVICE" => ServiceAccountDetailKind.Service,
                "TRACING" => ServiceAccountDetailKind.Tracing,
                _ => null,
            };
        }
    }
}