
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AuthnOrganizationConfig
    {
        /// <summary>
        /// AgentBuilderEnabled indicates whether Agent Builder is enabled for the organization.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_builder_enabled")]
        public bool? AgentBuilderEnabled { get; set; }

        /// <summary>
        /// AllowCustomIframes indicates whether to allow custom iframes for trace rendering.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allow_custom_iframes")]
        public bool? AllowCustomIframes { get; set; }

        /// <summary>
        /// ArbitraryCostTrackingEnabled indicates whether arbitrary cost tracking flows are enabled
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("arbitrary_cost_tracking_enabled")]
        public bool? ArbitraryCostTrackingEnabled { get; set; }

        /// <summary>
        /// Indicates whether this org can provision BYOC data planes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("byoc_enabled")]
        public bool? ByocEnabled { get; set; }

        /// <summary>
        /// ByocExternalID is the organization's assigned AWS external ID, stored only in org config.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("byoc_external_id")]
        public string? ByocExternalId { get; set; }

        /// <summary>
        /// ByocMaxDataPlanes is the maximum number of BYOC data planes this org may have provisioned at once.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("byoc_max_data_planes")]
        public int? ByocMaxDataPlanes { get; set; }

        /// <summary>
        /// CanAddSeats indicates whether this org can invite new users based on their plan.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_add_seats")]
        public bool? CanAddSeats { get; set; }

        /// <summary>
        /// CanDisablePublicSharing indicates whether this org can disable public sharing of resources like traces, datasets, and prompts.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_disable_public_sharing")]
        public bool? CanDisablePublicSharing { get; set; }

        /// <summary>
        /// CanRestrictBrowserSecrets indicates whether the org can restrict browser-level secrets in the Playground (enterprise-only).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_restrict_browser_secrets")]
        public bool? CanRestrictBrowserSecrets { get; set; }

        /// <summary>
        /// CanSetApiKeyMaxExpiry indicates whether the org can set a maximum expiry duration for API keys (enterprise-only).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_set_api_key_max_expiry")]
        public bool? CanSetApiKeyMaxExpiry { get; set; }

        /// <summary>
        /// CanUseAbac indicates whether this org can use attribute-based access control policies.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_use_abac")]
        public bool? CanUseAbac { get; set; }

        /// <summary>
        /// CanUseAuditLogs indicates whether this org can use audit logging functionality.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_use_audit_logs")]
        public bool? CanUseAuditLogs { get; set; }

        /// <summary>
        /// CanUseBulkExport indicates whether this org can create bulk exports.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_use_bulk_export")]
        public bool? CanUseBulkExport { get; set; }

        /// <summary>
        /// CanUseLanggraphCloud indicates whether this org can use LangGraph Platform.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_use_langgraph_cloud")]
        public bool? CanUseLanggraphCloud { get; set; }

        /// <summary>
        /// CanUseLLMAuthProxy indicates whether the org can use the LLM auth proxy (enterprise-only).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_use_llm_auth_proxy")]
        public bool? CanUseLlmAuthProxy { get; set; }

        /// <summary>
        /// CanUseRbac indicates whether this org can create new users using roles based on their plan.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_use_rbac")]
        public bool? CanUseRbac { get; set; }

        /// <summary>
        /// CanUseSamlSso indicates whether this org can configure SAML SSO.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_use_saml_sso")]
        public bool? CanUseSamlSso { get; set; }

        /// <summary>
        /// CLIOEnabled indicates whether CLIO is enabled for this org.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("clio_enabled")]
        public bool? ClioEnabled { get; set; }

        /// <summary>
        /// CodeEvaluatorExecutionBatchSize is a per-org override for how many code-evaluator<br/>
        /// executions are grouped into a single ACE /execute request. nil uses the global<br/>
        /// default (RUN_RULES_CODE_EXECUTE_BATCH_SIZE). Consumed only by smith-backend; carried<br/>
        /// here so the value survives the org-config JSON round-trip into the Python auth payload.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code_evaluator_execution_batch_size")]
        public int? CodeEvaluatorExecutionBatchSize { get; set; }

        /// <summary>
        /// DatadogRumSessionSampleRate indicates the sampling rate for datadog RUM sessions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("datadog_rum_session_sample_rate")]
        public int? DatadogRumSessionSampleRate { get; set; }

        /// <summary>
        /// DemoLgpNewGraphEnabled indicates whether this org can use the demo page for creating new graphs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("demo_lgp_new_graph_enabled")]
        public bool? DemoLgpNewGraphEnabled { get; set; }

        /// <summary>
        /// DevZeroDeploymentsEnabled indicates whether the org can create development deployments that scale to zero.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dev_zero_deployments_enabled")]
        public bool? DevZeroDeploymentsEnabled { get; set; }

        /// <summary>
        /// EnableAlignEvaluators indicates whether to enable the align evaluators flow for this org.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_align_evaluators")]
        public bool? EnableAlignEvaluators { get; set; }

        /// <summary>
        /// Deprecated: EnableBurndownVsCommitView is retained for backward compatibility and is always false; contract-usage visibility is no longer gated on it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_burndown_vs_commit_view")]
        public bool? EnableBurndownVsCommitView { get; set; }

        /// <summary>
        /// EnableGranularUsageReporting indicates whether the org can use granular usage reporting.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_granular_usage_reporting")]
        public bool? EnableGranularUsageReporting { get; set; }

        /// <summary>
        /// EnableLanggraphPricing indicates whether to show Agent marketplace in Langgraph tab.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_langgraph_pricing")]
        public bool? EnableLanggraphPricing { get; set; }

        /// <summary>
        /// EnableLgpListenersPage indicates whether the lgp listeners page should be shown
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_lgp_listeners_page")]
        public bool? EnableLgpListenersPage { get; set; }

        /// <summary>
        /// EnableMarkdownInTracing indicates whether markdown is enabled in tracing
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_markdown_in_tracing")]
        public bool? EnableMarkdownInTracing { get; set; }

        /// <summary>
        /// EnablePricingRedesign indicates whether the pricing redesign is enabled
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_pricing_redesign")]
        public bool? EnablePricingRedesign { get; set; }

        /// <summary>
        /// EnableQueryingV2Endpoints indicates whether to enable the querying v2 endpoints for this org.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_querying_v2_endpoints")]
        public bool? EnableQueryingV2Endpoints { get; set; }

        /// <summary>
        /// EnableRunTreeStreaming indicates whether to enable the run tree streaming feature for this org.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_run_tree_streaming")]
        public bool? EnableRunTreeStreaming { get; set; }

        /// <summary>
        /// EnableThreadViewPlayground indicates whether to allow opening top-level thread view runs in the playground.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_thread_view_playground")]
        public bool? EnableThreadViewPlayground { get; set; }

        /// <summary>
        /// EnableThreadsImprovements indicates whether to enable the threads improvements feature for this org.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_threads_improvements")]
        public bool? EnableThreadsImprovements { get; set; }

        /// <summary>
        /// EngineDefaultEnabled is the plan-level Engine entitlement. An explicit false<br/>
        /// disables Engine for the organization outright; true and nil both defer to the<br/>
        /// organization's own engine_enabled setting.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("engine_default_enabled")]
        public bool? EngineDefaultEnabled { get; set; }

        /// <summary>
        /// EngineLCUSpendLimitMonthly is an optional Metronome-set monthly LCU spend limit<br/>
        /// for Engine. nil means no limit at this layer. Both the Metronome plan and customer<br/>
        /// custom fields use this single key; the plan-then-customer config merge means the<br/>
        /// customer value (when set) overwrites the plan value, so only the resolved value<br/>
        /// arrives here. The effective enforced limit is the minimum of this and the org admin<br/>
        /// limit (organizations.engine_lcu_spend_limit_monthly).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("engine_lcu_spend_limit_monthly")]
        public double? EngineLcuSpendLimitMonthly { get; set; }

        /// <summary>
        /// ExtendedTraceRetentionDisabled requires base retention for new traces and<br/>
        /// suppresses trace retention upgrades in every workspace of the organization.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extended_trace_retention_disabled")]
        public bool? ExtendedTraceRetentionDisabled { get; set; }

        /// <summary>
        /// FleetBuiltinModelsEnabled indicates whether the org can use Fleet's served<br/>
        /// built-in models (the Fast/Pro/Max tiers). Resolved from the Metronome<br/>
        /// plan/customer custom field, falling back to organizations.config; code<br/>
        /// default false (paid feature, fail-closed).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fleet_builtin_models_enabled")]
        public bool? FleetBuiltinModelsEnabled { get; set; }

        /// <summary>
        /// FleetLCUSpendLimitMonthly caps an org's monthly Fleet LCU spend, resolved from<br/>
        /// Metronome custom fields. nil or negative means unlimited; 0 blocks all runs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fleet_lcu_spend_limit_monthly")]
        public double? FleetLcuSpendLimitMonthly { get; set; }

        /// <summary>
        /// FleetUserModelKeysRequired requires Fleet agents to call models only with a key<br/>
        /// an agent editor attached from their own credentials, never workspace or org secrets.<br/>
        /// The general-purpose agent does not support this yet and still uses workspace keys.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fleet_user_model_keys_required")]
        public bool? FleetUserModelKeysRequired { get; set; }

        /// <summary>
        /// FreeDeploymentTTLDays is the lifetime in days of the free deployments this org<br/>
        /// creates; they are deleted when it ends and limited to the SERVERLESS_S tier.<br/>
        /// nil or a value &lt;= 0 means free deployments never expire.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("free_deployment_ttl_days")]
        public int? FreeDeploymentTtlDays { get; set; }

        /// <summary>
        /// GatewayPIIRedactionEnabled indicates whether this org can use PII<br/>
        /// detection/redaction inside gateway data protection (guard) policies.<br/>
        /// When this is off, PII-configured guard policies are unavailable as a<br/>
        /// whole. Set by Metronome entitlement, not admin-patchable.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gateway_pii_redaction_enabled")]
        public bool? GatewayPiiRedactionEnabled { get; set; }

        /// <summary>
        /// IPAllowlistEnabled indicates whether this org can configure and enforce IP allowlists.<br/>
        /// Set by Metronome entitlement, not admin-patchable.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ip_allowlist_enabled")]
        public bool? IpAllowlistEnabled { get; set; }

        /// <summary>
        /// IsAnonymous, when true, restricts members to viewing only themselves in<br/>
        /// member-listing endpoints.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_anonymous")]
        public bool? IsAnonymous { get; set; }

        /// <summary>
        /// KvDatasetMessageSupport indicates whether to use the new messages experience for KV datasets.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kv_dataset_message_support")]
        public bool? KvDatasetMessageSupport { get; set; }

        /// <summary>
        /// LangChainProviderSpendLimitMonthly caps monthly at-cost Connect via LangSmith<br/>
        /// spend (USD). nil means unset, -1 means unlimited, and any other non-positive<br/>
        /// value blocks usage.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("langchain_provider_spend_limit_monthly")]
        public double? LangchainProviderSpendLimitMonthly { get; set; }

        /// <summary>
        /// LangGraphDeployOwnCloudEnabled indicates whether the org can deploy LangGraph cloud to their own cloud.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("langgraph_deploy_own_cloud_enabled")]
        public bool? LanggraphDeployOwnCloudEnabled { get; set; }

        /// <summary>
        /// LangGraphEnterpriseEnabled indicates whether the org has access to LangGraph Enterprise features.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("langgraph_enterprise_enabled")]
        public bool? LanggraphEnterpriseEnabled { get; set; }

        /// <summary>
        /// LangGraphRemoteReconcilerEnabled indicates whether an org's LangGraph deployments are reconciled via a remote reconciler instance.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("langgraph_remote_reconciler_enabled")]
        public bool? LanggraphRemoteReconcilerEnabled { get; set; }

        /// <summary>
        /// LangsmithAlertsPocEnabled indicates whether to enable the legacy alerts POC for this org.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("langsmith_alerts_poc_enabled")]
        public bool? LangsmithAlertsPocEnabled { get; set; }

        /// <summary>
        /// LangSmithChatCustomerMonthlyLSUMax is the customer-managed Chat limit beyond the<br/>
        /// included allowance, in whole LSUs. Zero permits included usage only; nil<br/>
        /// leaves the customer limit unset.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("langsmith_chat_customer_monthly_lsu_max")]
        public int? LangsmithChatCustomerMonthlyLsuMax { get; set; }

        /// <summary>
        /// LangSmithDeploymentDistributedRuntimeEnabled indicates whether distributed runtime is enabled for the organization.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("langsmith_deployment_distributed_runtime_enabled")]
        public bool? LangsmithDeploymentDistributedRuntimeEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("langsmith_deployment_dr_enabled_dev")]
        public bool? LangsmithDeploymentDrEnabledDev { get; set; }

        /// <summary>
        /// LgpTemplatesEnabled indicates whether to enable LGP templates for this org.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lgp_templates_enabled")]
        public bool? LgpTemplatesEnabled { get; set; }

        /// <summary>
        /// LLMGatewayEnabled indicates whether this org can use the LLM Gateway<br/>
        /// (admin UI and gateway policies).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("llm_gateway_enabled")]
        public bool? LlmGatewayEnabled { get; set; }

        /// <summary>
        /// LMTEnabled indicates whether this org's plan entitles it to use LangSmith<br/>
        /// Managed Tools. Set by Metronome entitlement and required for all<br/>
        /// Managed Tools APIs and MCP requests. Unset or false blocks access.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lmt_enabled")]
        public bool? LmtEnabled { get; set; }

        /// <summary>
        /// LMTLSUSpendLimitMonthly caps an org's monthly Managed Tools LSU spend,<br/>
        /// resolved from Metronome custom fields. Unset or zero blocks usage.<br/>
        /// Negative means unlimited; positive values cap monthly LSU usage.<br/>
        /// Per-org only, with no environment default.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lmt_lsu_spend_limit_monthly")]
        public double? LmtLsuSpendLimitMonthly { get; set; }

        /// <summary>
        /// MaxAgentBuilderAssistants is the maximum number of Agent Builder assistants allowed for this org.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_agent_builder_assistants")]
        public int? MaxAgentBuilderAssistants { get; set; }

        /// <summary>
        /// MaxAgentBuilderRuns is the maximum number of Agent Builder runs per month.<br/>
        /// Default is -1 (unlimited). Set to a positive value for a specific limit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_agent_builder_runs")]
        public int? MaxAgentBuilderRuns { get; set; }

        /// <summary>
        /// MaxFreeLanggraphCloudDeployments is the maximum number of free LangGraph Platform deployments allowed for this org.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_free_langgraph_cloud_deployments")]
        public int? MaxFreeLanggraphCloudDeployments { get; set; }

        /// <summary>
        /// MaxIdentities is the maximum number of identities allowed in this org.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_identities")]
        public int? MaxIdentities { get; set; }

        /// <summary>
        /// MaxLanggraphCloudDeployments is the maximum number of LangGraph Platform deployments allowed for this org.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_langgraph_cloud_deployments")]
        public int? MaxLanggraphCloudDeployments { get; set; }

        /// <summary>
        /// MaxPromptWebhooks limits each org's Prompt Hub webhooks.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_prompt_webhooks")]
        public int? MaxPromptWebhooks { get; set; }

        /// <summary>
        /// MaxSandboxCpu is the total CPU cores allowed for sandboxes (e.g., "4", "8").
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_sandbox_cpu")]
        public string? MaxSandboxCpu { get; set; }

        /// <summary>
        /// MaxSandboxCreateBurst is how many sandbox creates a workspace may make at<br/>
        /// once before MaxSandboxCreatesPerSecond paces them. 0 means one second's worth.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_sandbox_create_burst")]
        public int? MaxSandboxCreateBurst { get; set; }

        /// <summary>
        /// MaxSandboxCreatesPerSecond is the sustained rate of sandbox creates allowed<br/>
        /// per workspace. 0 or -1 means unlimited; use -1 to lift a non-zero default.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_sandbox_creates_per_second")]
        public int? MaxSandboxCreatesPerSecond { get; set; }

        /// <summary>
        /// MaxSandboxMemory is the total memory allowed for sandboxes (e.g., "8Gi", "16Gi").
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_sandbox_memory")]
        public string? MaxSandboxMemory { get; set; }

        /// <summary>
        /// MaxSandboxes is the maximum number of sandboxes allowed for this org.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_sandboxes")]
        public int? MaxSandboxes { get; set; }

        /// <summary>
        /// MaxWorkspaces is the maximum number of workspaces allowed in this org. -1 means no limit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_workspaces")]
        public int? MaxWorkspaces { get; set; }

        /// <summary>
        /// MessageViewBatchRateLimitBurst is a per-org override of the POST /v2/traces/messages<br/>
        /// burst. nil (or a value &lt;= 0) uses the global default (MESSAGE_VIEW_BATCH_RATE_LIMIT_BURST).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message_view_batch_rate_limit_burst")]
        public int? MessageViewBatchRateLimitBurst { get; set; }

        /// <summary>
        /// MessageViewBatchRateLimitPerSec is a per-org override of the POST /v2/traces/messages<br/>
        /// rate limit, which is applied to each workspace separately. nil (or a value &lt;= 0)<br/>
        /// uses the global default (MESSAGE_VIEW_BATCH_RATE_LIMIT_PER_SEC).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message_view_batch_rate_limit_per_sec")]
        public int? MessageViewBatchRateLimitPerSec { get; set; }

        /// <summary>
        /// ModelsConnectViaLangSmithEnabled indicates whether the org can use Connect via<br/>
        /// LangSmith for /langchain gateway model requests. Defaults false.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("models_connect_via_langsmith_enabled")]
        public bool? ModelsConnectViaLangsmithEnabled { get; set; }

        /// <summary>
        /// New Evaluator Version
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("new_rule_evaluator_creation_version")]
        public int? NewRuleEvaluatorCreationVersion { get; set; }

        /// <summary>
        /// PlanTier is the organization's payment plan tier (e.g., "free", "developer", "plus", "enterprise").<br/>
        /// Populated from Metronome's __tier custom field during auth verification.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("plan_tier")]
        public string? PlanTier { get; set; }

        /// <summary>
        /// PlaygroundEvaluatorStrategy indicates the method of running evaluators in the playground<br/>
        /// options are "cron", "background", or "sync"
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("playground_evaluator_strategy")]
        public string? PlaygroundEvaluatorStrategy { get; set; }

        /// <summary>
        /// PremierPlanApprovalDate is the date when the org was approved for the premier plan in YYYY-MM-DD format.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("premier_plan_approval_date")]
        public string? PremierPlanApprovalDate { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("private_network_connections_enabled")]
        public bool? PrivateNetworkConnectionsEnabled { get; set; }

        /// <summary>
        /// PromptOptimizationJobsEnabled indicates whether the org can use the prompt optimization jobs feature.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_optimization_jobs_enabled")]
        public bool? PromptOptimizationJobsEnabled { get; set; }

        /// <summary>
        /// SandboxCreateRateLimits sets the create rate for a service creating sandboxes<br/>
        /// on a workspace's behalf, keyed by service identity (e.g. "sandbox-evals").<br/>
        /// Each service is paced separately from the workspace's own creates; one not<br/>
        /// listed uses MaxSandboxCreatesPerSecond and MaxSandboxCreateBurst. Entries from<br/>
        /// the org, plan and customer layers merge, a later layer replacing an earlier<br/>
        /// one's entry for the same service.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandbox_create_rate_limits")]
        public global::System.Collections.Generic.Dictionary<string, global::LangSmith.AuthnSandboxCreateRateLimit>? SandboxCreateRateLimits { get; set; }

        /// <summary>
        /// SandboxEnabled indicates whether this org can use sandboxes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandbox_enabled")]
        public bool? SandboxEnabled { get; set; }

        /// <summary>
        /// SandboxNestedVirtualization lets this org's sandboxes use nested virtualization when the deployment mode is conditional.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandbox_nested_virtualization")]
        public bool? SandboxNestedVirtualization { get; set; }

        /// <summary>
        /// SandboxRestrictedEgress forces sandboxes onto the curated restricted-egress<br/>
        /// allowlist, regardless of access control supplied by the caller.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandbox_restricted_egress")]
        public bool? SandboxRestrictedEgress { get; set; }

        /// <summary>
        /// ShowPlaygroundPromptCanvas indicates whether to show the playground prompt canvas.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("show_playground_prompt_canvas")]
        public bool? ShowPlaygroundPromptCanvas { get; set; }

        /// <summary>
        /// ShowUpdatedResourceTags indicates whether to show updated resource tags to users in this org.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("show_updated_resource_tags")]
        public bool? ShowUpdatedResourceTags { get; set; }

        /// <summary>
        /// ShowUpdatedSidenav indicates whether to show updated side nav to users in this org.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("show_updated_sidenav")]
        public bool? ShowUpdatedSidenav { get; set; }

        /// <summary>
        /// StartupPlanApprovalDate is the date when the org was approved for the startup plan in YYYY-MM-DD format.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("startup_plan_approval_date")]
        public string? StartupPlanApprovalDate { get; set; }

        /// <summary>
        /// TenantSkipTopkFacets indicates whether the tenant should skip topk facets in run stats.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tenant_skip_topk_facets")]
        public bool? TenantSkipTopkFacets { get; set; }

        /// <summary>
        /// TunedEvalsEnabled indicates whether this org's plan entitles it to<br/>
        /// use LangChain Tuned Evaluators. Set by Metronome entitlement.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tuned_evals_enabled")]
        public bool? TunedEvalsEnabled { get; set; }

        /// <summary>
        /// UseExactSearchForPrompts indicates whether to use exact search for prompts.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("use_exact_search_for_prompts")]
        public bool? UseExactSearchForPrompts { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthnOrganizationConfig" /> class.
        /// </summary>
        /// <param name="agentBuilderEnabled">
        /// AgentBuilderEnabled indicates whether Agent Builder is enabled for the organization.
        /// </param>
        /// <param name="allowCustomIframes">
        /// AllowCustomIframes indicates whether to allow custom iframes for trace rendering.
        /// </param>
        /// <param name="arbitraryCostTrackingEnabled">
        /// ArbitraryCostTrackingEnabled indicates whether arbitrary cost tracking flows are enabled
        /// </param>
        /// <param name="byocEnabled">
        /// Indicates whether this org can provision BYOC data planes.
        /// </param>
        /// <param name="byocExternalId">
        /// ByocExternalID is the organization's assigned AWS external ID, stored only in org config.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="byocMaxDataPlanes">
        /// ByocMaxDataPlanes is the maximum number of BYOC data planes this org may have provisioned at once.
        /// </param>
        /// <param name="canAddSeats">
        /// CanAddSeats indicates whether this org can invite new users based on their plan.
        /// </param>
        /// <param name="canDisablePublicSharing">
        /// CanDisablePublicSharing indicates whether this org can disable public sharing of resources like traces, datasets, and prompts.
        /// </param>
        /// <param name="canRestrictBrowserSecrets">
        /// CanRestrictBrowserSecrets indicates whether the org can restrict browser-level secrets in the Playground (enterprise-only).
        /// </param>
        /// <param name="canSetApiKeyMaxExpiry">
        /// CanSetApiKeyMaxExpiry indicates whether the org can set a maximum expiry duration for API keys (enterprise-only).
        /// </param>
        /// <param name="canUseAbac">
        /// CanUseAbac indicates whether this org can use attribute-based access control policies.
        /// </param>
        /// <param name="canUseAuditLogs">
        /// CanUseAuditLogs indicates whether this org can use audit logging functionality.
        /// </param>
        /// <param name="canUseBulkExport">
        /// CanUseBulkExport indicates whether this org can create bulk exports.
        /// </param>
        /// <param name="canUseLanggraphCloud">
        /// CanUseLanggraphCloud indicates whether this org can use LangGraph Platform.
        /// </param>
        /// <param name="canUseLlmAuthProxy">
        /// CanUseLLMAuthProxy indicates whether the org can use the LLM auth proxy (enterprise-only).
        /// </param>
        /// <param name="canUseRbac">
        /// CanUseRbac indicates whether this org can create new users using roles based on their plan.
        /// </param>
        /// <param name="canUseSamlSso">
        /// CanUseSamlSso indicates whether this org can configure SAML SSO.
        /// </param>
        /// <param name="clioEnabled">
        /// CLIOEnabled indicates whether CLIO is enabled for this org.
        /// </param>
        /// <param name="codeEvaluatorExecutionBatchSize">
        /// CodeEvaluatorExecutionBatchSize is a per-org override for how many code-evaluator<br/>
        /// executions are grouped into a single ACE /execute request. nil uses the global<br/>
        /// default (RUN_RULES_CODE_EXECUTE_BATCH_SIZE). Consumed only by smith-backend; carried<br/>
        /// here so the value survives the org-config JSON round-trip into the Python auth payload.
        /// </param>
        /// <param name="datadogRumSessionSampleRate">
        /// DatadogRumSessionSampleRate indicates the sampling rate for datadog RUM sessions.
        /// </param>
        /// <param name="demoLgpNewGraphEnabled">
        /// DemoLgpNewGraphEnabled indicates whether this org can use the demo page for creating new graphs.
        /// </param>
        /// <param name="devZeroDeploymentsEnabled">
        /// DevZeroDeploymentsEnabled indicates whether the org can create development deployments that scale to zero.
        /// </param>
        /// <param name="enableAlignEvaluators">
        /// EnableAlignEvaluators indicates whether to enable the align evaluators flow for this org.
        /// </param>
        /// <param name="enableBurndownVsCommitView">
        /// Deprecated: EnableBurndownVsCommitView is retained for backward compatibility and is always false; contract-usage visibility is no longer gated on it.
        /// </param>
        /// <param name="enableGranularUsageReporting">
        /// EnableGranularUsageReporting indicates whether the org can use granular usage reporting.
        /// </param>
        /// <param name="enableLanggraphPricing">
        /// EnableLanggraphPricing indicates whether to show Agent marketplace in Langgraph tab.
        /// </param>
        /// <param name="enableLgpListenersPage">
        /// EnableLgpListenersPage indicates whether the lgp listeners page should be shown
        /// </param>
        /// <param name="enableMarkdownInTracing">
        /// EnableMarkdownInTracing indicates whether markdown is enabled in tracing
        /// </param>
        /// <param name="enablePricingRedesign">
        /// EnablePricingRedesign indicates whether the pricing redesign is enabled
        /// </param>
        /// <param name="enableQueryingV2Endpoints">
        /// EnableQueryingV2Endpoints indicates whether to enable the querying v2 endpoints for this org.
        /// </param>
        /// <param name="enableRunTreeStreaming">
        /// EnableRunTreeStreaming indicates whether to enable the run tree streaming feature for this org.
        /// </param>
        /// <param name="enableThreadViewPlayground">
        /// EnableThreadViewPlayground indicates whether to allow opening top-level thread view runs in the playground.
        /// </param>
        /// <param name="enableThreadsImprovements">
        /// EnableThreadsImprovements indicates whether to enable the threads improvements feature for this org.
        /// </param>
        /// <param name="engineDefaultEnabled">
        /// EngineDefaultEnabled is the plan-level Engine entitlement. An explicit false<br/>
        /// disables Engine for the organization outright; true and nil both defer to the<br/>
        /// organization's own engine_enabled setting.
        /// </param>
        /// <param name="engineLcuSpendLimitMonthly">
        /// EngineLCUSpendLimitMonthly is an optional Metronome-set monthly LCU spend limit<br/>
        /// for Engine. nil means no limit at this layer. Both the Metronome plan and customer<br/>
        /// custom fields use this single key; the plan-then-customer config merge means the<br/>
        /// customer value (when set) overwrites the plan value, so only the resolved value<br/>
        /// arrives here. The effective enforced limit is the minimum of this and the org admin<br/>
        /// limit (organizations.engine_lcu_spend_limit_monthly).
        /// </param>
        /// <param name="extendedTraceRetentionDisabled">
        /// ExtendedTraceRetentionDisabled requires base retention for new traces and<br/>
        /// suppresses trace retention upgrades in every workspace of the organization.
        /// </param>
        /// <param name="fleetBuiltinModelsEnabled">
        /// FleetBuiltinModelsEnabled indicates whether the org can use Fleet's served<br/>
        /// built-in models (the Fast/Pro/Max tiers). Resolved from the Metronome<br/>
        /// plan/customer custom field, falling back to organizations.config; code<br/>
        /// default false (paid feature, fail-closed).
        /// </param>
        /// <param name="fleetLcuSpendLimitMonthly">
        /// FleetLCUSpendLimitMonthly caps an org's monthly Fleet LCU spend, resolved from<br/>
        /// Metronome custom fields. nil or negative means unlimited; 0 blocks all runs.
        /// </param>
        /// <param name="fleetUserModelKeysRequired">
        /// FleetUserModelKeysRequired requires Fleet agents to call models only with a key<br/>
        /// an agent editor attached from their own credentials, never workspace or org secrets.<br/>
        /// The general-purpose agent does not support this yet and still uses workspace keys.
        /// </param>
        /// <param name="freeDeploymentTtlDays">
        /// FreeDeploymentTTLDays is the lifetime in days of the free deployments this org<br/>
        /// creates; they are deleted when it ends and limited to the SERVERLESS_S tier.<br/>
        /// nil or a value &lt;= 0 means free deployments never expire.
        /// </param>
        /// <param name="gatewayPiiRedactionEnabled">
        /// GatewayPIIRedactionEnabled indicates whether this org can use PII<br/>
        /// detection/redaction inside gateway data protection (guard) policies.<br/>
        /// When this is off, PII-configured guard policies are unavailable as a<br/>
        /// whole. Set by Metronome entitlement, not admin-patchable.
        /// </param>
        /// <param name="ipAllowlistEnabled">
        /// IPAllowlistEnabled indicates whether this org can configure and enforce IP allowlists.<br/>
        /// Set by Metronome entitlement, not admin-patchable.
        /// </param>
        /// <param name="isAnonymous">
        /// IsAnonymous, when true, restricts members to viewing only themselves in<br/>
        /// member-listing endpoints.
        /// </param>
        /// <param name="kvDatasetMessageSupport">
        /// KvDatasetMessageSupport indicates whether to use the new messages experience for KV datasets.
        /// </param>
        /// <param name="langchainProviderSpendLimitMonthly">
        /// LangChainProviderSpendLimitMonthly caps monthly at-cost Connect via LangSmith<br/>
        /// spend (USD). nil means unset, -1 means unlimited, and any other non-positive<br/>
        /// value blocks usage.
        /// </param>
        /// <param name="langgraphDeployOwnCloudEnabled">
        /// LangGraphDeployOwnCloudEnabled indicates whether the org can deploy LangGraph cloud to their own cloud.
        /// </param>
        /// <param name="langgraphEnterpriseEnabled">
        /// LangGraphEnterpriseEnabled indicates whether the org has access to LangGraph Enterprise features.
        /// </param>
        /// <param name="langgraphRemoteReconcilerEnabled">
        /// LangGraphRemoteReconcilerEnabled indicates whether an org's LangGraph deployments are reconciled via a remote reconciler instance.
        /// </param>
        /// <param name="langsmithAlertsPocEnabled">
        /// LangsmithAlertsPocEnabled indicates whether to enable the legacy alerts POC for this org.
        /// </param>
        /// <param name="langsmithChatCustomerMonthlyLsuMax">
        /// LangSmithChatCustomerMonthlyLSUMax is the customer-managed Chat limit beyond the<br/>
        /// included allowance, in whole LSUs. Zero permits included usage only; nil<br/>
        /// leaves the customer limit unset.
        /// </param>
        /// <param name="langsmithDeploymentDistributedRuntimeEnabled">
        /// LangSmithDeploymentDistributedRuntimeEnabled indicates whether distributed runtime is enabled for the organization.
        /// </param>
        /// <param name="langsmithDeploymentDrEnabledDev"></param>
        /// <param name="lgpTemplatesEnabled">
        /// LgpTemplatesEnabled indicates whether to enable LGP templates for this org.
        /// </param>
        /// <param name="llmGatewayEnabled">
        /// LLMGatewayEnabled indicates whether this org can use the LLM Gateway<br/>
        /// (admin UI and gateway policies).
        /// </param>
        /// <param name="lmtEnabled">
        /// LMTEnabled indicates whether this org's plan entitles it to use LangSmith<br/>
        /// Managed Tools. Set by Metronome entitlement and required for all<br/>
        /// Managed Tools APIs and MCP requests. Unset or false blocks access.
        /// </param>
        /// <param name="lmtLsuSpendLimitMonthly">
        /// LMTLSUSpendLimitMonthly caps an org's monthly Managed Tools LSU spend,<br/>
        /// resolved from Metronome custom fields. Unset or zero blocks usage.<br/>
        /// Negative means unlimited; positive values cap monthly LSU usage.<br/>
        /// Per-org only, with no environment default.
        /// </param>
        /// <param name="maxAgentBuilderAssistants">
        /// MaxAgentBuilderAssistants is the maximum number of Agent Builder assistants allowed for this org.
        /// </param>
        /// <param name="maxAgentBuilderRuns">
        /// MaxAgentBuilderRuns is the maximum number of Agent Builder runs per month.<br/>
        /// Default is -1 (unlimited). Set to a positive value for a specific limit.
        /// </param>
        /// <param name="maxFreeLanggraphCloudDeployments">
        /// MaxFreeLanggraphCloudDeployments is the maximum number of free LangGraph Platform deployments allowed for this org.
        /// </param>
        /// <param name="maxIdentities">
        /// MaxIdentities is the maximum number of identities allowed in this org.
        /// </param>
        /// <param name="maxLanggraphCloudDeployments">
        /// MaxLanggraphCloudDeployments is the maximum number of LangGraph Platform deployments allowed for this org.
        /// </param>
        /// <param name="maxPromptWebhooks">
        /// MaxPromptWebhooks limits each org's Prompt Hub webhooks.
        /// </param>
        /// <param name="maxSandboxCpu">
        /// MaxSandboxCpu is the total CPU cores allowed for sandboxes (e.g., "4", "8").
        /// </param>
        /// <param name="maxSandboxCreateBurst">
        /// MaxSandboxCreateBurst is how many sandbox creates a workspace may make at<br/>
        /// once before MaxSandboxCreatesPerSecond paces them. 0 means one second's worth.
        /// </param>
        /// <param name="maxSandboxCreatesPerSecond">
        /// MaxSandboxCreatesPerSecond is the sustained rate of sandbox creates allowed<br/>
        /// per workspace. 0 or -1 means unlimited; use -1 to lift a non-zero default.
        /// </param>
        /// <param name="maxSandboxMemory">
        /// MaxSandboxMemory is the total memory allowed for sandboxes (e.g., "8Gi", "16Gi").
        /// </param>
        /// <param name="maxSandboxes">
        /// MaxSandboxes is the maximum number of sandboxes allowed for this org.
        /// </param>
        /// <param name="maxWorkspaces">
        /// MaxWorkspaces is the maximum number of workspaces allowed in this org. -1 means no limit.
        /// </param>
        /// <param name="messageViewBatchRateLimitBurst">
        /// MessageViewBatchRateLimitBurst is a per-org override of the POST /v2/traces/messages<br/>
        /// burst. nil (or a value &lt;= 0) uses the global default (MESSAGE_VIEW_BATCH_RATE_LIMIT_BURST).
        /// </param>
        /// <param name="messageViewBatchRateLimitPerSec">
        /// MessageViewBatchRateLimitPerSec is a per-org override of the POST /v2/traces/messages<br/>
        /// rate limit, which is applied to each workspace separately. nil (or a value &lt;= 0)<br/>
        /// uses the global default (MESSAGE_VIEW_BATCH_RATE_LIMIT_PER_SEC).
        /// </param>
        /// <param name="modelsConnectViaLangsmithEnabled">
        /// ModelsConnectViaLangSmithEnabled indicates whether the org can use Connect via<br/>
        /// LangSmith for /langchain gateway model requests. Defaults false.
        /// </param>
        /// <param name="newRuleEvaluatorCreationVersion">
        /// New Evaluator Version
        /// </param>
        /// <param name="planTier">
        /// PlanTier is the organization's payment plan tier (e.g., "free", "developer", "plus", "enterprise").<br/>
        /// Populated from Metronome's __tier custom field during auth verification.
        /// </param>
        /// <param name="playgroundEvaluatorStrategy">
        /// PlaygroundEvaluatorStrategy indicates the method of running evaluators in the playground<br/>
        /// options are "cron", "background", or "sync"
        /// </param>
        /// <param name="premierPlanApprovalDate">
        /// PremierPlanApprovalDate is the date when the org was approved for the premier plan in YYYY-MM-DD format.
        /// </param>
        /// <param name="privateNetworkConnectionsEnabled"></param>
        /// <param name="promptOptimizationJobsEnabled">
        /// PromptOptimizationJobsEnabled indicates whether the org can use the prompt optimization jobs feature.
        /// </param>
        /// <param name="sandboxCreateRateLimits">
        /// SandboxCreateRateLimits sets the create rate for a service creating sandboxes<br/>
        /// on a workspace's behalf, keyed by service identity (e.g. "sandbox-evals").<br/>
        /// Each service is paced separately from the workspace's own creates; one not<br/>
        /// listed uses MaxSandboxCreatesPerSecond and MaxSandboxCreateBurst. Entries from<br/>
        /// the org, plan and customer layers merge, a later layer replacing an earlier<br/>
        /// one's entry for the same service.
        /// </param>
        /// <param name="sandboxEnabled">
        /// SandboxEnabled indicates whether this org can use sandboxes.
        /// </param>
        /// <param name="sandboxNestedVirtualization">
        /// SandboxNestedVirtualization lets this org's sandboxes use nested virtualization when the deployment mode is conditional.
        /// </param>
        /// <param name="sandboxRestrictedEgress">
        /// SandboxRestrictedEgress forces sandboxes onto the curated restricted-egress<br/>
        /// allowlist, regardless of access control supplied by the caller.
        /// </param>
        /// <param name="showPlaygroundPromptCanvas">
        /// ShowPlaygroundPromptCanvas indicates whether to show the playground prompt canvas.
        /// </param>
        /// <param name="showUpdatedResourceTags">
        /// ShowUpdatedResourceTags indicates whether to show updated resource tags to users in this org.
        /// </param>
        /// <param name="showUpdatedSidenav">
        /// ShowUpdatedSidenav indicates whether to show updated side nav to users in this org.
        /// </param>
        /// <param name="startupPlanApprovalDate">
        /// StartupPlanApprovalDate is the date when the org was approved for the startup plan in YYYY-MM-DD format.
        /// </param>
        /// <param name="tenantSkipTopkFacets">
        /// TenantSkipTopkFacets indicates whether the tenant should skip topk facets in run stats.
        /// </param>
        /// <param name="tunedEvalsEnabled">
        /// TunedEvalsEnabled indicates whether this org's plan entitles it to<br/>
        /// use LangChain Tuned Evaluators. Set by Metronome entitlement.
        /// </param>
        /// <param name="useExactSearchForPrompts">
        /// UseExactSearchForPrompts indicates whether to use exact search for prompts.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuthnOrganizationConfig(
            bool? agentBuilderEnabled,
            bool? allowCustomIframes,
            bool? arbitraryCostTrackingEnabled,
            bool? byocEnabled,
            string? byocExternalId,
            int? byocMaxDataPlanes,
            bool? canAddSeats,
            bool? canDisablePublicSharing,
            bool? canRestrictBrowserSecrets,
            bool? canSetApiKeyMaxExpiry,
            bool? canUseAbac,
            bool? canUseAuditLogs,
            bool? canUseBulkExport,
            bool? canUseLanggraphCloud,
            bool? canUseLlmAuthProxy,
            bool? canUseRbac,
            bool? canUseSamlSso,
            bool? clioEnabled,
            int? codeEvaluatorExecutionBatchSize,
            int? datadogRumSessionSampleRate,
            bool? demoLgpNewGraphEnabled,
            bool? devZeroDeploymentsEnabled,
            bool? enableAlignEvaluators,
            bool? enableBurndownVsCommitView,
            bool? enableGranularUsageReporting,
            bool? enableLanggraphPricing,
            bool? enableLgpListenersPage,
            bool? enableMarkdownInTracing,
            bool? enablePricingRedesign,
            bool? enableQueryingV2Endpoints,
            bool? enableRunTreeStreaming,
            bool? enableThreadViewPlayground,
            bool? enableThreadsImprovements,
            bool? engineDefaultEnabled,
            double? engineLcuSpendLimitMonthly,
            bool? extendedTraceRetentionDisabled,
            bool? fleetBuiltinModelsEnabled,
            double? fleetLcuSpendLimitMonthly,
            bool? fleetUserModelKeysRequired,
            int? freeDeploymentTtlDays,
            bool? gatewayPiiRedactionEnabled,
            bool? ipAllowlistEnabled,
            bool? isAnonymous,
            bool? kvDatasetMessageSupport,
            double? langchainProviderSpendLimitMonthly,
            bool? langgraphDeployOwnCloudEnabled,
            bool? langgraphEnterpriseEnabled,
            bool? langgraphRemoteReconcilerEnabled,
            bool? langsmithAlertsPocEnabled,
            int? langsmithChatCustomerMonthlyLsuMax,
            bool? langsmithDeploymentDistributedRuntimeEnabled,
            bool? langsmithDeploymentDrEnabledDev,
            bool? lgpTemplatesEnabled,
            bool? llmGatewayEnabled,
            bool? lmtEnabled,
            double? lmtLsuSpendLimitMonthly,
            int? maxAgentBuilderAssistants,
            int? maxAgentBuilderRuns,
            int? maxFreeLanggraphCloudDeployments,
            int? maxIdentities,
            int? maxLanggraphCloudDeployments,
            int? maxPromptWebhooks,
            string? maxSandboxCpu,
            int? maxSandboxCreateBurst,
            int? maxSandboxCreatesPerSecond,
            string? maxSandboxMemory,
            int? maxSandboxes,
            int? maxWorkspaces,
            int? messageViewBatchRateLimitBurst,
            int? messageViewBatchRateLimitPerSec,
            bool? modelsConnectViaLangsmithEnabled,
            int? newRuleEvaluatorCreationVersion,
            string? planTier,
            string? playgroundEvaluatorStrategy,
            string? premierPlanApprovalDate,
            bool? privateNetworkConnectionsEnabled,
            bool? promptOptimizationJobsEnabled,
            global::System.Collections.Generic.Dictionary<string, global::LangSmith.AuthnSandboxCreateRateLimit>? sandboxCreateRateLimits,
            bool? sandboxEnabled,
            bool? sandboxNestedVirtualization,
            bool? sandboxRestrictedEgress,
            bool? showPlaygroundPromptCanvas,
            bool? showUpdatedResourceTags,
            bool? showUpdatedSidenav,
            string? startupPlanApprovalDate,
            bool? tenantSkipTopkFacets,
            bool? tunedEvalsEnabled,
            bool? useExactSearchForPrompts)
        {
            this.AgentBuilderEnabled = agentBuilderEnabled;
            this.AllowCustomIframes = allowCustomIframes;
            this.ArbitraryCostTrackingEnabled = arbitraryCostTrackingEnabled;
            this.ByocEnabled = byocEnabled;
            this.ByocExternalId = byocExternalId;
            this.ByocMaxDataPlanes = byocMaxDataPlanes;
            this.CanAddSeats = canAddSeats;
            this.CanDisablePublicSharing = canDisablePublicSharing;
            this.CanRestrictBrowserSecrets = canRestrictBrowserSecrets;
            this.CanSetApiKeyMaxExpiry = canSetApiKeyMaxExpiry;
            this.CanUseAbac = canUseAbac;
            this.CanUseAuditLogs = canUseAuditLogs;
            this.CanUseBulkExport = canUseBulkExport;
            this.CanUseLanggraphCloud = canUseLanggraphCloud;
            this.CanUseLlmAuthProxy = canUseLlmAuthProxy;
            this.CanUseRbac = canUseRbac;
            this.CanUseSamlSso = canUseSamlSso;
            this.ClioEnabled = clioEnabled;
            this.CodeEvaluatorExecutionBatchSize = codeEvaluatorExecutionBatchSize;
            this.DatadogRumSessionSampleRate = datadogRumSessionSampleRate;
            this.DemoLgpNewGraphEnabled = demoLgpNewGraphEnabled;
            this.DevZeroDeploymentsEnabled = devZeroDeploymentsEnabled;
            this.EnableAlignEvaluators = enableAlignEvaluators;
            this.EnableBurndownVsCommitView = enableBurndownVsCommitView;
            this.EnableGranularUsageReporting = enableGranularUsageReporting;
            this.EnableLanggraphPricing = enableLanggraphPricing;
            this.EnableLgpListenersPage = enableLgpListenersPage;
            this.EnableMarkdownInTracing = enableMarkdownInTracing;
            this.EnablePricingRedesign = enablePricingRedesign;
            this.EnableQueryingV2Endpoints = enableQueryingV2Endpoints;
            this.EnableRunTreeStreaming = enableRunTreeStreaming;
            this.EnableThreadViewPlayground = enableThreadViewPlayground;
            this.EnableThreadsImprovements = enableThreadsImprovements;
            this.EngineDefaultEnabled = engineDefaultEnabled;
            this.EngineLcuSpendLimitMonthly = engineLcuSpendLimitMonthly;
            this.ExtendedTraceRetentionDisabled = extendedTraceRetentionDisabled;
            this.FleetBuiltinModelsEnabled = fleetBuiltinModelsEnabled;
            this.FleetLcuSpendLimitMonthly = fleetLcuSpendLimitMonthly;
            this.FleetUserModelKeysRequired = fleetUserModelKeysRequired;
            this.FreeDeploymentTtlDays = freeDeploymentTtlDays;
            this.GatewayPiiRedactionEnabled = gatewayPiiRedactionEnabled;
            this.IpAllowlistEnabled = ipAllowlistEnabled;
            this.IsAnonymous = isAnonymous;
            this.KvDatasetMessageSupport = kvDatasetMessageSupport;
            this.LangchainProviderSpendLimitMonthly = langchainProviderSpendLimitMonthly;
            this.LanggraphDeployOwnCloudEnabled = langgraphDeployOwnCloudEnabled;
            this.LanggraphEnterpriseEnabled = langgraphEnterpriseEnabled;
            this.LanggraphRemoteReconcilerEnabled = langgraphRemoteReconcilerEnabled;
            this.LangsmithAlertsPocEnabled = langsmithAlertsPocEnabled;
            this.LangsmithChatCustomerMonthlyLsuMax = langsmithChatCustomerMonthlyLsuMax;
            this.LangsmithDeploymentDistributedRuntimeEnabled = langsmithDeploymentDistributedRuntimeEnabled;
            this.LangsmithDeploymentDrEnabledDev = langsmithDeploymentDrEnabledDev;
            this.LgpTemplatesEnabled = lgpTemplatesEnabled;
            this.LlmGatewayEnabled = llmGatewayEnabled;
            this.LmtEnabled = lmtEnabled;
            this.LmtLsuSpendLimitMonthly = lmtLsuSpendLimitMonthly;
            this.MaxAgentBuilderAssistants = maxAgentBuilderAssistants;
            this.MaxAgentBuilderRuns = maxAgentBuilderRuns;
            this.MaxFreeLanggraphCloudDeployments = maxFreeLanggraphCloudDeployments;
            this.MaxIdentities = maxIdentities;
            this.MaxLanggraphCloudDeployments = maxLanggraphCloudDeployments;
            this.MaxPromptWebhooks = maxPromptWebhooks;
            this.MaxSandboxCpu = maxSandboxCpu;
            this.MaxSandboxCreateBurst = maxSandboxCreateBurst;
            this.MaxSandboxCreatesPerSecond = maxSandboxCreatesPerSecond;
            this.MaxSandboxMemory = maxSandboxMemory;
            this.MaxSandboxes = maxSandboxes;
            this.MaxWorkspaces = maxWorkspaces;
            this.MessageViewBatchRateLimitBurst = messageViewBatchRateLimitBurst;
            this.MessageViewBatchRateLimitPerSec = messageViewBatchRateLimitPerSec;
            this.ModelsConnectViaLangsmithEnabled = modelsConnectViaLangsmithEnabled;
            this.NewRuleEvaluatorCreationVersion = newRuleEvaluatorCreationVersion;
            this.PlanTier = planTier;
            this.PlaygroundEvaluatorStrategy = playgroundEvaluatorStrategy;
            this.PremierPlanApprovalDate = premierPlanApprovalDate;
            this.PrivateNetworkConnectionsEnabled = privateNetworkConnectionsEnabled;
            this.PromptOptimizationJobsEnabled = promptOptimizationJobsEnabled;
            this.SandboxCreateRateLimits = sandboxCreateRateLimits;
            this.SandboxEnabled = sandboxEnabled;
            this.SandboxNestedVirtualization = sandboxNestedVirtualization;
            this.SandboxRestrictedEgress = sandboxRestrictedEgress;
            this.ShowPlaygroundPromptCanvas = showPlaygroundPromptCanvas;
            this.ShowUpdatedResourceTags = showUpdatedResourceTags;
            this.ShowUpdatedSidenav = showUpdatedSidenav;
            this.StartupPlanApprovalDate = startupPlanApprovalDate;
            this.TenantSkipTopkFacets = tenantSkipTopkFacets;
            this.TunedEvalsEnabled = tunedEvalsEnabled;
            this.UseExactSearchForPrompts = useExactSearchForPrompts;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthnOrganizationConfig" /> class.
        /// </summary>
        public AuthnOrganizationConfig()
        {
        }

    }
}