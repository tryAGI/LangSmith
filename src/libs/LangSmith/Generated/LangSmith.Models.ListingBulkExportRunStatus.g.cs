
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum ListingBulkExportRunStatus
    {
        /// <summary>
        ///
        /// </summary>
        Cancelled,
        /// <summary>
        ///
        /// </summary>
        Completed,
        /// <summary>
        ///
        /// </summary>
        Created,
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        Running,
        /// <summary>
        ///
        /// </summary>
        TimedOut,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListingBulkExportRunStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListingBulkExportRunStatus value)
        {
            return value switch
            {
                ListingBulkExportRunStatus.Cancelled => "Cancelled",
                ListingBulkExportRunStatus.Completed => "Completed",
                ListingBulkExportRunStatus.Created => "Created",
                ListingBulkExportRunStatus.Failed => "Failed",
                ListingBulkExportRunStatus.Running => "Running",
                ListingBulkExportRunStatus.TimedOut => "TimedOut",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListingBulkExportRunStatus? ToEnum(string value)
        {
            return value switch
            {
                "Cancelled" => ListingBulkExportRunStatus.Cancelled,
                "Completed" => ListingBulkExportRunStatus.Completed,
                "Created" => ListingBulkExportRunStatus.Created,
                "Failed" => ListingBulkExportRunStatus.Failed,
                "Running" => ListingBulkExportRunStatus.Running,
                "TimedOut" => ListingBulkExportRunStatus.TimedOut,
                _ => null,
            };
        }
    }
}