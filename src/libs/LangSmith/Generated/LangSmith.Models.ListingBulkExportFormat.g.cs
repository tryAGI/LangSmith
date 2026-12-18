
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum ListingBulkExportFormat
    {
        /// <summary>
        ///
        /// </summary>
        Parquet,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListingBulkExportFormatExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListingBulkExportFormat value)
        {
            return value switch
            {
                ListingBulkExportFormat.Parquet => "Parquet",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListingBulkExportFormat? ToEnum(string value)
        {
            return value switch
            {
                "Parquet" => ListingBulkExportFormat.Parquet,
                _ => null,
            };
        }
    }
}