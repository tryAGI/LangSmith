
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// `base64` when `content` is base64-encoded binary content; omitted for<br/>
    /// text.
    /// </summary>
    public enum AgentsFileEntryEncoding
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
    public static class AgentsFileEntryEncodingExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsFileEntryEncoding value)
        {
            return value switch
            {
                AgentsFileEntryEncoding.Base64 => "base64",
                AgentsFileEntryEncoding.Utf8 => "utf-8",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsFileEntryEncoding? ToEnum(string value)
        {
            return value switch
            {
                "base64" => AgentsFileEntryEncoding.Base64,
                "utf-8" => AgentsFileEntryEncoding.Utf8,
                _ => null,
            };
        }
    }
}