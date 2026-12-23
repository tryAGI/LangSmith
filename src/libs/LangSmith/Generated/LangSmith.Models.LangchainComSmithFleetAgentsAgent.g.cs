
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class LangchainComSmithFleetAgentsAgent
    {
        /// <summary>
        /// The caller's access level on this agent.<br/>
        /// Example: write
        /// </summary>
        /// <example>write</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("access_level")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.LangchainComSmithFleetAgentsAgentAccessLevelJsonConverter))]
        public global::LangSmith.LangchainComSmithFleetAgentsAgentAccessLevel? AccessLevel { get; set; }

        /// <summary>
        /// Example: 2026-10-05T15:00:00Z
        /// </summary>
        /// <example>2026-10-05T15:00:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("archived_at")]
        public global::System.DateTime? ArchivedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("backend")]
        public global::LangSmith.AgentsAgentBackend? Backend { get; set; }

        /// <summary>
        /// True when the caller may share or delete this agent. Set only when per-resource grants are enabled.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_manage")]
        public bool? CanManage { get; set; }

        /// <summary>
        /// Example: 2026-01-15T09:30:00Z
        /// </summary>
        /// <example>2026-01-15T09:30:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Example: Researches topics and drafts summaries.
        /// </summary>
        /// <example>Researches topics and drafts summaries.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("display")]
        public global::LangSmith.AgentsAgentDisplay? Display { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extras")]
        public object? Extras { get; set; }

        /// <summary>
        /// Raw file map. Returned only when `include_files=true`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("files")]
        public global::System.Collections.Generic.Dictionary<string, global::LangSmith.AgentsFileEntry>? Files { get; set; }

        /// <summary>
        /// Example: 11111111-1111-1111-1111-111111111111
        /// </summary>
        /// <example>11111111-1111-1111-1111-111111111111</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public global::System.Guid? Id { get; set; }

        /// <summary>
        /// Deprecated: use `system_prompt`. Echoed alongside `system_prompt` with<br/>
        /// the same value for backwards compatibility.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        /// True when the caller owns this agent.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_owner")]
        public bool? IsOwner { get; set; }

        /// <summary>
        /// True when a workspace admin has locked the agent. A locked agent can't start runs or call tools.<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("locked")]
        public bool? Locked { get; set; }

        /// <summary>
        /// Example: 2026-11-01T00:00:00Z
        /// </summary>
        /// <example>2026-11-01T00:00:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("locked_at")]
        public global::System.DateTime? LockedAt { get; set; }

        /// <summary>
        /// The user who locked the agent. Empty when a service API key locked it.<br/>
        /// Example: 7f8e9d0c-1b2a-3948-5766-8594a3b2c1d0
        /// </summary>
        /// <example>7f8e9d0c-1b2a-3948-5766-8594a3b2c1d0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("locked_by")]
        public global::System.Guid? LockedBy { get; set; }

        /// <summary>
        /// The service API key that locked the agent, when no user did.<br/>
        /// Example: 3c2b1a09-8f7e-4d6c-5b4a-392817061524
        /// </summary>
        /// <example>3c2b1a09-8f7e-4d6c-5b4a-392817061524</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("locked_by_api_key_id")]
        public global::System.Guid? LockedByApiKeyId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public global::LangSmith.AgentsAgentModel? Model { get; set; }

        /// <summary>
        /// Example: Research Assistant
        /// </summary>
        /// <example>Research Assistant</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("options")]
        public global::LangSmith.AgentsAgentOptions? Options { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("owner")]
        public global::LangSmith.UsersUserRef? Owner { get; set; }

        /// <summary>
        /// Example: 7f8e9d0c-1b2a-3948-5766-8594a3b2c1d0
        /// </summary>
        /// <example>7f8e9d0c-1b2a-3948-5766-8594a3b2c1d0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("owner_id")]
        public global::System.Guid? OwnerId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("permissions")]
        public global::LangSmith.AgentsAgentPermissions? Permissions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("registry")]
        public global::LangSmith.AgentsAgentRegistry? Registry { get; set; }

        /// <summary>
        /// Opaque identifier for the agent's current revision.<br/>
        /// Example: rev_3f9a2b1c
        /// </summary>
        /// <example>rev_3f9a2b1c</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("revision")]
        public string? Revision { get; set; }

        /// <summary>
        /// Subagents parsed from `subagents/&lt;name&gt;/AGENTS.md` + `subagents/&lt;name&gt;/tools.json`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subagents")]
        public global::System.Collections.Generic.IList<global::LangSmith.AgentsSubagentSpec>? Subagents { get; set; }

        /// <summary>
        /// Agent system prompt parsed from `AGENTS.md`.<br/>
        /// Example: You are a helpful research assistant.
        /// </summary>
        /// <example>You are a helpful research assistant.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("system_prompt")]
        public string? SystemPrompt { get; set; }

        /// <summary>
        /// Tool config parsed from `tools.json`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        public global::LangSmith.AgentsToolsConfig? Tools { get; set; }

        /// <summary>
        /// The tracing project the agent's runs are traced to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tracing")]
        public global::LangSmith.AgentsAgentTracing? Tracing { get; set; }

        /// <summary>
        /// Example: 2026-01-15T09:30:00Z
        /// </summary>
        /// <example>2026-01-15T09:30:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        public global::System.DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="LangchainComSmithFleetAgentsAgent" /> class.
        /// </summary>
        /// <param name="accessLevel">
        /// The caller's access level on this agent.<br/>
        /// Example: write
        /// </param>
        /// <param name="archivedAt">
        /// Example: 2026-10-05T15:00:00Z
        /// </param>
        /// <param name="backend"></param>
        /// <param name="canManage">
        /// True when the caller may share or delete this agent. Set only when per-resource grants are enabled.<br/>
        /// Example: true
        /// </param>
        /// <param name="createdAt">
        /// Example: 2026-01-15T09:30:00Z
        /// </param>
        /// <param name="description">
        /// Example: Researches topics and drafts summaries.
        /// </param>
        /// <param name="display"></param>
        /// <param name="extras"></param>
        /// <param name="files">
        /// Raw file map. Returned only when `include_files=true`.
        /// </param>
        /// <param name="id">
        /// Example: 11111111-1111-1111-1111-111111111111
        /// </param>
        /// <param name="instructions">
        /// Deprecated: use `system_prompt`. Echoed alongside `system_prompt` with<br/>
        /// the same value for backwards compatibility.
        /// </param>
        /// <param name="isOwner">
        /// True when the caller owns this agent.<br/>
        /// Example: true
        /// </param>
        /// <param name="locked">
        /// True when a workspace admin has locked the agent. A locked agent can't start runs or call tools.<br/>
        /// Example: false
        /// </param>
        /// <param name="lockedAt">
        /// Example: 2026-11-01T00:00:00Z
        /// </param>
        /// <param name="lockedBy">
        /// The user who locked the agent. Empty when a service API key locked it.<br/>
        /// Example: 7f8e9d0c-1b2a-3948-5766-8594a3b2c1d0
        /// </param>
        /// <param name="lockedByApiKeyId">
        /// The service API key that locked the agent, when no user did.<br/>
        /// Example: 3c2b1a09-8f7e-4d6c-5b4a-392817061524
        /// </param>
        /// <param name="model"></param>
        /// <param name="name">
        /// Example: Research Assistant
        /// </param>
        /// <param name="options"></param>
        /// <param name="owner"></param>
        /// <param name="ownerId">
        /// Example: 7f8e9d0c-1b2a-3948-5766-8594a3b2c1d0
        /// </param>
        /// <param name="permissions"></param>
        /// <param name="registry"></param>
        /// <param name="revision">
        /// Opaque identifier for the agent's current revision.<br/>
        /// Example: rev_3f9a2b1c
        /// </param>
        /// <param name="subagents">
        /// Subagents parsed from `subagents/&lt;name&gt;/AGENTS.md` + `subagents/&lt;name&gt;/tools.json`.
        /// </param>
        /// <param name="systemPrompt">
        /// Agent system prompt parsed from `AGENTS.md`.<br/>
        /// Example: You are a helpful research assistant.
        /// </param>
        /// <param name="tools">
        /// Tool config parsed from `tools.json`.
        /// </param>
        /// <param name="tracing">
        /// The tracing project the agent's runs are traced to.
        /// </param>
        /// <param name="updatedAt">
        /// Example: 2026-01-15T09:30:00Z
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LangchainComSmithFleetAgentsAgent(
            global::LangSmith.LangchainComSmithFleetAgentsAgentAccessLevel? accessLevel,
            global::System.DateTime? archivedAt,
            global::LangSmith.AgentsAgentBackend? backend,
            bool? canManage,
            global::System.DateTime? createdAt,
            string? description,
            global::LangSmith.AgentsAgentDisplay? display,
            object? extras,
            global::System.Collections.Generic.Dictionary<string, global::LangSmith.AgentsFileEntry>? files,
            global::System.Guid? id,
            string? instructions,
            bool? isOwner,
            bool? locked,
            global::System.DateTime? lockedAt,
            global::System.Guid? lockedBy,
            global::System.Guid? lockedByApiKeyId,
            global::LangSmith.AgentsAgentModel? model,
            string? name,
            global::LangSmith.AgentsAgentOptions? options,
            global::LangSmith.UsersUserRef? owner,
            global::System.Guid? ownerId,
            global::LangSmith.AgentsAgentPermissions? permissions,
            global::LangSmith.AgentsAgentRegistry? registry,
            string? revision,
            global::System.Collections.Generic.IList<global::LangSmith.AgentsSubagentSpec>? subagents,
            string? systemPrompt,
            global::LangSmith.AgentsToolsConfig? tools,
            global::LangSmith.AgentsAgentTracing? tracing,
            global::System.DateTime? updatedAt)
        {
            this.AccessLevel = accessLevel;
            this.ArchivedAt = archivedAt;
            this.Backend = backend;
            this.CanManage = canManage;
            this.CreatedAt = createdAt;
            this.Description = description;
            this.Display = display;
            this.Extras = extras;
            this.Files = files;
            this.Id = id;
            this.Instructions = instructions;
            this.IsOwner = isOwner;
            this.Locked = locked;
            this.LockedAt = lockedAt;
            this.LockedBy = lockedBy;
            this.LockedByApiKeyId = lockedByApiKeyId;
            this.Model = model;
            this.Name = name;
            this.Options = options;
            this.Owner = owner;
            this.OwnerId = ownerId;
            this.Permissions = permissions;
            this.Registry = registry;
            this.Revision = revision;
            this.Subagents = subagents;
            this.SystemPrompt = systemPrompt;
            this.Tools = tools;
            this.Tracing = tracing;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LangchainComSmithFleetAgentsAgent" /> class.
        /// </summary>
        public LangchainComSmithFleetAgentsAgent()
        {
        }

    }
}