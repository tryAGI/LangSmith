
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DirectoryFileEntry
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.DirectoryFileEntryTypeJsonConverter))]
        public global::LangSmith.DirectoryFileEntryType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Content { get; set; }

        /// <summary>
        /// base64 when content is base64-encoded bytes that are not UTF-8 text; omitted or utf-8 for text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("encoding")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.DirectoryFileEntryEncodingJsonConverter))]
        public global::LangSmith.DirectoryFileEntryEncoding? Encoding { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DirectoryFileEntry" /> class.
        /// </summary>
        /// <param name="content"></param>
        /// <param name="type"></param>
        /// <param name="encoding">
        /// base64 when content is base64-encoded bytes that are not UTF-8 text; omitted or utf-8 for text.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DirectoryFileEntry(
            string content,
            global::LangSmith.DirectoryFileEntryType type,
            global::LangSmith.DirectoryFileEntryEncoding? encoding)
        {
            this.Type = type;
            this.Content = content ?? throw new global::System.ArgumentNullException(nameof(content));
            this.Encoding = encoding;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DirectoryFileEntry" /> class.
        /// </summary>
        public DirectoryFileEntry()
        {
        }

    }
}