
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxesCaptureSnapshotPayload
    {
        /// <summary>
        /// if omitted, creates a fresh checkpoint from the running VM
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("checkpoint")]
        public string? Checkpoint { get; set; }

        /// <summary>
        /// Must be true when the included settings hold literal secret values (opaque values rather than workspace secret references, and any env var value), acknowledging that the snapshot stores them and every sandbox created from it can use them.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("confirm_allow_snapshot_secret_values")]
        public bool? ConfirmAllowSnapshotSecretValues { get; set; }

        /// <summary>
        /// Description says what this snapshot's image can do, so a caller can hand it to an agent as a capability summary. At most 1024 characters.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// sandbox-local Docker image to export
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("docker_image")]
        public string? DockerImage { get; set; }

        /// <summary>
        /// required for Docker image export unless the sandbox has a capacity
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fs_capacity_bytes")]
        public long? FsCapacityBytes { get; set; }

        /// <summary>
        /// ImageConfig sets the command and ports the snapshot records, as a Docker image's ENTRYPOINT, CMD and EXPOSE do. By default a capture keeps<br/>
        /// those of the snapshot the sandbox was created from; each field given here replaces that one, and an empty list clears it. A function<br/>
        /// serving the snapshot runs this command and listens on its one exposed port.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("image_config")]
        public global::LangSmith.SandboxesSnapshotImageConfig? ImageConfig { get; set; }

        /// <summary>
        /// Sandbox settings to carry into the snapshot. Sandboxes created from it start with each carried setting their create request leaves unset: "mounts" (the mount_config, with its auth), "proxy_config", "env_vars", "resources" (CPU and memory), "lifecycle" (idle_ttl_seconds, delete_after_stop_seconds, preserve_memory_on_stop), and "labels" (merged under this request's labels; reserved com.langchain.* labels are left out). "all" names every one of these. VM memory is captured with include_memory, not here. Warning: mounts, proxy_config and env_vars carry the sandbox's credentials, and every sandbox created from the snapshot can use them.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("include")]
        public global::System.Collections.Generic.IList<global::LangSmith.SandboxesCaptureSnapshotPayloadIncludeItem>? Include { get; set; }

        /// <summary>
        /// IncludeMemory, when true, captures a full VM memory snapshot<br/>
        /// alongside the filesystem clone. Only honored when the sandbox is running<br/>
        /// AND Checkpoint is omitted (i.e. a fresh in-VM checkpoint is requested).<br/>
        /// Defaults to false to keep snapshots small unless memory restore is<br/>
        /// explicitly desired. The memory is deleted 7 days after capture; after<br/>
        /// that, sandboxes created from the snapshot cold-boot from its filesystem.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("include_memory")]
        public bool? IncludeMemory { get; set; }

        /// <summary>
        /// Labels seed the captured snapshot's labels.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("labels")]
        public global::System.Collections.Generic.Dictionary<string, string>? Labels { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// RunConfig overrides the runtime configuration the snapshot carries: for a<br/>
        /// docker_image export, the image's USER, WORKDIR and ENV; for a capture of<br/>
        /// the running VM, the sandbox's own. user and work_dir replace, env_vars<br/>
        /// merge.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("run_config")]
        public global::LangSmith.SandboxapiRunConfig? RunConfig { get; set; }

        /// <summary>
        /// StartupCommand replaces the command the snapshot carries for sandboxes created from it to keep running in the background. By default a capture of the running VM keeps the sandbox's own and a docker_image export carries none; an empty string or<br/>
        /// array sets none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("startup_command")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>))]
        public global::LangSmith.OneOf<string, global::System.Collections.Generic.IList<string>>? StartupCommand { get; set; }

        /// <summary>
        /// mutable Docker-style tag; defaults to "latest"
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tag")]
        public string? Tag { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesCaptureSnapshotPayload" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="checkpoint">
        /// if omitted, creates a fresh checkpoint from the running VM
        /// </param>
        /// <param name="confirmAllowSnapshotSecretValues">
        /// Must be true when the included settings hold literal secret values (opaque values rather than workspace secret references, and any env var value), acknowledging that the snapshot stores them and every sandbox created from it can use them.
        /// </param>
        /// <param name="description">
        /// Description says what this snapshot's image can do, so a caller can hand it to an agent as a capability summary. At most 1024 characters.
        /// </param>
        /// <param name="dockerImage">
        /// sandbox-local Docker image to export
        /// </param>
        /// <param name="fsCapacityBytes">
        /// required for Docker image export unless the sandbox has a capacity
        /// </param>
        /// <param name="imageConfig">
        /// ImageConfig sets the command and ports the snapshot records, as a Docker image's ENTRYPOINT, CMD and EXPOSE do. By default a capture keeps<br/>
        /// those of the snapshot the sandbox was created from; each field given here replaces that one, and an empty list clears it. A function<br/>
        /// serving the snapshot runs this command and listens on its one exposed port.
        /// </param>
        /// <param name="include">
        /// Sandbox settings to carry into the snapshot. Sandboxes created from it start with each carried setting their create request leaves unset: "mounts" (the mount_config, with its auth), "proxy_config", "env_vars", "resources" (CPU and memory), "lifecycle" (idle_ttl_seconds, delete_after_stop_seconds, preserve_memory_on_stop), and "labels" (merged under this request's labels; reserved com.langchain.* labels are left out). "all" names every one of these. VM memory is captured with include_memory, not here. Warning: mounts, proxy_config and env_vars carry the sandbox's credentials, and every sandbox created from the snapshot can use them.
        /// </param>
        /// <param name="includeMemory">
        /// IncludeMemory, when true, captures a full VM memory snapshot<br/>
        /// alongside the filesystem clone. Only honored when the sandbox is running<br/>
        /// AND Checkpoint is omitted (i.e. a fresh in-VM checkpoint is requested).<br/>
        /// Defaults to false to keep snapshots small unless memory restore is<br/>
        /// explicitly desired. The memory is deleted 7 days after capture; after<br/>
        /// that, sandboxes created from the snapshot cold-boot from its filesystem.
        /// </param>
        /// <param name="labels">
        /// Labels seed the captured snapshot's labels.
        /// </param>
        /// <param name="runConfig">
        /// RunConfig overrides the runtime configuration the snapshot carries: for a<br/>
        /// docker_image export, the image's USER, WORKDIR and ENV; for a capture of<br/>
        /// the running VM, the sandbox's own. user and work_dir replace, env_vars<br/>
        /// merge.
        /// </param>
        /// <param name="startupCommand">
        /// StartupCommand replaces the command the snapshot carries for sandboxes created from it to keep running in the background. By default a capture of the running VM keeps the sandbox's own and a docker_image export carries none; an empty string or<br/>
        /// array sets none.
        /// </param>
        /// <param name="tag">
        /// mutable Docker-style tag; defaults to "latest"
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxesCaptureSnapshotPayload(
            string name,
            string? checkpoint,
            bool? confirmAllowSnapshotSecretValues,
            string? description,
            string? dockerImage,
            long? fsCapacityBytes,
            global::LangSmith.SandboxesSnapshotImageConfig? imageConfig,
            global::System.Collections.Generic.IList<global::LangSmith.SandboxesCaptureSnapshotPayloadIncludeItem>? include,
            bool? includeMemory,
            global::System.Collections.Generic.Dictionary<string, string>? labels,
            global::LangSmith.SandboxapiRunConfig? runConfig,
            global::LangSmith.OneOf<string, global::System.Collections.Generic.IList<string>>? startupCommand,
            string? tag)
        {
            this.Checkpoint = checkpoint;
            this.ConfirmAllowSnapshotSecretValues = confirmAllowSnapshotSecretValues;
            this.Description = description;
            this.DockerImage = dockerImage;
            this.FsCapacityBytes = fsCapacityBytes;
            this.ImageConfig = imageConfig;
            this.Include = include;
            this.IncludeMemory = includeMemory;
            this.Labels = labels;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.RunConfig = runConfig;
            this.StartupCommand = startupCommand;
            this.Tag = tag;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesCaptureSnapshotPayload" /> class.
        /// </summary>
        public SandboxesCaptureSnapshotPayload()
        {
        }

    }
}