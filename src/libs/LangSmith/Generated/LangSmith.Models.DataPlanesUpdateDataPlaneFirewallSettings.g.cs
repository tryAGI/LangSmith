
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DataPlanesUpdateDataPlaneFirewallSettings
    {
        /// <summary>
        /// AllowHTTP allows outbound plain HTTP in addition to HTTPS. Keeps its value when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allow_http")]
        public bool? AllowHttp { get; set; }

        /// <summary>
        /// AllowedCidrs replaces the map of IPv4 CIDRs that workloads may reach to their allowed TCP ports: up to 500 CIDRs, each with 1 to 20 unique ports. Keeps its value when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_cidrs")]
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<int>>? AllowedCidrs { get; set; }

        /// <summary>
        /// AllowedDomains replaces the domains that workloads may reach: up to 500 unique lowercase domains, including .aws.langchain-byoc.com. A leading dot also matches subdomains. Keeps its value when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_domains")]
        public global::System.Collections.Generic.IList<string>? AllowedDomains { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesUpdateDataPlaneFirewallSettings" /> class.
        /// </summary>
        /// <param name="allowHttp">
        /// AllowHTTP allows outbound plain HTTP in addition to HTTPS. Keeps its value when omitted.
        /// </param>
        /// <param name="allowedCidrs">
        /// AllowedCidrs replaces the map of IPv4 CIDRs that workloads may reach to their allowed TCP ports: up to 500 CIDRs, each with 1 to 20 unique ports. Keeps its value when omitted.
        /// </param>
        /// <param name="allowedDomains">
        /// AllowedDomains replaces the domains that workloads may reach: up to 500 unique lowercase domains, including .aws.langchain-byoc.com. A leading dot also matches subdomains. Keeps its value when omitted.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DataPlanesUpdateDataPlaneFirewallSettings(
            bool? allowHttp,
            global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.IList<int>>? allowedCidrs,
            global::System.Collections.Generic.IList<string>? allowedDomains)
        {
            this.AllowHttp = allowHttp;
            this.AllowedCidrs = allowedCidrs;
            this.AllowedDomains = allowedDomains;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesUpdateDataPlaneFirewallSettings" /> class.
        /// </summary>
        public DataPlanesUpdateDataPlaneFirewallSettings()
        {
        }

    }
}