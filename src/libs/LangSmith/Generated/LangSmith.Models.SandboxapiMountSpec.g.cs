
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonPolymorphic(
        TypeDiscriminatorPropertyName = "type",
        IgnoreUnrecognizedTypeDiscriminators = true,
        UnknownDerivedTypeHandling = global::System.Text.Json.Serialization.JsonUnknownDerivedTypeHandling.FallBackToBaseType)]
    [global::System.Text.Json.Serialization.JsonDerivedType(typeof(global::LangSmith.SandboxapiAzureBlobContainerMountSpec), typeDiscriminator: "azure_blob")]
    [global::System.Text.Json.Serialization.JsonDerivedType(typeof(global::LangSmith.SandboxapiContextHubRepoMountSpec), typeDiscriminator: "contexthub")]
    [global::System.Text.Json.Serialization.JsonDerivedType(typeof(global::LangSmith.SandboxapiGCSBucketMountSpec), typeDiscriminator: "gcs")]
    [global::System.Text.Json.Serialization.JsonDerivedType(typeof(global::LangSmith.SandboxapiGitRepoMountSpec), typeDiscriminator: "git")]
    [global::System.Text.Json.Serialization.JsonDerivedType(typeof(global::LangSmith.SandboxapiS3BucketMountSpec), typeDiscriminator: "s3")]
    public partial class SandboxapiMountSpec
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("azure_blob")]
        public global::LangSmith.SandboxapiAzureBlobMountSpec? AzureBlob { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cache")]
        public global::LangSmith.SandboxapiMountCacheSpec? Cache { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contexthub")]
        public global::LangSmith.SandboxapiContextHubMountSpec? Contexthub { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("encryption")]
        public global::LangSmith.SandboxapiMountEncryptionSpec? Encryption { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gcs")]
        public global::LangSmith.SandboxapiGCSMountSpec? Gcs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("git")]
        public global::LangSmith.SandboxapiGitMountSpec? Git { get; set; }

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
        [global::System.Text.Json.Serialization.JsonPropertyName("s3")]
        public global::LangSmith.SandboxapiS3MountSpec? S3 { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiMountSpec" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mountPath"></param>
        /// <param name="azureBlob"></param>
        /// <param name="cache"></param>
        /// <param name="contexthub"></param>
        /// <param name="encryption"></param>
        /// <param name="gcs"></param>
        /// <param name="git"></param>
        /// <param name="readOnly"></param>
        /// <param name="refreshIntervalSeconds">
        /// RefreshIntervalSeconds is the longest a bucket or git mount goes without picking up a change made at its source, such as an object another client added to the bucket.<br/>
        /// Defaults to 300 for bucket mounts and 30 for git mounts. A bucket mount lists each directory it reads again once per interval, so a short interval on a very large directory slows access to it.
        /// </param>
        /// <param name="s3"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxapiMountSpec(
            string id,
            string mountPath,
            global::LangSmith.SandboxapiAzureBlobMountSpec? azureBlob,
            global::LangSmith.SandboxapiMountCacheSpec? cache,
            global::LangSmith.SandboxapiContextHubMountSpec? contexthub,
            global::LangSmith.SandboxapiMountEncryptionSpec? encryption,
            global::LangSmith.SandboxapiGCSMountSpec? gcs,
            global::LangSmith.SandboxapiGitMountSpec? git,
            bool? readOnly,
            int? refreshIntervalSeconds,
            global::LangSmith.SandboxapiS3MountSpec? s3)
        {
            this.AzureBlob = azureBlob;
            this.Cache = cache;
            this.Contexthub = contexthub;
            this.Encryption = encryption;
            this.Gcs = gcs;
            this.Git = git;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.MountPath = mountPath ?? throw new global::System.ArgumentNullException(nameof(mountPath));
            this.ReadOnly = readOnly;
            this.RefreshIntervalSeconds = refreshIntervalSeconds;
            this.S3 = s3;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiMountSpec" /> class.
        /// </summary>
        public SandboxapiMountSpec()
        {
        }

    }
}