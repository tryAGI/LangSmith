
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Sandbox cluster an instance-admin registration, rotation or rotation finish wrote.
    /// </summary>
    public sealed partial class AuditLogSandboxCluster
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ingress_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string IngressUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("volume_uuid")]
        public string? VolumeUuid { get; set; }

        /// <summary>
        /// Set on a rotation finish sent with skip_quiet_window: true, which drops the previous secret even while hosts still sign with it. Also set when the call was refused.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_quiet_window_skip_requested")]
        public bool? IsQuietWindowSkipRequested { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogSandboxCluster" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="ingressUrl"></param>
        /// <param name="volumeUuid"></param>
        /// <param name="isQuietWindowSkipRequested">
        /// Set on a rotation finish sent with skip_quiet_window: true, which drops the previous secret even while hosts still sign with it. Also set when the call was refused.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogSandboxCluster(
            string name,
            string ingressUrl,
            string? volumeUuid,
            bool? isQuietWindowSkipRequested)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.IngressUrl = ingressUrl ?? throw new global::System.ArgumentNullException(nameof(ingressUrl));
            this.VolumeUuid = volumeUuid;
            this.IsQuietWindowSkipRequested = isQuietWindowSkipRequested;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogSandboxCluster" /> class.
        /// </summary>
        public AuditLogSandboxCluster()
        {
        }

    }
}