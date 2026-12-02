
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// TenantMappings maps tenant claim values to workspace UUIDs, at most 500. Replaces the whole map; an empty object clears it. Keeps its value when omitted.
    /// </summary>
    public sealed partial class DataPlanesUpdateDataPlaneFleetOIDCSettingsTenantMappings
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}