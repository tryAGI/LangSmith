
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum ListingBotocoreS3ConfigUsEast1RegionalEndpoint
    {
        /// <summary>
        ///
        /// </summary>
        Legacy,
        /// <summary>
        ///
        /// </summary>
        Regional,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListingBotocoreS3ConfigUsEast1RegionalEndpointExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListingBotocoreS3ConfigUsEast1RegionalEndpoint value)
        {
            return value switch
            {
                ListingBotocoreS3ConfigUsEast1RegionalEndpoint.Legacy => "legacy",
                ListingBotocoreS3ConfigUsEast1RegionalEndpoint.Regional => "regional",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListingBotocoreS3ConfigUsEast1RegionalEndpoint? ToEnum(string value)
        {
            return value switch
            {
                "legacy" => ListingBotocoreS3ConfigUsEast1RegionalEndpoint.Legacy,
                "regional" => ListingBotocoreS3ConfigUsEast1RegionalEndpoint.Regional,
                _ => null,
            };
        }
    }
}