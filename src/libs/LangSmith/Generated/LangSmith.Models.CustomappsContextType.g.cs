
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum CustomappsContextType
    {
        /// <summary>
        ///
        /// </summary>
        ContextTypeAnnotationQueue,
        /// <summary>
        ///
        /// </summary>
        ContextTypeNone,
        /// <summary>
        ///
        /// </summary>
        ContextTypeThread,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CustomappsContextTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CustomappsContextType value)
        {
            return value switch
            {
                CustomappsContextType.ContextTypeAnnotationQueue => "annotation_queue",
                CustomappsContextType.ContextTypeNone => "none",
                CustomappsContextType.ContextTypeThread => "thread",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CustomappsContextType? ToEnum(string value)
        {
            return value switch
            {
                "annotation_queue" => CustomappsContextType.ContextTypeAnnotationQueue,
                "none" => CustomappsContextType.ContextTypeNone,
                "thread" => CustomappsContextType.ContextTypeThread,
                _ => null,
            };
        }
    }
}