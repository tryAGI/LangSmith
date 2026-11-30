
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomappsCreateCustomAppPayload
    {
        /// <summary>
        /// Where the app is shown. Defaults to none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("context_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.CustomappsContextTypeJsonConverter))]
        public global::LangSmith.CustomappsContextType? ContextType { get; set; }

        /// <summary>
        /// The path of the bundle file that renders the app. Must be one of files.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("entrypoint")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Entrypoint { get; set; }

        /// <summary>
        /// The app's bundle: file contents keyed by relative path, at most 5 MiB in<br/>
        /// total.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("files")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> Files { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The app's source code, as a base64-encoded gzip tarball of at most 50 MiB.<br/>
        /// It is stored with the app; files is what runs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_archive")]
        public string? SourceArchive { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomappsCreateCustomAppPayload" /> class.
        /// </summary>
        /// <param name="entrypoint">
        /// The path of the bundle file that renders the app. Must be one of files.
        /// </param>
        /// <param name="files">
        /// The app's bundle: file contents keyed by relative path, at most 5 MiB in<br/>
        /// total.
        /// </param>
        /// <param name="name"></param>
        /// <param name="contextType">
        /// Where the app is shown. Defaults to none.
        /// </param>
        /// <param name="sourceArchive">
        /// The app's source code, as a base64-encoded gzip tarball of at most 50 MiB.<br/>
        /// It is stored with the app; files is what runs.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomappsCreateCustomAppPayload(
            string entrypoint,
            global::System.Collections.Generic.Dictionary<string, string> files,
            string name,
            global::LangSmith.CustomappsContextType? contextType,
            string? sourceArchive)
        {
            this.ContextType = contextType;
            this.Entrypoint = entrypoint ?? throw new global::System.ArgumentNullException(nameof(entrypoint));
            this.Files = files ?? throw new global::System.ArgumentNullException(nameof(files));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.SourceArchive = sourceArchive;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomappsCreateCustomAppPayload" /> class.
        /// </summary>
        public CustomappsCreateCustomAppPayload()
        {
        }

    }
}