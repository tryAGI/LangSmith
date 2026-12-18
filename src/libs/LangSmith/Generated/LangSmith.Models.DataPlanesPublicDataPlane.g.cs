
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DataPlanesPublicDataPlane
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_url")]
        public string? ApiUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public string? CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_domain")]
        public global::LangSmith.DataPlanesDataPlaneCustomDomain? CustomDomain { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("firewall")]
        public global::LangSmith.DataPlanesDataPlaneFirewallSettings? Firewall { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fleet_oidc")]
        public global::LangSmith.DataPlanesDataPlaneFleetOIDCSettings? FleetOidc { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// ImageRegistry is the customer's repository a GCP data plane pulls LangSmith's images from. Omitted when it pulls them from LangSmith's registry.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("image_registry")]
        public global::LangSmith.DataPlanesDataPlaneImageRegistry? ImageRegistry { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ingress")]
        public global::LangSmith.DataPlanesDataPlaneIngressSettings? Ingress { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maintenance_window")]
        public string? MaintenanceWindow { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provisioning_settings")]
        public global::LangSmith.DataPlanesDataPlaneProvisioningSettings? ProvisioningSettings { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        public string? Region { get; set; }

        /// <summary>
        /// SandboxHosts sizes the pool of hosts that run sandboxes. AWS only; omitted when sandboxes are off.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandbox_hosts")]
        public global::LangSmith.DataPlanesDataPlaneSandboxHostSettings? SandboxHosts { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.DataPlanesStatusJsonConverter))]
        public global::LangSmith.DataPlanesStatus? Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status_updated_at")]
        public string? StatusUpdatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ttl")]
        public global::LangSmith.DataPlanesDataPlaneTTLSettings? Ttl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspaces")]
        public global::System.Collections.Generic.IList<global::LangSmith.DataPlanesPublicDataPlaneWorkspace>? Workspaces { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesPublicDataPlane" /> class.
        /// </summary>
        /// <param name="apiUrl"></param>
        /// <param name="createdAt"></param>
        /// <param name="customDomain"></param>
        /// <param name="firewall"></param>
        /// <param name="fleetOidc"></param>
        /// <param name="id"></param>
        /// <param name="imageRegistry">
        /// ImageRegistry is the customer's repository a GCP data plane pulls LangSmith's images from. Omitted when it pulls them from LangSmith's registry.
        /// </param>
        /// <param name="ingress"></param>
        /// <param name="maintenanceWindow"></param>
        /// <param name="name"></param>
        /// <param name="provisioningSettings"></param>
        /// <param name="region"></param>
        /// <param name="sandboxHosts">
        /// SandboxHosts sizes the pool of hosts that run sandboxes. AWS only; omitted when sandboxes are off.
        /// </param>
        /// <param name="status"></param>
        /// <param name="statusUpdatedAt"></param>
        /// <param name="ttl"></param>
        /// <param name="workspaces"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DataPlanesPublicDataPlane(
            string? apiUrl,
            string? createdAt,
            global::LangSmith.DataPlanesDataPlaneCustomDomain? customDomain,
            global::LangSmith.DataPlanesDataPlaneFirewallSettings? firewall,
            global::LangSmith.DataPlanesDataPlaneFleetOIDCSettings? fleetOidc,
            string? id,
            global::LangSmith.DataPlanesDataPlaneImageRegistry? imageRegistry,
            global::LangSmith.DataPlanesDataPlaneIngressSettings? ingress,
            string? maintenanceWindow,
            string? name,
            global::LangSmith.DataPlanesDataPlaneProvisioningSettings? provisioningSettings,
            string? region,
            global::LangSmith.DataPlanesDataPlaneSandboxHostSettings? sandboxHosts,
            global::LangSmith.DataPlanesStatus? status,
            string? statusUpdatedAt,
            global::LangSmith.DataPlanesDataPlaneTTLSettings? ttl,
            global::System.Collections.Generic.IList<global::LangSmith.DataPlanesPublicDataPlaneWorkspace>? workspaces)
        {
            this.ApiUrl = apiUrl;
            this.CreatedAt = createdAt;
            this.CustomDomain = customDomain;
            this.Firewall = firewall;
            this.FleetOidc = fleetOidc;
            this.Id = id;
            this.ImageRegistry = imageRegistry;
            this.Ingress = ingress;
            this.MaintenanceWindow = maintenanceWindow;
            this.Name = name;
            this.ProvisioningSettings = provisioningSettings;
            this.Region = region;
            this.SandboxHosts = sandboxHosts;
            this.Status = status;
            this.StatusUpdatedAt = statusUpdatedAt;
            this.Ttl = ttl;
            this.Workspaces = workspaces;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesPublicDataPlane" /> class.
        /// </summary>
        public DataPlanesPublicDataPlane()
        {
        }

    }
}