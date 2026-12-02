
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ThreadEvaluatorSampleResponse
    {
        /// <summary>
        /// Deprecated: use `thread_ids[0]`. Kept for clients that predate `limit`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("thread_id")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public string? ThreadId { get; set; }

        /// <summary>
        /// Up to `limit` matching thread IDs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("thread_ids")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> ThreadIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ThreadEvaluatorSampleResponse" /> class.
        /// </summary>
        /// <param name="threadIds">
        /// Up to `limit` matching thread IDs.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ThreadEvaluatorSampleResponse(
            global::System.Collections.Generic.IList<string> threadIds)
        {
            this.ThreadIds = threadIds ?? throw new global::System.ArgumentNullException(nameof(threadIds));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ThreadEvaluatorSampleResponse" /> class.
        /// </summary>
        public ThreadEvaluatorSampleResponse()
        {
        }

    }
}