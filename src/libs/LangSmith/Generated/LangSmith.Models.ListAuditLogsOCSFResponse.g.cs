
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Response model for listing audit logs in OCSF format with pagination.
    /// </summary>
    public sealed partial class ListAuditLogsOCSFResponse
    {
        /// <summary>
        /// Cursor for the next page, to send back as cursor. Null after the last page.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_cursor")]
        public string? NextCursor { get; set; }

        /// <summary>
        /// Same value as next_cursor. The SDK pagers read this field, which lets them also page servers that return only cursor, so it stays.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cursor")]
        public string? Cursor { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::LangSmith.OCSFApiActivity> Items { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListAuditLogsOCSFResponse" /> class.
        /// </summary>
        /// <param name="items"></param>
        /// <param name="nextCursor">
        /// Cursor for the next page, to send back as cursor. Null after the last page.
        /// </param>
        /// <param name="cursor">
        /// Same value as next_cursor. The SDK pagers read this field, which lets them also page servers that return only cursor, so it stays.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListAuditLogsOCSFResponse(
            global::System.Collections.Generic.IList<global::LangSmith.OCSFApiActivity> items,
            string? nextCursor,
            string? cursor)
        {
            this.NextCursor = nextCursor;
            this.Cursor = cursor;
            this.Items = items ?? throw new global::System.ArgumentNullException(nameof(items));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListAuditLogsOCSFResponse" /> class.
        /// </summary>
        public ListAuditLogsOCSFResponse()
        {
        }

    }
}