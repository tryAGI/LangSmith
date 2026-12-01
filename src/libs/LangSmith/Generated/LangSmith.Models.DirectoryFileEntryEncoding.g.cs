
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// base64 when content is base64-encoded bytes that are not UTF-8 text; omitted or utf-8 for text.
    /// </summary>
    public enum DirectoryFileEntryEncoding
    {
        /// <summary>
        ///
        /// </summary>
        Base64,
        /// <summary>
        ///
        /// </summary>
        Utf8,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DirectoryFileEntryEncodingExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DirectoryFileEntryEncoding value)
        {
            return value switch
            {
                DirectoryFileEntryEncoding.Base64 => "base64",
                DirectoryFileEntryEncoding.Utf8 => "utf-8",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DirectoryFileEntryEncoding? ToEnum(string value)
        {
            return value switch
            {
                "base64" => DirectoryFileEntryEncoding.Base64,
                "utf-8" => DirectoryFileEntryEncoding.Utf8,
                _ => null,
            };
        }
    }
}