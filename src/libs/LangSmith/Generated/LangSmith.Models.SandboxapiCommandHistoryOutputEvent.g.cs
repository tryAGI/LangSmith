
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxapiCommandHistoryOutputEvent
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data_offset_bytes")]
        public long? DataOffsetBytes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("size_bytes")]
        public long? SizeBytes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stream")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.SandboxapiCommandHistoryOutputStreamJsonConverter))]
        public global::LangSmith.SandboxapiCommandHistoryOutputStream? Stream { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timestamp_micros")]
        public int? TimestampMicros { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiCommandHistoryOutputEvent" /> class.
        /// </summary>
        /// <param name="dataOffsetBytes"></param>
        /// <param name="sizeBytes"></param>
        /// <param name="stream"></param>
        /// <param name="timestampMicros"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxapiCommandHistoryOutputEvent(
            long? dataOffsetBytes,
            long? sizeBytes,
            global::LangSmith.SandboxapiCommandHistoryOutputStream? stream,
            int? timestampMicros)
        {
            this.DataOffsetBytes = dataOffsetBytes;
            this.SizeBytes = sizeBytes;
            this.Stream = stream;
            this.TimestampMicros = timestampMicros;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiCommandHistoryOutputEvent" /> class.
        /// </summary>
        public SandboxapiCommandHistoryOutputEvent()
        {
        }

    }
}