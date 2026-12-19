
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxesSandboxResponse
    {
        /// <summary>
        /// AccessDelegation is the LangSmith access this sandbox was granted, absent when it has none. It is reported exactly as it was requested at create.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("access_delegation")]
        public global::LangSmith.SandboxesAccessDelegation? AccessDelegation { get; set; }

        /// <summary>
        /// Architecture is the CPU architecture the sandbox runs on, that of the snapshot it was created from. Absent when that<br/>
        /// snapshot predates recording its architecture or no longer exists.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("architecture")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.SandboxesSandboxResponseArchitectureJsonConverter))]
        public global::LangSmith.SandboxesSandboxResponseArchitecture? Architecture { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cpu_millicores")]
        public int? CpuMillicores { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public string? CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by")]
        public string? CreatedBy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dataplane_url")]
        public string? DataplaneUrl { get; set; }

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
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("idle_ttl_seconds")]
        public int? IdleTtlSeconds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("labels")]
        public global::System.Collections.Generic.Dictionary<string, string>? Labels { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mem_bytes")]
        public long? MemBytes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mount_config")]
        public global::LangSmith.SandboxesSandboxMountConfig? MountConfig { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// NestedVirtualization reports whether the sandbox asked to run virtual machines of its own. It takes effect only<br/>
        /// while its organization has nested virtualization enabled, from the sandbox's next start.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nested_virtualization")]
        public bool? NestedVirtualization { get; set; }

        /// <summary>
        /// Persistent reports whether the sandbox keeps its filesystem across stops. When false, its writes are discarded whenever it stops and it is not charged for storage.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("persistent")]
        public bool? Persistent { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("preserve_memory_on_stop")]
        public bool? PreserveMemoryOnStop { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("proxy_config")]
        public global::LangSmith.SandboxesProxyConfig? ProxyConfig { get; set; }

        /// <summary>
        /// RunConfig is what the sandbox's commands run with: the user, working directory and base env beneath env_vars.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("run_config")]
        public global::LangSmith.SandboxapiRunConfig? RunConfig { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("size_class")]
        public string? SizeClass { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("snapshot_id")]
        public string? SnapshotId { get; set; }

        /// <summary>
        /// StartupCommand is the command the sandbox keeps running in the background. Absent when it has none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("startup_command")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>))]
        public global::LangSmith.OneOf<string, global::System.Collections.Generic.IList<string>>? StartupCommand { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public string? Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status_message")]
        public string? StatusMessage { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stopped_at")]
        public string? StoppedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        public string? UpdatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_by")]
        public string? UpdatedBy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("vcpus")]
        public int? Vcpus { get; set; }

        /// <summary>
        /// Volumes (beta) are the volumes attached to the sandbox, in slot order. Absent when the workspace does not have sandbox volumes enabled.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("volumes")]
        public global::System.Collections.Generic.IList<global::LangSmith.SandboxesSandboxVolumeResponse>? Volumes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesSandboxResponse" /> class.
        /// </summary>
        /// <param name="accessDelegation">
        /// AccessDelegation is the LangSmith access this sandbox was granted, absent when it has none. It is reported exactly as it was requested at create.
        /// </param>
        /// <param name="architecture">
        /// Architecture is the CPU architecture the sandbox runs on, that of the snapshot it was created from. Absent when that<br/>
        /// snapshot predates recording its architecture or no longer exists.
        /// </param>
        /// <param name="cpuMillicores"></param>
        /// <param name="createdAt"></param>
        /// <param name="createdBy"></param>
        /// <param name="dataplaneUrl"></param>
        /// <param name="deleteAfterStopSeconds"></param>
        /// <param name="fsCapacityBytes"></param>
        /// <param name="id"></param>
        /// <param name="idleTtlSeconds"></param>
        /// <param name="labels"></param>
        /// <param name="memBytes"></param>
        /// <param name="mountConfig"></param>
        /// <param name="name"></param>
        /// <param name="nestedVirtualization">
        /// NestedVirtualization reports whether the sandbox asked to run virtual machines of its own. It takes effect only<br/>
        /// while its organization has nested virtualization enabled, from the sandbox's next start.
        /// </param>
        /// <param name="persistent">
        /// Persistent reports whether the sandbox keeps its filesystem across stops. When false, its writes are discarded whenever it stops and it is not charged for storage.
        /// </param>
        /// <param name="preserveMemoryOnStop"></param>
        /// <param name="proxyConfig"></param>
        /// <param name="runConfig">
        /// RunConfig is what the sandbox's commands run with: the user, working directory and base env beneath env_vars.
        /// </param>
        /// <param name="sizeClass"></param>
        /// <param name="snapshotId"></param>
        /// <param name="startupCommand">
        /// StartupCommand is the command the sandbox keeps running in the background. Absent when it has none.
        /// </param>
        /// <param name="status"></param>
        /// <param name="statusMessage"></param>
        /// <param name="stoppedAt"></param>
        /// <param name="updatedAt"></param>
        /// <param name="updatedBy"></param>
        /// <param name="vcpus"></param>
        /// <param name="volumes">
        /// Volumes (beta) are the volumes attached to the sandbox, in slot order. Absent when the workspace does not have sandbox volumes enabled.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxesSandboxResponse(
            global::LangSmith.SandboxesAccessDelegation? accessDelegation,
            global::LangSmith.SandboxesSandboxResponseArchitecture? architecture,
            int? cpuMillicores,
            string? createdAt,
            string? createdBy,
            string? dataplaneUrl,
            int? deleteAfterStopSeconds,
            long? fsCapacityBytes,
            string? id,
            int? idleTtlSeconds,
            global::System.Collections.Generic.Dictionary<string, string>? labels,
            long? memBytes,
            global::LangSmith.SandboxesSandboxMountConfig? mountConfig,
            string? name,
            bool? nestedVirtualization,
            bool? persistent,
            bool? preserveMemoryOnStop,
            global::LangSmith.SandboxesProxyConfig? proxyConfig,
            global::LangSmith.SandboxapiRunConfig? runConfig,
            string? sizeClass,
            string? snapshotId,
            global::LangSmith.OneOf<string, global::System.Collections.Generic.IList<string>>? startupCommand,
            string? status,
            string? statusMessage,
            string? stoppedAt,
            string? updatedAt,
            string? updatedBy,
            int? vcpus,
            global::System.Collections.Generic.IList<global::LangSmith.SandboxesSandboxVolumeResponse>? volumes)
        {
            this.AccessDelegation = accessDelegation;
            this.Architecture = architecture;
            this.CpuMillicores = cpuMillicores;
            this.CreatedAt = createdAt;
            this.CreatedBy = createdBy;
            this.DataplaneUrl = dataplaneUrl;
            this.DeleteAfterStopSeconds = deleteAfterStopSeconds;
            this.FsCapacityBytes = fsCapacityBytes;
            this.Id = id;
            this.IdleTtlSeconds = idleTtlSeconds;
            this.Labels = labels;
            this.MemBytes = memBytes;
            this.MountConfig = mountConfig;
            this.Name = name;
            this.NestedVirtualization = nestedVirtualization;
            this.Persistent = persistent;
            this.PreserveMemoryOnStop = preserveMemoryOnStop;
            this.ProxyConfig = proxyConfig;
            this.RunConfig = runConfig;
            this.SizeClass = sizeClass;
            this.SnapshotId = snapshotId;
            this.StartupCommand = startupCommand;
            this.Status = status;
            this.StatusMessage = statusMessage;
            this.StoppedAt = stoppedAt;
            this.UpdatedAt = updatedAt;
            this.UpdatedBy = updatedBy;
            this.Vcpus = vcpus;
            this.Volumes = volumes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesSandboxResponse" /> class.
        /// </summary>
        public SandboxesSandboxResponse()
        {
        }

    }
}