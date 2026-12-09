#nullable enable

namespace LangSmith
{
    public partial interface IDataPlanesClient
    {
        /// <summary>
        /// Update data plane settings<br/>
        /// Update specific settings for a data plane owned by the caller's organization.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.DataPlanesPublicDataPlane> UpdateDataPlaneSettingsAsync(
            global::System.Guid id,

            global::LangSmith.DataPlanesUpdateDataPlaneRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update data plane settings<br/>
        /// Update specific settings for a data plane owned by the caller's organization.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.DataPlanesPublicDataPlane>> UpdateDataPlaneSettingsAsResponseAsync(
            global::System.Guid id,

            global::LangSmith.DataPlanesUpdateDataPlaneRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update data plane settings<br/>
        /// Update specific settings for a data plane owned by the caller's organization.
        /// </summary>
        /// <param name="id"></param>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.DataPlanesPublicDataPlane> UpdateDataPlaneSettingsAsync(
            global::System.Guid id,
            global::LangSmith.DataPlanesUpdateDataPlaneFirewallSettings? firewall = default,
            global::LangSmith.DataPlanesUpdateDataPlaneFleetOIDCSettings? fleetOidc = default,
            global::LangSmith.DataPlanesDataPlaneIngressSettings? ingress = default,
            string? maintenanceWindow = default,
            global::LangSmith.DataPlanesUpdateDataPlaneSandboxHostSettings? sandboxHosts = default,
            global::LangSmith.DataPlanesUpdateDataPlaneTTLSettings? ttl = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}