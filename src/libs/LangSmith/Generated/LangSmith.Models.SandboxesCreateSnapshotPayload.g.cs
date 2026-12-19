
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxesCreateSnapshotPayload
    {
        /// <summary>
        /// Architecture is the CPU architecture to build the snapshot for: amd64 (x86-64) or arm64. The image must have a<br/>
        /// build for it, and sandboxes created from the snapshot run on it. Omitted, the snapshot is built for the deployment's<br/>
        /// default architecture. A deployment with no hosts of the architecture rejects the request.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("architecture")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.SandboxesCreateSnapshotPayloadArchitectureJsonConverter))]
        public global::LangSmith.SandboxesCreateSnapshotPayloadArchitecture? Architecture { get; set; }

        /// <summary>
        /// Description says what this snapshot's image can do, so a caller can hand it to an agent as a capability summary. At most 1024 characters.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("docker_image")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DockerImage { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fs_capacity_bytes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long FsCapacityBytes { get; set; }

        /// <summary>
        /// Labels seed the snapshot's labels, overriding any label of the same key derived from the Docker image.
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
        /// NestedVirtualization, when true, makes sandboxes created from this snapshot ask to run virtual machines of their<br/>
        /// own, unless their create request says otherwise. Default false.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nested_virtualization")]
        public bool? NestedVirtualization { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("registry_id")]
        public string? RegistryId { get; set; }

        /// <summary>
        /// RunConfig overrides the runtime configuration taken from the Docker image.<br/>
        /// Every sandbox created from the snapshot runs as the image's USER, in its<br/>
        /// WORKDIR, with its ENV beneath the sandbox's own env_vars; user and<br/>
        /// work_dir given here replace the image's, and env_vars merge over it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("run_config")]
        public global::LangSmith.SandboxapiRunConfig? RunConfig { get; set; }

        /// <summary>
        /// StartupCommand is what sandboxes created from the snapshot keep running in the background, unless their create request sets their<br/>
        /// own. A string runs through the sandbox's shell; an array is an argv. Unlike a Docker image's CMD, it runs in the<br/>
        /// background alongside the sandbox rather than as its main process.<br/>
        /// Anyone who can read the snapshot sees it, so pass credentials in run_config.env_vars, not on its command line.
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
        /// Initializes a new instance of the <see cref="SandboxesCreateSnapshotPayload" /> class.
        /// </summary>
        /// <param name="dockerImage"></param>
        /// <param name="fsCapacityBytes"></param>
        /// <param name="name"></param>
        /// <param name="architecture">
        /// Architecture is the CPU architecture to build the snapshot for: amd64 (x86-64) or arm64. The image must have a<br/>
        /// build for it, and sandboxes created from the snapshot run on it. Omitted, the snapshot is built for the deployment's<br/>
        /// default architecture. A deployment with no hosts of the architecture rejects the request.
        /// </param>
        /// <param name="description">
        /// Description says what this snapshot's image can do, so a caller can hand it to an agent as a capability summary. At most 1024 characters.
        /// </param>
        /// <param name="labels">
        /// Labels seed the snapshot's labels, overriding any label of the same key derived from the Docker image.
        /// </param>
        /// <param name="nestedVirtualization">
        /// NestedVirtualization, when true, makes sandboxes created from this snapshot ask to run virtual machines of their<br/>
        /// own, unless their create request says otherwise. Default false.
        /// </param>
        /// <param name="registryId"></param>
        /// <param name="runConfig">
        /// RunConfig overrides the runtime configuration taken from the Docker image.<br/>
        /// Every sandbox created from the snapshot runs as the image's USER, in its<br/>
        /// WORKDIR, with its ENV beneath the sandbox's own env_vars; user and<br/>
        /// work_dir given here replace the image's, and env_vars merge over it.
        /// </param>
        /// <param name="startupCommand">
        /// StartupCommand is what sandboxes created from the snapshot keep running in the background, unless their create request sets their<br/>
        /// own. A string runs through the sandbox's shell; an array is an argv. Unlike a Docker image's CMD, it runs in the<br/>
        /// background alongside the sandbox rather than as its main process.<br/>
        /// Anyone who can read the snapshot sees it, so pass credentials in run_config.env_vars, not on its command line.
        /// </param>
        /// <param name="tag">
        /// mutable Docker-style tag; defaults to "latest"
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxesCreateSnapshotPayload(
            string dockerImage,
            long fsCapacityBytes,
            string name,
            global::LangSmith.SandboxesCreateSnapshotPayloadArchitecture? architecture,
            string? description,
            global::System.Collections.Generic.Dictionary<string, string>? labels,
            bool? nestedVirtualization,
            string? registryId,
            global::LangSmith.SandboxapiRunConfig? runConfig,
            global::LangSmith.OneOf<string, global::System.Collections.Generic.IList<string>>? startupCommand,
            string? tag)
        {
            this.Architecture = architecture;
            this.Description = description;
            this.DockerImage = dockerImage ?? throw new global::System.ArgumentNullException(nameof(dockerImage));
            this.FsCapacityBytes = fsCapacityBytes;
            this.Labels = labels;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.NestedVirtualization = nestedVirtualization;
            this.RegistryId = registryId;
            this.RunConfig = runConfig;
            this.StartupCommand = startupCommand;
            this.Tag = tag;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesCreateSnapshotPayload" /> class.
        /// </summary>
        public SandboxesCreateSnapshotPayload()
        {
        }

    }
}