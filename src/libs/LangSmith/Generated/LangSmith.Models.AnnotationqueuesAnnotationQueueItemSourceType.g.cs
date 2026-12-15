
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum AnnotationqueuesAnnotationQueueItemSourceType
    {
        /// <summary>
        ///
        /// </summary>
        AnnotationQueueItemSourceAPI,
        /// <summary>
        ///
        /// </summary>
        AnnotationQueueItemSourceBulkAdd,
        /// <summary>
        ///
        /// </summary>
        AnnotationQueueItemSourceFlagIssue,
        /// <summary>
        ///
        /// </summary>
        AnnotationQueueItemSourceRule,
        /// <summary>
        ///
        /// </summary>
        AnnotationQueueItemSourceUI,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AnnotationqueuesAnnotationQueueItemSourceTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AnnotationqueuesAnnotationQueueItemSourceType value)
        {
            return value switch
            {
                AnnotationqueuesAnnotationQueueItemSourceType.AnnotationQueueItemSourceAPI => "API",
                AnnotationqueuesAnnotationQueueItemSourceType.AnnotationQueueItemSourceBulkAdd => "BULK_ADD",
                AnnotationqueuesAnnotationQueueItemSourceType.AnnotationQueueItemSourceFlagIssue => "FLAG_ISSUE",
                AnnotationqueuesAnnotationQueueItemSourceType.AnnotationQueueItemSourceRule => "RULE",
                AnnotationqueuesAnnotationQueueItemSourceType.AnnotationQueueItemSourceUI => "UI",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AnnotationqueuesAnnotationQueueItemSourceType? ToEnum(string value)
        {
            return value switch
            {
                "API" => AnnotationqueuesAnnotationQueueItemSourceType.AnnotationQueueItemSourceAPI,
                "BULK_ADD" => AnnotationqueuesAnnotationQueueItemSourceType.AnnotationQueueItemSourceBulkAdd,
                "FLAG_ISSUE" => AnnotationqueuesAnnotationQueueItemSourceType.AnnotationQueueItemSourceFlagIssue,
                "RULE" => AnnotationqueuesAnnotationQueueItemSourceType.AnnotationQueueItemSourceRule,
                "UI" => AnnotationqueuesAnnotationQueueItemSourceType.AnnotationQueueItemSourceUI,
                _ => null,
            };
        }
    }
}