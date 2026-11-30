
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum GetCustomAppsContextType
    {
        /// <summary>
        ///
        /// </summary>
        AnnotationQueue,
        /// <summary>
        ///
        /// </summary>
        None,
        /// <summary>
        ///
        /// </summary>
        Thread,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetCustomAppsContextTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetCustomAppsContextType value)
        {
            return value switch
            {
                GetCustomAppsContextType.AnnotationQueue => "annotation_queue",
                GetCustomAppsContextType.None => "none",
                GetCustomAppsContextType.Thread => "thread",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetCustomAppsContextType? ToEnum(string value)
        {
            return value switch
            {
                "annotation_queue" => GetCustomAppsContextType.AnnotationQueue,
                "none" => GetCustomAppsContextType.None,
                "thread" => GetCustomAppsContextType.Thread,
                _ => null,
            };
        }
    }
}