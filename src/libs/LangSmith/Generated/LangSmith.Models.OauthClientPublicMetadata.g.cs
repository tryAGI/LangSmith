
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OauthClientPublicMetadata
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_id")]
        public string? ClientId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_name")]
        public string? ClientName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_uri")]
        public string? ClientUri { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("logo_uri")]
        public string? LogoUri { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("policy_uri")]
        public string? PolicyUri { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("snowflake")]
        public global::LangSmith.OauthDeviceTarget? Snowflake { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("snowflake_request")]
        public string? SnowflakeRequest { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tos_uri")]
        public string? TosUri { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OauthClientPublicMetadata" /> class.
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="clientName"></param>
        /// <param name="clientUri"></param>
        /// <param name="logoUri"></param>
        /// <param name="policyUri"></param>
        /// <param name="snowflake"></param>
        /// <param name="snowflakeRequest"></param>
        /// <param name="tosUri"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OauthClientPublicMetadata(
            string? clientId,
            string? clientName,
            string? clientUri,
            string? logoUri,
            string? policyUri,
            global::LangSmith.OauthDeviceTarget? snowflake,
            string? snowflakeRequest,
            string? tosUri)
        {
            this.ClientId = clientId;
            this.ClientName = clientName;
            this.ClientUri = clientUri;
            this.LogoUri = logoUri;
            this.PolicyUri = policyUri;
            this.Snowflake = snowflake;
            this.SnowflakeRequest = snowflakeRequest;
            this.TosUri = tosUri;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OauthClientPublicMetadata" /> class.
        /// </summary>
        public OauthClientPublicMetadata()
        {
        }

    }
}