
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DataPlanesUpdateDataPlaneSandboxHostSettings
    {
        /// <summary>
        /// HeadroomHosts is how many empty hosts are kept ready above current need, from 0 to max_hosts. Keeps its value when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("headroom_hosts")]
        public int? HeadroomHosts { get; set; }

        /// <summary>
        /// MaxHosts is the most sandbox hosts the pool scales up to, at least min_hosts and at most max_hosts_limit. Keeps its value when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_hosts")]
        public int? MaxHosts { get; set; }

        /// <summary>
        /// MinHosts is the fewest sandbox hosts kept running, at least 1 and at most max_hosts. Keeps its value when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("min_hosts")]
        public int? MinHosts { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesUpdateDataPlaneSandboxHostSettings" /> class.
        /// </summary>
        /// <param name="headroomHosts">
        /// HeadroomHosts is how many empty hosts are kept ready above current need, from 0 to max_hosts. Keeps its value when omitted.
        /// </param>
        /// <param name="maxHosts">
        /// MaxHosts is the most sandbox hosts the pool scales up to, at least min_hosts and at most max_hosts_limit. Keeps its value when omitted.
        /// </param>
        /// <param name="minHosts">
        /// MinHosts is the fewest sandbox hosts kept running, at least 1 and at most max_hosts. Keeps its value when omitted.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DataPlanesUpdateDataPlaneSandboxHostSettings(
            int? headroomHosts,
            int? maxHosts,
            int? minHosts)
        {
            this.HeadroomHosts = headroomHosts;
            this.MaxHosts = maxHosts;
            this.MinHosts = minHosts;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesUpdateDataPlaneSandboxHostSettings" /> class.
        /// </summary>
        public DataPlanesUpdateDataPlaneSandboxHostSettings()
        {
        }

    }
}