
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomappsUpdateCustomAppPayload
    {
        /// <summary>
        /// A new entrypoint. When files is sent, it must be one of them; otherwise<br/>
        /// it must name a file in the current bundle.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("entrypoint")]
        public string? Entrypoint { get; set; }

        /// <summary>
        /// A new bundle, replacing the whole current one: file contents keyed by<br/>
        /// relative path. Publishes a new version to every viewer.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("files")]
        public global::System.Collections.Generic.Dictionary<string, string>? Files { get; set; }

        /// <summary>
        /// A new name for the app.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// New source code for the app, replacing the stored source: a base64-encoded<br/>
        /// gzip tarball of at most 50 MiB.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_archive")]
        public string? SourceArchive { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomappsUpdateCustomAppPayload" /> class.
        /// </summary>
        /// <param name="entrypoint">
        /// A new entrypoint. When files is sent, it must be one of them; otherwise<br/>
        /// it must name a file in the current bundle.
        /// </param>
        /// <param name="files">
        /// A new bundle, replacing the whole current one: file contents keyed by<br/>
        /// relative path. Publishes a new version to every viewer.
        /// </param>
        /// <param name="name">
        /// A new name for the app.
        /// </param>
        /// <param name="sourceArchive">
        /// New source code for the app, replacing the stored source: a base64-encoded<br/>
        /// gzip tarball of at most 50 MiB.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomappsUpdateCustomAppPayload(
            string? entrypoint,
            global::System.Collections.Generic.Dictionary<string, string>? files,
            string? name,
            string? sourceArchive)
        {
            this.Entrypoint = entrypoint;
            this.Files = files;
            this.Name = name;
            this.SourceArchive = sourceArchive;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomappsUpdateCustomAppPayload" /> class.
        /// </summary>
        public CustomappsUpdateCustomAppPayload()
        {
        }

    }
}