
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum ListingBulkExportDestinationDestinationType
    {
        /// <summary>
        ///
        /// </summary>
        S3,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListingBulkExportDestinationDestinationTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListingBulkExportDestinationDestinationType value)
        {
            return value switch
            {
                ListingBulkExportDestinationDestinationType.S3 => "s3",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListingBulkExportDestinationDestinationType? ToEnum(string value)
        {
            return value switch
            {
                "s3" => ListingBulkExportDestinationDestinationType.S3,
                _ => null,
            };
        }
    }
}