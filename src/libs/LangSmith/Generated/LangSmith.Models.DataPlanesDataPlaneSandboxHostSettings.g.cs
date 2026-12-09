
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DataPlanesDataPlaneSandboxHostSettings
    {
        /// <summary>
        /// HeadroomHosts is how many empty hosts are kept ready above current need.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("headroom_hosts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int HeadroomHosts { get; set; }

        /// <summary>
        /// MaxHosts is the most sandbox hosts the pool scales up to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_hosts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MaxHosts { get; set; }

        /// <summary>
        /// MaxHostsLimit is the highest max_hosts this data plane accepts. Contact LangChain to raise it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_hosts_limit")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MaxHostsLimit { get; set; }

        /// <summary>
        /// MinHosts is the fewest sandbox hosts kept running, even when no sandboxes run. Raise it before a large burst so sandboxes start without waiting for new hosts.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("min_hosts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MinHosts { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesDataPlaneSandboxHostSettings" /> class.
        /// </summary>
        /// <param name="headroomHosts">
        /// HeadroomHosts is how many empty hosts are kept ready above current need.
        /// </param>
        /// <param name="maxHosts">
        /// MaxHosts is the most sandbox hosts the pool scales up to.
        /// </param>
        /// <param name="maxHostsLimit">
        /// MaxHostsLimit is the highest max_hosts this data plane accepts. Contact LangChain to raise it.
        /// </param>
        /// <param name="minHosts">
        /// MinHosts is the fewest sandbox hosts kept running, even when no sandboxes run. Raise it before a large burst so sandboxes start without waiting for new hosts.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DataPlanesDataPlaneSandboxHostSettings(
            int headroomHosts,
            int maxHosts,
            int maxHostsLimit,
            int minHosts)
        {
            this.HeadroomHosts = headroomHosts;
            this.MaxHosts = maxHosts;
            this.MaxHostsLimit = maxHostsLimit;
            this.MinHosts = minHosts;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesDataPlaneSandboxHostSettings" /> class.
        /// </summary>
        public DataPlanesDataPlaneSandboxHostSettings()
        {
        }

    }
}