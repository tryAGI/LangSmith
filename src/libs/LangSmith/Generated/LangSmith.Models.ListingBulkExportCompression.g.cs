
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum ListingBulkExportCompression
    {
        /// <summary>
        ///
        /// </summary>
        Gzip,
        /// <summary>
        ///
        /// </summary>
        None,
        /// <summary>
        ///
        /// </summary>
        Snappy,
        /// <summary>
        ///
        /// </summary>
        Zstandard,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListingBulkExportCompressionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListingBulkExportCompression value)
        {
            return value switch
            {
                ListingBulkExportCompression.Gzip => "gzip",
                ListingBulkExportCompression.None => "none",
                ListingBulkExportCompression.Snappy => "snappy",
                ListingBulkExportCompression.Zstandard => "zstandard",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListingBulkExportCompression? ToEnum(string value)
        {
            return value switch
            {
                "gzip" => ListingBulkExportCompression.Gzip,
                "none" => ListingBulkExportCompression.None,
                "snappy" => ListingBulkExportCompression.Snappy,
                "zstandard" => ListingBulkExportCompression.Zstandard,
                _ => null,
            };
        }
    }
}