
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum AnnotationqueuesAnnotationQueueItemPlacementResponseSection
    {
        /// <summary>
        ///
        /// </summary>
        Archived,
        /// <summary>
        ///
        /// </summary>
        NeedsMyReview,
        /// <summary>
        ///
        /// </summary>
        NeedsOthersReview,
        /// <summary>
        ///
        /// </summary>
        WaitingOnOthers,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AnnotationqueuesAnnotationQueueItemPlacementResponseSectionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AnnotationqueuesAnnotationQueueItemPlacementResponseSection value)
        {
            return value switch
            {
                AnnotationqueuesAnnotationQueueItemPlacementResponseSection.Archived => "archived",
                AnnotationqueuesAnnotationQueueItemPlacementResponseSection.NeedsMyReview => "needs_my_review",
                AnnotationqueuesAnnotationQueueItemPlacementResponseSection.NeedsOthersReview => "needs_others_review",
                AnnotationqueuesAnnotationQueueItemPlacementResponseSection.WaitingOnOthers => "waiting_on_others",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AnnotationqueuesAnnotationQueueItemPlacementResponseSection? ToEnum(string value)
        {
            return value switch
            {
                "archived" => AnnotationqueuesAnnotationQueueItemPlacementResponseSection.Archived,
                "needs_my_review" => AnnotationqueuesAnnotationQueueItemPlacementResponseSection.NeedsMyReview,
                "needs_others_review" => AnnotationqueuesAnnotationQueueItemPlacementResponseSection.NeedsOthersReview,
                "waiting_on_others" => AnnotationqueuesAnnotationQueueItemPlacementResponseSection.WaitingOnOthers,
                _ => null,
            };
        }
    }
}