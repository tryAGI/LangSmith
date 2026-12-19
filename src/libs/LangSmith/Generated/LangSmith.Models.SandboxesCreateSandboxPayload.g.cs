
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxesCreateSandboxPayload
    {
        /// <summary>
        /// AccessDelegation lets code inside the sandbox call the LangSmith API as you, with at most the permissions granted here. Omit for no access.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("access_delegation")]
        public global::LangSmith.SandboxesAccessDelegation? AccessDelegation { get; set; }

        /// <summary>
        /// Architecture is the CPU architecture to run the sandbox on: amd64 (x86-64) or arm64. With no snapshot named, or a<br/>
        /// system/ snapshot, the sandbox boots that architecture's build of it; any other snapshot must be built for it.<br/>
        /// Omitted, the sandbox runs on the architecture of its snapshot, or the deployment's default for a system snapshot.<br/>
        /// A deployment with no hosts of the architecture rejects the request.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("architecture")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.SandboxesCreateSandboxPayloadArchitectureJsonConverter))]
        public global::LangSmith.SandboxesCreateSandboxPayloadArchitecture? Architecture { get; set; }

        /// <summary>
        /// CPUMillicores optionally requests CPU at millicore granularity (e.g. 500 = 0.5 vCPU); takes precedence over VCPUs. Fractional (sub-vCPU) values are not available for every sandbox.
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
        [global::System.Text.Json.Serialization.JsonPropertyName("env_vars")]
        public global::System.Collections.Generic.Dictionary<string, string>? EnvVars { get; set; }

        /// <summary>
        /// Disk for the sandbox, in bytes; defaults to the snapshot's and cannot be smaller. A sandbox with persistent=false gets at most 16 GiB of disk per vCPU, so at most 256 GiB: omit CPU and it is derived from the disk, set it and a larger disk is rejected.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fs_capacity_bytes")]
        public long? FsCapacityBytes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("idle_ttl_seconds")]
        public int? IdleTtlSeconds { get; set; }

        /// <summary>
        /// Labels are free-form key/value metadata persisted with the sandbox and returned on reads. Labels from the source snapshot are inherited unless overridden here.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("labels")]
        public global::System.Collections.Generic.Dictionary<string, string>? Labels { get; set; }

        /// <summary>
        /// Memory for the sandbox, in bytes. Memory is tied to CPU at 4 GiB per vCPU: omit it and it follows that ratio; set it and it must stay within 50% of the ratio for the requested CPU, so a 1 vCPU sandbox accepts 2-6 GiB. Setting memory without CPU derives the CPU from the same ratio. Maximum 64 GiB.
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
        /// NestedVirtualization, when true, lets the sandbox run virtual machines of its own, for example with KVM.<br/>
        /// It requires an organization with nested virtualization enabled; a create that asks for it without that is<br/>
        /// rejected. When omitted, the sandbox takes its snapshot's setting, which defaults to false.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nested_virtualization")]
        public bool? NestedVirtualization { get; set; }

        /// <summary>
        /// Persistent keeps the sandbox's filesystem across stops (the default, true). Set it to false for a disposable sandbox: its writes are discarded whenever it stops, the next start boots it fresh from its snapshot, and it is never charged for storage. A sandbox that is not persistent cannot preserve memory on stop or have its filesystem captured as a snapshot (exporting a Docker image from it with docker_image still works), and some snapshots captured from other sandboxes cannot start one; such a create is rejected.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("persistent")]
        public bool? Persistent { get; set; }

        /// <summary>
        /// PreserveMemoryOnStop, when true, suspends the sandbox's memory on a<br/>
        /// voluntary stop (idle timeout or explicit stop) so the next start resumes<br/>
        /// from where it left off. Default false discards memory and keeps only the<br/>
        /// filesystem, so the next start is a cold boot. Restarts triggered by<br/>
        /// infrastructure maintenance always preserve memory regardless of this setting.<br/>
        /// Saved memory is deleted 7 days after the stop; a later start cold-boots.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("preserve_memory_on_stop")]
        public bool? PreserveMemoryOnStop { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("proxy_config")]
        public global::LangSmith.SandboxesProxyConfig? ProxyConfig { get; set; }

        /// <summary>
        /// RestoreMemory selects how the sandbox handles a snapshot's captured memory:<br/>
        ///   nil   → if-present: resume from memory when the snapshot has it, else cold-boot (default).<br/>
        ///   true  → always: resume from memory; rejected if the snapshot has none.<br/>
        ///   false → never: always cold-boot.<br/>
        /// A snapshot's memory is deleted 7 days after capture and then counts as<br/>
        /// none: the default cold-boots, and true is rejected.<br/>
        /// Applies to this request only.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("restore_memory")]
        public bool? RestoreMemory { get; set; }

        /// <summary>
        /// RunConfig overrides the snapshot's run config for this sandbox: user and<br/>
        /// work_dir replace the snapshot's, env_vars merge over it. The result is<br/>
        /// what the sandbox boots with, and what a snapshot captured from it carries.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("run_config")]
        public global::LangSmith.SandboxapiRunConfig? RunConfig { get; set; }

        /// <summary>
        /// Snapshot is a Docker-style name or name:tag reference to boot from. A bare name resolves to name:latest.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("snapshot")]
        public string? Snapshot { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("snapshot_id")]
        public string? SnapshotId { get; set; }

        /// <summary>
        /// SnapshotName is a synonym for Snapshot, accepted for compatibility with clients that predate it. Set one or the other.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("snapshot_name")]
        public string? SnapshotName { get; set; }

        /// <summary>
        /// StartupCommand is a command the sandbox keeps running in the background, as its run_config user and in its work_dir. It starts at<br/>
        /// create and at every start after a stop that discarded memory, and again whenever it exits: a second later at first, waiting twice as<br/>
        /// long after each quick exit, up to five minutes. It must stay in the foreground, as a container's main process does: once it exits,<br/>
        /// whatever it left running (`cmd &amp;`, a daemon that forked) is killed before it restarts. A start that restores memory keeps it running<br/>
        /// as it was. A string runs through the sandbox's shell; an array is an argv. Omitted, the sandbox takes its snapshot's; an empty<br/>
        /// string or array sets none.<br/>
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
        /// Volumes (beta) attaches existing volumes at mount paths inside the sandbox. At most 4; requires sandbox volumes to be enabled for your workspace. Attaching a volume requires being its creator or holding sandboxes:exec.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("volumes")]
        public global::System.Collections.Generic.IList<global::LangSmith.SandboxesVolumeMountRequest>? Volumes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesCreateSandboxPayload" /> class.
        /// </summary>
        /// <param name="accessDelegation">
        /// AccessDelegation lets code inside the sandbox call the LangSmith API as you, with at most the permissions granted here. Omit for no access.
        /// </param>
        /// <param name="architecture">
        /// Architecture is the CPU architecture to run the sandbox on: amd64 (x86-64) or arm64. With no snapshot named, or a<br/>
        /// system/ snapshot, the sandbox boots that architecture's build of it; any other snapshot must be built for it.<br/>
        /// Omitted, the sandbox runs on the architecture of its snapshot, or the deployment's default for a system snapshot.<br/>
        /// A deployment with no hosts of the architecture rejects the request.
        /// </param>
        /// <param name="cpuMillicores">
        /// CPUMillicores optionally requests CPU at millicore granularity (e.g. 500 = 0.5 vCPU); takes precedence over VCPUs. Fractional (sub-vCPU) values are not available for every sandbox.
        /// </param>
        /// <param name="deleteAfterStopSeconds"></param>
        /// <param name="envVars"></param>
        /// <param name="fsCapacityBytes">
        /// Disk for the sandbox, in bytes; defaults to the snapshot's and cannot be smaller. A sandbox with persistent=false gets at most 16 GiB of disk per vCPU, so at most 256 GiB: omit CPU and it is derived from the disk, set it and a larger disk is rejected.
        /// </param>
        /// <param name="idleTtlSeconds"></param>
        /// <param name="labels">
        /// Labels are free-form key/value metadata persisted with the sandbox and returned on reads. Labels from the source snapshot are inherited unless overridden here.
        /// </param>
        /// <param name="memBytes">
        /// Memory for the sandbox, in bytes. Memory is tied to CPU at 4 GiB per vCPU: omit it and it follows that ratio; set it and it must stay within 50% of the ratio for the requested CPU, so a 1 vCPU sandbox accepts 2-6 GiB. Setting memory without CPU derives the CPU from the same ratio. Maximum 64 GiB.
        /// </param>
        /// <param name="mountConfig"></param>
        /// <param name="name"></param>
        /// <param name="nestedVirtualization">
        /// NestedVirtualization, when true, lets the sandbox run virtual machines of its own, for example with KVM.<br/>
        /// It requires an organization with nested virtualization enabled; a create that asks for it without that is<br/>
        /// rejected. When omitted, the sandbox takes its snapshot's setting, which defaults to false.
        /// </param>
        /// <param name="persistent">
        /// Persistent keeps the sandbox's filesystem across stops (the default, true). Set it to false for a disposable sandbox: its writes are discarded whenever it stops, the next start boots it fresh from its snapshot, and it is never charged for storage. A sandbox that is not persistent cannot preserve memory on stop or have its filesystem captured as a snapshot (exporting a Docker image from it with docker_image still works), and some snapshots captured from other sandboxes cannot start one; such a create is rejected.
        /// </param>
        /// <param name="preserveMemoryOnStop">
        /// PreserveMemoryOnStop, when true, suspends the sandbox's memory on a<br/>
        /// voluntary stop (idle timeout or explicit stop) so the next start resumes<br/>
        /// from where it left off. Default false discards memory and keeps only the<br/>
        /// filesystem, so the next start is a cold boot. Restarts triggered by<br/>
        /// infrastructure maintenance always preserve memory regardless of this setting.<br/>
        /// Saved memory is deleted 7 days after the stop; a later start cold-boots.
        /// </param>
        /// <param name="proxyConfig"></param>
        /// <param name="restoreMemory">
        /// RestoreMemory selects how the sandbox handles a snapshot's captured memory:<br/>
        ///   nil   → if-present: resume from memory when the snapshot has it, else cold-boot (default).<br/>
        ///   true  → always: resume from memory; rejected if the snapshot has none.<br/>
        ///   false → never: always cold-boot.<br/>
        /// A snapshot's memory is deleted 7 days after capture and then counts as<br/>
        /// none: the default cold-boots, and true is rejected.<br/>
        /// Applies to this request only.
        /// </param>
        /// <param name="runConfig">
        /// RunConfig overrides the snapshot's run config for this sandbox: user and<br/>
        /// work_dir replace the snapshot's, env_vars merge over it. The result is<br/>
        /// what the sandbox boots with, and what a snapshot captured from it carries.
        /// </param>
        /// <param name="snapshot">
        /// Snapshot is a Docker-style name or name:tag reference to boot from. A bare name resolves to name:latest.
        /// </param>
        /// <param name="snapshotId"></param>
        /// <param name="snapshotName">
        /// SnapshotName is a synonym for Snapshot, accepted for compatibility with clients that predate it. Set one or the other.
        /// </param>
        /// <param name="startupCommand">
        /// StartupCommand is a command the sandbox keeps running in the background, as its run_config user and in its work_dir. It starts at<br/>
        /// create and at every start after a stop that discarded memory, and again whenever it exits: a second later at first, waiting twice as<br/>
        /// long after each quick exit, up to five minutes. It must stay in the foreground, as a container's main process does: once it exits,<br/>
        /// whatever it left running (`cmd &amp;`, a daemon that forked) is killed before it restarts. A start that restores memory keeps it running<br/>
        /// as it was. A string runs through the sandbox's shell; an array is an argv. Omitted, the sandbox takes its snapshot's; an empty<br/>
        /// string or array sets none.<br/>
        /// Anyone who can read the sandbox sees it, so pass credentials in run_config.env_vars, not on its command line.
        /// </param>
        /// <param name="tagValueIds"></param>
        /// <param name="vcpus"></param>
        /// <param name="volumes">
        /// Volumes (beta) attaches existing volumes at mount paths inside the sandbox. At most 4; requires sandbox volumes to be enabled for your workspace. Attaching a volume requires being its creator or holding sandboxes:exec.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxesCreateSandboxPayload(
            global::LangSmith.SandboxesAccessDelegation? accessDelegation,
            global::LangSmith.SandboxesCreateSandboxPayloadArchitecture? architecture,
            int? cpuMillicores,
            int? deleteAfterStopSeconds,
            global::System.Collections.Generic.Dictionary<string, string>? envVars,
            long? fsCapacityBytes,
            int? idleTtlSeconds,
            global::System.Collections.Generic.Dictionary<string, string>? labels,
            long? memBytes,
            global::LangSmith.SandboxesSandboxMountConfig? mountConfig,
            string? name,
            bool? nestedVirtualization,
            bool? persistent,
            bool? preserveMemoryOnStop,
            global::LangSmith.SandboxesProxyConfig? proxyConfig,
            bool? restoreMemory,
            global::LangSmith.SandboxapiRunConfig? runConfig,
            string? snapshot,
            string? snapshotId,
            string? snapshotName,
            global::LangSmith.OneOf<string, global::System.Collections.Generic.IList<string>>? startupCommand,
            global::System.Collections.Generic.IList<string>? tagValueIds,
            int? vcpus,
            global::System.Collections.Generic.IList<global::LangSmith.SandboxesVolumeMountRequest>? volumes)
        {
            this.AccessDelegation = accessDelegation;
            this.Architecture = architecture;
            this.CpuMillicores = cpuMillicores;
            this.DeleteAfterStopSeconds = deleteAfterStopSeconds;
            this.EnvVars = envVars;
            this.FsCapacityBytes = fsCapacityBytes;
            this.IdleTtlSeconds = idleTtlSeconds;
            this.Labels = labels;
            this.MemBytes = memBytes;
            this.MountConfig = mountConfig;
            this.Name = name;
            this.NestedVirtualization = nestedVirtualization;
            this.Persistent = persistent;
            this.PreserveMemoryOnStop = preserveMemoryOnStop;
            this.ProxyConfig = proxyConfig;
            this.RestoreMemory = restoreMemory;
            this.RunConfig = runConfig;
            this.Snapshot = snapshot;
            this.SnapshotId = snapshotId;
            this.SnapshotName = snapshotName;
            this.StartupCommand = startupCommand;
            this.TagValueIds = tagValueIds;
            this.Vcpus = vcpus;
            this.Volumes = volumes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesCreateSandboxPayload" /> class.
        /// </summary>
        public SandboxesCreateSandboxPayload()
        {
        }

    }
}