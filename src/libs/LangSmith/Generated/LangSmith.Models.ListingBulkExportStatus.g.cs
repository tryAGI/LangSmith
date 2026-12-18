
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum ListingBulkExportStatus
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
        IntervalScheduled,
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
    public static class ListingBulkExportStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListingBulkExportStatus value)
        {
            return value switch
            {
                ListingBulkExportStatus.Cancelled => "Cancelled",
                ListingBulkExportStatus.Completed => "Completed",
                ListingBulkExportStatus.Created => "Created",
                ListingBulkExportStatus.Failed => "Failed",
                ListingBulkExportStatus.IntervalScheduled => "IntervalScheduled",
                ListingBulkExportStatus.Running => "Running",
                ListingBulkExportStatus.TimedOut => "TimedOut",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListingBulkExportStatus? ToEnum(string value)
        {
            return value switch
            {
                "Cancelled" => ListingBulkExportStatus.Cancelled,
                "Completed" => ListingBulkExportStatus.Completed,
                "Created" => ListingBulkExportStatus.Created,
                "Failed" => ListingBulkExportStatus.Failed,
                "IntervalScheduled" => ListingBulkExportStatus.IntervalScheduled,
                "Running" => ListingBulkExportStatus.Running,
                "TimedOut" => ListingBulkExportStatus.TimedOut,
                _ => null,
            };
        }
    }
}