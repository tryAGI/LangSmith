
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum ListingRunMetadataExecutionBackend
    {
        /// <summary>
        ///
        /// </summary>
        Clickhouse,
        /// <summary>
        ///
        /// </summary>
        Smithdb,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListingRunMetadataExecutionBackendExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListingRunMetadataExecutionBackend value)
        {
            return value switch
            {
                ListingRunMetadataExecutionBackend.Clickhouse => "clickhouse",
                ListingRunMetadataExecutionBackend.Smithdb => "smithdb",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListingRunMetadataExecutionBackend? ToEnum(string value)
        {
            return value switch
            {
                "clickhouse" => ListingRunMetadataExecutionBackend.Clickhouse,
                "smithdb" => ListingRunMetadataExecutionBackend.Smithdb,
                _ => null,
            };
        }
    }
}