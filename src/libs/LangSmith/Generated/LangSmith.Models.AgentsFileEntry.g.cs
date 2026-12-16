
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentsFileEntry
    {
        /// <summary>
        /// Optional pin to a specific skill commit (`type=skill` only). Defaults to<br/>
        /// the repo's latest commit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("commit_id")]
        public string? CommitId { get; set; }

        /// <summary>
        /// File contents as a UTF-8 string, or base64 when `encoding` is `base64`.<br/>
        /// Required for `file` entries; must be empty for `skill` entries.<br/>
        /// Example: # AGENTS.md<br/>
        /// You are a helpful agent.
        /// </summary>
        /// <example>
        /// # AGENTS.md<br/>
        /// You are a helpful agent.
        /// </example>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        public string? Content { get; set; }

        /// <summary>
        /// `base64` when `content` is base64-encoded binary content; omitted for<br/>
        /// text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("encoding")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AgentsFileEntryEncodingJsonConverter))]
        public global::LangSmith.AgentsFileEntryEncoding? Encoding { get; set; }

        /// <summary>
        /// Workspace skill repo handle. Required when `type=skill`, otherwise empty.<br/>
        /// Resolve it with `GET /v1/fleet/skills/{skill_id}` — a skill's id is its repo_handle.<br/>
        /// Example: summarizer
        /// </summary>
        /// <example>summarizer</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("repo_handle")]
        public string? RepoHandle { get; set; }

        /// <summary>
        /// Entry kind. `file` (default) carries inline `content`; `skill` links a<br/>
        /// shared workspace skill repo via `repo_handle`.<br/>
        /// Example: file
        /// </summary>
        /// <example>file</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AgentsFileEntryTypeJsonConverter))]
        public global::LangSmith.AgentsFileEntryType? Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsFileEntry" /> class.
        /// </summary>
        /// <param name="commitId">
        /// Optional pin to a specific skill commit (`type=skill` only). Defaults to<br/>
        /// the repo's latest commit.
        /// </param>
        /// <param name="content">
        /// File contents as a UTF-8 string, or base64 when `encoding` is `base64`.<br/>
        /// Required for `file` entries; must be empty for `skill` entries.<br/>
        /// Example: # AGENTS.md<br/>
        /// You are a helpful agent.
        /// </param>
        /// <param name="encoding">
        /// `base64` when `content` is base64-encoded binary content; omitted for<br/>
        /// text.
        /// </param>
        /// <param name="repoHandle">
        /// Workspace skill repo handle. Required when `type=skill`, otherwise empty.<br/>
        /// Resolve it with `GET /v1/fleet/skills/{skill_id}` — a skill's id is its repo_handle.<br/>
        /// Example: summarizer
        /// </param>
        /// <param name="type">
        /// Entry kind. `file` (default) carries inline `content`; `skill` links a<br/>
        /// shared workspace skill repo via `repo_handle`.<br/>
        /// Example: file
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsFileEntry(
            string? commitId,
            string? content,
            global::LangSmith.AgentsFileEntryEncoding? encoding,
            string? repoHandle,
            global::LangSmith.AgentsFileEntryType? type)
        {
            this.CommitId = commitId;
            this.Content = content;
            this.Encoding = encoding;
            this.RepoHandle = repoHandle;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsFileEntry" /> class.
        /// </summary>
        public AgentsFileEntry()
        {
        }

    }
}