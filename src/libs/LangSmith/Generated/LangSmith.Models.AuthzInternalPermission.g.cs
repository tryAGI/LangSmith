
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum AuthzInternalPermission
    {
        /// <summary>
        ///
        /// </summary>
        AgentAuthConnectionsCreate,
        /// <summary>
        ///
        /// </summary>
        AgentAuthConnectionsDelete,
        /// <summary>
        ///
        /// </summary>
        AgentAuthConnectionsRead,
        /// <summary>
        ///
        /// </summary>
        AgentAuthConnectionsRevoke,
        /// <summary>
        ///
        /// </summary>
        AgentAuthConnectionsUpdate,
        /// <summary>
        ///
        /// </summary>
        AgentAuthCredentialsUse,
        /// <summary>
        ///
        /// </summary>
        AnnotationQueuesCreate,
        /// <summary>
        ///
        /// </summary>
        AnnotationQueuesDelete,
        /// <summary>
        ///
        /// </summary>
        AnnotationQueuesExport,
        /// <summary>
        ///
        /// </summary>
        AnnotationQueuesRead,
        /// <summary>
        ///
        /// </summary>
        AnnotationQueuesUpdate,
        /// <summary>
        ///
        /// </summary>
        BulkExportsManage,
        /// <summary>
        ///
        /// </summary>
        BulkExportsRead,
        /// <summary>
        ///
        /// </summary>
        ChartsCreate,
        /// <summary>
        ///
        /// </summary>
        ChartsCreatePublicLink,
        /// <summary>
        ///
        /// </summary>
        ChartsDelete,
        /// <summary>
        ///
        /// </summary>
        ChartsRead,
        /// <summary>
        ///
        /// </summary>
        ChartsUpdate,
        /// <summary>
        ///
        /// </summary>
        CustomAppsCreate,
        /// <summary>
        ///
        /// </summary>
        CustomAppsDelete,
        /// <summary>
        ///
        /// </summary>
        CustomAppsDownload,
        /// <summary>
        ///
        /// </summary>
        CustomAppsRead,
        /// <summary>
        ///
        /// </summary>
        CustomAppsUpdate,
        /// <summary>
        ///
        /// </summary>
        DatasetsClone,
        /// <summary>
        ///
        /// </summary>
        DatasetsCreate,
        /// <summary>
        ///
        /// </summary>
        DatasetsCreatePublicLink,
        /// <summary>
        ///
        /// </summary>
        DatasetsDelete,
        /// <summary>
        ///
        /// </summary>
        DatasetsDownload,
        /// <summary>
        ///
        /// </summary>
        DatasetsRead,
        /// <summary>
        ///
        /// </summary>
        DatasetsShare,
        /// <summary>
        ///
        /// </summary>
        DatasetsTagOnCreate,
        /// <summary>
        ///
        /// </summary>
        DatasetsUpdate,
        /// <summary>
        ///
        /// </summary>
        DeploymentsActForUser,
        /// <summary>
        ///
        /// </summary>
        DeploymentsCancelRuns,
        /// <summary>
        ///
        /// </summary>
        DeploymentsCreate,
        /// <summary>
        ///
        /// </summary>
        DeploymentsDelete,
        /// <summary>
        ///
        /// </summary>
        DeploymentsRead,
        /// <summary>
        ///
        /// </summary>
        DeploymentsUpdate,
        /// <summary>
        ///
        /// </summary>
        ExperimentsRun,
        /// <summary>
        ///
        /// </summary>
        FeedbackConfigsCreate,
        /// <summary>
        ///
        /// </summary>
        FeedbackConfigsDelete,
        /// <summary>
        ///
        /// </summary>
        FeedbackConfigsManageEnforced,
        /// <summary>
        ///
        /// </summary>
        FeedbackConfigsUpdate,
        /// <summary>
        ///
        /// </summary>
        FeedbackCreate,
        /// <summary>
        ///
        /// </summary>
        FeedbackDelete,
        /// <summary>
        ///
        /// </summary>
        FeedbackRead,
        /// <summary>
        ///
        /// </summary>
        FeedbackUpdate,
        /// <summary>
        ///
        /// </summary>
        FleetAgentsCreate,
        /// <summary>
        ///
        /// </summary>
        FleetAgentsDelete,
        /// <summary>
        ///
        /// </summary>
        FleetAgentsInvoke,
        /// <summary>
        ///
        /// </summary>
        FleetAgentsManage,
        /// <summary>
        ///
        /// </summary>
        FleetAgentsRead,
        /// <summary>
        ///
        /// </summary>
        FleetAgentsShare,
        /// <summary>
        ///
        /// </summary>
        FleetAgentsShareWithWorkspace,
        /// <summary>
        ///
        /// </summary>
        FleetAgentsUpdate,
        /// <summary>
        ///
        /// </summary>
        FleetSkillsCreate,
        /// <summary>
        ///
        /// </summary>
        FleetSkillsDelete,
        /// <summary>
        ///
        /// </summary>
        FleetSkillsRead,
        /// <summary>
        ///
        /// </summary>
        FleetSkillsUpdate,
        /// <summary>
        ///
        /// </summary>
        FleetReadAdminConfig,
        /// <summary>
        ///
        /// </summary>
        FleetWriteAdminConfig,
        /// <summary>
        ///
        /// </summary>
        FunctionsCreate,
        /// <summary>
        ///
        /// </summary>
        FunctionsDelete,
        /// <summary>
        ///
        /// </summary>
        FunctionsUpdate,
        /// <summary>
        ///
        /// </summary>
        GatewayInvoke,
        /// <summary>
        ///
        /// </summary>
        IssuesCreate,
        /// <summary>
        ///
        /// </summary>
        IssuesDelete,
        /// <summary>
        ///
        /// </summary>
        IssuesRead,
        /// <summary>
        ///
        /// </summary>
        IssuesUpdate,
        /// <summary>
        ///
        /// </summary>
        McpServersCreate,
        /// <summary>
        ///
        /// </summary>
        McpServersCreatePersonal,
        /// <summary>
        ///
        /// </summary>
        McpServersDelete,
        /// <summary>
        ///
        /// </summary>
        McpServersInvoke,
        /// <summary>
        ///
        /// </summary>
        McpServersManage,
        /// <summary>
        ///
        /// </summary>
        McpServersRead,
        /// <summary>
        ///
        /// </summary>
        McpServersShare,
        /// <summary>
        ///
        /// </summary>
        McpServersUpdate,
        /// <summary>
        ///
        /// </summary>
        ModelPriceMapCreate,
        /// <summary>
        ///
        /// </summary>
        ModelPriceMapDelete,
        /// <summary>
        ///
        /// </summary>
        ModelPriceMapRead,
        /// <summary>
        ///
        /// </summary>
        ModelPriceMapUpdate,
        /// <summary>
        ///
        /// </summary>
        OrganizationAccessControlManage,
        /// <summary>
        ///
        /// </summary>
        OrganizationAuditLogsRead,
        /// <summary>
        ///
        /// </summary>
        OrganizationAuthenticationManage,
        /// <summary>
        ///
        /// </summary>
        OrganizationBillingManage,
        /// <summary>
        ///
        /// </summary>
        OrganizationBillingRead,
        /// <summary>
        ///
        /// </summary>
        OrganizationChartsManage,
        /// <summary>
        ///
        /// </summary>
        OrganizationChartsRead,
        /// <summary>
        ///
        /// </summary>
        OrganizationEngineManage,
        /// <summary>
        ///
        /// </summary>
        OrganizationEngineRead,
        /// <summary>
        ///
        /// </summary>
        OrganizationGatewayManage,
        /// <summary>
        ///
        /// </summary>
        OrganizationInfrastructureManage,
        /// <summary>
        ///
        /// </summary>
        OrganizationInfrastructureRead,
        /// <summary>
        ///
        /// </summary>
        OrganizationInstallationOperationsManage,
        /// <summary>
        ///
        /// </summary>
        OrganizationInstallationOperationsRead,
        /// <summary>
        ///
        /// </summary>
        OrganizationInstallationUsageManage,
        /// <summary>
        ///
        /// </summary>
        OrganizationIntegrationsManage,
        /// <summary>
        ///
        /// </summary>
        OrganizationIntegrationsRead,
        /// <summary>
        ///
        /// </summary>
        OrganizationManage,
        /// <summary>
        ///
        /// </summary>
        OrganizationManageModelConfigs,
        /// <summary>
        ///
        /// </summary>
        OrganizationManageModelSecrets,
        /// <summary>
        ///
        /// </summary>
        OrganizationMembersManage,
        /// <summary>
        ///
        /// </summary>
        OrganizationModelPriceMapManage,
        /// <summary>
        ///
        /// </summary>
        OrganizationModelPriceMapRead,
        /// <summary>
        ///
        /// </summary>
        OrganizationPATsCreate,
        /// <summary>
        ///
        /// </summary>
        OrganizationPATsManage,
        /// <summary>
        ///
        /// </summary>
        OrganizationPATsRead,
        /// <summary>
        ///
        /// </summary>
        OrganizationRead,
        /// <summary>
        ///
        /// </summary>
        OrganizationReadMetadata,
        /// <summary>
        ///
        /// </summary>
        OrganizationResourcesShare,
        /// <summary>
        ///
        /// </summary>
        OrganizationRetentionManage,
        /// <summary>
        ///
        /// </summary>
        OrganizationScimTokensManage,
        /// <summary>
        ///
        /// </summary>
        OrganizationSecurityPolicyManage,
        /// <summary>
        ///
        /// </summary>
        OrganizationServiceKeyManage,
        /// <summary>
        ///
        /// </summary>
        OrganizationSettingsManage,
        /// <summary>
        ///
        /// </summary>
        OrganizationUsageControlsManage,
        /// <summary>
        ///
        /// </summary>
        OrganizationWorkspacesManage,
        /// <summary>
        ///
        /// </summary>
        ProjectsCreate,
        /// <summary>
        ///
        /// </summary>
        ProjectsDecreaseTraceTier,
        /// <summary>
        ///
        /// </summary>
        ProjectsDelete,
        /// <summary>
        ///
        /// </summary>
        ProjectsIncreaseTraceTier,
        /// <summary>
        ///
        /// </summary>
        ProjectsRead,
        /// <summary>
        ///
        /// </summary>
        ProjectsTagOnCreate,
        /// <summary>
        ///
        /// </summary>
        ProjectsUpdate,
        /// <summary>
        ///
        /// </summary>
        PromptsCreate,
        /// <summary>
        ///
        /// </summary>
        PromptsDelete,
        /// <summary>
        ///
        /// </summary>
        PromptsMakePublic,
        /// <summary>
        ///
        /// </summary>
        PromptsRead,
        /// <summary>
        ///
        /// </summary>
        PromptsShare,
        /// <summary>
        ///
        /// </summary>
        PromptsTag,
        /// <summary>
        ///
        /// </summary>
        PromptsTagOnCreate,
        /// <summary>
        ///
        /// </summary>
        PromptsUpdate,
        /// <summary>
        ///
        /// </summary>
        RulesConfigureRetention,
        /// <summary>
        ///
        /// </summary>
        RulesCreate,
        /// <summary>
        ///
        /// </summary>
        RulesDelete,
        /// <summary>
        ///
        /// </summary>
        RulesRead,
        /// <summary>
        ///
        /// </summary>
        RulesUpdate,
        /// <summary>
        ///
        /// </summary>
        RunsCreate,
        /// <summary>
        ///
        /// </summary>
        RunsCreatePublicLink,
        /// <summary>
        ///
        /// </summary>
        RunsDelete,
        /// <summary>
        ///
        /// </summary>
        RunsRead,
        /// <summary>
        ///
        /// </summary>
        RunsReadInputs,
        /// <summary>
        ///
        /// </summary>
        RunsReadOutputs,
        /// <summary>
        ///
        /// </summary>
        RunsReadStats,
        /// <summary>
        ///
        /// </summary>
        RunsShare,
        /// <summary>
        ///
        /// </summary>
        SandboxesCreate,
        /// <summary>
        ///
        /// </summary>
        SandboxesDelete,
        /// <summary>
        ///
        /// </summary>
        SandboxesExec,
        /// <summary>
        ///
        /// </summary>
        SandboxesRead,
        /// <summary>
        ///
        /// </summary>
        SandboxesTagOnCreate,
        /// <summary>
        ///
        /// </summary>
        SandboxesUpdate,
        /// <summary>
        ///
        /// </summary>
        SkillsCreate,
        /// <summary>
        ///
        /// </summary>
        SkillsDelete,
        /// <summary>
        ///
        /// </summary>
        SkillsManage,
        /// <summary>
        ///
        /// </summary>
        SkillsRead,
        /// <summary>
        ///
        /// </summary>
        SkillsShare,
        /// <summary>
        ///
        /// </summary>
        SkillsShareWithWorkspace,
        /// <summary>
        ///
        /// </summary>
        SkillsUpdate,
        /// <summary>
        ///
        /// </summary>
        SnapshotsCreate,
        /// <summary>
        ///
        /// </summary>
        SnapshotsDelete,
        /// <summary>
        ///
        /// </summary>
        SnapshotsUpdate,
        /// <summary>
        ///
        /// </summary>
        ToolKitsCreate,
        /// <summary>
        ///
        /// </summary>
        ToolKitsDelete,
        /// <summary>
        ///
        /// </summary>
        ToolKitsRead,
        /// <summary>
        ///
        /// </summary>
        ToolKitsUpdate,
        /// <summary>
        ///
        /// </summary>
        WorkspacesAccessControlAssignRestricted,
        /// <summary>
        ///
        /// </summary>
        WorkspacesCredentialsManage,
        /// <summary>
        ///
        /// </summary>
        WorkspacesCredentialsReadMetadata,
        /// <summary>
        ///
        /// </summary>
        WorkspacesCredentialsUse,
        /// <summary>
        ///
        /// </summary>
        WorkspacesDelete,
        /// <summary>
        ///
        /// </summary>
        WorkspacesFleetFeedbackReadAll,
        /// <summary>
        ///
        /// </summary>
        WorkspacesIntegrationsManage,
        /// <summary>
        ///
        /// </summary>
        WorkspacesIntegrationsRead,
        /// <summary>
        ///
        /// </summary>
        WorkspacesManage,
        /// <summary>
        ///
        /// </summary>
        WorkspacesManageKeys,
        /// <summary>
        ///
        /// </summary>
        WorkspacesManageMembers,
        /// <summary>
        ///
        /// </summary>
        WorkspacesManageModelConfigs,
        /// <summary>
        ///
        /// </summary>
        WorkspacesManageSecrets,
        /// <summary>
        ///
        /// </summary>
        WorkspacesRead,
        /// <summary>
        ///
        /// </summary>
        WorkspacesResourceTagsManage,
        /// <summary>
        ///
        /// </summary>
        WorkspacesResourcesAdminAll,
        /// <summary>
        ///
        /// </summary>
        WorkspacesResourcesReadMetadata,
        /// <summary>
        ///
        /// </summary>
        WorkspacesRetentionManage,
        /// <summary>
        ///
        /// </summary>
        WorkspacesSandboxProxyProfilesManage,
        /// <summary>
        ///
        /// </summary>
        WorkspacesSecurityPolicyManage,
        /// <summary>
        ///
        /// </summary>
        WorkspacesSettingsManage,
        /// <summary>
        ///
        /// </summary>
        WorkspacesTracingKeysCreate,
        /// <summary>
        ///
        /// </summary>
        WorkspacesUsageControlsManage,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AuthzInternalPermissionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AuthzInternalPermission value)
        {
            return value switch
            {
                AuthzInternalPermission.AgentAuthConnectionsCreate => "agent-auth-connections:create",
                AuthzInternalPermission.AgentAuthConnectionsDelete => "agent-auth-connections:delete",
                AuthzInternalPermission.AgentAuthConnectionsRead => "agent-auth-connections:read",
                AuthzInternalPermission.AgentAuthConnectionsRevoke => "agent-auth-connections:revoke",
                AuthzInternalPermission.AgentAuthConnectionsUpdate => "agent-auth-connections:update",
                AuthzInternalPermission.AgentAuthCredentialsUse => "agent-auth-credentials:use",
                AuthzInternalPermission.AnnotationQueuesCreate => "annotation-queues:create",
                AuthzInternalPermission.AnnotationQueuesDelete => "annotation-queues:delete",
                AuthzInternalPermission.AnnotationQueuesExport => "annotation-queues:export",
                AuthzInternalPermission.AnnotationQueuesRead => "annotation-queues:read",
                AuthzInternalPermission.AnnotationQueuesUpdate => "annotation-queues:update",
                AuthzInternalPermission.BulkExportsManage => "bulk-exports:manage",
                AuthzInternalPermission.BulkExportsRead => "bulk-exports:read",
                AuthzInternalPermission.ChartsCreate => "charts:create",
                AuthzInternalPermission.ChartsCreatePublicLink => "charts:create-public-link",
                AuthzInternalPermission.ChartsDelete => "charts:delete",
                AuthzInternalPermission.ChartsRead => "charts:read",
                AuthzInternalPermission.ChartsUpdate => "charts:update",
                AuthzInternalPermission.CustomAppsCreate => "custom-apps:create",
                AuthzInternalPermission.CustomAppsDelete => "custom-apps:delete",
                AuthzInternalPermission.CustomAppsDownload => "custom-apps:download",
                AuthzInternalPermission.CustomAppsRead => "custom-apps:read",
                AuthzInternalPermission.CustomAppsUpdate => "custom-apps:update",
                AuthzInternalPermission.DatasetsClone => "datasets:clone",
                AuthzInternalPermission.DatasetsCreate => "datasets:create",
                AuthzInternalPermission.DatasetsCreatePublicLink => "datasets:create-public-link",
                AuthzInternalPermission.DatasetsDelete => "datasets:delete",
                AuthzInternalPermission.DatasetsDownload => "datasets:download",
                AuthzInternalPermission.DatasetsRead => "datasets:read",
                AuthzInternalPermission.DatasetsShare => "datasets:share",
                AuthzInternalPermission.DatasetsTagOnCreate => "datasets:tag-on-create",
                AuthzInternalPermission.DatasetsUpdate => "datasets:update",
                AuthzInternalPermission.DeploymentsActForUser => "deployments:act-for-user",
                AuthzInternalPermission.DeploymentsCancelRuns => "deployments:cancel-runs",
                AuthzInternalPermission.DeploymentsCreate => "deployments:create",
                AuthzInternalPermission.DeploymentsDelete => "deployments:delete",
                AuthzInternalPermission.DeploymentsRead => "deployments:read",
                AuthzInternalPermission.DeploymentsUpdate => "deployments:update",
                AuthzInternalPermission.ExperimentsRun => "experiments:run",
                AuthzInternalPermission.FeedbackConfigsCreate => "feedback-configs:create",
                AuthzInternalPermission.FeedbackConfigsDelete => "feedback-configs:delete",
                AuthzInternalPermission.FeedbackConfigsManageEnforced => "feedback-configs:manage-enforced",
                AuthzInternalPermission.FeedbackConfigsUpdate => "feedback-configs:update",
                AuthzInternalPermission.FeedbackCreate => "feedback:create",
                AuthzInternalPermission.FeedbackDelete => "feedback:delete",
                AuthzInternalPermission.FeedbackRead => "feedback:read",
                AuthzInternalPermission.FeedbackUpdate => "feedback:update",
                AuthzInternalPermission.FleetAgentsCreate => "fleet-agents:create",
                AuthzInternalPermission.FleetAgentsDelete => "fleet-agents:delete",
                AuthzInternalPermission.FleetAgentsInvoke => "fleet-agents:invoke",
                AuthzInternalPermission.FleetAgentsManage => "fleet-agents:manage",
                AuthzInternalPermission.FleetAgentsRead => "fleet-agents:read",
                AuthzInternalPermission.FleetAgentsShare => "fleet-agents:share",
                AuthzInternalPermission.FleetAgentsShareWithWorkspace => "fleet-agents:share-with-workspace",
                AuthzInternalPermission.FleetAgentsUpdate => "fleet-agents:update",
                AuthzInternalPermission.FleetSkillsCreate => "fleet-skills:create",
                AuthzInternalPermission.FleetSkillsDelete => "fleet-skills:delete",
                AuthzInternalPermission.FleetSkillsRead => "fleet-skills:read",
                AuthzInternalPermission.FleetSkillsUpdate => "fleet-skills:update",
                AuthzInternalPermission.FleetReadAdminConfig => "fleet:read-admin-config",
                AuthzInternalPermission.FleetWriteAdminConfig => "fleet:write-admin-config",
                AuthzInternalPermission.FunctionsCreate => "functions:create",
                AuthzInternalPermission.FunctionsDelete => "functions:delete",
                AuthzInternalPermission.FunctionsUpdate => "functions:update",
                AuthzInternalPermission.GatewayInvoke => "gateway:invoke",
                AuthzInternalPermission.IssuesCreate => "issues:create",
                AuthzInternalPermission.IssuesDelete => "issues:delete",
                AuthzInternalPermission.IssuesRead => "issues:read",
                AuthzInternalPermission.IssuesUpdate => "issues:update",
                AuthzInternalPermission.McpServersCreate => "mcp-servers:create",
                AuthzInternalPermission.McpServersCreatePersonal => "mcp-servers:create-personal",
                AuthzInternalPermission.McpServersDelete => "mcp-servers:delete",
                AuthzInternalPermission.McpServersInvoke => "mcp-servers:invoke",
                AuthzInternalPermission.McpServersManage => "mcp-servers:manage",
                AuthzInternalPermission.McpServersRead => "mcp-servers:read",
                AuthzInternalPermission.McpServersShare => "mcp-servers:share",
                AuthzInternalPermission.McpServersUpdate => "mcp-servers:update",
                AuthzInternalPermission.ModelPriceMapCreate => "model-price-map:create",
                AuthzInternalPermission.ModelPriceMapDelete => "model-price-map:delete",
                AuthzInternalPermission.ModelPriceMapRead => "model-price-map:read",
                AuthzInternalPermission.ModelPriceMapUpdate => "model-price-map:update",
                AuthzInternalPermission.OrganizationAccessControlManage => "organization:access-control:manage",
                AuthzInternalPermission.OrganizationAuditLogsRead => "organization:audit-logs:read",
                AuthzInternalPermission.OrganizationAuthenticationManage => "organization:authentication:manage",
                AuthzInternalPermission.OrganizationBillingManage => "organization:billing:manage",
                AuthzInternalPermission.OrganizationBillingRead => "organization:billing:read",
                AuthzInternalPermission.OrganizationChartsManage => "organization:charts:manage",
                AuthzInternalPermission.OrganizationChartsRead => "organization:charts:read",
                AuthzInternalPermission.OrganizationEngineManage => "organization:engine:manage",
                AuthzInternalPermission.OrganizationEngineRead => "organization:engine:read",
                AuthzInternalPermission.OrganizationGatewayManage => "organization:gateway:manage",
                AuthzInternalPermission.OrganizationInfrastructureManage => "organization:infrastructure:manage",
                AuthzInternalPermission.OrganizationInfrastructureRead => "organization:infrastructure:read",
                AuthzInternalPermission.OrganizationInstallationOperationsManage => "organization:installation-operations:manage",
                AuthzInternalPermission.OrganizationInstallationOperationsRead => "organization:installation-operations:read",
                AuthzInternalPermission.OrganizationInstallationUsageManage => "organization:installation-usage:manage",
                AuthzInternalPermission.OrganizationIntegrationsManage => "organization:integrations:manage",
                AuthzInternalPermission.OrganizationIntegrationsRead => "organization:integrations:read",
                AuthzInternalPermission.OrganizationManage => "organization:manage",
                AuthzInternalPermission.OrganizationManageModelConfigs => "organization:manage-model-configs",
                AuthzInternalPermission.OrganizationManageModelSecrets => "organization:manage-model-secrets",
                AuthzInternalPermission.OrganizationMembersManage => "organization:members:manage",
                AuthzInternalPermission.OrganizationModelPriceMapManage => "organization:model-price-map:manage",
                AuthzInternalPermission.OrganizationModelPriceMapRead => "organization:model-price-map:read",
                AuthzInternalPermission.OrganizationPATsCreate => "organization:pats:create",
                AuthzInternalPermission.OrganizationPATsManage => "organization:pats:manage",
                AuthzInternalPermission.OrganizationPATsRead => "organization:pats:read",
                AuthzInternalPermission.OrganizationRead => "organization:read",
                AuthzInternalPermission.OrganizationReadMetadata => "organization:read-metadata",
                AuthzInternalPermission.OrganizationResourcesShare => "organization:resources:share",
                AuthzInternalPermission.OrganizationRetentionManage => "organization:retention:manage",
                AuthzInternalPermission.OrganizationScimTokensManage => "organization:scim-tokens:manage",
                AuthzInternalPermission.OrganizationSecurityPolicyManage => "organization:security-policy:manage",
                AuthzInternalPermission.OrganizationServiceKeyManage => "organization:service-key:manage",
                AuthzInternalPermission.OrganizationSettingsManage => "organization:settings:manage",
                AuthzInternalPermission.OrganizationUsageControlsManage => "organization:usage-controls:manage",
                AuthzInternalPermission.OrganizationWorkspacesManage => "organization:workspaces:manage",
                AuthzInternalPermission.ProjectsCreate => "projects:create",
                AuthzInternalPermission.ProjectsDecreaseTraceTier => "projects:decrease-trace-tier",
                AuthzInternalPermission.ProjectsDelete => "projects:delete",
                AuthzInternalPermission.ProjectsIncreaseTraceTier => "projects:increase-trace-tier",
                AuthzInternalPermission.ProjectsRead => "projects:read",
                AuthzInternalPermission.ProjectsTagOnCreate => "projects:tag-on-create",
                AuthzInternalPermission.ProjectsUpdate => "projects:update",
                AuthzInternalPermission.PromptsCreate => "prompts:create",
                AuthzInternalPermission.PromptsDelete => "prompts:delete",
                AuthzInternalPermission.PromptsMakePublic => "prompts:make-public",
                AuthzInternalPermission.PromptsRead => "prompts:read",
                AuthzInternalPermission.PromptsShare => "prompts:share",
                AuthzInternalPermission.PromptsTag => "prompts:tag",
                AuthzInternalPermission.PromptsTagOnCreate => "prompts:tag-on-create",
                AuthzInternalPermission.PromptsUpdate => "prompts:update",
                AuthzInternalPermission.RulesConfigureRetention => "rules:configure-retention",
                AuthzInternalPermission.RulesCreate => "rules:create",
                AuthzInternalPermission.RulesDelete => "rules:delete",
                AuthzInternalPermission.RulesRead => "rules:read",
                AuthzInternalPermission.RulesUpdate => "rules:update",
                AuthzInternalPermission.RunsCreate => "runs:create",
                AuthzInternalPermission.RunsCreatePublicLink => "runs:create-public-link",
                AuthzInternalPermission.RunsDelete => "runs:delete",
                AuthzInternalPermission.RunsRead => "runs:read",
                AuthzInternalPermission.RunsReadInputs => "runs:read-inputs",
                AuthzInternalPermission.RunsReadOutputs => "runs:read-outputs",
                AuthzInternalPermission.RunsReadStats => "runs:read-stats",
                AuthzInternalPermission.RunsShare => "runs:share",
                AuthzInternalPermission.SandboxesCreate => "sandboxes:create",
                AuthzInternalPermission.SandboxesDelete => "sandboxes:delete",
                AuthzInternalPermission.SandboxesExec => "sandboxes:exec",
                AuthzInternalPermission.SandboxesRead => "sandboxes:read",
                AuthzInternalPermission.SandboxesTagOnCreate => "sandboxes:tag-on-create",
                AuthzInternalPermission.SandboxesUpdate => "sandboxes:update",
                AuthzInternalPermission.SkillsCreate => "skills:create",
                AuthzInternalPermission.SkillsDelete => "skills:delete",
                AuthzInternalPermission.SkillsManage => "skills:manage",
                AuthzInternalPermission.SkillsRead => "skills:read",
                AuthzInternalPermission.SkillsShare => "skills:share",
                AuthzInternalPermission.SkillsShareWithWorkspace => "skills:share-with-workspace",
                AuthzInternalPermission.SkillsUpdate => "skills:update",
                AuthzInternalPermission.SnapshotsCreate => "snapshots:create",
                AuthzInternalPermission.SnapshotsDelete => "snapshots:delete",
                AuthzInternalPermission.SnapshotsUpdate => "snapshots:update",
                AuthzInternalPermission.ToolKitsCreate => "tool-kits:create",
                AuthzInternalPermission.ToolKitsDelete => "tool-kits:delete",
                AuthzInternalPermission.ToolKitsRead => "tool-kits:read",
                AuthzInternalPermission.ToolKitsUpdate => "tool-kits:update",
                AuthzInternalPermission.WorkspacesAccessControlAssignRestricted => "workspaces:access-control:assign-restricted",
                AuthzInternalPermission.WorkspacesCredentialsManage => "workspaces:credentials:manage",
                AuthzInternalPermission.WorkspacesCredentialsReadMetadata => "workspaces:credentials:read-metadata",
                AuthzInternalPermission.WorkspacesCredentialsUse => "workspaces:credentials:use",
                AuthzInternalPermission.WorkspacesDelete => "workspaces:delete",
                AuthzInternalPermission.WorkspacesFleetFeedbackReadAll => "workspaces:fleet-feedback:read-all",
                AuthzInternalPermission.WorkspacesIntegrationsManage => "workspaces:integrations:manage",
                AuthzInternalPermission.WorkspacesIntegrationsRead => "workspaces:integrations:read",
                AuthzInternalPermission.WorkspacesManage => "workspaces:manage",
                AuthzInternalPermission.WorkspacesManageKeys => "workspaces:manage-keys",
                AuthzInternalPermission.WorkspacesManageMembers => "workspaces:manage-members",
                AuthzInternalPermission.WorkspacesManageModelConfigs => "workspaces:manage-model-configs",
                AuthzInternalPermission.WorkspacesManageSecrets => "workspaces:manage-secrets",
                AuthzInternalPermission.WorkspacesRead => "workspaces:read",
                AuthzInternalPermission.WorkspacesResourceTagsManage => "workspaces:resource-tags:manage",
                AuthzInternalPermission.WorkspacesResourcesAdminAll => "workspaces:resources:admin-all",
                AuthzInternalPermission.WorkspacesResourcesReadMetadata => "workspaces:resources:read-metadata",
                AuthzInternalPermission.WorkspacesRetentionManage => "workspaces:retention:manage",
                AuthzInternalPermission.WorkspacesSandboxProxyProfilesManage => "workspaces:sandbox-proxy-profiles:manage",
                AuthzInternalPermission.WorkspacesSecurityPolicyManage => "workspaces:security-policy:manage",
                AuthzInternalPermission.WorkspacesSettingsManage => "workspaces:settings:manage",
                AuthzInternalPermission.WorkspacesTracingKeysCreate => "workspaces:tracing-keys:create",
                AuthzInternalPermission.WorkspacesUsageControlsManage => "workspaces:usage-controls:manage",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AuthzInternalPermission? ToEnum(string value)
        {
            return value switch
            {
                "agent-auth-connections:create" => AuthzInternalPermission.AgentAuthConnectionsCreate,
                "agent-auth-connections:delete" => AuthzInternalPermission.AgentAuthConnectionsDelete,
                "agent-auth-connections:read" => AuthzInternalPermission.AgentAuthConnectionsRead,
                "agent-auth-connections:revoke" => AuthzInternalPermission.AgentAuthConnectionsRevoke,
                "agent-auth-connections:update" => AuthzInternalPermission.AgentAuthConnectionsUpdate,
                "agent-auth-credentials:use" => AuthzInternalPermission.AgentAuthCredentialsUse,
                "annotation-queues:create" => AuthzInternalPermission.AnnotationQueuesCreate,
                "annotation-queues:delete" => AuthzInternalPermission.AnnotationQueuesDelete,
                "annotation-queues:export" => AuthzInternalPermission.AnnotationQueuesExport,
                "annotation-queues:read" => AuthzInternalPermission.AnnotationQueuesRead,
                "annotation-queues:update" => AuthzInternalPermission.AnnotationQueuesUpdate,
                "bulk-exports:manage" => AuthzInternalPermission.BulkExportsManage,
                "bulk-exports:read" => AuthzInternalPermission.BulkExportsRead,
                "charts:create" => AuthzInternalPermission.ChartsCreate,
                "charts:create-public-link" => AuthzInternalPermission.ChartsCreatePublicLink,
                "charts:delete" => AuthzInternalPermission.ChartsDelete,
                "charts:read" => AuthzInternalPermission.ChartsRead,
                "charts:update" => AuthzInternalPermission.ChartsUpdate,
                "custom-apps:create" => AuthzInternalPermission.CustomAppsCreate,
                "custom-apps:delete" => AuthzInternalPermission.CustomAppsDelete,
                "custom-apps:download" => AuthzInternalPermission.CustomAppsDownload,
                "custom-apps:read" => AuthzInternalPermission.CustomAppsRead,
                "custom-apps:update" => AuthzInternalPermission.CustomAppsUpdate,
                "datasets:clone" => AuthzInternalPermission.DatasetsClone,
                "datasets:create" => AuthzInternalPermission.DatasetsCreate,
                "datasets:create-public-link" => AuthzInternalPermission.DatasetsCreatePublicLink,
                "datasets:delete" => AuthzInternalPermission.DatasetsDelete,
                "datasets:download" => AuthzInternalPermission.DatasetsDownload,
                "datasets:read" => AuthzInternalPermission.DatasetsRead,
                "datasets:share" => AuthzInternalPermission.DatasetsShare,
                "datasets:tag-on-create" => AuthzInternalPermission.DatasetsTagOnCreate,
                "datasets:update" => AuthzInternalPermission.DatasetsUpdate,
                "deployments:act-for-user" => AuthzInternalPermission.DeploymentsActForUser,
                "deployments:cancel-runs" => AuthzInternalPermission.DeploymentsCancelRuns,
                "deployments:create" => AuthzInternalPermission.DeploymentsCreate,
                "deployments:delete" => AuthzInternalPermission.DeploymentsDelete,
                "deployments:read" => AuthzInternalPermission.DeploymentsRead,
                "deployments:update" => AuthzInternalPermission.DeploymentsUpdate,
                "experiments:run" => AuthzInternalPermission.ExperimentsRun,
                "feedback-configs:create" => AuthzInternalPermission.FeedbackConfigsCreate,
                "feedback-configs:delete" => AuthzInternalPermission.FeedbackConfigsDelete,
                "feedback-configs:manage-enforced" => AuthzInternalPermission.FeedbackConfigsManageEnforced,
                "feedback-configs:update" => AuthzInternalPermission.FeedbackConfigsUpdate,
                "feedback:create" => AuthzInternalPermission.FeedbackCreate,
                "feedback:delete" => AuthzInternalPermission.FeedbackDelete,
                "feedback:read" => AuthzInternalPermission.FeedbackRead,
                "feedback:update" => AuthzInternalPermission.FeedbackUpdate,
                "fleet-agents:create" => AuthzInternalPermission.FleetAgentsCreate,
                "fleet-agents:delete" => AuthzInternalPermission.FleetAgentsDelete,
                "fleet-agents:invoke" => AuthzInternalPermission.FleetAgentsInvoke,
                "fleet-agents:manage" => AuthzInternalPermission.FleetAgentsManage,
                "fleet-agents:read" => AuthzInternalPermission.FleetAgentsRead,
                "fleet-agents:share" => AuthzInternalPermission.FleetAgentsShare,
                "fleet-agents:share-with-workspace" => AuthzInternalPermission.FleetAgentsShareWithWorkspace,
                "fleet-agents:update" => AuthzInternalPermission.FleetAgentsUpdate,
                "fleet-skills:create" => AuthzInternalPermission.FleetSkillsCreate,
                "fleet-skills:delete" => AuthzInternalPermission.FleetSkillsDelete,
                "fleet-skills:read" => AuthzInternalPermission.FleetSkillsRead,
                "fleet-skills:update" => AuthzInternalPermission.FleetSkillsUpdate,
                "fleet:read-admin-config" => AuthzInternalPermission.FleetReadAdminConfig,
                "fleet:write-admin-config" => AuthzInternalPermission.FleetWriteAdminConfig,
                "functions:create" => AuthzInternalPermission.FunctionsCreate,
                "functions:delete" => AuthzInternalPermission.FunctionsDelete,
                "functions:update" => AuthzInternalPermission.FunctionsUpdate,
                "gateway:invoke" => AuthzInternalPermission.GatewayInvoke,
                "issues:create" => AuthzInternalPermission.IssuesCreate,
                "issues:delete" => AuthzInternalPermission.IssuesDelete,
                "issues:read" => AuthzInternalPermission.IssuesRead,
                "issues:update" => AuthzInternalPermission.IssuesUpdate,
                "mcp-servers:create" => AuthzInternalPermission.McpServersCreate,
                "mcp-servers:create-personal" => AuthzInternalPermission.McpServersCreatePersonal,
                "mcp-servers:delete" => AuthzInternalPermission.McpServersDelete,
                "mcp-servers:invoke" => AuthzInternalPermission.McpServersInvoke,
                "mcp-servers:manage" => AuthzInternalPermission.McpServersManage,
                "mcp-servers:read" => AuthzInternalPermission.McpServersRead,
                "mcp-servers:share" => AuthzInternalPermission.McpServersShare,
                "mcp-servers:update" => AuthzInternalPermission.McpServersUpdate,
                "model-price-map:create" => AuthzInternalPermission.ModelPriceMapCreate,
                "model-price-map:delete" => AuthzInternalPermission.ModelPriceMapDelete,
                "model-price-map:read" => AuthzInternalPermission.ModelPriceMapRead,
                "model-price-map:update" => AuthzInternalPermission.ModelPriceMapUpdate,
                "organization:access-control:manage" => AuthzInternalPermission.OrganizationAccessControlManage,
                "organization:audit-logs:read" => AuthzInternalPermission.OrganizationAuditLogsRead,
                "organization:authentication:manage" => AuthzInternalPermission.OrganizationAuthenticationManage,
                "organization:billing:manage" => AuthzInternalPermission.OrganizationBillingManage,
                "organization:billing:read" => AuthzInternalPermission.OrganizationBillingRead,
                "organization:charts:manage" => AuthzInternalPermission.OrganizationChartsManage,
                "organization:charts:read" => AuthzInternalPermission.OrganizationChartsRead,
                "organization:engine:manage" => AuthzInternalPermission.OrganizationEngineManage,
                "organization:engine:read" => AuthzInternalPermission.OrganizationEngineRead,
                "organization:gateway:manage" => AuthzInternalPermission.OrganizationGatewayManage,
                "organization:infrastructure:manage" => AuthzInternalPermission.OrganizationInfrastructureManage,
                "organization:infrastructure:read" => AuthzInternalPermission.OrganizationInfrastructureRead,
                "organization:installation-operations:manage" => AuthzInternalPermission.OrganizationInstallationOperationsManage,
                "organization:installation-operations:read" => AuthzInternalPermission.OrganizationInstallationOperationsRead,
                "organization:installation-usage:manage" => AuthzInternalPermission.OrganizationInstallationUsageManage,
                "organization:integrations:manage" => AuthzInternalPermission.OrganizationIntegrationsManage,
                "organization:integrations:read" => AuthzInternalPermission.OrganizationIntegrationsRead,
                "organization:manage" => AuthzInternalPermission.OrganizationManage,
                "organization:manage-model-configs" => AuthzInternalPermission.OrganizationManageModelConfigs,
                "organization:manage-model-secrets" => AuthzInternalPermission.OrganizationManageModelSecrets,
                "organization:members:manage" => AuthzInternalPermission.OrganizationMembersManage,
                "organization:model-price-map:manage" => AuthzInternalPermission.OrganizationModelPriceMapManage,
                "organization:model-price-map:read" => AuthzInternalPermission.OrganizationModelPriceMapRead,
                "organization:pats:create" => AuthzInternalPermission.OrganizationPATsCreate,
                "organization:pats:manage" => AuthzInternalPermission.OrganizationPATsManage,
                "organization:pats:read" => AuthzInternalPermission.OrganizationPATsRead,
                "organization:read" => AuthzInternalPermission.OrganizationRead,
                "organization:read-metadata" => AuthzInternalPermission.OrganizationReadMetadata,
                "organization:resources:share" => AuthzInternalPermission.OrganizationResourcesShare,
                "organization:retention:manage" => AuthzInternalPermission.OrganizationRetentionManage,
                "organization:scim-tokens:manage" => AuthzInternalPermission.OrganizationScimTokensManage,
                "organization:security-policy:manage" => AuthzInternalPermission.OrganizationSecurityPolicyManage,
                "organization:service-key:manage" => AuthzInternalPermission.OrganizationServiceKeyManage,
                "organization:settings:manage" => AuthzInternalPermission.OrganizationSettingsManage,
                "organization:usage-controls:manage" => AuthzInternalPermission.OrganizationUsageControlsManage,
                "organization:workspaces:manage" => AuthzInternalPermission.OrganizationWorkspacesManage,
                "projects:create" => AuthzInternalPermission.ProjectsCreate,
                "projects:decrease-trace-tier" => AuthzInternalPermission.ProjectsDecreaseTraceTier,
                "projects:delete" => AuthzInternalPermission.ProjectsDelete,
                "projects:increase-trace-tier" => AuthzInternalPermission.ProjectsIncreaseTraceTier,
                "projects:read" => AuthzInternalPermission.ProjectsRead,
                "projects:tag-on-create" => AuthzInternalPermission.ProjectsTagOnCreate,
                "projects:update" => AuthzInternalPermission.ProjectsUpdate,
                "prompts:create" => AuthzInternalPermission.PromptsCreate,
                "prompts:delete" => AuthzInternalPermission.PromptsDelete,
                "prompts:make-public" => AuthzInternalPermission.PromptsMakePublic,
                "prompts:read" => AuthzInternalPermission.PromptsRead,
                "prompts:share" => AuthzInternalPermission.PromptsShare,
                "prompts:tag" => AuthzInternalPermission.PromptsTag,
                "prompts:tag-on-create" => AuthzInternalPermission.PromptsTagOnCreate,
                "prompts:update" => AuthzInternalPermission.PromptsUpdate,
                "rules:configure-retention" => AuthzInternalPermission.RulesConfigureRetention,
                "rules:create" => AuthzInternalPermission.RulesCreate,
                "rules:delete" => AuthzInternalPermission.RulesDelete,
                "rules:read" => AuthzInternalPermission.RulesRead,
                "rules:update" => AuthzInternalPermission.RulesUpdate,
                "runs:create" => AuthzInternalPermission.RunsCreate,
                "runs:create-public-link" => AuthzInternalPermission.RunsCreatePublicLink,
                "runs:delete" => AuthzInternalPermission.RunsDelete,
                "runs:read" => AuthzInternalPermission.RunsRead,
                "runs:read-inputs" => AuthzInternalPermission.RunsReadInputs,
                "runs:read-outputs" => AuthzInternalPermission.RunsReadOutputs,
                "runs:read-stats" => AuthzInternalPermission.RunsReadStats,
                "runs:share" => AuthzInternalPermission.RunsShare,
                "sandboxes:create" => AuthzInternalPermission.SandboxesCreate,
                "sandboxes:delete" => AuthzInternalPermission.SandboxesDelete,
                "sandboxes:exec" => AuthzInternalPermission.SandboxesExec,
                "sandboxes:read" => AuthzInternalPermission.SandboxesRead,
                "sandboxes:tag-on-create" => AuthzInternalPermission.SandboxesTagOnCreate,
                "sandboxes:update" => AuthzInternalPermission.SandboxesUpdate,
                "skills:create" => AuthzInternalPermission.SkillsCreate,
                "skills:delete" => AuthzInternalPermission.SkillsDelete,
                "skills:manage" => AuthzInternalPermission.SkillsManage,
                "skills:read" => AuthzInternalPermission.SkillsRead,
                "skills:share" => AuthzInternalPermission.SkillsShare,
                "skills:share-with-workspace" => AuthzInternalPermission.SkillsShareWithWorkspace,
                "skills:update" => AuthzInternalPermission.SkillsUpdate,
                "snapshots:create" => AuthzInternalPermission.SnapshotsCreate,
                "snapshots:delete" => AuthzInternalPermission.SnapshotsDelete,
                "snapshots:update" => AuthzInternalPermission.SnapshotsUpdate,
                "tool-kits:create" => AuthzInternalPermission.ToolKitsCreate,
                "tool-kits:delete" => AuthzInternalPermission.ToolKitsDelete,
                "tool-kits:read" => AuthzInternalPermission.ToolKitsRead,
                "tool-kits:update" => AuthzInternalPermission.ToolKitsUpdate,
                "workspaces:access-control:assign-restricted" => AuthzInternalPermission.WorkspacesAccessControlAssignRestricted,
                "workspaces:credentials:manage" => AuthzInternalPermission.WorkspacesCredentialsManage,
                "workspaces:credentials:read-metadata" => AuthzInternalPermission.WorkspacesCredentialsReadMetadata,
                "workspaces:credentials:use" => AuthzInternalPermission.WorkspacesCredentialsUse,
                "workspaces:delete" => AuthzInternalPermission.WorkspacesDelete,
                "workspaces:fleet-feedback:read-all" => AuthzInternalPermission.WorkspacesFleetFeedbackReadAll,
                "workspaces:integrations:manage" => AuthzInternalPermission.WorkspacesIntegrationsManage,
                "workspaces:integrations:read" => AuthzInternalPermission.WorkspacesIntegrationsRead,
                "workspaces:manage" => AuthzInternalPermission.WorkspacesManage,
                "workspaces:manage-keys" => AuthzInternalPermission.WorkspacesManageKeys,
                "workspaces:manage-members" => AuthzInternalPermission.WorkspacesManageMembers,
                "workspaces:manage-model-configs" => AuthzInternalPermission.WorkspacesManageModelConfigs,
                "workspaces:manage-secrets" => AuthzInternalPermission.WorkspacesManageSecrets,
                "workspaces:read" => AuthzInternalPermission.WorkspacesRead,
                "workspaces:resource-tags:manage" => AuthzInternalPermission.WorkspacesResourceTagsManage,
                "workspaces:resources:admin-all" => AuthzInternalPermission.WorkspacesResourcesAdminAll,
                "workspaces:resources:read-metadata" => AuthzInternalPermission.WorkspacesResourcesReadMetadata,
                "workspaces:retention:manage" => AuthzInternalPermission.WorkspacesRetentionManage,
                "workspaces:sandbox-proxy-profiles:manage" => AuthzInternalPermission.WorkspacesSandboxProxyProfilesManage,
                "workspaces:security-policy:manage" => AuthzInternalPermission.WorkspacesSecurityPolicyManage,
                "workspaces:settings:manage" => AuthzInternalPermission.WorkspacesSettingsManage,
                "workspaces:tracing-keys:create" => AuthzInternalPermission.WorkspacesTracingKeysCreate,
                "workspaces:usage-controls:manage" => AuthzInternalPermission.WorkspacesUsageControlsManage,
                _ => null,
            };
        }
    }
}