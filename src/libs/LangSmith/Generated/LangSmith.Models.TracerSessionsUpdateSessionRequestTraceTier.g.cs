
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Retention tier for new traces: LONG_LIVED or SHORT_LIVED. Changing it requires the permission to increase or decrease the project's trace tier.
    /// </summary>
    public enum TracerSessionsUpdateSessionRequestTraceTier
    {
        /// <summary>
        /// LONG_LIVED or SHORT_LIVED. Changing it requires the permission to increase or decrease the project's trace tier.
        /// </summary>
        LongLived,
        /// <summary>
        /// LONG_LIVED or SHORT_LIVED. Changing it requires the permission to increase or decrease the project's trace tier.
        /// </summary>
        ShortLived,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TracerSessionsUpdateSessionRequestTraceTierExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TracerSessionsUpdateSessionRequestTraceTier value)
        {
            return value switch
            {
                TracerSessionsUpdateSessionRequestTraceTier.LongLived => "LONG_LIVED",
                TracerSessionsUpdateSessionRequestTraceTier.ShortLived => "SHORT_LIVED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TracerSessionsUpdateSessionRequestTraceTier? ToEnum(string value)
        {
            return value switch
            {
                "LONG_LIVED" => TracerSessionsUpdateSessionRequestTraceTier.LongLived,
                "SHORT_LIVED" => TracerSessionsUpdateSessionRequestTraceTier.ShortLived,
                _ => null,
            };
        }
    }
}