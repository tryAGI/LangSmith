
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CommitsCreateCommitReq
    {
        /// <summary>
        /// Description is an optional human-readable note stored with the commit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Manifest is the serialized prompt object (LangChain JSON) to store as the new commit. A manifest identical to the latest commit is rejected with 409.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("manifest")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Manifest { get; set; }

        /// <summary>
        /// ParentCommit is the hash (8 to 64 characters) of the repository's latest commit. Omit it only for the first commit; any other value is rejected with 409.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parent_commit")]
        public string? ParentCommit { get; set; }

        /// <summary>
        /// SkipWebhooks allows skipping webhook notifications. Can be true (boolean) to skip all, or an array of webhook UUIDs to skip specific ones.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("skip_webhooks")]
        public object? SkipWebhooks { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CommitsCreateCommitReq" /> class.
        /// </summary>
        /// <param name="manifest">
        /// Manifest is the serialized prompt object (LangChain JSON) to store as the new commit. A manifest identical to the latest commit is rejected with 409.
        /// </param>
        /// <param name="description">
        /// Description is an optional human-readable note stored with the commit.
        /// </param>
        /// <param name="parentCommit">
        /// ParentCommit is the hash (8 to 64 characters) of the repository's latest commit. Omit it only for the first commit; any other value is rejected with 409.
        /// </param>
        /// <param name="skipWebhooks">
        /// SkipWebhooks allows skipping webhook notifications. Can be true (boolean) to skip all, or an array of webhook UUIDs to skip specific ones.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CommitsCreateCommitReq(
            object manifest,
            string? description,
            string? parentCommit,
            object? skipWebhooks)
        {
            this.Description = description;
            this.Manifest = manifest ?? throw new global::System.ArgumentNullException(nameof(manifest));
            this.ParentCommit = parentCommit;
            this.SkipWebhooks = skipWebhooks;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CommitsCreateCommitReq" /> class.
        /// </summary>
        public CommitsCreateCommitReq()
        {
        }

    }
}