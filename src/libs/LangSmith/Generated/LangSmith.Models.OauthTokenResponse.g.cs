
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OauthTokenResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("access_token")]
        public string? AccessToken { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_in")]
        public int? ExpiresIn { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id_token")]
        public string? IdToken { get; set; }

        /// <summary>
        /// IssuedTokenType is set for the token-exchange grant (RFC 8693 §2.2.1).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("issued_token_type")]
        public string? IssuedTokenType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("refresh_expires_at")]
        public int? RefreshExpiresAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("refresh_token")]
        public string? RefreshToken { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("token_type")]
        public string? TokenType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_id")]
        public string? WorkspaceId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OauthTokenResponse" /> class.
        /// </summary>
        /// <param name="accessToken"></param>
        /// <param name="expiresIn"></param>
        /// <param name="idToken"></param>
        /// <param name="issuedTokenType">
        /// IssuedTokenType is set for the token-exchange grant (RFC 8693 §2.2.1).
        /// </param>
        /// <param name="refreshExpiresAt"></param>
        /// <param name="refreshToken"></param>
        /// <param name="tokenType"></param>
        /// <param name="workspaceId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OauthTokenResponse(
            string? accessToken,
            int? expiresIn,
            string? idToken,
            string? issuedTokenType,
            int? refreshExpiresAt,
            string? refreshToken,
            string? tokenType,
            string? workspaceId)
        {
            this.AccessToken = accessToken;
            this.ExpiresIn = expiresIn;
            this.IdToken = idToken;
            this.IssuedTokenType = issuedTokenType;
            this.RefreshExpiresAt = refreshExpiresAt;
            this.RefreshToken = refreshToken;
            this.TokenType = tokenType;
            this.WorkspaceId = workspaceId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OauthTokenResponse" /> class.
        /// </summary>
        public OauthTokenResponse()
        {
        }

    }
}