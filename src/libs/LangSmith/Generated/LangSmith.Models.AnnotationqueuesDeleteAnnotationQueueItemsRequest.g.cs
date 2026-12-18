
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AnnotationqueuesDeleteAnnotationQueueItemsRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("item_ids")]
        public global::System.Collections.Generic.IList<string>? ItemIds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("run_ids")]
        public global::System.Collections.Generic.IList<string>? RunIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnnotationqueuesDeleteAnnotationQueueItemsRequest" /> class.
        /// </summary>
        /// <param name="itemIds"></param>
        /// <param name="runIds"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnnotationqueuesDeleteAnnotationQueueItemsRequest(
            global::System.Collections.Generic.IList<string>? itemIds,
            global::System.Collections.Generic.IList<string>? runIds)
        {
            this.ItemIds = itemIds;
            this.RunIds = runIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnnotationqueuesDeleteAnnotationQueueItemsRequest" /> class.
        /// </summary>
        public AnnotationqueuesDeleteAnnotationQueueItemsRequest()
        {
        }

    }
}