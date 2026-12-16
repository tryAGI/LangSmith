
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OrganizationDomain
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("domain")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Domain { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("record_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RecordName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("record_value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RecordValue { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_verified")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsVerified { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_login_policy_active")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsLoginPolicyActive { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("verified_at")]
        public global::System.DateTime? VerifiedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationDomain" /> class.
        /// </summary>
        /// <param name="domain"></param>
        /// <param name="recordName"></param>
        /// <param name="recordValue"></param>
        /// <param name="isVerified"></param>
        /// <param name="isLoginPolicyActive"></param>
        /// <param name="verifiedAt"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OrganizationDomain(
            string domain,
            string recordName,
            string recordValue,
            bool isVerified,
            bool isLoginPolicyActive,
            global::System.DateTime? verifiedAt)
        {
            this.Domain = domain ?? throw new global::System.ArgumentNullException(nameof(domain));
            this.RecordName = recordName ?? throw new global::System.ArgumentNullException(nameof(recordName));
            this.RecordValue = recordValue ?? throw new global::System.ArgumentNullException(nameof(recordValue));
            this.IsVerified = isVerified;
            this.IsLoginPolicyActive = isLoginPolicyActive;
            this.VerifiedAt = verifiedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationDomain" /> class.
        /// </summary>
        public OrganizationDomain()
        {
        }

    }
}