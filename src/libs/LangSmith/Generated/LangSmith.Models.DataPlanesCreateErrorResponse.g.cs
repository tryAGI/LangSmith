
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DataPlanesCreateErrorResponse
    {
        /// <summary>
        /// Code is a stable machine-readable identifier of the failure.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Code { get; set; }

        /// <summary>
        /// Detail explains what failed and how to fix it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("detail")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Detail { get; set; }

        /// <summary>
        /// Instance is the request URI that failed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instance")]
        public string? Instance { get; set; }

        /// <summary>
        /// Status is the HTTP status code.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Status { get; set; }

        /// <summary>
        /// Title is the short HTTP status text of the response.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Title { get; set; }

        /// <summary>
        /// Type is a URI reference for the problem type. Use code to identify the failure.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesCreateErrorResponse" /> class.
        /// </summary>
        /// <param name="code">
        /// Code is a stable machine-readable identifier of the failure.
        /// </param>
        /// <param name="detail">
        /// Detail explains what failed and how to fix it.
        /// </param>
        /// <param name="status">
        /// Status is the HTTP status code.
        /// </param>
        /// <param name="title">
        /// Title is the short HTTP status text of the response.
        /// </param>
        /// <param name="type">
        /// Type is a URI reference for the problem type. Use code to identify the failure.
        /// </param>
        /// <param name="instance">
        /// Instance is the request URI that failed.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DataPlanesCreateErrorResponse(
            string code,
            string detail,
            int status,
            string title,
            string type,
            string? instance)
        {
            this.Code = code ?? throw new global::System.ArgumentNullException(nameof(code));
            this.Detail = detail ?? throw new global::System.ArgumentNullException(nameof(detail));
            this.Instance = instance;
            this.Status = status;
            this.Title = title ?? throw new global::System.ArgumentNullException(nameof(title));
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesCreateErrorResponse" /> class.
        /// </summary>
        public DataPlanesCreateErrorResponse()
        {
        }

    }
}