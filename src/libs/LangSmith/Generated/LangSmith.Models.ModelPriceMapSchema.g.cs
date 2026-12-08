
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// A model price entry used to compute the cost of LLM runs.
    /// </summary>
    public sealed partial class ModelPriceMapSchema
    {
        /// <summary>
        /// ID of the entry.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public global::System.Guid? Id { get; set; }

        /// <summary>
        /// Display name for the entry, usually the model name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Only price runs that started at or after this time. Null applies to runs from any time.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_time")]
        public global::System.DateTime? StartTime { get; set; }

        /// <summary>
        /// Workspace that owns the entry. Null for organization entries and for LangSmith default entries.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tenant_id")]
        public global::System.Guid? TenantId { get; set; }

        /// <summary>
        /// Organization that owns the entry, which every workspace in it prices against unless the workspace overrides it. Null otherwise.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organization_id")]
        public global::System.Guid? OrganizationId { get; set; }

        /// <summary>
        /// Which scope owns the entry. Server-assigned from the route that created it.<br/>
        /// Default Value: BUILTIN
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.ModelPriceMapSchemaScopeJsonConverter))]
        public global::LangSmith.ModelPriceMapSchemaScope? Scope { get; set; }

        /// <summary>
        /// Invocation parameter keys checked, in order, for the model name when the run does not report `ls_model_name` metadata.<br/>
        /// Default Value: [model, model_name, model_id, model_path, endpoint_name]
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("match_path")]
        public global::System.Collections.Generic.IList<string>? MatchPath { get; set; }

        /// <summary>
        /// Regular expression matched against the run's model name, for example `^gpt-4o-mini$`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("match_pattern")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string MatchPattern { get; set; }

        /// <summary>
        /// Saved model configuration this price belongs to. It prices only runs made through that configuration, such as LLM gateway requests, and takes precedence over prices matched by model name. Set exactly one of this and `match_pattern`; a request with both or neither is rejected with 422.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_config_id")]
        public global::System.Guid? ModelConfigId { get; set; }

        /// <summary>
        /// Cost in US dollars per input (prompt) token.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_cost")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string PromptCost { get; set; }

        /// <summary>
        /// Cost in US dollars per output (completion) token.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("completion_cost")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CompletionCost { get; set; }

        /// <summary>
        /// Cost in US dollars per input token for specific token types, keyed by the token detail name the run reports, for example `cache_read`. Input tokens not covered here are priced at `prompt_cost`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_cost_details")]
        public global::System.Collections.Generic.Dictionary<string, string>? PromptCostDetails { get; set; }

        /// <summary>
        /// Cost in US dollars per output token for specific token types, keyed by the token detail name the run reports, for example `audio`. Output tokens not covered here are priced at `completion_cost`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("completion_cost_details")]
        public global::System.Collections.Generic.Dictionary<string, string>? CompletionCostDetails { get; set; }

        /// <summary>
        /// Only price runs from this provider (the `ls_provider` metadata, case-insensitive), for example `openai` or `anthropic`. Null matches any provider.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public string? Provider { get; set; }

        /// <summary>
        /// Only price requests with more input tokens than this, for long-context pricing tiers. Null applies to every request.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_tokens_above")]
        public int? PromptTokensAbove { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelPriceMapSchema" /> class.
        /// </summary>
        /// <param name="name">
        /// Display name for the entry, usually the model name.
        /// </param>
        /// <param name="matchPattern">
        /// Regular expression matched against the run's model name, for example `^gpt-4o-mini$`.
        /// </param>
        /// <param name="promptCost">
        /// Cost in US dollars per input (prompt) token.
        /// </param>
        /// <param name="completionCost">
        /// Cost in US dollars per output (completion) token.
        /// </param>
        /// <param name="id">
        /// ID of the entry.
        /// </param>
        /// <param name="startTime">
        /// Only price runs that started at or after this time. Null applies to runs from any time.
        /// </param>
        /// <param name="tenantId">
        /// Workspace that owns the entry. Null for organization entries and for LangSmith default entries.
        /// </param>
        /// <param name="organizationId">
        /// Organization that owns the entry, which every workspace in it prices against unless the workspace overrides it. Null otherwise.
        /// </param>
        /// <param name="scope">
        /// Which scope owns the entry. Server-assigned from the route that created it.<br/>
        /// Default Value: BUILTIN
        /// </param>
        /// <param name="matchPath">
        /// Invocation parameter keys checked, in order, for the model name when the run does not report `ls_model_name` metadata.<br/>
        /// Default Value: [model, model_name, model_id, model_path, endpoint_name]
        /// </param>
        /// <param name="modelConfigId">
        /// Saved model configuration this price belongs to. It prices only runs made through that configuration, such as LLM gateway requests, and takes precedence over prices matched by model name. Set exactly one of this and `match_pattern`; a request with both or neither is rejected with 422.
        /// </param>
        /// <param name="promptCostDetails">
        /// Cost in US dollars per input token for specific token types, keyed by the token detail name the run reports, for example `cache_read`. Input tokens not covered here are priced at `prompt_cost`.
        /// </param>
        /// <param name="completionCostDetails">
        /// Cost in US dollars per output token for specific token types, keyed by the token detail name the run reports, for example `audio`. Output tokens not covered here are priced at `completion_cost`.
        /// </param>
        /// <param name="provider">
        /// Only price runs from this provider (the `ls_provider` metadata, case-insensitive), for example `openai` or `anthropic`. Null matches any provider.
        /// </param>
        /// <param name="promptTokensAbove">
        /// Only price requests with more input tokens than this, for long-context pricing tiers. Null applies to every request.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelPriceMapSchema(
            string name,
            string matchPattern,
            string promptCost,
            string completionCost,
            global::System.Guid? id,
            global::System.DateTime? startTime,
            global::System.Guid? tenantId,
            global::System.Guid? organizationId,
            global::LangSmith.ModelPriceMapSchemaScope? scope,
            global::System.Collections.Generic.IList<string>? matchPath,
            global::System.Guid? modelConfigId,
            global::System.Collections.Generic.Dictionary<string, string>? promptCostDetails,
            global::System.Collections.Generic.Dictionary<string, string>? completionCostDetails,
            string? provider,
            int? promptTokensAbove)
        {
            this.Id = id;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.StartTime = startTime;
            this.TenantId = tenantId;
            this.OrganizationId = organizationId;
            this.Scope = scope;
            this.MatchPath = matchPath;
            this.MatchPattern = matchPattern ?? throw new global::System.ArgumentNullException(nameof(matchPattern));
            this.ModelConfigId = modelConfigId;
            this.PromptCost = promptCost ?? throw new global::System.ArgumentNullException(nameof(promptCost));
            this.CompletionCost = completionCost ?? throw new global::System.ArgumentNullException(nameof(completionCost));
            this.PromptCostDetails = promptCostDetails;
            this.CompletionCostDetails = completionCostDetails;
            this.Provider = provider;
            this.PromptTokensAbove = promptTokensAbove;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelPriceMapSchema" /> class.
        /// </summary>
        public ModelPriceMapSchema()
        {
        }

    }
}