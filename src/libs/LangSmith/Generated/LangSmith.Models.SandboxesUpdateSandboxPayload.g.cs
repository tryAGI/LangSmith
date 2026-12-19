
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxesUpdateSandboxPayload
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cpu_millicores")]
        public int? CpuMillicores { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("delete_after_stop_seconds")]
        public int? DeleteAfterStopSeconds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fs_capacity_bytes")]
        public long? FsCapacityBytes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("idle_ttl_seconds")]
        public int? IdleTtlSeconds { get; set; }

        /// <summary>
        /// New memory for the sandbox, in bytes. The 4 GiB per vCPU ratio applies when the sandbox is created; a resize enforces only the maximum of 64 GiB.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mem_bytes")]
        public long? MemBytes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("proxy_config")]
        public global::LangSmith.SandboxesProxyConfig? ProxyConfig { get; set; }

        /// <summary>
        /// RunConfig changes what subsequent commands run with: user and work_dir<br/>
        /// replace the current values, env_vars merge over them. Commands already<br/>
        /// running are unaffected.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("run_config")]
        public global::LangSmith.SandboxapiRunConfig? RunConfig { get; set; }

        /// <summary>
        /// StartupCommand replaces the command the sandbox keeps running, from its next start: that start stops the old command and starts the<br/>
        /// new one, even when it restores memory. An empty string or array removes it. The running sandbox is unaffected until then.<br/>
        /// Anyone who can read the sandbox sees it, so pass credentials in run_config.env_vars, not on its command line.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("startup_command")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>))]
        public global::LangSmith.OneOf<string, global::System.Collections.Generic.IList<string>>? StartupCommand { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tag_value_ids")]
        public global::System.Collections.Generic.IList<string>? TagValueIds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("vcpus")]
        public int? Vcpus { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesUpdateSandboxPayload" /> class.
        /// </summary>
        /// <param name="cpuMillicores"></param>
        /// <param name="deleteAfterStopSeconds"></param>
        /// <param name="fsCapacityBytes"></param>
        /// <param name="idleTtlSeconds"></param>
        /// <param name="memBytes">
        /// New memory for the sandbox, in bytes. The 4 GiB per vCPU ratio applies when the sandbox is created; a resize enforces only the maximum of 64 GiB.
        /// </param>
        /// <param name="name"></param>
        /// <param name="proxyConfig"></param>
        /// <param name="runConfig">
        /// RunConfig changes what subsequent commands run with: user and work_dir<br/>
        /// replace the current values, env_vars merge over them. Commands already<br/>
        /// running are unaffected.
        /// </param>
        /// <param name="startupCommand">
        /// StartupCommand replaces the command the sandbox keeps running, from its next start: that start stops the old command and starts the<br/>
        /// new one, even when it restores memory. An empty string or array removes it. The running sandbox is unaffected until then.<br/>
        /// Anyone who can read the sandbox sees it, so pass credentials in run_config.env_vars, not on its command line.
        /// </param>
        /// <param name="tagValueIds"></param>
        /// <param name="vcpus"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxesUpdateSandboxPayload(
            int? cpuMillicores,
            int? deleteAfterStopSeconds,
            long? fsCapacityBytes,
            int? idleTtlSeconds,
            long? memBytes,
            string? name,
            global::LangSmith.SandboxesProxyConfig? proxyConfig,
            global::LangSmith.SandboxapiRunConfig? runConfig,
            global::LangSmith.OneOf<string, global::System.Collections.Generic.IList<string>>? startupCommand,
            global::System.Collections.Generic.IList<string>? tagValueIds,
            int? vcpus)
        {
            this.CpuMillicores = cpuMillicores;
            this.DeleteAfterStopSeconds = deleteAfterStopSeconds;
            this.FsCapacityBytes = fsCapacityBytes;
            this.IdleTtlSeconds = idleTtlSeconds;
            this.MemBytes = memBytes;
            this.Name = name;
            this.ProxyConfig = proxyConfig;
            this.RunConfig = runConfig;
            this.StartupCommand = startupCommand;
            this.TagValueIds = tagValueIds;
            this.Vcpus = vcpus;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesUpdateSandboxPayload" /> class.
        /// </summary>
        public SandboxesUpdateSandboxPayload()
        {
        }

    }
}