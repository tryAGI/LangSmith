
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Fields to create a repo
    /// </summary>
    public sealed partial class CreateRepoRequest
    {
        /// <summary>
        /// IDs of resource tag values to apply to the new repo. At most 100.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tag_value_ids")]
        public global::System.Collections.Generic.IList<global::System.Guid>? TagValueIds { get; set; }

        /// <summary>
        /// Name of the repo, unique in the workspace: lowercase letters, digits, hyphens and underscores, starting with a letter.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repo_handle")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RepoHandle { get; set; }

        /// <summary>
        /// Short description of the repo.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Markdown readme shown on the repo page.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("readme")]
        public string? Readme { get; set; }

        /// <summary>
        /// Whether anyone can read the repo. Public repos are refused when the organization disables public sharing.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_public")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsPublic { get; set; }

        /// <summary>
        /// Free-form labels stored on the repo, for example a use case or model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tags")]
        public global::System.Collections.Generic.IList<string>? Tags { get; set; }

        /// <summary>
        /// Kind of repo: prompt (the default), file, agent or skill.<br/>
        /// Default Value: prompt
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repo_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.CreateRepoRequestRepoTypeJsonConverter))]
        public global::LangSmith.CreateRepoRequestRepoType? RepoType { get; set; }

        /// <summary>
        /// Where the repo comes from: internal or external.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        public global::LangSmith.CreateRepoRequestSource? Source { get; set; }

        /// <summary>
        /// When true, only the repo's owners can manage its tags and owners or delete it. The creator becomes the first owner.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("restricted_mode")]
        public bool? RestrictedMode { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateRepoRequest" /> class.
        /// </summary>
        /// <param name="repoHandle">
        /// Name of the repo, unique in the workspace: lowercase letters, digits, hyphens and underscores, starting with a letter.
        /// </param>
        /// <param name="isPublic">
        /// Whether anyone can read the repo. Public repos are refused when the organization disables public sharing.
        /// </param>
        /// <param name="tagValueIds">
        /// IDs of resource tag values to apply to the new repo. At most 100.
        /// </param>
        /// <param name="description">
        /// Short description of the repo.
        /// </param>
        /// <param name="readme">
        /// Markdown readme shown on the repo page.
        /// </param>
        /// <param name="tags">
        /// Free-form labels stored on the repo, for example a use case or model.
        /// </param>
        /// <param name="repoType">
        /// Kind of repo: prompt (the default), file, agent or skill.<br/>
        /// Default Value: prompt
        /// </param>
        /// <param name="source">
        /// Where the repo comes from: internal or external.
        /// </param>
        /// <param name="restrictedMode">
        /// When true, only the repo's owners can manage its tags and owners or delete it. The creator becomes the first owner.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateRepoRequest(
            string repoHandle,
            bool isPublic,
            global::System.Collections.Generic.IList<global::System.Guid>? tagValueIds,
            string? description,
            string? readme,
            global::System.Collections.Generic.IList<string>? tags,
            global::LangSmith.CreateRepoRequestRepoType? repoType,
            global::LangSmith.CreateRepoRequestSource? source,
            bool? restrictedMode)
        {
            this.TagValueIds = tagValueIds;
            this.RepoHandle = repoHandle ?? throw new global::System.ArgumentNullException(nameof(repoHandle));
            this.Description = description;
            this.Readme = readme;
            this.IsPublic = isPublic;
            this.Tags = tags;
            this.RepoType = repoType;
            this.Source = source;
            this.RestrictedMode = restrictedMode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateRepoRequest" /> class.
        /// </summary>
        public CreateRepoRequest()
        {
        }

    }
}