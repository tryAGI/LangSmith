
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListingRunMetadata
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_time")]
        public global::System.DateTime? EndTime { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution_backend")]
        public global::LangSmith.ListingRunMetadataExecutionBackend? ExecutionBackend { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prefix")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Prefix { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("result")]
        public global::LangSmith.ListingRunProgress? Result { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_time")]
        public global::System.DateTime? StartTime { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListingRunMetadata" /> class.
        /// </summary>
        /// <param name="prefix"></param>
        /// <param name="endTime"></param>
        /// <param name="executionBackend"></param>
        /// <param name="result"></param>
        /// <param name="startTime"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListingRunMetadata(
            string prefix,
            global::System.DateTime? endTime,
            global::LangSmith.ListingRunMetadataExecutionBackend? executionBackend,
            global::LangSmith.ListingRunProgress? result,
            global::System.DateTime? startTime)
        {
            this.EndTime = endTime;
            this.ExecutionBackend = executionBackend;
            this.Prefix = prefix ?? throw new global::System.ArgumentNullException(nameof(prefix));
            this.Result = result;
            this.StartTime = startTime;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListingRunMetadata" /> class.
        /// </summary>
        public ListingRunMetadata()
        {
        }

    }
}