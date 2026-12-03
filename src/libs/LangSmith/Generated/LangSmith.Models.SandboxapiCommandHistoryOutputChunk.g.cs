
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxapiCommandHistoryOutputChunk
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public byte[]? Data { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data_offset_bytes")]
        public long? DataOffsetBytes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("events")]
        public global::System.Collections.Generic.IList<global::LangSmith.SandboxapiCommandHistoryOutputEvent>? Events { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_eof")]
        public bool? IsEof { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_truncated")]
        public bool? IsTruncated { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_offset_bytes")]
        public long? NextOffsetBytes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("requested_offset_bytes")]
        public long? RequestedOffsetBytes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_size_bytes")]
        public long? TotalSizeBytes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiCommandHistoryOutputChunk" /> class.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="dataOffsetBytes"></param>
        /// <param name="events"></param>
        /// <param name="isEof"></param>
        /// <param name="isTruncated"></param>
        /// <param name="nextOffsetBytes"></param>
        /// <param name="requestedOffsetBytes"></param>
        /// <param name="totalSizeBytes"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxapiCommandHistoryOutputChunk(
            byte[]? data,
            long? dataOffsetBytes,
            global::System.Collections.Generic.IList<global::LangSmith.SandboxapiCommandHistoryOutputEvent>? events,
            bool? isEof,
            bool? isTruncated,
            long? nextOffsetBytes,
            long? requestedOffsetBytes,
            long? totalSizeBytes)
        {
            this.Data = data;
            this.DataOffsetBytes = dataOffsetBytes;
            this.Events = events;
            this.IsEof = isEof;
            this.IsTruncated = isTruncated;
            this.NextOffsetBytes = nextOffsetBytes;
            this.RequestedOffsetBytes = requestedOffsetBytes;
            this.TotalSizeBytes = totalSizeBytes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiCommandHistoryOutputChunk" /> class.
        /// </summary>
        public SandboxapiCommandHistoryOutputChunk()
        {
        }

    }
}