
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Rename a rule or switch it on or off. To change its issuer, subject or<br/>
    /// claims, delete it and create a new one.
    /// </summary>
    public sealed partial class FederationRuleUpdateRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("display_name")]
        public string? DisplayName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_enabled")]
        public bool? IsEnabled { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="FederationRuleUpdateRequest" /> class.
        /// </summary>
        /// <param name="displayName"></param>
        /// <param name="isEnabled"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public FederationRuleUpdateRequest(
            string? displayName,
            bool? isEnabled)
        {
            this.DisplayName = displayName;
            this.IsEnabled = isEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FederationRuleUpdateRequest" /> class.
        /// </summary>
        public FederationRuleUpdateRequest()
        {
        }

    }
}