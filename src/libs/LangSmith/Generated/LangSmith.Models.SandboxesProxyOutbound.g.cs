
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxesProxyOutbound
    {
        /// <summary>
        /// InterceptHTTPS lets the handler answer forward, inspect or respond for HTTPS destinations, which terminates TLS for them with the proxy's CA. When false the handler can only tunnel or deny an HTTPS destination.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("intercept_https")]
        public bool? InterceptHttps { get; set; }

        /// <summary>
        /// RequestHeaders are sent verbatim on every call to URL. Plaintext or opaque; workspace secrets are not allowed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_headers")]
        public global::System.Collections.Generic.IList<global::LangSmith.SandboxesProxyHeader>? RequestHeaders { get; set; }

        /// <summary>
        /// TimeoutSeconds bounds each call to URL; on timeout the request is refused with 502. Default 10.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeout_seconds")]
        public int? TimeoutSeconds { get; set; }

        /// <summary>
        /// TTLSeconds is how long an answer is cached when it names no ttl_seconds of its own; 0 disables caching. Default 60.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ttl_seconds")]
        public int? TtlSeconds { get; set; }

        /// <summary>
        /// URL is the handler's endpoint, validated as a callback URL.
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
        /// Initializes a new instance of the <see cref="SandboxesProxyOutbound" /> class.
        /// </summary>
        /// <param name="url">
        /// URL is the handler's endpoint, validated as a callback URL.
        /// </param>
        /// <param name="interceptHttps">
        /// InterceptHTTPS lets the handler answer forward, inspect or respond for HTTPS destinations, which terminates TLS for them with the proxy's CA. When false the handler can only tunnel or deny an HTTPS destination.
        /// </param>
        /// <param name="requestHeaders">
        /// RequestHeaders are sent verbatim on every call to URL. Plaintext or opaque; workspace secrets are not allowed.
        /// </param>
        /// <param name="timeoutSeconds">
        /// TimeoutSeconds bounds each call to URL; on timeout the request is refused with 502. Default 10.
        /// </param>
        /// <param name="ttlSeconds">
        /// TTLSeconds is how long an answer is cached when it names no ttl_seconds of its own; 0 disables caching. Default 60.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxesProxyOutbound(
            string url,
            bool? interceptHttps,
            global::System.Collections.Generic.IList<global::LangSmith.SandboxesProxyHeader>? requestHeaders,
            int? timeoutSeconds,
            int? ttlSeconds)
        {
            this.InterceptHttps = interceptHttps;
            this.RequestHeaders = requestHeaders;
            this.TimeoutSeconds = timeoutSeconds;
            this.TtlSeconds = ttlSeconds;
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesProxyOutbound" /> class.
        /// </summary>
        public SandboxesProxyOutbound()
        {
        }

    }
}