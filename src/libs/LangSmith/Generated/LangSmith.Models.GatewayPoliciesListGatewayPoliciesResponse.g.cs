
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GatewayPoliciesListGatewayPoliciesResponse
    {
        /// <summary>
        /// Policies on this page, ordered by priority, then newest first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::LangSmith.GatewayPoliciesGatewayPolicyRecord> Items { get; set; }

        /// <summary>
        /// The cursor for the next page, or null after the last page.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_cursor")]
        public string? NextCursor { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GatewayPoliciesListGatewayPoliciesResponse" /> class.
        /// </summary>
        /// <param name="items">
        /// Policies on this page, ordered by priority, then newest first.
        /// </param>
        /// <param name="nextCursor">
        /// The cursor for the next page, or null after the last page.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GatewayPoliciesListGatewayPoliciesResponse(
            global::System.Collections.Generic.IList<global::LangSmith.GatewayPoliciesGatewayPolicyRecord> items,
            string? nextCursor)
        {
            this.Items = items ?? throw new global::System.ArgumentNullException(nameof(items));
            this.NextCursor = nextCursor;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GatewayPoliciesListGatewayPoliciesResponse" /> class.
        /// </summary>
        public GatewayPoliciesListGatewayPoliciesResponse()
        {
        }

    }
}