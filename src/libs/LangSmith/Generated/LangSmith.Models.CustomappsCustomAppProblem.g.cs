
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomappsCustomAppProblem
    {
        /// <summary>
        /// Identifies an error a client can act on, such as<br/>
        /// custom_app_limit_reached.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        public string? Code { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("detail")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Detail { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instance")]
        public string? Instance { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("remedy")]
        public string? Remedy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Title { get; set; }

        /// <summary>
        ///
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
        /// Initializes a new instance of the <see cref="CustomappsCustomAppProblem" /> class.
        /// </summary>
        /// <param name="detail"></param>
        /// <param name="status"></param>
        /// <param name="title"></param>
        /// <param name="type"></param>
        /// <param name="code">
        /// Identifies an error a client can act on, such as<br/>
        /// custom_app_limit_reached.
        /// </param>
        /// <param name="instance"></param>
        /// <param name="remedy"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomappsCustomAppProblem(
            string detail,
            int status,
            string title,
            string type,
            string? code,
            string? instance,
            string? remedy)
        {
            this.Code = code;
            this.Detail = detail ?? throw new global::System.ArgumentNullException(nameof(detail));
            this.Instance = instance;
            this.Remedy = remedy;
            this.Status = status;
            this.Title = title ?? throw new global::System.ArgumentNullException(nameof(title));
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomappsCustomAppProblem" /> class.
        /// </summary>
        public CustomappsCustomAppProblem()
        {
        }

    }
}