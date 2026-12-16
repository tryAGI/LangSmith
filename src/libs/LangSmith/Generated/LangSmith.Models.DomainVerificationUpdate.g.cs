
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DomainVerificationUpdate
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expected_version")]
        public string? ExpectedVersion { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("domains")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Domains { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("login_policy")]
        public global::LangSmith.DomainVerificationUpdateLoginPolicy? LoginPolicy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("block_message")]
        public string? BlockMessage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DomainVerificationUpdate" /> class.
        /// </summary>
        /// <param name="isEnabled"></param>
        /// <param name="domains"></param>
        /// <param name="expectedVersion"></param>
        /// <param name="loginPolicy"></param>
        /// <param name="blockMessage"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DomainVerificationUpdate(
            bool isEnabled,
            global::System.Collections.Generic.IList<string> domains,
            string? expectedVersion,
            global::LangSmith.DomainVerificationUpdateLoginPolicy? loginPolicy,
            string? blockMessage)
        {
            this.ExpectedVersion = expectedVersion;
            this.IsEnabled = isEnabled;
            this.Domains = domains ?? throw new global::System.ArgumentNullException(nameof(domains));
            this.LoginPolicy = loginPolicy;
            this.BlockMessage = blockMessage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DomainVerificationUpdate" /> class.
        /// </summary>
        public DomainVerificationUpdate()
        {
        }

    }
}