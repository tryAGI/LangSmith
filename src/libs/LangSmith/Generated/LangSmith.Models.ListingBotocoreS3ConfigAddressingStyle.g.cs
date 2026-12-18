
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum ListingBotocoreS3ConfigAddressingStyle
    {
        /// <summary>
        ///
        /// </summary>
        Auto,
        /// <summary>
        ///
        /// </summary>
        Path,
        /// <summary>
        ///
        /// </summary>
        Virtual,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListingBotocoreS3ConfigAddressingStyleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListingBotocoreS3ConfigAddressingStyle value)
        {
            return value switch
            {
                ListingBotocoreS3ConfigAddressingStyle.Auto => "auto",
                ListingBotocoreS3ConfigAddressingStyle.Path => "path",
                ListingBotocoreS3ConfigAddressingStyle.Virtual => "virtual",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListingBotocoreS3ConfigAddressingStyle? ToEnum(string value)
        {
            return value switch
            {
                "auto" => ListingBotocoreS3ConfigAddressingStyle.Auto,
                "path" => ListingBotocoreS3ConfigAddressingStyle.Path,
                "virtual" => ListingBotocoreS3ConfigAddressingStyle.Virtual,
                _ => null,
            };
        }
    }
}