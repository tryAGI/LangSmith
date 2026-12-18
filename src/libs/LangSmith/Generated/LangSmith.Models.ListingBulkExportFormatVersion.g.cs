
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum ListingBulkExportFormatVersion
    {
        /// <summary>
        ///
        /// </summary>
        V1,
        /// <summary>
        ///
        /// </summary>
        V2Beta,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListingBulkExportFormatVersionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListingBulkExportFormatVersion value)
        {
            return value switch
            {
                ListingBulkExportFormatVersion.V1 => "v1",
                ListingBulkExportFormatVersion.V2Beta => "v2_beta",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListingBulkExportFormatVersion? ToEnum(string value)
        {
            return value switch
            {
                "v1" => ListingBulkExportFormatVersion.V1,
                "v2_beta" => ListingBulkExportFormatVersion.V2Beta,
                _ => null,
            };
        }
    }
}