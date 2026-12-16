
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DomainVerificationSettings
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Version { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("login_policy")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.DomainVerificationSettingsLoginPolicyJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.DomainVerificationSettingsLoginPolicy LoginPolicy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("block_message")]
        public string? BlockMessage { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("domains")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::LangSmith.OrganizationDomain> Domains { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DomainVerificationSettings" /> class.
        /// </summary>
        /// <param name="version"></param>
        /// <param name="isEnabled"></param>
        /// <param name="loginPolicy"></param>
        /// <param name="domains"></param>
        /// <param name="blockMessage"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DomainVerificationSettings(
            string version,
            bool isEnabled,
            global::LangSmith.DomainVerificationSettingsLoginPolicy loginPolicy,
            global::System.Collections.Generic.IList<global::LangSmith.OrganizationDomain> domains,
            string? blockMessage)
        {
            this.Version = version ?? throw new global::System.ArgumentNullException(nameof(version));
            this.IsEnabled = isEnabled;
            this.LoginPolicy = loginPolicy;
            this.BlockMessage = blockMessage;
            this.Domains = domains ?? throw new global::System.ArgumentNullException(nameof(domains));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DomainVerificationSettings" /> class.
        /// </summary>
        public DomainVerificationSettings()
        {
        }

    }
}