
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Other top-level token claims the rule requires. Each must be a string claim with exactly this value.
    /// </summary>
    public sealed partial class FederationRuleClaims
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}