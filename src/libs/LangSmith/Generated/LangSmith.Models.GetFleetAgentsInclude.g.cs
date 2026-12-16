
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum GetFleetAgentsInclude
    {
        /// <summary>
        ///
        /// </summary>
        Owner,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetFleetAgentsIncludeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetFleetAgentsInclude value)
        {
            return value switch
            {
                GetFleetAgentsInclude.Owner => "owner",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetFleetAgentsInclude? ToEnum(string value)
        {
            return value switch
            {
                "owner" => GetFleetAgentsInclude.Owner,
                _ => null,
            };
        }
    }
}