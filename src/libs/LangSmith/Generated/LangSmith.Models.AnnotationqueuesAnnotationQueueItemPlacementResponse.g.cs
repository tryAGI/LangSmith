
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AnnotationqueuesAnnotationQueueItemPlacementResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cursor")]
        public string? Cursor { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("item_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AnnotationqueuesAnnotationQueueItemTypeJsonConverter))]
        public global::LangSmith.AnnotationqueuesAnnotationQueueItemType? ItemType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("position")]
        public int? Position { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("section")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AnnotationqueuesAnnotationQueueItemPlacementResponseSectionJsonConverter))]
        public global::LangSmith.AnnotationqueuesAnnotationQueueItemPlacementResponseSection? Section { get; set; }

        /// <summary>
        /// For an item in needs_others_review, the cursor that opens it in<br/>
        /// waiting_on_others instead, for clients that show that list in its place.<br/>
        /// Null opens the first page; null for every other section.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("waiting_on_others_cursor")]
        public string? WaitingOnOthersCursor { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnnotationqueuesAnnotationQueueItemPlacementResponse" /> class.
        /// </summary>
        /// <param name="cursor"></param>
        /// <param name="itemType"></param>
        /// <param name="position"></param>
        /// <param name="section"></param>
        /// <param name="waitingOnOthersCursor">
        /// For an item in needs_others_review, the cursor that opens it in<br/>
        /// waiting_on_others instead, for clients that show that list in its place.<br/>
        /// Null opens the first page; null for every other section.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnnotationqueuesAnnotationQueueItemPlacementResponse(
            string? cursor,
            global::LangSmith.AnnotationqueuesAnnotationQueueItemType? itemType,
            int? position,
            global::LangSmith.AnnotationqueuesAnnotationQueueItemPlacementResponseSection? section,
            string? waitingOnOthersCursor)
        {
            this.Cursor = cursor;
            this.ItemType = itemType;
            this.Position = position;
            this.Section = section;
            this.WaitingOnOthersCursor = waitingOnOthersCursor;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnnotationqueuesAnnotationQueueItemPlacementResponse" /> class.
        /// </summary>
        public AnnotationqueuesAnnotationQueueItemPlacementResponse()
        {
        }

    }
}