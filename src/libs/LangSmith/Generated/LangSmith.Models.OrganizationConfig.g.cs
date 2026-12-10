
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Organization level configuration. May include any field that exists in tenant config and additional fields.<br/>
    /// Each field's type annotation drives how Metronome custom-field values are validated<br/>
    /// when resolving config (see smith-backend's ``_parse_metronome_value`` and smith-go's<br/>
    /// ``rejectInvalidMetronomeValue``): a value that doesn't fit the annotated type is<br/>
    /// dropped and the field keeps whatever value was already resolved for it, rather than<br/>
    /// raising. Changing a field's type here changes what Metronome values are accepted for it.
    /// </summary>
    public sealed partial class OrganizationConfig
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("plan_tier")]
        public string? PlanTier { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("engine_default_enabled")]
        public bool? EngineDefaultEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("engine_lcu_spend_limit_monthly")]
        public double? EngineLcuSpendLimitMonthly { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("langsmith_chat_customer_monthly_lsu_max")]
        public int? LangsmithChatCustomerMonthlyLsuMax { get; set; }

        /// <summary>
        /// Default Value: 5
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_identities")]
        public int? MaxIdentities { get; set; }

        /// <summary>
        /// Default Value: 1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_workspaces")]
        public int? MaxWorkspaces { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code_evaluator_execution_batch_size")]
        public int? CodeEvaluatorExecutionBatchSize { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message_view_batch_rate_limit_per_sec")]
        public int? MessageViewBatchRateLimitPerSec { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message_view_batch_rate_limit_burst")]
        public int? MessageViewBatchRateLimitBurst { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_use_rbac")]
        public bool? CanUseRbac { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_use_abac")]
        public bool? CanUseAbac { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_use_audit_logs")]
        public bool? CanUseAuditLogs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_use_teams")]
        public bool? CanUseTeams { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_use_per_resource_grants")]
        public bool? CanUsePerResourceGrants { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_use_approvals")]
        public bool? CanUseApprovals { get; set; }

        /// <summary>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_add_seats")]
        public bool? CanAddSeats { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("startup_plan_approval_date")]
        public string? StartupPlanApprovalDate { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("partner_plan_approval_date")]
        public string? PartnerPlanApprovalDate { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("premier_plan_approval_date")]
        public string? PremierPlanApprovalDate { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_disable_public_sharing")]
        public bool? CanDisablePublicSharing { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_use_langgraph_cloud")]
        public bool? CanUseLanggraphCloud { get; set; }

        /// <summary>
        /// Default Value: 3
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_langgraph_cloud_deployments")]
        public int? MaxLanggraphCloudDeployments { get; set; }

        /// <summary>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_free_langgraph_cloud_deployments")]
        public int? MaxFreeLanggraphCloudDeployments { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("free_deployment_ttl_days")]
        public int? FreeDeploymentTtlDays { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("private_network_connections_enabled")]
        public bool? PrivateNetworkConnectionsEnabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandbox_enabled")]
        public bool? SandboxEnabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandbox_restricted_egress")]
        public bool? SandboxRestrictedEgress { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandbox_nested_virtualization")]
        public bool? SandboxNestedVirtualization { get; set; }

        /// <summary>
        /// Default Value: 10
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_sandboxes")]
        public int? MaxSandboxes { get; set; }

        /// <summary>
        /// Default Value: 200
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_sandbox_cpu")]
        public string? MaxSandboxCpu { get; set; }

        /// <summary>
        /// Default Value: 400Gi
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_sandbox_memory")]
        public string? MaxSandboxMemory { get; set; }

        /// <summary>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_sandbox_creates_per_second")]
        public int? MaxSandboxCreatesPerSecond { get; set; }

        /// <summary>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_sandbox_create_burst")]
        public int? MaxSandboxCreateBurst { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandbox_create_rate_limits")]
        public global::System.Collections.Generic.Dictionary<string, global::LangSmith.SandboxCreateRateLimit>? SandboxCreateRateLimits { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_use_saml_sso")]
        public bool? CanUseSamlSso { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_use_bulk_export")]
        public bool? CanUseBulkExport { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("show_updated_sidenav")]
        public bool? ShowUpdatedSidenav { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("show_updated_resource_tags")]
        public bool? ShowUpdatedResourceTags { get; set; }

        /// <summary>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kv_dataset_message_support")]
        public bool? KvDatasetMessageSupport { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("show_playground_prompt_canvas")]
        public bool? ShowPlaygroundPromptCanvas { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allow_custom_iframes")]
        public bool? AllowCustomIframes { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("byoc_enabled")]
        public bool? ByocEnabled { get; set; }

        /// <summary>
        /// The organization's assigned AWS external ID for BYOC role trust policies.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("byoc_external_id")]
        public string? ByocExternalId { get; set; }

        /// <summary>
        /// Default Value: 5
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("byoc_max_data_planes")]
        public int? ByocMaxDataPlanes { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_langgraph_pricing")]
        public bool? EnableLanggraphPricing { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_thread_view_playground")]
        public bool? EnableThreadViewPlayground { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("use_exact_search_for_prompts")]
        public bool? UseExactSearchForPrompts { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("langgraph_deploy_own_cloud_enabled")]
        public bool? LanggraphDeployOwnCloudEnabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_optimization_jobs_enabled")]
        public bool? PromptOptimizationJobsEnabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("demo_lgp_new_graph_enabled")]
        public bool? DemoLgpNewGraphEnabled { get; set; }

        /// <summary>
        /// Default Value: 20
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("datadog_rum_session_sample_rate")]
        public int? DatadogRumSessionSampleRate { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("langgraph_remote_reconciler_enabled")]
        public bool? LanggraphRemoteReconcilerEnabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("langgraph_enterprise_enabled")]
        public bool? LanggraphEnterpriseEnabled { get; set; }

        /// <summary>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("langsmith_alerts_poc_enabled")]
        public bool? LangsmithAlertsPocEnabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tenant_skip_topk_facets")]
        public bool? TenantSkipTopkFacets { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lgp_templates_enabled")]
        public bool? LgpTemplatesEnabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_align_evaluators")]
        public bool? EnableAlignEvaluators { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_run_tree_streaming")]
        public bool? EnableRunTreeStreaming { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_querying_v2_endpoints")]
        public bool? EnableQueryingV2Endpoints { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_threads_improvements")]
        public bool? EnableThreadsImprovements { get; set; }

        /// <summary>
        /// Default Value: 1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_prompt_webhooks")]
        public int? MaxPromptWebhooks { get; set; }

        /// <summary>
        /// Default Value: sync
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("playground_evaluator_strategy")]
        public string? PlaygroundEvaluatorStrategy { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_set_api_key_max_expiry")]
        public bool? CanSetApiKeyMaxExpiry { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_use_llm_auth_proxy")]
        public bool? CanUseLlmAuthProxy { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_restrict_browser_secrets")]
        public bool? CanRestrictBrowserSecrets { get; set; }

        /// <summary>
        /// Default Value: 3
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("new_rule_evaluator_creation_version")]
        public int? NewRuleEvaluatorCreationVersion { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_lgp_listeners_page")]
        public bool? EnableLgpListenersPage { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("clio_enabled")]
        public bool? ClioEnabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_markdown_in_tracing")]
        public bool? EnableMarkdownInTracing { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_pricing_redesign")]
        public bool? EnablePricingRedesign { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("arbitrary_cost_tracking_enabled")]
        public bool? ArbitraryCostTrackingEnabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("langsmith_deployment_distributed_runtime_enabled")]
        public bool? LangsmithDeploymentDistributedRuntimeEnabled { get; set; }

        /// <summary>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_builder_enabled")]
        public bool? AgentBuilderEnabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fleet_builtin_models_enabled")]
        public bool? FleetBuiltinModelsEnabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fleet_user_model_keys_required")]
        public bool? FleetUserModelKeysRequired { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("models_connect_via_langsmith_enabled")]
        public bool? ModelsConnectViaLangsmithEnabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dev_zero_deployments_enabled")]
        public bool? DevZeroDeploymentsEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fleet_lcu_spend_limit_monthly")]
        public double? FleetLcuSpendLimitMonthly { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("langchain_provider_spend_limit_monthly")]
        public double? LangchainProviderSpendLimitMonthly { get; set; }

        /// <summary>
        /// Default Value: 1000
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_agent_builder_assistants")]
        public int? MaxAgentBuilderAssistants { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_granular_usage_reporting")]
        public bool? EnableGranularUsageReporting { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_burndown_vs_commit_view")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public bool? EnableBurndownVsCommitView { get; set; }

        /// <summary>
        /// Default Value: -1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_agent_builder_runs")]
        public int? MaxAgentBuilderRuns { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("langsmith_deployment_dr_enabled_dev")]
        public bool? LangsmithDeploymentDrEnabledDev { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ip_allowlist_enabled")]
        public bool? IpAllowlistEnabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("llm_gateway_enabled")]
        public bool? LlmGatewayEnabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tuned_evals_enabled")]
        public bool? TunedEvalsEnabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gateway_pii_redaction_enabled")]
        public bool? GatewayPiiRedactionEnabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managed_deep_agents_enabled")]
        public bool? ManagedDeepAgentsEnabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lmt_enabled")]
        public bool? LmtEnabled { get; set; }

        /// <summary>
        /// Caps an org's monthly Managed Tools LSU spend, resolved from Metronome custom fields. Unset or zero blocks usage. Negative means unlimited; positive values cap monthly LSU usage. Per-org only, with no environment default.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lmt_lsu_spend_limit_monthly")]
        public double? LmtLsuSpendLimitMonthly { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_anonymous")]
        public bool? IsAnonymous { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationConfig" /> class.
        /// </summary>
        /// <param name="planTier"></param>
        /// <param name="engineDefaultEnabled"></param>
        /// <param name="engineLcuSpendLimitMonthly"></param>
        /// <param name="langsmithChatCustomerMonthlyLsuMax"></param>
        /// <param name="maxIdentities">
        /// Default Value: 5
        /// </param>
        /// <param name="maxWorkspaces">
        /// Default Value: 1
        /// </param>
        /// <param name="codeEvaluatorExecutionBatchSize"></param>
        /// <param name="messageViewBatchRateLimitPerSec"></param>
        /// <param name="messageViewBatchRateLimitBurst"></param>
        /// <param name="canUseRbac">
        /// Default Value: false
        /// </param>
        /// <param name="canUseAbac">
        /// Default Value: false
        /// </param>
        /// <param name="canUseAuditLogs">
        /// Default Value: false
        /// </param>
        /// <param name="canUseTeams"></param>
        /// <param name="canUsePerResourceGrants">
        /// Default Value: false
        /// </param>
        /// <param name="canUseApprovals">
        /// Default Value: false
        /// </param>
        /// <param name="canAddSeats">
        /// Default Value: true
        /// </param>
        /// <param name="startupPlanApprovalDate"></param>
        /// <param name="partnerPlanApprovalDate"></param>
        /// <param name="premierPlanApprovalDate"></param>
        /// <param name="canDisablePublicSharing">
        /// Default Value: false
        /// </param>
        /// <param name="canUseLanggraphCloud">
        /// Default Value: false
        /// </param>
        /// <param name="maxLanggraphCloudDeployments">
        /// Default Value: 3
        /// </param>
        /// <param name="maxFreeLanggraphCloudDeployments">
        /// Default Value: 0
        /// </param>
        /// <param name="freeDeploymentTtlDays"></param>
        /// <param name="privateNetworkConnectionsEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="sandboxEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="sandboxRestrictedEgress">
        /// Default Value: false
        /// </param>
        /// <param name="sandboxNestedVirtualization">
        /// Default Value: false
        /// </param>
        /// <param name="maxSandboxes">
        /// Default Value: 10
        /// </param>
        /// <param name="maxSandboxCpu">
        /// Default Value: 200
        /// </param>
        /// <param name="maxSandboxMemory">
        /// Default Value: 400Gi
        /// </param>
        /// <param name="maxSandboxCreatesPerSecond">
        /// Default Value: 0
        /// </param>
        /// <param name="maxSandboxCreateBurst">
        /// Default Value: 0
        /// </param>
        /// <param name="sandboxCreateRateLimits"></param>
        /// <param name="canUseSamlSso">
        /// Default Value: false
        /// </param>
        /// <param name="canUseBulkExport">
        /// Default Value: false
        /// </param>
        /// <param name="showUpdatedSidenav">
        /// Default Value: false
        /// </param>
        /// <param name="showUpdatedResourceTags">
        /// Default Value: false
        /// </param>
        /// <param name="kvDatasetMessageSupport">
        /// Default Value: true
        /// </param>
        /// <param name="showPlaygroundPromptCanvas">
        /// Default Value: false
        /// </param>
        /// <param name="allowCustomIframes">
        /// Default Value: false
        /// </param>
        /// <param name="byocEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="byocExternalId">
        /// The organization's assigned AWS external ID for BYOC role trust policies.<br/>
        /// Included only in responses
        /// </param>
        /// <param name="byocMaxDataPlanes">
        /// Default Value: 5
        /// </param>
        /// <param name="enableLanggraphPricing">
        /// Default Value: false
        /// </param>
        /// <param name="enableThreadViewPlayground">
        /// Default Value: false
        /// </param>
        /// <param name="useExactSearchForPrompts">
        /// Default Value: false
        /// </param>
        /// <param name="langgraphDeployOwnCloudEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="promptOptimizationJobsEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="demoLgpNewGraphEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="datadogRumSessionSampleRate">
        /// Default Value: 20
        /// </param>
        /// <param name="langgraphRemoteReconcilerEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="langgraphEnterpriseEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="langsmithAlertsPocEnabled">
        /// Default Value: true
        /// </param>
        /// <param name="tenantSkipTopkFacets">
        /// Default Value: false
        /// </param>
        /// <param name="lgpTemplatesEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="enableAlignEvaluators">
        /// Default Value: false
        /// </param>
        /// <param name="enableRunTreeStreaming">
        /// Default Value: false
        /// </param>
        /// <param name="enableQueryingV2Endpoints">
        /// Default Value: false
        /// </param>
        /// <param name="enableThreadsImprovements">
        /// Default Value: false
        /// </param>
        /// <param name="maxPromptWebhooks">
        /// Default Value: 1
        /// </param>
        /// <param name="playgroundEvaluatorStrategy">
        /// Default Value: sync
        /// </param>
        /// <param name="canSetApiKeyMaxExpiry">
        /// Default Value: false
        /// </param>
        /// <param name="canUseLlmAuthProxy">
        /// Default Value: false
        /// </param>
        /// <param name="canRestrictBrowserSecrets">
        /// Default Value: false
        /// </param>
        /// <param name="newRuleEvaluatorCreationVersion">
        /// Default Value: 3
        /// </param>
        /// <param name="enableLgpListenersPage">
        /// Default Value: false
        /// </param>
        /// <param name="clioEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="enableMarkdownInTracing">
        /// Default Value: false
        /// </param>
        /// <param name="enablePricingRedesign">
        /// Default Value: false
        /// </param>
        /// <param name="arbitraryCostTrackingEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="langsmithDeploymentDistributedRuntimeEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="agentBuilderEnabled">
        /// Default Value: true
        /// </param>
        /// <param name="fleetBuiltinModelsEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="fleetUserModelKeysRequired">
        /// Default Value: false
        /// </param>
        /// <param name="modelsConnectViaLangsmithEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="devZeroDeploymentsEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="fleetLcuSpendLimitMonthly"></param>
        /// <param name="langchainProviderSpendLimitMonthly"></param>
        /// <param name="maxAgentBuilderAssistants">
        /// Default Value: 1000
        /// </param>
        /// <param name="enableGranularUsageReporting">
        /// Default Value: false
        /// </param>
        /// <param name="maxAgentBuilderRuns">
        /// Default Value: -1
        /// </param>
        /// <param name="langsmithDeploymentDrEnabledDev">
        /// Default Value: false
        /// </param>
        /// <param name="ipAllowlistEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="llmGatewayEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="tunedEvalsEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="gatewayPiiRedactionEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="managedDeepAgentsEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="lmtEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="lmtLsuSpendLimitMonthly">
        /// Caps an org's monthly Managed Tools LSU spend, resolved from Metronome custom fields. Unset or zero blocks usage. Negative means unlimited; positive values cap monthly LSU usage. Per-org only, with no environment default.
        /// </param>
        /// <param name="isAnonymous"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OrganizationConfig(
            string? planTier,
            bool? engineDefaultEnabled,
            double? engineLcuSpendLimitMonthly,
            int? langsmithChatCustomerMonthlyLsuMax,
            int? maxIdentities,
            int? maxWorkspaces,
            int? codeEvaluatorExecutionBatchSize,
            int? messageViewBatchRateLimitPerSec,
            int? messageViewBatchRateLimitBurst,
            bool? canUseRbac,
            bool? canUseAbac,
            bool? canUseAuditLogs,
            bool? canUseTeams,
            bool? canUsePerResourceGrants,
            bool? canUseApprovals,
            bool? canAddSeats,
            string? startupPlanApprovalDate,
            string? partnerPlanApprovalDate,
            string? premierPlanApprovalDate,
            bool? canDisablePublicSharing,
            bool? canUseLanggraphCloud,
            int? maxLanggraphCloudDeployments,
            int? maxFreeLanggraphCloudDeployments,
            int? freeDeploymentTtlDays,
            bool? privateNetworkConnectionsEnabled,
            bool? sandboxEnabled,
            bool? sandboxRestrictedEgress,
            bool? sandboxNestedVirtualization,
            int? maxSandboxes,
            string? maxSandboxCpu,
            string? maxSandboxMemory,
            int? maxSandboxCreatesPerSecond,
            int? maxSandboxCreateBurst,
            global::System.Collections.Generic.Dictionary<string, global::LangSmith.SandboxCreateRateLimit>? sandboxCreateRateLimits,
            bool? canUseSamlSso,
            bool? canUseBulkExport,
            bool? showUpdatedSidenav,
            bool? showUpdatedResourceTags,
            bool? kvDatasetMessageSupport,
            bool? showPlaygroundPromptCanvas,
            bool? allowCustomIframes,
            bool? byocEnabled,
            string? byocExternalId,
            int? byocMaxDataPlanes,
            bool? enableLanggraphPricing,
            bool? enableThreadViewPlayground,
            bool? useExactSearchForPrompts,
            bool? langgraphDeployOwnCloudEnabled,
            bool? promptOptimizationJobsEnabled,
            bool? demoLgpNewGraphEnabled,
            int? datadogRumSessionSampleRate,
            bool? langgraphRemoteReconcilerEnabled,
            bool? langgraphEnterpriseEnabled,
            bool? langsmithAlertsPocEnabled,
            bool? tenantSkipTopkFacets,
            bool? lgpTemplatesEnabled,
            bool? enableAlignEvaluators,
            bool? enableRunTreeStreaming,
            bool? enableQueryingV2Endpoints,
            bool? enableThreadsImprovements,
            int? maxPromptWebhooks,
            string? playgroundEvaluatorStrategy,
            bool? canSetApiKeyMaxExpiry,
            bool? canUseLlmAuthProxy,
            bool? canRestrictBrowserSecrets,
            int? newRuleEvaluatorCreationVersion,
            bool? enableLgpListenersPage,
            bool? clioEnabled,
            bool? enableMarkdownInTracing,
            bool? enablePricingRedesign,
            bool? arbitraryCostTrackingEnabled,
            bool? langsmithDeploymentDistributedRuntimeEnabled,
            bool? agentBuilderEnabled,
            bool? fleetBuiltinModelsEnabled,
            bool? fleetUserModelKeysRequired,
            bool? modelsConnectViaLangsmithEnabled,
            bool? devZeroDeploymentsEnabled,
            double? fleetLcuSpendLimitMonthly,
            double? langchainProviderSpendLimitMonthly,
            int? maxAgentBuilderAssistants,
            bool? enableGranularUsageReporting,
            int? maxAgentBuilderRuns,
            bool? langsmithDeploymentDrEnabledDev,
            bool? ipAllowlistEnabled,
            bool? llmGatewayEnabled,
            bool? tunedEvalsEnabled,
            bool? gatewayPiiRedactionEnabled,
            bool? managedDeepAgentsEnabled,
            bool? lmtEnabled,
            double? lmtLsuSpendLimitMonthly,
            bool? isAnonymous)
        {
            this.PlanTier = planTier;
            this.EngineDefaultEnabled = engineDefaultEnabled;
            this.EngineLcuSpendLimitMonthly = engineLcuSpendLimitMonthly;
            this.LangsmithChatCustomerMonthlyLsuMax = langsmithChatCustomerMonthlyLsuMax;
            this.MaxIdentities = maxIdentities;
            this.MaxWorkspaces = maxWorkspaces;
            this.CodeEvaluatorExecutionBatchSize = codeEvaluatorExecutionBatchSize;
            this.MessageViewBatchRateLimitPerSec = messageViewBatchRateLimitPerSec;
            this.MessageViewBatchRateLimitBurst = messageViewBatchRateLimitBurst;
            this.CanUseRbac = canUseRbac;
            this.CanUseAbac = canUseAbac;
            this.CanUseAuditLogs = canUseAuditLogs;
            this.CanUseTeams = canUseTeams;
            this.CanUsePerResourceGrants = canUsePerResourceGrants;
            this.CanUseApprovals = canUseApprovals;
            this.CanAddSeats = canAddSeats;
            this.StartupPlanApprovalDate = startupPlanApprovalDate;
            this.PartnerPlanApprovalDate = partnerPlanApprovalDate;
            this.PremierPlanApprovalDate = premierPlanApprovalDate;
            this.CanDisablePublicSharing = canDisablePublicSharing;
            this.CanUseLanggraphCloud = canUseLanggraphCloud;
            this.MaxLanggraphCloudDeployments = maxLanggraphCloudDeployments;
            this.MaxFreeLanggraphCloudDeployments = maxFreeLanggraphCloudDeployments;
            this.FreeDeploymentTtlDays = freeDeploymentTtlDays;
            this.PrivateNetworkConnectionsEnabled = privateNetworkConnectionsEnabled;
            this.SandboxEnabled = sandboxEnabled;
            this.SandboxRestrictedEgress = sandboxRestrictedEgress;
            this.SandboxNestedVirtualization = sandboxNestedVirtualization;
            this.MaxSandboxes = maxSandboxes;
            this.MaxSandboxCpu = maxSandboxCpu;
            this.MaxSandboxMemory = maxSandboxMemory;
            this.MaxSandboxCreatesPerSecond = maxSandboxCreatesPerSecond;
            this.MaxSandboxCreateBurst = maxSandboxCreateBurst;
            this.SandboxCreateRateLimits = sandboxCreateRateLimits;
            this.CanUseSamlSso = canUseSamlSso;
            this.CanUseBulkExport = canUseBulkExport;
            this.ShowUpdatedSidenav = showUpdatedSidenav;
            this.ShowUpdatedResourceTags = showUpdatedResourceTags;
            this.KvDatasetMessageSupport = kvDatasetMessageSupport;
            this.ShowPlaygroundPromptCanvas = showPlaygroundPromptCanvas;
            this.AllowCustomIframes = allowCustomIframes;
            this.ByocEnabled = byocEnabled;
            this.ByocExternalId = byocExternalId;
            this.ByocMaxDataPlanes = byocMaxDataPlanes;
            this.EnableLanggraphPricing = enableLanggraphPricing;
            this.EnableThreadViewPlayground = enableThreadViewPlayground;
            this.UseExactSearchForPrompts = useExactSearchForPrompts;
            this.LanggraphDeployOwnCloudEnabled = langgraphDeployOwnCloudEnabled;
            this.PromptOptimizationJobsEnabled = promptOptimizationJobsEnabled;
            this.DemoLgpNewGraphEnabled = demoLgpNewGraphEnabled;
            this.DatadogRumSessionSampleRate = datadogRumSessionSampleRate;
            this.LanggraphRemoteReconcilerEnabled = langgraphRemoteReconcilerEnabled;
            this.LanggraphEnterpriseEnabled = langgraphEnterpriseEnabled;
            this.LangsmithAlertsPocEnabled = langsmithAlertsPocEnabled;
            this.TenantSkipTopkFacets = tenantSkipTopkFacets;
            this.LgpTemplatesEnabled = lgpTemplatesEnabled;
            this.EnableAlignEvaluators = enableAlignEvaluators;
            this.EnableRunTreeStreaming = enableRunTreeStreaming;
            this.EnableQueryingV2Endpoints = enableQueryingV2Endpoints;
            this.EnableThreadsImprovements = enableThreadsImprovements;
            this.MaxPromptWebhooks = maxPromptWebhooks;
            this.PlaygroundEvaluatorStrategy = playgroundEvaluatorStrategy;
            this.CanSetApiKeyMaxExpiry = canSetApiKeyMaxExpiry;
            this.CanUseLlmAuthProxy = canUseLlmAuthProxy;
            this.CanRestrictBrowserSecrets = canRestrictBrowserSecrets;
            this.NewRuleEvaluatorCreationVersion = newRuleEvaluatorCreationVersion;
            this.EnableLgpListenersPage = enableLgpListenersPage;
            this.ClioEnabled = clioEnabled;
            this.EnableMarkdownInTracing = enableMarkdownInTracing;
            this.EnablePricingRedesign = enablePricingRedesign;
            this.ArbitraryCostTrackingEnabled = arbitraryCostTrackingEnabled;
            this.LangsmithDeploymentDistributedRuntimeEnabled = langsmithDeploymentDistributedRuntimeEnabled;
            this.AgentBuilderEnabled = agentBuilderEnabled;
            this.FleetBuiltinModelsEnabled = fleetBuiltinModelsEnabled;
            this.FleetUserModelKeysRequired = fleetUserModelKeysRequired;
            this.ModelsConnectViaLangsmithEnabled = modelsConnectViaLangsmithEnabled;
            this.DevZeroDeploymentsEnabled = devZeroDeploymentsEnabled;
            this.FleetLcuSpendLimitMonthly = fleetLcuSpendLimitMonthly;
            this.LangchainProviderSpendLimitMonthly = langchainProviderSpendLimitMonthly;
            this.MaxAgentBuilderAssistants = maxAgentBuilderAssistants;
            this.EnableGranularUsageReporting = enableGranularUsageReporting;
            this.MaxAgentBuilderRuns = maxAgentBuilderRuns;
            this.LangsmithDeploymentDrEnabledDev = langsmithDeploymentDrEnabledDev;
            this.IpAllowlistEnabled = ipAllowlistEnabled;
            this.LlmGatewayEnabled = llmGatewayEnabled;
            this.TunedEvalsEnabled = tunedEvalsEnabled;
            this.GatewayPiiRedactionEnabled = gatewayPiiRedactionEnabled;
            this.ManagedDeepAgentsEnabled = managedDeepAgentsEnabled;
            this.LmtEnabled = lmtEnabled;
            this.LmtLsuSpendLimitMonthly = lmtLsuSpendLimitMonthly;
            this.IsAnonymous = isAnonymous;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationConfig" /> class.
        /// </summary>
        public OrganizationConfig()
        {
        }

    }
}