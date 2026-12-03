
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum OrganizationDeletionStatus
    {
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        Queued,
        /// <summary>
        ///
        /// </summary>
        Retrying,
        /// <summary>
        ///
        /// </summary>
        Running,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OrganizationDeletionStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OrganizationDeletionStatus value)
        {
            return value switch
            {
                OrganizationDeletionStatus.Failed => "FAILED",
                OrganizationDeletionStatus.Queued => "QUEUED",
                OrganizationDeletionStatus.Retrying => "RETRYING",
                OrganizationDeletionStatus.Running => "RUNNING",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OrganizationDeletionStatus? ToEnum(string value)
        {
            return value switch
            {
                "FAILED" => OrganizationDeletionStatus.Failed,
                "QUEUED" => OrganizationDeletionStatus.Queued,
                "RETRYING" => OrganizationDeletionStatus.Retrying,
                "RUNNING" => OrganizationDeletionStatus.Running,
                _ => null,
            };
        }
    }
}