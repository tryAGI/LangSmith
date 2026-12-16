
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Fields to update a repo
    /// </summary>
    public sealed partial class UpdateRepoRequest
    {
        /// <summary>
        /// New description. Omitted fields keep their current value.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// New markdown readme.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("readme")]
        public string? Readme { get; set; }

        /// <summary>
        /// Labels for the repo, replacing the current list.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tags")]
        public global::System.Collections.Generic.IList<string>? Tags { get; set; }

        /// <summary>
        /// Make the repo public or private. Changing it requires the prompts:make-public permission.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_public")]
        public bool? IsPublic { get; set; }

        /// <summary>
        /// Archive the repo (true) or restore it (false). Archived repos are hidden from lists by default.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_archived")]
        public bool? IsArchived { get; set; }

        /// <summary>
        /// Turn restricted mode on or off. Turning it on requires the prompts:tag permission; turning it off requires being an owner of the repo.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("restricted_mode")]
        public bool? RestrictedMode { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateRepoRequest" /> class.
        /// </summary>
        /// <param name="description">
        /// New description. Omitted fields keep their current value.
        /// </param>
        /// <param name="readme">
        /// New markdown readme.
        /// </param>
        /// <param name="tags">
        /// Labels for the repo, replacing the current list.
        /// </param>
        /// <param name="isPublic">
        /// Make the repo public or private. Changing it requires the prompts:make-public permission.
        /// </param>
        /// <param name="isArchived">
        /// Archive the repo (true) or restore it (false). Archived repos are hidden from lists by default.
        /// </param>
        /// <param name="restrictedMode">
        /// Turn restricted mode on or off. Turning it on requires the prompts:tag permission; turning it off requires being an owner of the repo.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateRepoRequest(
            string? description,
            string? readme,
            global::System.Collections.Generic.IList<string>? tags,
            bool? isPublic,
            bool? isArchived,
            bool? restrictedMode)
        {
            this.Description = description;
            this.Readme = readme;
            this.Tags = tags;
            this.IsPublic = isPublic;
            this.IsArchived = isArchived;
            this.RestrictedMode = restrictedMode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateRepoRequest" /> class.
        /// </summary>
        public UpdateRepoRequest()
        {
        }

    }
}