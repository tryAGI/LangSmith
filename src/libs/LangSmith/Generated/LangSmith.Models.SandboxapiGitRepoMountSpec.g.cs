
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxapiGitRepoMountSpec
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("git")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.SandboxapiGitMountSpec Git { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mount_path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string MountPath { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("read_only")]
        public bool? ReadOnly { get; set; }

        /// <summary>
        /// RefreshIntervalSeconds is the longest a bucket or git mount goes without picking up a change made at its source, such as an object another client added to the bucket.<br/>
        /// Defaults to 300 for bucket mounts and 30 for git mounts. A bucket mount lists each directory it reads again once per interval, so a short interval on a very large directory slows access to it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("refresh_interval_seconds")]
        public int? RefreshIntervalSeconds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.SandboxapiMountKindJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.SandboxapiMountKind Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiGitRepoMountSpec" /> class.
        /// </summary>
        /// <param name="git"></param>
        /// <param name="id"></param>
        /// <param name="mountPath"></param>
        /// <param name="type"></param>
        /// <param name="readOnly"></param>
        /// <param name="refreshIntervalSeconds">
        /// RefreshIntervalSeconds is the longest a bucket or git mount goes without picking up a change made at its source, such as an object another client added to the bucket.<br/>
        /// Defaults to 300 for bucket mounts and 30 for git mounts. A bucket mount lists each directory it reads again once per interval, so a short interval on a very large directory slows access to it.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxapiGitRepoMountSpec(
            global::LangSmith.SandboxapiGitMountSpec git,
            string id,
            string mountPath,
            global::LangSmith.SandboxapiMountKind type,
            bool? readOnly,
            int? refreshIntervalSeconds)
        {
            this.Git = git ?? throw new global::System.ArgumentNullException(nameof(git));
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.MountPath = mountPath ?? throw new global::System.ArgumentNullException(nameof(mountPath));
            this.ReadOnly = readOnly;
            this.RefreshIntervalSeconds = refreshIntervalSeconds;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiGitRepoMountSpec" /> class.
        /// </summary>
        public SandboxapiGitRepoMountSpec()
        {
        }

    }
}