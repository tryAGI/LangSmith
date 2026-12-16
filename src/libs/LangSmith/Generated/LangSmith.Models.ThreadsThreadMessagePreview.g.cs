
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ThreadsThreadMessagePreview
    {
        /// <summary>
        /// Example: Sure, I can help with that.
        /// </summary>
        /// <example>Sure, I can help with that.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        public string? Content { get; set; }

        /// <summary>
        /// Example: ai
        /// </summary>
        /// <example>ai</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.ThreadsThreadMessagePreviewTypeJsonConverter))]
        public global::LangSmith.ThreadsThreadMessagePreviewType? Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ThreadsThreadMessagePreview" /> class.
        /// </summary>
        /// <param name="content">
        /// Example: Sure, I can help with that.
        /// </param>
        /// <param name="type">
        /// Example: ai
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ThreadsThreadMessagePreview(
            string? content,
            global::LangSmith.ThreadsThreadMessagePreviewType? type)
        {
            this.Content = content;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ThreadsThreadMessagePreview" /> class.
        /// </summary>
        public ThreadsThreadMessagePreview()
        {
        }

    }
}