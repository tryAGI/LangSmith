
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// AllowedCidrs replaces the map of IPv4 CIDRs that workloads may reach to their allowed TCP ports: up to 500 CIDRs, each with 1 to 20 unique ports. Keeps its value when omitted.
    /// </summary>
    public sealed partial class DataPlanesUpdateDataPlaneFirewallSettingsAllowedCidrs
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}