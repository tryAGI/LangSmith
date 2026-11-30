
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomappsCustomApp
    {
        /// <summary>
        /// Where the app is shown: none for a standalone app, annotation_queue or<br/>
        /// thread for an app shown alongside an annotation queue or a thread.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("context_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.CustomappsContextTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.CustomappsContextType ContextType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// The name of the user who created the app.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by")]
        public string? CreatedBy { get; set; }

        /// <summary>
        /// The bundle's version, incremented each time new files are published.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("current_version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int CurrentVersion { get; set; }

        /// <summary>
        /// The path of the bundle file that renders the app.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("entrypoint")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Entrypoint { get; set; }

        /// <summary>
        /// The app's bundle: file contents keyed by relative path. Only create, get<br/>
        /// and update return it, and the v2 get returns it only when include_files is<br/>
        /// true.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("files")]
        public global::System.Collections.Generic.Dictionary<string, string>? Files { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        /// Whether the app has been deployed. Lists hide undeployed apps unless<br/>
        /// include_undeployed is set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_deployed")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsDeployed { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Who can see the app: workspace for the workspace that owns it,<br/>
        /// organization for every workspace in the organization.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.CustomappsScopeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.CustomappsScope Scope { get; set; }

        /// <summary>
        /// The workspace that owns the app; null for an app shared with the whole<br/>
        /// organization.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tenant_id")]
        public global::System.Guid? TenantId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// The name of the user who last updated the app.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_by")]
        public string? UpdatedBy { get; set; }

        /// <summary>
        /// Views of the app over the last 7 days. Only list responses count views;<br/>
        /// other responses return 0.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("views_7d")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Views7d { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomappsCustomApp" /> class.
        /// </summary>
        /// <param name="contextType">
        /// Where the app is shown: none for a standalone app, annotation_queue or<br/>
        /// thread for an app shown alongside an annotation queue or a thread.
        /// </param>
        /// <param name="createdAt"></param>
        /// <param name="currentVersion">
        /// The bundle's version, incremented each time new files are published.
        /// </param>
        /// <param name="entrypoint">
        /// The path of the bundle file that renders the app.
        /// </param>
        /// <param name="id"></param>
        /// <param name="isDeployed">
        /// Whether the app has been deployed. Lists hide undeployed apps unless<br/>
        /// include_undeployed is set.
        /// </param>
        /// <param name="name"></param>
        /// <param name="scope">
        /// Who can see the app: workspace for the workspace that owns it,<br/>
        /// organization for every workspace in the organization.
        /// </param>
        /// <param name="updatedAt"></param>
        /// <param name="views7d">
        /// Views of the app over the last 7 days. Only list responses count views;<br/>
        /// other responses return 0.
        /// </param>
        /// <param name="createdBy">
        /// The name of the user who created the app.
        /// </param>
        /// <param name="files">
        /// The app's bundle: file contents keyed by relative path. Only create, get<br/>
        /// and update return it, and the v2 get returns it only when include_files is<br/>
        /// true.
        /// </param>
        /// <param name="tenantId">
        /// The workspace that owns the app; null for an app shared with the whole<br/>
        /// organization.
        /// </param>
        /// <param name="updatedBy">
        /// The name of the user who last updated the app.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomappsCustomApp(
            global::LangSmith.CustomappsContextType contextType,
            global::System.DateTime createdAt,
            int currentVersion,
            string entrypoint,
            global::System.Guid id,
            bool isDeployed,
            string name,
            global::LangSmith.CustomappsScope scope,
            global::System.DateTime updatedAt,
            int views7d,
            string? createdBy,
            global::System.Collections.Generic.Dictionary<string, string>? files,
            global::System.Guid? tenantId,
            string? updatedBy)
        {
            this.ContextType = contextType;
            this.CreatedAt = createdAt;
            this.CreatedBy = createdBy;
            this.CurrentVersion = currentVersion;
            this.Entrypoint = entrypoint ?? throw new global::System.ArgumentNullException(nameof(entrypoint));
            this.Files = files;
            this.Id = id;
            this.IsDeployed = isDeployed;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Scope = scope;
            this.TenantId = tenantId;
            this.UpdatedAt = updatedAt;
            this.UpdatedBy = updatedBy;
            this.Views7d = views7d;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomappsCustomApp" /> class.
        /// </summary>
        public CustomappsCustomApp()
        {
        }

    }
}