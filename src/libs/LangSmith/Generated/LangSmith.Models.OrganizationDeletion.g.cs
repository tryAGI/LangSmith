
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Progress of an organization deletion.
    /// </summary>
    public sealed partial class OrganizationDeletion
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.OrganizationDeletionStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.OrganizationDeletionStatus Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("requested_at")]
        public global::System.DateTime? RequestedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_failed_at")]
        public global::System.DateTime? LastFailedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_error")]
        public string? LastError { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationDeletion" /> class.
        /// </summary>
        /// <param name="status"></param>
        /// <param name="requestedAt"></param>
        /// <param name="lastFailedAt"></param>
        /// <param name="lastError"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OrganizationDeletion(
            global::LangSmith.OrganizationDeletionStatus status,
            global::System.DateTime? requestedAt,
            global::System.DateTime? lastFailedAt,
            string? lastError)
        {
            this.Status = status;
            this.RequestedAt = requestedAt;
            this.LastFailedAt = lastFailedAt;
            this.LastError = lastError;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationDeletion" /> class.
        /// </summary>
        public OrganizationDeletion()
        {
        }

    }
}