
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum GetPlatformAnnotationQueuesItemsStatus
    {
        /// <summary>
        /// open, waiting_on_others, needs_my_review, needs_others_review, or archived
        /// </summary>
        Archived,
        /// <summary>
        /// open, waiting_on_others, needs_my_review, needs_others_review, or archived
        /// </summary>
        NeedsMyReview,
        /// <summary>
        /// open, waiting_on_others, needs_my_review, needs_others_review, or archived
        /// </summary>
        NeedsOthersReview,
        /// <summary>
        /// open, waiting_on_others, needs_my_review, needs_others_review, or archived
        /// </summary>
        Open,
        /// <summary>
        /// open, waiting_on_others, needs_my_review, needs_others_review, or archived
        /// </summary>
        WaitingOnOthers,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetPlatformAnnotationQueuesItemsStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetPlatformAnnotationQueuesItemsStatus value)
        {
            return value switch
            {
                GetPlatformAnnotationQueuesItemsStatus.Archived => "archived",
                GetPlatformAnnotationQueuesItemsStatus.NeedsMyReview => "needs_my_review",
                GetPlatformAnnotationQueuesItemsStatus.NeedsOthersReview => "needs_others_review",
                GetPlatformAnnotationQueuesItemsStatus.Open => "open",
                GetPlatformAnnotationQueuesItemsStatus.WaitingOnOthers => "waiting_on_others",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetPlatformAnnotationQueuesItemsStatus? ToEnum(string value)
        {
            return value switch
            {
                "archived" => GetPlatformAnnotationQueuesItemsStatus.Archived,
                "needs_my_review" => GetPlatformAnnotationQueuesItemsStatus.NeedsMyReview,
                "needs_others_review" => GetPlatformAnnotationQueuesItemsStatus.NeedsOthersReview,
                "open" => GetPlatformAnnotationQueuesItemsStatus.Open,
                "waiting_on_others" => GetPlatformAnnotationQueuesItemsStatus.WaitingOnOthers,
                _ => null,
            };
        }
    }
}