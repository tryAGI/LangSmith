
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DataPlanesUpdateDataPlaneRequest
    {
        /// <summary>
        /// Firewall changes the outbound firewall. AWS only; fails when the firewall is disabled. Omitted fields keep their value.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("firewall")]
        public global::LangSmith.DataPlanesUpdateDataPlaneFirewallSettings? Firewall { get; set; }

        /// <summary>
        /// FleetOIDC changes the Fleet OIDC authentication settings. Not supported for GCP data planes. Omitted fields keep their value.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fleet_oidc")]
        public global::LangSmith.DataPlanesUpdateDataPlaneFleetOIDCSettings? FleetOidc { get; set; }

        /// <summary>
        /// Ingress is supported for AWS and GCP data planes.<br/>
        /// Ingress replaces the current allowed source CIDR list.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ingress")]
        public global::LangSmith.DataPlanesDataPlaneIngressSettings? Ingress { get; set; }

        /// <summary>
        /// MaintenanceWindow is a weekly UTC window such as sun:02:00-sun:04:00, starting on the hour. It lasts 2 hours on AWS and GCP, or 4 hours on Azure.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maintenance_window")]
        public string? MaintenanceWindow { get; set; }

        /// <summary>
        /// SandboxHosts changes the sandbox host pool size. AWS only; fails when sandboxes are off. Omitted fields keep their value.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandbox_hosts")]
        public global::LangSmith.DataPlanesUpdateDataPlaneSandboxHostSettings? SandboxHosts { get; set; }

        /// <summary>
        /// TTL changes blob retention. Not supported for GCP data planes. Omitted fields keep their value.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ttl")]
        public global::LangSmith.DataPlanesUpdateDataPlaneTTLSettings? Ttl { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesUpdateDataPlaneRequest" /> class.
        /// </summary>
        /// <param name="firewall">
        /// Firewall changes the outbound firewall. AWS only; fails when the firewall is disabled. Omitted fields keep their value.
        /// </param>
        /// <param name="fleetOidc">
        /// FleetOIDC changes the Fleet OIDC authentication settings. Not supported for GCP data planes. Omitted fields keep their value.
        /// </param>
        /// <param name="ingress">
        /// Ingress is supported for AWS and GCP data planes.<br/>
        /// Ingress replaces the current allowed source CIDR list.
        /// </param>
        /// <param name="maintenanceWindow">
        /// MaintenanceWindow is a weekly UTC window such as sun:02:00-sun:04:00, starting on the hour. It lasts 2 hours on AWS and GCP, or 4 hours on Azure.
        /// </param>
        /// <param name="sandboxHosts">
        /// SandboxHosts changes the sandbox host pool size. AWS only; fails when sandboxes are off. Omitted fields keep their value.
        /// </param>
        /// <param name="ttl">
        /// TTL changes blob retention. Not supported for GCP data planes. Omitted fields keep their value.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DataPlanesUpdateDataPlaneRequest(
            global::LangSmith.DataPlanesUpdateDataPlaneFirewallSettings? firewall,
            global::LangSmith.DataPlanesUpdateDataPlaneFleetOIDCSettings? fleetOidc,
            global::LangSmith.DataPlanesDataPlaneIngressSettings? ingress,
            string? maintenanceWindow,
            global::LangSmith.DataPlanesUpdateDataPlaneSandboxHostSettings? sandboxHosts,
            global::LangSmith.DataPlanesUpdateDataPlaneTTLSettings? ttl)
        {
            this.Firewall = firewall;
            this.FleetOidc = fleetOidc;
            this.Ingress = ingress;
            this.MaintenanceWindow = maintenanceWindow;
            this.SandboxHosts = sandboxHosts;
            this.Ttl = ttl;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesUpdateDataPlaneRequest" /> class.
        /// </summary>
        public DataPlanesUpdateDataPlaneRequest()
        {
        }

    }
}