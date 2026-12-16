
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum GetFleetAgentsInclude2
    {
        /// <summary>
        /// `owner` (resolve `owner_id` into an `owner` object) and/or `files` (raw file map). Omitted by default. The legacy `include_files=true` boolean is a deprecated alias for `include=files`.
        /// </summary>
        Files,
        /// <summary>
        /// `owner` (resolve `owner_id` into an `owner` object) and/or `files` (raw file map). Omitted by default. The legacy `include_files=true` boolean is a deprecated alias for `include=files`.
        /// </summary>
        Owner,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetFleetAgentsInclude2Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetFleetAgentsInclude2 value)
        {
            return value switch
            {
                GetFleetAgentsInclude2.Files => "files",
                GetFleetAgentsInclude2.Owner => "owner",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetFleetAgentsInclude2? ToEnum(string value)
        {
            return value switch
            {
                "files" => GetFleetAgentsInclude2.Files,
                "owner" => GetFleetAgentsInclude2.Owner,
                _ => null,
            };
        }
    }
}