
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxesCommandExitWebhook
    {
        /// <summary>
        /// Headers are optional static HTTP headers sent on the webhook request.<br/>
        /// Reserved headers (Content-Type, Host, Content-Length, Transfer-Encoding,<br/>
        /// and X-LangSmith-Signature-JWT) are rejected.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("headers")]
        public global::System.Collections.Generic.Dictionary<string, string>? Headers { get; set; }

        /// <summary>
        /// Metadata is an optional JSON object echoed back in the webhook payload<br/>
        /// for caller correlation (at most 4 KiB JSON-encoded).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// URL is the HTTPS endpoint receiving the signed exit notification POST.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesCommandExitWebhook" /> class.
        /// </summary>
        /// <param name="url">
        /// URL is the HTTPS endpoint receiving the signed exit notification POST.
        /// </param>
        /// <param name="headers">
        /// Headers are optional static HTTP headers sent on the webhook request.<br/>
        /// Reserved headers (Content-Type, Host, Content-Length, Transfer-Encoding,<br/>
        /// and X-LangSmith-Signature-JWT) are rejected.
        /// </param>
        /// <param name="metadata">
        /// Metadata is an optional JSON object echoed back in the webhook payload<br/>
        /// for caller correlation (at most 4 KiB JSON-encoded).
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxesCommandExitWebhook(
            string url,
            global::System.Collections.Generic.Dictionary<string, string>? headers,
            object? metadata)
        {
            this.Headers = headers;
            this.Metadata = metadata;
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesCommandExitWebhook" /> class.
        /// </summary>
        public SandboxesCommandExitWebhook()
        {
        }

    }
}