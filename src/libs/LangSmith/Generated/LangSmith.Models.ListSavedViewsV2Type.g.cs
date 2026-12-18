
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum ListSavedViewsV2Type
    {
        /// <summary>
        /// runs, threads or single_run. All types when omitted.
        /// </summary>
        Runs,
        /// <summary>
        /// runs, threads or single_run. All types when omitted.
        /// </summary>
        SingleRun,
        /// <summary>
        /// runs, threads or single_run. All types when omitted.
        /// </summary>
        Threads,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListSavedViewsV2TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListSavedViewsV2Type value)
        {
            return value switch
            {
                ListSavedViewsV2Type.Runs => "runs",
                ListSavedViewsV2Type.SingleRun => "single_run",
                ListSavedViewsV2Type.Threads => "threads",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListSavedViewsV2Type? ToEnum(string value)
        {
            return value switch
            {
                "runs" => ListSavedViewsV2Type.Runs,
                "single_run" => ListSavedViewsV2Type.SingleRun,
                "threads" => ListSavedViewsV2Type.Threads,
                _ => null,
            };
        }
    }
}