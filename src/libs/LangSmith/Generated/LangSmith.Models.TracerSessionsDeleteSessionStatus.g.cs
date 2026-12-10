
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class TracerSessionsDeleteSessionStatus
    {
        /// <summary>
        /// Why the project was kept. Present only when status is FAILED.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Project ID, as requested.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        /// DELETED when the project is gone, including when it was already absent.<br/>
        /// FAILED when it was kept; description says why.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.TracerSessionsDeleteSessionStatusStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.TracerSessionsDeleteSessionStatusStatus Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TracerSessionsDeleteSessionStatus" /> class.
        /// </summary>
        /// <param name="id">
        /// Project ID, as requested.
        /// </param>
        /// <param name="status">
        /// DELETED when the project is gone, including when it was already absent.<br/>
        /// FAILED when it was kept; description says why.
        /// </param>
        /// <param name="description">
        /// Why the project was kept. Present only when status is FAILED.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TracerSessionsDeleteSessionStatus(
            global::System.Guid id,
            global::LangSmith.TracerSessionsDeleteSessionStatusStatus status,
            string? description)
        {
            this.Description = description;
            this.Id = id;
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TracerSessionsDeleteSessionStatus" /> class.
        /// </summary>
        public TracerSessionsDeleteSessionStatus()
        {
        }

    }
}