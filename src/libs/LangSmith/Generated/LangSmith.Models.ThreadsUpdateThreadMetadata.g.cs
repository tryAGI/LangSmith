
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ThreadsUpdateThreadMetadata
    {
        /// <summary>
        /// Whether the thread is pinned.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_pinned")]
        public bool? IsPinned { get; set; }

        /// <summary>
        /// Whether the thread is a test run.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_test_run")]
        public bool? IsTestRun { get; set; }

        /// <summary>
        /// Whether the thread has been read.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("read_status")]
        public bool? ReadStatus { get; set; }

        /// <summary>
        /// When the thread's sandbox was last recreated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandbox_recreated_at")]
        public global::System.DateTime? SandboxRecreatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ThreadsUpdateThreadMetadata" /> class.
        /// </summary>
        /// <param name="isPinned">
        /// Whether the thread is pinned.
        /// </param>
        /// <param name="isTestRun">
        /// Whether the thread is a test run.
        /// </param>
        /// <param name="readStatus">
        /// Whether the thread has been read.
        /// </param>
        /// <param name="sandboxRecreatedAt">
        /// When the thread's sandbox was last recreated.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ThreadsUpdateThreadMetadata(
            bool? isPinned,
            bool? isTestRun,
            bool? readStatus,
            global::System.DateTime? sandboxRecreatedAt)
        {
            this.IsPinned = isPinned;
            this.IsTestRun = isTestRun;
            this.ReadStatus = readStatus;
            this.SandboxRecreatedAt = sandboxRecreatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ThreadsUpdateThreadMetadata" /> class.
        /// </summary>
        public ThreadsUpdateThreadMetadata()
        {
        }

    }
}