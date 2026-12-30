
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Operations that are logged in audit_logs database table.
    /// </summary>
    public enum AuditLogOperation
    {
        /// <summary>
        ///
        /// </summary>
        AccessResourceWithOversight,
        /// <summary>
        ///
        /// </summary>
        ActOnDeploymentOnBehalfOf,
        /// <summary>
        ///
        /// </summary>
        ActivateSandboxCluster,
        /// <summary>
        ///
        /// </summary>
        AddAnnotationQueueReviewer,
        /// <summary>
        ///
        /// </summary>
        AddBasicAuthUsersToOrg,
        /// <summary>
        ///
        /// </summary>
        AddItemsToAnnotationQueue,
        /// <summary>
        ///
        /// </summary>
        AddMemberToWorkspace,
        /// <summary>
        ///
        /// </summary>
        AddMembersToWorkspaceBatch,
        /// <summary>
        ///
        /// </summary>
        AddRunsToAnnotationQueue,
        /// <summary>
        ///
        /// </summary>
        AddTeamMembers,
        /// <summary>
        ///
        /// </summary>
        AddUserGroupMembers,
        /// <summary>
        ///
        /// </summary>
        ArchiveComputerEnvironment,
        /// <summary>
        ///
        /// </summary>
        AttachAccessPolicies,
        /// <summary>
        ///
        /// </summary>
        AttachTeamAccessPolicy,
        /// <summary>
        ///
        /// </summary>
        AttachUserGroupAccessPolicy,
        /// <summary>
        ///
        /// </summary>
        BatchDeleteSandboxClaims,
        /// <summary>
        ///
        /// </summary>
        BatchQueryRuns,
        /// <summary>
        ///
        /// </summary>
        BatchQueryTraceMessages,
        /// <summary>
        ///
        /// </summary>
        BulkDeleteCustomApps,
        /// <summary>
        ///
        /// </summary>
        BulkDeleteEvaluators,
        /// <summary>
        ///
        /// </summary>
        CancelBulkExport,
        /// <summary>
        ///
        /// </summary>
        CancelDeploymentRuns,
        /// <summary>
        ///
        /// </summary>
        CancelRedTeamRun,
        /// <summary>
        ///
        /// </summary>
        CancelSimulationBuild,
        /// <summary>
        ///
        /// </summary>
        CancelSimulationRun,
        /// <summary>
        ///
        /// </summary>
        CancelTasksetBuild,
        /// <summary>
        ///
        /// </summary>
        CancelTasksetRun,
        /// <summary>
        ///
        /// </summary>
        CaptureSandboxSnapshot,
        /// <summary>
        ///
        /// </summary>
        ClaimPendingOrganizationInvite,
        /// <summary>
        ///
        /// </summary>
        ClaimPendingWorkspaceInvite,
        /// <summary>
        ///
        /// </summary>
        ClearAnnotationQueueItemFinal,
        /// <summary>
        ///
        /// </summary>
        CloneChartSection,
        /// <summary>
        ///
        /// </summary>
        CloneDataset,
        /// <summary>
        ///
        /// </summary>
        CloneSandboxVolume,
        /// <summary>
        ///
        /// </summary>
        CompleteOauthConnection,
        /// <summary>
        ///
        /// </summary>
        ConfirmOauthConnection,
        /// <summary>
        ///
        /// </summary>
        ConfirmPaymentCheckoutSession,
        /// <summary>
        ///
        /// </summary>
        ConfirmSsoUserEmail,
        /// <summary>
        ///
        /// </summary>
        ConnectGatewayVendorAdminKey,
        /// <summary>
        ///
        /// </summary>
        CordonSandboxCluster,
        /// <summary>
        ///
        /// </summary>
        CountExamples,
        /// <summary>
        ///
        /// </summary>
        CreateAccessPolicy,
        /// <summary>
        ///
        /// </summary>
        CreateAgent,
        /// <summary>
        ///
        /// </summary>
        CreateAgentAuthApp,
        /// <summary>
        ///
        /// </summary>
        CreateAgentAuthAppInstallation,
        /// <summary>
        ///
        /// </summary>
        CreateAgentAuthConnection,
        /// <summary>
        ///
        /// </summary>
        CreateAgentAuthOidcIntegration,
        /// <summary>
        ///
        /// </summary>
        CreateAgentAuthOutboundIdentity,
        /// <summary>
        ///
        /// </summary>
        CreateAgentEnvironment,
        /// <summary>
        ///
        /// </summary>
        CreateAgentEnvironmentApiKey,
        /// <summary>
        ///
        /// </summary>
        CreateAgentFederatedLogin,
        /// <summary>
        ///
        /// </summary>
        CreateAgentPolicy,
        /// <summary>
        ///
        /// </summary>
        CreateAgentRuntimeBinding,
        /// <summary>
        ///
        /// </summary>
        CreateAlertRule,
        /// <summary>
        ///
        /// </summary>
        CreateAnnotationQueue,
        /// <summary>
        ///
        /// </summary>
        CreateAnnotationQueueItemStatus,
        /// <summary>
        ///
        /// </summary>
        CreateAnnotationQueueRunStatus,
        /// <summary>
        ///
        /// </summary>
        CreateApiKey,
        /// <summary>
        ///
        /// </summary>
        CreateApprovalRule,
        /// <summary>
        ///
        /// </summary>
        CreateBulkExport,
        /// <summary>
        ///
        /// </summary>
        CreateBulkExportDestination,
        /// <summary>
        ///
        /// </summary>
        CreateChannelSubscription,
        /// <summary>
        ///
        /// </summary>
        CreateChart,
        /// <summary>
        ///
        /// </summary>
        CreateChartSection,
        /// <summary>
        ///
        /// </summary>
        CreateCommit,
        /// <summary>
        ///
        /// </summary>
        CreateComparativeExperiment,
        /// <summary>
        ///
        /// </summary>
        CreateComputerEnvironment,
        /// <summary>
        ///
        /// </summary>
        CreateConnection,
        /// <summary>
        ///
        /// </summary>
        CreateCredential,
        /// <summary>
        ///
        /// </summary>
        CreateCsvDataset,
        /// <summary>
        ///
        /// </summary>
        CreateCustomApp,
        /// <summary>
        ///
        /// </summary>
        CreateCustomAppEditingCredential,
        /// <summary>
        ///
        /// </summary>
        CreateCustomAppEditingSandbox,
        /// <summary>
        ///
        /// </summary>
        CreateCustomView,
        /// <summary>
        ///
        /// </summary>
        CreateDataPlane,
        /// <summary>
        ///
        /// </summary>
        CreateDataset,
        /// <summary>
        ///
        /// </summary>
        CreateDeployment,
        /// <summary>
        ///
        /// </summary>
        CreateDeploymentsGithubRepository,
        /// <summary>
        ///
        /// </summary>
        CreateDirectoryCommit,
        /// <summary>
        ///
        /// </summary>
        CreateEvaluator,
        /// <summary>
        ///
        /// </summary>
        CreateExample,
        /// <summary>
        ///
        /// </summary>
        CreateExamples,
        /// <summary>
        ///
        /// </summary>
        CreateExperimentViaUpload,
        /// <summary>
        ///
        /// </summary>
        CreateExperimentViewOverride,
        /// <summary>
        ///
        /// </summary>
        CreateFederationRule,
        /// <summary>
        ///
        /// </summary>
        CreateFeedback,
        /// <summary>
        ///
        /// </summary>
        CreateFeedbackConfig,
        /// <summary>
        ///
        /// </summary>
        CreateFeedbackFormula,
        /// <summary>
        ///
        /// </summary>
        CreateFilterView,
        /// <summary>
        ///
        /// </summary>
        CreateFleetUsageLimit,
        /// <summary>
        ///
        /// </summary>
        CreateFleetWebhook,
        /// <summary>
        ///
        /// </summary>
        CreateForgeConfiguration,
        /// <summary>
        ///
        /// </summary>
        CreateGatewayPolicy,
        /// <summary>
        ///
        /// </summary>
        CreateHubEnvironment,
        /// <summary>
        ///
        /// </summary>
        CreateInsightsJob,
        /// <summary>
        ///
        /// </summary>
        CreateInsightsJobConfig,
        /// <summary>
        ///
        /// </summary>
        CreateLicenseShareLink,
        /// <summary>
        ///
        /// </summary>
        CreateMcpCredentialSession,
        /// <summary>
        ///
        /// </summary>
        CreateMcpGateway,
        /// <summary>
        ///
        /// </summary>
        CreateMcpProfile,
        /// <summary>
        ///
        /// </summary>
        CreateMcpServer,
        /// <summary>
        ///
        /// </summary>
        CreateMcpVendorSettings,
        /// <summary>
        ///
        /// </summary>
        CreateModelPriceMap,
        /// <summary>
        ///
        /// </summary>
        CreateOauthClient,
        /// <summary>
        ///
        /// </summary>
        CreateOauthProvider,
        /// <summary>
        ///
        /// </summary>
        CreateOidcIntegration,
        /// <summary>
        ///
        /// </summary>
        CreateOidcSsoSettings,
        /// <summary>
        ///
        /// </summary>
        CreateOnboardingState,
        /// <summary>
        ///
        /// </summary>
        CreateOrgChart,
        /// <summary>
        ///
        /// </summary>
        CreateOrgChartSection,
        /// <summary>
        ///
        /// </summary>
        CreateOrganization,
        /// <summary>
        ///
        /// </summary>
        CreatePaymentAccountLink,
        /// <summary>
        ///
        /// </summary>
        CreatePaymentCheckoutSession,
        /// <summary>
        ///
        /// </summary>
        CreatePaymentSetupIntent,
        /// <summary>
        ///
        /// </summary>
        CreatePersonalAccessToken,
        /// <summary>
        ///
        /// </summary>
        CreatePlaygroundExperiment,
        /// <summary>
        ///
        /// </summary>
        CreatePlaygroundSettings,
        /// <summary>
        ///
        /// </summary>
        CreatePromptCanvasQuickAction,
        /// <summary>
        ///
        /// </summary>
        CreatePromptWebhook,
        /// <summary>
        ///
        /// </summary>
        CreateProvisionedSaasOrg,
        /// <summary>
        ///
        /// </summary>
        CreateRedTeamRun,
        /// <summary>
        ///
        /// </summary>
        CreateRedTeamTarget,
        /// <summary>
        ///
        /// </summary>
        CreateRedactionRule,
        /// <summary>
        ///
        /// </summary>
        CreateResourceGrant,
        /// <summary>
        ///
        /// </summary>
        CreateRole,
        /// <summary>
        ///
        /// </summary>
        CreateSandboxClaim,
        /// <summary>
        ///
        /// </summary>
        CreateSandboxFunction,
        /// <summary>
        ///
        /// </summary>
        CreateSandboxPolicy,
        /// <summary>
        ///
        /// </summary>
        CreateSandboxProxyProfile,
        /// <summary>
        ///
        /// </summary>
        CreateSandboxRegistry,
        /// <summary>
        ///
        /// </summary>
        CreateSandboxSnapshot,
        /// <summary>
        ///
        /// </summary>
        CreateSandboxVolume,
        /// <summary>
        ///
        /// </summary>
        CreateScimGroup,
        /// <summary>
        ///
        /// </summary>
        CreateScimToken,
        /// <summary>
        ///
        /// </summary>
        CreateScimUser,
        /// <summary>
        ///
        /// </summary>
        CreateSelfHostedCustomer,
        /// <summary>
        ///
        /// </summary>
        CreateServiceAccount,
        /// <summary>
        ///
        /// </summary>
        CreateServiceKey,
        /// <summary>
        ///
        /// </summary>
        CreateSimulation,
        /// <summary>
        ///
        /// </summary>
        CreateSimulationBuildReply,
        /// <summary>
        ///
        /// </summary>
        CreateSimulationFlagOrBlocker,
        /// <summary>
        ///
        /// </summary>
        CreateSimulationRun,
        /// <summary>
        ///
        /// </summary>
        CreateSimulationVersion,
        /// <summary>
        ///
        /// </summary>
        CreateSnowflakeInstallation,
        /// <summary>
        ///
        /// </summary>
        CreateSsoSettings,
        /// <summary>
        ///
        /// </summary>
        CreateTagKey,
        /// <summary>
        ///
        /// </summary>
        CreateTagValue,
        /// <summary>
        ///
        /// </summary>
        CreateTagging,
        /// <summary>
        ///
        /// </summary>
        CreateTaskset,
        /// <summary>
        ///
        /// </summary>
        CreateTasksetBuildReply,
        /// <summary>
        ///
        /// </summary>
        CreateTasksetRun,
        /// <summary>
        ///
        /// </summary>
        CreateTasksetTask,
        /// <summary>
        ///
        /// </summary>
        CreateTasksetTaskVersion,
        /// <summary>
        ///
        /// </summary>
        CreateTasksetVersion,
        /// <summary>
        ///
        /// </summary>
        CreateTasksetWorld,
        /// <summary>
        ///
        /// </summary>
        CreateTasksetWorldVersion,
        /// <summary>
        ///
        /// </summary>
        CreateTeam,
        /// <summary>
        ///
        /// </summary>
        CreateTeamWorkspaceGrant,
        /// <summary>
        ///
        /// </summary>
        CreateTenant,
        /// <summary>
        ///
        /// </summary>
        CreateTool,
        /// <summary>
        ///
        /// </summary>
        CreateTracerSession,
        /// <summary>
        ///
        /// </summary>
        CreateUserGroup,
        /// <summary>
        ///
        /// </summary>
        CreateUserGroupWorkspaceGrant,
        /// <summary>
        ///
        /// </summary>
        CreateWebhookDestination,
        /// <summary>
        ///
        /// </summary>
        CreateWorkspace,
        /// <summary>
        ///
        /// </summary>
        DecideApprovalRequest,
        /// <summary>
        ///
        /// </summary>
        DeleteAccessPolicy,
        /// <summary>
        ///
        /// </summary>
        DeleteAgent,
        /// <summary>
        ///
        /// </summary>
        DeleteAgentAuthApp,
        /// <summary>
        ///
        /// </summary>
        DeleteAgentAuthAppInstallation,
        /// <summary>
        ///
        /// </summary>
        DeleteAgentAuthConnection,
        /// <summary>
        ///
        /// </summary>
        DeleteAgentAuthOidcIntegration,
        /// <summary>
        ///
        /// </summary>
        DeleteAgentAuthOutboundIdentity,
        /// <summary>
        ///
        /// </summary>
        DeleteAgentEnvironmentApiKey,
        /// <summary>
        ///
        /// </summary>
        DeleteAgentFederatedLogin,
        /// <summary>
        ///
        /// </summary>
        DeleteAgentPolicy,
        /// <summary>
        ///
        /// </summary>
        DeleteAlertRule,
        /// <summary>
        ///
        /// </summary>
        DeleteAnnotationQueue,
        /// <summary>
        ///
        /// </summary>
        DeleteAnnotationQueueItem,
        /// <summary>
        ///
        /// </summary>
        DeleteAnnotationQueueRun,
        /// <summary>
        ///
        /// </summary>
        DeleteAnnotationQueueRuns,
        /// <summary>
        ///
        /// </summary>
        DeleteAnnotationQueues,
        /// <summary>
        ///
        /// </summary>
        DeleteApiKey,
        /// <summary>
        ///
        /// </summary>
        DeleteApprovalRule,
        /// <summary>
        ///
        /// </summary>
        DeleteBuiltinOauthApp,
        /// <summary>
        ///
        /// </summary>
        DeleteBulkExportDestination,
        /// <summary>
        ///
        /// </summary>
        DeleteChannelSubscription,
        /// <summary>
        ///
        /// </summary>
        DeleteChart,
        /// <summary>
        ///
        /// </summary>
        DeleteChartSection,
        /// <summary>
        ///
        /// </summary>
        DeleteComparativeExperiment,
        /// <summary>
        ///
        /// </summary>
        DeleteConnection,
        /// <summary>
        ///
        /// </summary>
        DeleteCredential,
        /// <summary>
        ///
        /// </summary>
        DeleteCustomApp,
        /// <summary>
        ///
        /// </summary>
        DeleteCustomAppEditingSandbox,
        /// <summary>
        ///
        /// </summary>
        DeleteCustomView,
        /// <summary>
        ///
        /// </summary>
        DeleteDataPlane,
        /// <summary>
        ///
        /// </summary>
        DeleteDataset,
        /// <summary>
        ///
        /// </summary>
        DeleteDatasets,
        /// <summary>
        ///
        /// </summary>
        DeleteDeployment,
        /// <summary>
        ///
        /// </summary>
        DeleteDirectory,
        /// <summary>
        ///
        /// </summary>
        DeleteEntitlements,
        /// <summary>
        ///
        /// </summary>
        DeleteEvaluator,
        /// <summary>
        ///
        /// </summary>
        DeleteExample,
        /// <summary>
        ///
        /// </summary>
        DeleteExamples,
        /// <summary>
        ///
        /// </summary>
        DeleteExperimentViewOverride,
        /// <summary>
        ///
        /// </summary>
        DeleteFeatureDefaultModel,
        /// <summary>
        ///
        /// </summary>
        DeleteFeatureDisabledModel,
        /// <summary>
        ///
        /// </summary>
        DeleteFederationRule,
        /// <summary>
        ///
        /// </summary>
        DeleteFeedbackConfig,
        /// <summary>
        ///
        /// </summary>
        DeleteFeedbackFormula,
        /// <summary>
        ///
        /// </summary>
        DeleteFilterView,
        /// <summary>
        ///
        /// </summary>
        DeleteFleetFeedback,
        /// <summary>
        ///
        /// </summary>
        DeleteFleetUsageLimit,
        /// <summary>
        ///
        /// </summary>
        DeleteFleetWebhook,
        /// <summary>
        ///
        /// </summary>
        DeleteForgeConfiguration,
        /// <summary>
        ///
        /// </summary>
        DeleteGatewayPolicy,
        /// <summary>
        ///
        /// </summary>
        DeleteGithubAppConfiguration,
        /// <summary>
        ///
        /// </summary>
        DeleteGitlabConnection,
        /// <summary>
        ///
        /// </summary>
        DeleteHubEnvironment,
        /// <summary>
        ///
        /// </summary>
        DeleteInsightsJob,
        /// <summary>
        ///
        /// </summary>
        DeleteInsightsJobConfig,
        /// <summary>
        ///
        /// </summary>
        DeleteMcpGateway,
        /// <summary>
        ///
        /// </summary>
        DeleteMcpOidcConnection,
        /// <summary>
        ///
        /// </summary>
        DeleteMcpProfile,
        /// <summary>
        ///
        /// </summary>
        DeleteMcpServer,
        /// <summary>
        ///
        /// </summary>
        DeleteMcpVendorSettings,
        /// <summary>
        ///
        /// </summary>
        DeleteModelPriceMap,
        /// <summary>
        ///
        /// </summary>
        DeleteOauthClient,
        /// <summary>
        ///
        /// </summary>
        DeleteOauthProvider,
        /// <summary>
        ///
        /// </summary>
        DeleteOidcIntegration,
        /// <summary>
        ///
        /// </summary>
        DeleteOidcSsoLoginMethod,
        /// <summary>
        ///
        /// </summary>
        DeleteOidcSsoSettings,
        /// <summary>
        ///
        /// </summary>
        DeleteOrgChart,
        /// <summary>
        ///
        /// </summary>
        DeleteOrgChartSection,
        /// <summary>
        ///
        /// </summary>
        DeleteOrgMember,
        /// <summary>
        ///
        /// </summary>
        DeleteOrgPendingMember,
        /// <summary>
        ///
        /// </summary>
        DeleteOrganization,
        /// <summary>
        ///
        /// </summary>
        DeletePendingOrganizationInvite,
        /// <summary>
        ///
        /// </summary>
        DeletePendingWorkspaceInvite,
        /// <summary>
        ///
        /// </summary>
        DeletePersonalAccessToken,
        /// <summary>
        ///
        /// </summary>
        DeletePlaygroundSettings,
        /// <summary>
        ///
        /// </summary>
        DeletePromptCanvasQuickAction,
        /// <summary>
        ///
        /// </summary>
        DeletePromptWebhook,
        /// <summary>
        ///
        /// </summary>
        DeleteRedactionRule,
        /// <summary>
        ///
        /// </summary>
        DeleteResourceGrant,
        /// <summary>
        ///
        /// </summary>
        DeleteRole,
        /// <summary>
        ///
        /// </summary>
        DeleteRuns,
        /// <summary>
        ///
        /// </summary>
        DeleteSandboxClaim,
        /// <summary>
        ///
        /// </summary>
        DeleteSandboxFunction,
        /// <summary>
        ///
        /// </summary>
        DeleteSandboxPolicy,
        /// <summary>
        ///
        /// </summary>
        DeleteSandboxProxyProfile,
        /// <summary>
        ///
        /// </summary>
        DeleteSandboxRegistry,
        /// <summary>
        ///
        /// </summary>
        DeleteSandboxSnapshot,
        /// <summary>
        ///
        /// </summary>
        DeleteSandboxVolume,
        /// <summary>
        ///
        /// </summary>
        DeleteScimGroup,
        /// <summary>
        ///
        /// </summary>
        DeleteScimToken,
        /// <summary>
        ///
        /// </summary>
        DeleteScimUser,
        /// <summary>
        ///
        /// </summary>
        DeleteServiceAccount,
        /// <summary>
        ///
        /// </summary>
        DeleteServiceKey,
        /// <summary>
        ///
        /// </summary>
        DeleteSimulation,
        /// <summary>
        ///
        /// </summary>
        DeleteSimulationRunTask,
        /// <summary>
        ///
        /// </summary>
        DeleteSimulationTask,
        /// <summary>
        ///
        /// </summary>
        DeleteSlackAppConfiguration,
        /// <summary>
        ///
        /// </summary>
        DeleteSsoSettings,
        /// <summary>
        ///
        /// </summary>
        DeleteTagKey,
        /// <summary>
        ///
        /// </summary>
        DeleteTagValue,
        /// <summary>
        ///
        /// </summary>
        DeleteTagging,
        /// <summary>
        ///
        /// </summary>
        DeleteTaskset,
        /// <summary>
        ///
        /// </summary>
        DeleteTasksetTask,
        /// <summary>
        ///
        /// </summary>
        DeleteTeam,
        /// <summary>
        ///
        /// </summary>
        DeleteTeamWorkspaceGrant,
        /// <summary>
        ///
        /// </summary>
        DeleteTool,
        /// <summary>
        ///
        /// </summary>
        DeleteTracerSession,
        /// <summary>
        ///
        /// </summary>
        DeleteTracerSessions,
        /// <summary>
        ///
        /// </summary>
        DeleteUsageLimit,
        /// <summary>
        ///
        /// </summary>
        DeleteUserGroup,
        /// <summary>
        ///
        /// </summary>
        DeleteUserGroupWorkspaceGrant,
        /// <summary>
        ///
        /// </summary>
        DeleteWebhookDestination,
        /// <summary>
        ///
        /// </summary>
        DeleteWorkspace,
        /// <summary>
        ///
        /// </summary>
        DeleteWorkspaceMember,
        /// <summary>
        ///
        /// </summary>
        DeleteWorkspacePendingMember,
        /// <summary>
        ///
        /// </summary>
        DeleteWorkspaceSecret,
        /// <summary>
        ///
        /// </summary>
        DeploySandboxFunction,
        /// <summary>
        ///
        /// </summary>
        DetachAccessPolicies,
        /// <summary>
        ///
        /// </summary>
        DetachTeamAccessPolicy,
        /// <summary>
        ///
        /// </summary>
        DetachUserGroupAccessPolicy,
        /// <summary>
        ///
        /// </summary>
        DiffDatasetVersions,
        /// <summary>
        ///
        /// </summary>
        DisableAgentEnvironment,
        /// <summary>
        ///
        /// </summary>
        DisableSnowflakeInstallation,
        /// <summary>
        ///
        /// </summary>
        DisconnectGatewayVendorAdminKey,
        /// <summary>
        ///
        /// </summary>
        DownloadCustomAppSource,
        /// <summary>
        ///
        /// </summary>
        DownloadDataset,
        /// <summary>
        ///
        /// </summary>
        DownloadSimulationBundle,
        /// <summary>
        ///
        /// </summary>
        DownloadSimulationRunArtifacts,
        /// <summary>
        ///
        /// </summary>
        DownloadSimulationRunBundle,
        /// <summary>
        ///
        /// </summary>
        DownloadTasksetBundle,
        /// <summary>
        ///
        /// </summary>
        DownloadTasksetRunArtifacts,
        /// <summary>
        ///
        /// </summary>
        EnableAgentEnvironment,
        /// <summary>
        ///
        /// </summary>
        EvaluateExperiment,
        /// <summary>
        ///
        /// </summary>
        ExchangeAgentAuthOutboundIdentityToken,
        /// <summary>
        ///
        /// </summary>
        ExchangeWorkloadToken,
        /// <summary>
        ///
        /// </summary>
        ExecuteCustomCode,
        /// <summary>
        ///
        /// </summary>
        ExportAnnotationQueue,
        /// <summary>
        ///
        /// </summary>
        ExportGranularUsageDeploymentsCsv,
        /// <summary>
        ///
        /// </summary>
        ExportGranularUsageTracesCsv,
        /// <summary>
        ///
        /// </summary>
        ExportUsageBackfillCsv,
        /// <summary>
        ///
        /// </summary>
        FinishSandboxClusterRotation,
        /// <summary>
        ///
        /// </summary>
        ForgetSandboxCluster,
        /// <summary>
        ///
        /// </summary>
        GenerateDataset,
        /// <summary>
        ///
        /// </summary>
        GenerateInsightsJobConfig,
        /// <summary>
        ///
        /// </summary>
        GenerateRunsQuery,
        /// <summary>
        ///
        /// </summary>
        GenerateSandboxDownloadUrl,
        /// <summary>
        ///
        /// </summary>
        GenerateSandboxFunctionToken,
        /// <summary>
        ///
        /// </summary>
        GenerateSandboxServiceUrl,
        /// <summary>
        ///
        /// </summary>
        GenerateSharedDatasetQuery,
        /// <summary>
        ///
        /// </summary>
        GetAnnotationQueue,
        /// <summary>
        ///
        /// </summary>
        GetAnnotationQueueArchivedSize,
        /// <summary>
        ///
        /// </summary>
        GetAnnotationQueueItemReviews,
        /// <summary>
        ///
        /// </summary>
        GetAnnotationQueueItems,
        /// <summary>
        ///
        /// </summary>
        GetAnnotationQueueReviewers,
        /// <summary>
        ///
        /// </summary>
        GetAnnotationQueueRun,
        /// <summary>
        ///
        /// </summary>
        GetAnnotationQueueRuns,
        /// <summary>
        ///
        /// </summary>
        GetAnnotationQueueSize,
        /// <summary>
        ///
        /// </summary>
        GetAnnotationQueueTotalSize,
        /// <summary>
        ///
        /// </summary>
        GetAnnotationQueuesForRun,
        /// <summary>
        ///
        /// </summary>
        GetAuditLogs,
        /// <summary>
        ///
        /// </summary>
        GetBulkExport,
        /// <summary>
        ///
        /// </summary>
        GetBulkExportRun,
        /// <summary>
        ///
        /// </summary>
        GetBulkExportRuns,
        /// <summary>
        ///
        /// </summary>
        GetBulkExportRunsFiltered,
        /// <summary>
        ///
        /// </summary>
        GetCompanyInfo,
        /// <summary>
        ///
        /// </summary>
        GetDatasetComparisonView,
        /// <summary>
        ///
        /// </summary>
        GetDatasetVersion,
        /// <summary>
        ///
        /// </summary>
        GetDatasetVersions,
        /// <summary>
        ///
        /// </summary>
        GetEntitlements,
        /// <summary>
        ///
        /// </summary>
        GetExample,
        /// <summary>
        ///
        /// </summary>
        GetExperimentViewOverride,
        /// <summary>
        ///
        /// </summary>
        GetExperimentViewOverrides,
        /// <summary>
        ///
        /// </summary>
        GetFeedbackFormula,
        /// <summary>
        ///
        /// </summary>
        GetFilterView,
        /// <summary>
        ///
        /// </summary>
        GetGranularUsageDeployments,
        /// <summary>
        ///
        /// </summary>
        GetGranularUsageTraces,
        /// <summary>
        ///
        /// </summary>
        GetInsightsJob,
        /// <summary>
        ///
        /// </summary>
        GetInsightsJobRuns,
        /// <summary>
        ///
        /// </summary>
        GetLoginMethods,
        /// <summary>
        ///
        /// </summary>
        GetMcpTools,
        /// <summary>
        ///
        /// </summary>
        GetOnboardingState,
        /// <summary>
        ///
        /// </summary>
        GetOrgDashboard,
        /// <summary>
        ///
        /// </summary>
        GetOrgUsage,
        /// <summary>
        ///
        /// </summary>
        GetOrgUsageLimits,
        /// <summary>
        ///
        /// </summary>
        GetOrganizationBillingInfo,
        /// <summary>
        ///
        /// </summary>
        GetOrganizationInfo,
        /// <summary>
        ///
        /// </summary>
        GetPairwiseQueue,
        /// <summary>
        ///
        /// </summary>
        GetProvisionedSaasOrg,
        /// <summary>
        ///
        /// </summary>
        GetRunCluster,
        /// <summary>
        ///
        /// </summary>
        GetRunUrl,
        /// <summary>
        ///
        /// </summary>
        GetSandboxClaim,
        /// <summary>
        ///
        /// </summary>
        GetSandboxClaimStatus,
        /// <summary>
        ///
        /// </summary>
        GetSandboxFunction,
        /// <summary>
        ///
        /// </summary>
        GetSandboxFunctionLogs,
        /// <summary>
        ///
        /// </summary>
        GetSandboxRegistry,
        /// <summary>
        ///
        /// </summary>
        GetSandboxSnapshot,
        /// <summary>
        ///
        /// </summary>
        GetSandboxVolume,
        /// <summary>
        ///
        /// </summary>
        GetSelfHostedCustomer,
        /// <summary>
        ///
        /// </summary>
        GetServiceAccount,
        /// <summary>
        ///
        /// </summary>
        GetSharedExamplesCount,
        /// <summary>
        ///
        /// </summary>
        GetSharedTokens,
        /// <summary>
        ///
        /// </summary>
        GetSimulationFileContent,
        /// <summary>
        ///
        /// </summary>
        GetSsoSettings,
        /// <summary>
        ///
        /// </summary>
        GetSsoSettingsCurrent,
        /// <summary>
        ///
        /// </summary>
        GetTagKey,
        /// <summary>
        ///
        /// </summary>
        GetTagValue,
        /// <summary>
        ///
        /// </summary>
        GetTasksetTaskFileContent,
        /// <summary>
        ///
        /// </summary>
        GetTasksetWorldFileContent,
        /// <summary>
        ///
        /// </summary>
        GetUsageLimits,
        /// <summary>
        ///
        /// </summary>
        GetWorkspaceStats,
        /// <summary>
        ///
        /// </summary>
        GetWorkspaceUsageLimitsInfo,
        /// <summary>
        ///
        /// </summary>
        InvalidateMcpToolsCache,
        /// <summary>
        ///
        /// </summary>
        InviteProvisionedOrgMember,
        /// <summary>
        ///
        /// </summary>
        InviteUserToOrg,
        /// <summary>
        ///
        /// </summary>
        InviteUsersToOrgBatch,
        /// <summary>
        ///
        /// </summary>
        InvokeGateway,
        /// <summary>
        ///
        /// </summary>
        InvokeMcpGateway,
        /// <summary>
        ///
        /// </summary>
        InvokeMcpServer,
        /// <summary>
        ///
        /// </summary>
        IssueAgentAuthOutboundIdentityToken,
        /// <summary>
        ///
        /// </summary>
        LinkAgentAuthPrincipalIdentity,
        /// <summary>
        ///
        /// </summary>
        ListAccessPolicies,
        /// <summary>
        ///
        /// </summary>
        ListAllOrgPersonalAccessTokens,
        /// <summary>
        ///
        /// </summary>
        ListAnnotationQueues,
        /// <summary>
        ///
        /// </summary>
        ListBulkExportDestinations,
        /// <summary>
        ///
        /// </summary>
        ListBulkExports,
        /// <summary>
        ///
        /// </summary>
        ListChartSections,
        /// <summary>
        ///
        /// </summary>
        ListCustomApps,
        /// <summary>
        ///
        /// </summary>
        ListDatasetVersions,
        /// <summary>
        ///
        /// </summary>
        ListDatasets,
        /// <summary>
        ///
        /// </summary>
        ListExamples,
        /// <summary>
        ///
        /// </summary>
        ListFeedbackConfigs,
        /// <summary>
        ///
        /// </summary>
        ListFeedbackFormulas,
        /// <summary>
        ///
        /// </summary>
        ListFilterViews,
        /// <summary>
        ///
        /// </summary>
        ListGithubThreadOutcomes,
        /// <summary>
        ///
        /// </summary>
        ListInsightsJobConfigs,
        /// <summary>
        ///
        /// </summary>
        ListInsightsJobs,
        /// <summary>
        ///
        /// </summary>
        ListOrgMembers,
        /// <summary>
        ///
        /// </summary>
        ListOrgPersonalAccessTokens,
        /// <summary>
        ///
        /// </summary>
        ListOrgResources,
        /// <summary>
        ///
        /// </summary>
        ListOrgServiceKeys,
        /// <summary>
        ///
        /// </summary>
        ListOrganizationRoles,
        /// <summary>
        ///
        /// </summary>
        ListOrganizations,
        /// <summary>
        ///
        /// </summary>
        ListPairwiseEntries,
        /// <summary>
        ///
        /// </summary>
        ListPairwiseQueues,
        /// <summary>
        ///
        /// </summary>
        ListPendingOrganizationInvites,
        /// <summary>
        ///
        /// </summary>
        ListPendingWorkspaceInvites,
        /// <summary>
        ///
        /// </summary>
        ListPermissions,
        /// <summary>
        ///
        /// </summary>
        ListRules,
        /// <summary>
        ///
        /// </summary>
        ListSandboxClaims,
        /// <summary>
        ///
        /// </summary>
        ListSandboxFunctions,
        /// <summary>
        ///
        /// </summary>
        ListSandboxRegistries,
        /// <summary>
        ///
        /// </summary>
        ListSandboxSnapshots,
        /// <summary>
        ///
        /// </summary>
        ListSandboxVolumes,
        /// <summary>
        ///
        /// </summary>
        ListServiceAccounts,
        /// <summary>
        ///
        /// </summary>
        ListTagKeys,
        /// <summary>
        ///
        /// </summary>
        ListTagValues,
        /// <summary>
        ///
        /// </summary>
        ListTaggings,
        /// <summary>
        ///
        /// </summary>
        ListTags,
        /// <summary>
        ///
        /// </summary>
        ListTagsForResource,
        /// <summary>
        ///
        /// </summary>
        ListWorkspaceMembers,
        /// <summary>
        ///
        /// </summary>
        ListWorkspaces,
        /// <summary>
        ///
        /// </summary>
        Login,
        /// <summary>
        ///
        /// </summary>
        MapSandboxWorkspaceCluster,
        /// <summary>
        ///
        /// </summary>
        McpProxy,
        /// <summary>
        ///
        /// </summary>
        McpProxyGet,
        /// <summary>
        ///
        /// </summary>
        MintAgentAccessToken,
        /// <summary>
        ///
        /// </summary>
        MintSelfHostedLicense,
        /// <summary>
        ///
        /// </summary>
        PopulateAnnotationQueue,
        /// <summary>
        ///
        /// </summary>
        PromoteOrgResource,
        /// <summary>
        ///
        /// </summary>
        ProvisionSsoUser,
        /// <summary>
        ///
        /// </summary>
        PublishSimulationVersion,
        /// <summary>
        ///
        /// </summary>
        PurchasePrepaidGatewayProviderCredits,
        /// <summary>
        ///
        /// </summary>
        QueryGithubThreadOutcomes,
        /// <summary>
        ///
        /// </summary>
        QueryRun,
        /// <summary>
        ///
        /// </summary>
        QueryRuns,
        /// <summary>
        ///
        /// </summary>
        QuerySingleThreadStats,
        /// <summary>
        ///
        /// </summary>
        QueryThreadMessages,
        /// <summary>
        ///
        /// </summary>
        QueryThreadStats,
        /// <summary>
        ///
        /// </summary>
        QueryThreadTraces,
        /// <summary>
        ///
        /// </summary>
        QueryThreads,
        /// <summary>
        ///
        /// </summary>
        QueryTrace,
        /// <summary>
        ///
        /// </summary>
        QueryTraceMessages,
        /// <summary>
        ///
        /// </summary>
        QueryTraces,
        /// <summary>
        ///
        /// </summary>
        ReadAccessPolicy,
        /// <summary>
        ///
        /// </summary>
        ReadBulkExportDestination,
        /// <summary>
        ///
        /// </summary>
        ReadChart,
        /// <summary>
        ///
        /// </summary>
        ReadChartPreview,
        /// <summary>
        ///
        /// </summary>
        ReadChartSection,
        /// <summary>
        ///
        /// </summary>
        ReadCharts,
        /// <summary>
        ///
        /// </summary>
        ReadComparativeExperiments,
        /// <summary>
        ///
        /// </summary>
        ReadCredentialOauth2,
        /// <summary>
        ///
        /// </summary>
        ReadCredentialSecret,
        /// <summary>
        ///
        /// </summary>
        ReadDatasetDelta,
        /// <summary>
        ///
        /// </summary>
        ReadDatasetShareState,
        /// <summary>
        ///
        /// </summary>
        ReadExample,
        /// <summary>
        ///
        /// </summary>
        ReadExamples,
        /// <summary>
        ///
        /// </summary>
        ReadFeedback,
        /// <summary>
        ///
        /// </summary>
        ReadFeedbacks,
        /// <summary>
        ///
        /// </summary>
        ReadModelPriceMap,
        /// <summary>
        ///
        /// </summary>
        ReadOrgEncryptedSecrets,
        /// <summary>
        ///
        /// </summary>
        ReadRoleAccessPolicies,
        /// <summary>
        ///
        /// </summary>
        ReadRun,
        /// <summary>
        ///
        /// </summary>
        ReadRuns,
        /// <summary>
        ///
        /// </summary>
        ReadSharedDelta,
        /// <summary>
        ///
        /// </summary>
        ReadSharedDeltaStream,
        /// <summary>
        ///
        /// </summary>
        ReadTeamAccessPolicies,
        /// <summary>
        ///
        /// </summary>
        ReadTracerSession,
        /// <summary>
        ///
        /// </summary>
        ReadTracingDashboard,
        /// <summary>
        ///
        /// </summary>
        ReadUserGroupAccessPolicies,
        /// <summary>
        ///
        /// </summary>
        ReadWorkspaceEncryptedSecrets,
        /// <summary>
        ///
        /// </summary>
        ReadWorkspaceSecrets,
        /// <summary>
        ///
        /// </summary>
        RefreshMcpGatewayTools,
        /// <summary>
        ///
        /// </summary>
        RefreshRedTeamDiscovery,
        /// <summary>
        ///
        /// </summary>
        RegisterMcpServerOauth,
        /// <summary>
        ///
        /// </summary>
        RegisterSandboxCluster,
        /// <summary>
        ///
        /// </summary>
        ReinstatePersonalAccessToken,
        /// <summary>
        ///
        /// </summary>
        RemoveAnnotationQueueReviewer,
        /// <summary>
        ///
        /// </summary>
        RemoveOrgResource,
        /// <summary>
        ///
        /// </summary>
        RemoveTeamMember,
        /// <summary>
        ///
        /// </summary>
        RemoveUserGroupMember,
        /// <summary>
        ///
        /// </summary>
        RenameFilterView,
        /// <summary>
        ///
        /// </summary>
        ResolveAgentAuthAgent,
        /// <summary>
        ///
        /// </summary>
        ResolveAnnotationQueueRun,
        /// <summary>
        ///
        /// </summary>
        ResolveSimulationFlagOrBlocker,
        /// <summary>
        ///
        /// </summary>
        ResolveTasksetBuildBlocker,
        /// <summary>
        ///
        /// </summary>
        ResolveTasksetBuildFlag,
        /// <summary>
        ///
        /// </summary>
        ResumeSimulationBuild,
        /// <summary>
        ///
        /// </summary>
        RetireSandboxCluster,
        /// <summary>
        ///
        /// </summary>
        RevokeOauthGrant,
        /// <summary>
        ///
        /// </summary>
        RevokePersonalAccessToken,
        /// <summary>
        ///
        /// </summary>
        RotateOauthClientSecret,
        /// <summary>
        ///
        /// </summary>
        RotateSandboxClusterSecret,
        /// <summary>
        ///
        /// </summary>
        RunDeploymentOnBehalfOf,
        /// <summary>
        ///
        /// </summary>
        SendSsoEmailConfirmation,
        /// <summary>
        ///
        /// </summary>
        SetAnnotationQueueItemFinal,
        /// <summary>
        ///
        /// </summary>
        SetSandboxClusterDefault,
        /// <summary>
        ///
        /// </summary>
        SetTenantHandle,
        /// <summary>
        ///
        /// </summary>
        ShareDataset,
        /// <summary>
        ///
        /// </summary>
        ShareRun,
        /// <summary>
        ///
        /// </summary>
        ShareThread,
        /// <summary>
        ///
        /// </summary>
        StartAgentAuthSecretInput,
        /// <summary>
        ///
        /// </summary>
        StartOauthConnection,
        /// <summary>
        ///
        /// </summary>
        StartSandboxClaim,
        /// <summary>
        ///
        /// </summary>
        StartSimulationRun,
        /// <summary>
        ///
        /// </summary>
        StopSandboxClaim,
        /// <summary>
        ///
        /// </summary>
        StreamDatasetComparisonView,
        /// <summary>
        ///
        /// </summary>
        StreamFeedbackDelta,
        /// <summary>
        ///
        /// </summary>
        StreamGroupedExperiments,
        /// <summary>
        ///
        /// </summary>
        SubmitNpsResponse,
        /// <summary>
        ///
        /// </summary>
        SubmitProductFeedback,
        /// <summary>
        ///
        /// </summary>
        SyncExamples,
        /// <summary>
        ///
        /// </summary>
        TagSandboxSnapshot,
        /// <summary>
        ///
        /// </summary>
        TestAlertRule,
        /// <summary>
        ///
        /// </summary>
        TestEvaluator,
        /// <summary>
        ///
        /// </summary>
        TestFleetWebhook,
        /// <summary>
        ///
        /// </summary>
        TestOpGeneric,
        /// <summary>
        ///
        /// </summary>
        TestPromptWebhook,
        /// <summary>
        ///
        /// </summary>
        TestRedTeamConnection,
        /// <summary>
        ///
        /// </summary>
        TestWebhookDestination,
        /// <summary>
        ///
        /// </summary>
        TriggerFleetManagedToolsMigration,
        /// <summary>
        ///
        /// </summary>
        TriggerForgeConfiguration,
        /// <summary>
        ///
        /// </summary>
        UnlinkAgentAuthPrincipalIdentity,
        /// <summary>
        ///
        /// </summary>
        UnmapSandboxWorkspaceCluster,
        /// <summary>
        ///
        /// </summary>
        UnshareDataset,
        /// <summary>
        ///
        /// </summary>
        UnshareEntities,
        /// <summary>
        ///
        /// </summary>
        UnshareRun,
        /// <summary>
        ///
        /// </summary>
        UnshareThread,
        /// <summary>
        ///
        /// </summary>
        UpdateAccessPolicy,
        /// <summary>
        ///
        /// </summary>
        UpdateAgent,
        /// <summary>
        ///
        /// </summary>
        UpdateAgentAuthApp,
        /// <summary>
        ///
        /// </summary>
        UpdateAgentAuthConnection,
        /// <summary>
        ///
        /// </summary>
        UpdateAgentAuthOidcIntegration,
        /// <summary>
        ///
        /// </summary>
        UpdateAgentAuthOutboundIdentity,
        /// <summary>
        ///
        /// </summary>
        UpdateAgentAuthSettings,
        /// <summary>
        ///
        /// </summary>
        UpdateAgentPolicy,
        /// <summary>
        ///
        /// </summary>
        UpdateAgentRuntime,
        /// <summary>
        ///
        /// </summary>
        UpdateAlertRule,
        /// <summary>
        ///
        /// </summary>
        UpdateAnnotationQueue,
        /// <summary>
        ///
        /// </summary>
        UpdateAnnotationQueueItem,
        /// <summary>
        ///
        /// </summary>
        UpdateAnnotationQueueItemReview,
        /// <summary>
        ///
        /// </summary>
        UpdateAnnotationQueueRun,
        /// <summary>
        ///
        /// </summary>
        UpdateApprovalRule,
        /// <summary>
        ///
        /// </summary>
        UpdateBasicAuthUser,
        /// <summary>
        ///
        /// </summary>
        UpdateBulkExportDestination,
        /// <summary>
        ///
        /// </summary>
        UpdateBusinessInfo,
        /// <summary>
        ///
        /// </summary>
        UpdateChart,
        /// <summary>
        ///
        /// </summary>
        UpdateChartSection,
        /// <summary>
        ///
        /// </summary>
        UpdateComputerEnvironment,
        /// <summary>
        ///
        /// </summary>
        UpdateConnection,
        /// <summary>
        ///
        /// </summary>
        UpdateCredential,
        /// <summary>
        ///
        /// </summary>
        UpdateCustomApp,
        /// <summary>
        ///
        /// </summary>
        UpdateCustomAppClaim,
        /// <summary>
        ///
        /// </summary>
        UpdateCustomAppShare,
        /// <summary>
        ///
        /// </summary>
        UpdateCustomView,
        /// <summary>
        ///
        /// </summary>
        UpdateDataPlane,
        /// <summary>
        ///
        /// </summary>
        UpdateDataset,
        /// <summary>
        ///
        /// </summary>
        UpdateDatasetSplits,
        /// <summary>
        ///
        /// </summary>
        UpdateDatasetVersion,
        /// <summary>
        ///
        /// </summary>
        UpdateDefaultSsoProvisionOrganization,
        /// <summary>
        ///
        /// </summary>
        UpdateDeployment,
        /// <summary>
        ///
        /// </summary>
        UpdateDeploymentRunOnBehalfOf,
        /// <summary>
        ///
        /// </summary>
        UpdateEntitlements,
        /// <summary>
        ///
        /// </summary>
        UpdateEvaluator,
        /// <summary>
        ///
        /// </summary>
        UpdateExample,
        /// <summary>
        ///
        /// </summary>
        UpdateExamples,
        /// <summary>
        ///
        /// </summary>
        UpdateExamplesMetadata,
        /// <summary>
        ///
        /// </summary>
        UpdateExperimentViewOverride,
        /// <summary>
        ///
        /// </summary>
        UpdateFederationRule,
        /// <summary>
        ///
        /// </summary>
        UpdateFeedbackConfig,
        /// <summary>
        ///
        /// </summary>
        UpdateFeedbackFormula,
        /// <summary>
        ///
        /// </summary>
        UpdateFilterView,
        /// <summary>
        ///
        /// </summary>
        UpdateFleetFeedback,
        /// <summary>
        ///
        /// </summary>
        UpdateFleetUsageLimit,
        /// <summary>
        ///
        /// </summary>
        UpdateFleetWebhook,
        /// <summary>
        ///
        /// </summary>
        UpdateForgeConfiguration,
        /// <summary>
        ///
        /// </summary>
        UpdateGatewayPolicy,
        /// <summary>
        ///
        /// </summary>
        UpdateGithubAppConfiguration,
        /// <summary>
        ///
        /// </summary>
        UpdateHubEnvironment,
        /// <summary>
        ///
        /// </summary>
        UpdateInsightsJob,
        /// <summary>
        ///
        /// </summary>
        UpdateInsightsJobConfig,
        /// <summary>
        ///
        /// </summary>
        UpdateLoginMethods,
        /// <summary>
        ///
        /// </summary>
        UpdateMcpGateway,
        /// <summary>
        ///
        /// </summary>
        UpdateMcpOidcConnection,
        /// <summary>
        ///
        /// </summary>
        UpdateMcpProfile,
        /// <summary>
        ///
        /// </summary>
        UpdateMcpServer,
        /// <summary>
        ///
        /// </summary>
        UpdateMcpVendorSettings,
        /// <summary>
        ///
        /// </summary>
        UpdateModelPriceMap,
        /// <summary>
        ///
        /// </summary>
        UpdateOauthClient,
        /// <summary>
        ///
        /// </summary>
        UpdateOauthProvider,
        /// <summary>
        ///
        /// </summary>
        UpdateOidcIntegration,
        /// <summary>
        ///
        /// </summary>
        UpdateOidcSsoSettings,
        /// <summary>
        ///
        /// </summary>
        UpdateOnboardingState,
        /// <summary>
        ///
        /// </summary>
        UpdateOrgChart,
        /// <summary>
        ///
        /// </summary>
        UpdateOrgChartSection,
        /// <summary>
        ///
        /// </summary>
        UpdateOrgMember,
        /// <summary>
        ///
        /// </summary>
        UpdateOrgPendingMember,
        /// <summary>
        ///
        /// </summary>
        UpdateOrgSecrets,
        /// <summary>
        ///
        /// </summary>
        UpdateOrganizationInfo,
        /// <summary>
        ///
        /// </summary>
        UpdatePaymentMethod,
        /// <summary>
        ///
        /// </summary>
        UpdatePaymentPlan,
        /// <summary>
        ///
        /// </summary>
        UpdatePlaygroundSettings,
        /// <summary>
        ///
        /// </summary>
        UpdatePromptCanvasQuickAction,
        /// <summary>
        ///
        /// </summary>
        UpdatePromptWebhook,
        /// <summary>
        ///
        /// </summary>
        UpdateProvisionedSaasOrg,
        /// <summary>
        ///
        /// </summary>
        UpdateRedTeamIssue,
        /// <summary>
        ///
        /// </summary>
        UpdateRedTeamTarget,
        /// <summary>
        ///
        /// </summary>
        UpdateRedactionRule,
        /// <summary>
        ///
        /// </summary>
        UpdateRedactionSettings,
        /// <summary>
        ///
        /// </summary>
        UpdateResourceGrant,
        /// <summary>
        ///
        /// </summary>
        UpdateRole,
        /// <summary>
        ///
        /// </summary>
        UpdateSandboxClaim,
        /// <summary>
        ///
        /// </summary>
        UpdateSandboxClusterVolumeUuid,
        /// <summary>
        ///
        /// </summary>
        UpdateSandboxFunction,
        /// <summary>
        ///
        /// </summary>
        UpdateSandboxPolicy,
        /// <summary>
        ///
        /// </summary>
        UpdateSandboxProxyProfile,
        /// <summary>
        ///
        /// </summary>
        UpdateSandboxRecreateRefusal,
        /// <summary>
        ///
        /// </summary>
        UpdateSandboxRegistry,
        /// <summary>
        ///
        /// </summary>
        UpdateSandboxVolume,
        /// <summary>
        ///
        /// </summary>
        UpdateScimGroup,
        /// <summary>
        ///
        /// </summary>
        UpdateScimToken,
        /// <summary>
        ///
        /// </summary>
        UpdateScimUser,
        /// <summary>
        ///
        /// </summary>
        UpdateSelfHostedCustomer,
        /// <summary>
        ///
        /// </summary>
        UpdateSelfHostedLicense,
        /// <summary>
        ///
        /// </summary>
        UpdateServiceAccount,
        /// <summary>
        ///
        /// </summary>
        UpdateServiceKey,
        /// <summary>
        ///
        /// </summary>
        UpdateSimulation,
        /// <summary>
        ///
        /// </summary>
        UpdateSsoLoginProtocol,
        /// <summary>
        ///
        /// </summary>
        UpdateSsoSettings,
        /// <summary>
        ///
        /// </summary>
        UpdateTagKey,
        /// <summary>
        ///
        /// </summary>
        UpdateTagValue,
        /// <summary>
        ///
        /// </summary>
        UpdateTaskset,
        /// <summary>
        ///
        /// </summary>
        UpdateTeam,
        /// <summary>
        ///
        /// </summary>
        UpdateTeamWorkspaceGrant,
        /// <summary>
        ///
        /// </summary>
        UpdateTool,
        /// <summary>
        ///
        /// </summary>
        UpdateTraceFlightScore,
        /// <summary>
        ///
        /// </summary>
        UpdateTracerSession,
        /// <summary>
        ///
        /// </summary>
        UpdateTtlSettings,
        /// <summary>
        ///
        /// </summary>
        UpdateUsageLimit,
        /// <summary>
        ///
        /// </summary>
        UpdateUserGroup,
        /// <summary>
        ///
        /// </summary>
        UpdateUserGroupWorkspaceGrant,
        /// <summary>
        ///
        /// </summary>
        UpdateWebhookDestination,
        /// <summary>
        ///
        /// </summary>
        UpdateWorkspace,
        /// <summary>
        ///
        /// </summary>
        UpdateWorkspaceMember,
        /// <summary>
        ///
        /// </summary>
        UpdateWorkspacePatAccessPolicy,
        /// <summary>
        ///
        /// </summary>
        UpdateWorkspacePendingMember,
        /// <summary>
        ///
        /// </summary>
        UpdateWorkspaceSecrets,
        /// <summary>
        ///
        /// </summary>
        UploadSimulationAgentServiceGraph,
        /// <summary>
        ///
        /// </summary>
        UploadSimulationRunAgentServiceGraph,
        /// <summary>
        ///
        /// </summary>
        UploadSimulationRunArtifacts,
        /// <summary>
        ///
        /// </summary>
        UploadSimulationRunTask,
        /// <summary>
        ///
        /// </summary>
        UploadSimulationRunWorld,
        /// <summary>
        ///
        /// </summary>
        UploadSimulationTask,
        /// <summary>
        ///
        /// </summary>
        UploadSimulationWorld,
        /// <summary>
        ///
        /// </summary>
        UploadTasksetRunArtifacts,
        /// <summary>
        ///
        /// </summary>
        UpsertBuiltinOauthApp,
        /// <summary>
        ///
        /// </summary>
        UpsertFeatureDefaultModel,
        /// <summary>
        ///
        /// </summary>
        UpsertFeatureDisabledModel,
        /// <summary>
        ///
        /// </summary>
        UpsertGithubAppConfiguration,
        /// <summary>
        ///
        /// </summary>
        UpsertGitlabConnection,
        /// <summary>
        ///
        /// </summary>
        UpsertRoleRestriction,
        /// <summary>
        ///
        /// </summary>
        UpsertSlackAppConfiguration,
        /// <summary>
        ///
        /// </summary>
        UpsertWorkspaceSecret,
        /// <summary>
        ///
        /// </summary>
        ValidateExample,
        /// <summary>
        ///
        /// </summary>
        ValidateExamples,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AuditLogOperationExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AuditLogOperation value)
        {
            return value switch
            {
                AuditLogOperation.AccessResourceWithOversight => "access_resource_with_oversight",
                AuditLogOperation.ActOnDeploymentOnBehalfOf => "act_on_deployment_on_behalf_of",
                AuditLogOperation.ActivateSandboxCluster => "activate_sandbox_cluster",
                AuditLogOperation.AddAnnotationQueueReviewer => "add_annotation_queue_reviewer",
                AuditLogOperation.AddBasicAuthUsersToOrg => "add_basic_auth_users_to_org",
                AuditLogOperation.AddItemsToAnnotationQueue => "add_items_to_annotation_queue",
                AuditLogOperation.AddMemberToWorkspace => "add_member_to_workspace",
                AuditLogOperation.AddMembersToWorkspaceBatch => "add_members_to_workspace_batch",
                AuditLogOperation.AddRunsToAnnotationQueue => "add_runs_to_annotation_queue",
                AuditLogOperation.AddTeamMembers => "add_team_members",
                AuditLogOperation.AddUserGroupMembers => "add_user_group_members",
                AuditLogOperation.ArchiveComputerEnvironment => "archive_computer_environment",
                AuditLogOperation.AttachAccessPolicies => "attach_access_policies",
                AuditLogOperation.AttachTeamAccessPolicy => "attach_team_access_policy",
                AuditLogOperation.AttachUserGroupAccessPolicy => "attach_user_group_access_policy",
                AuditLogOperation.BatchDeleteSandboxClaims => "batch_delete_sandbox_claims",
                AuditLogOperation.BatchQueryRuns => "batch_query_runs",
                AuditLogOperation.BatchQueryTraceMessages => "batch_query_trace_messages",
                AuditLogOperation.BulkDeleteCustomApps => "bulk_delete_custom_apps",
                AuditLogOperation.BulkDeleteEvaluators => "bulk_delete_evaluators",
                AuditLogOperation.CancelBulkExport => "cancel_bulk_export",
                AuditLogOperation.CancelDeploymentRuns => "cancel_deployment_runs",
                AuditLogOperation.CancelRedTeamRun => "cancel_red_team_run",
                AuditLogOperation.CancelSimulationBuild => "cancel_simulation_build",
                AuditLogOperation.CancelSimulationRun => "cancel_simulation_run",
                AuditLogOperation.CancelTasksetBuild => "cancel_taskset_build",
                AuditLogOperation.CancelTasksetRun => "cancel_taskset_run",
                AuditLogOperation.CaptureSandboxSnapshot => "capture_sandbox_snapshot",
                AuditLogOperation.ClaimPendingOrganizationInvite => "claim_pending_organization_invite",
                AuditLogOperation.ClaimPendingWorkspaceInvite => "claim_pending_workspace_invite",
                AuditLogOperation.ClearAnnotationQueueItemFinal => "clear_annotation_queue_item_final",
                AuditLogOperation.CloneChartSection => "clone_chart_section",
                AuditLogOperation.CloneDataset => "clone_dataset",
                AuditLogOperation.CloneSandboxVolume => "clone_sandbox_volume",
                AuditLogOperation.CompleteOauthConnection => "complete_oauth_connection",
                AuditLogOperation.ConfirmOauthConnection => "confirm_oauth_connection",
                AuditLogOperation.ConfirmPaymentCheckoutSession => "confirm_payment_checkout_session",
                AuditLogOperation.ConfirmSsoUserEmail => "confirm_sso_user_email",
                AuditLogOperation.ConnectGatewayVendorAdminKey => "connect_gateway_vendor_admin_key",
                AuditLogOperation.CordonSandboxCluster => "cordon_sandbox_cluster",
                AuditLogOperation.CountExamples => "count_examples",
                AuditLogOperation.CreateAccessPolicy => "create_access_policy",
                AuditLogOperation.CreateAgent => "create_agent",
                AuditLogOperation.CreateAgentAuthApp => "create_agent_auth_app",
                AuditLogOperation.CreateAgentAuthAppInstallation => "create_agent_auth_app_installation",
                AuditLogOperation.CreateAgentAuthConnection => "create_agent_auth_connection",
                AuditLogOperation.CreateAgentAuthOidcIntegration => "create_agent_auth_oidc_integration",
                AuditLogOperation.CreateAgentAuthOutboundIdentity => "create_agent_auth_outbound_identity",
                AuditLogOperation.CreateAgentEnvironment => "create_agent_environment",
                AuditLogOperation.CreateAgentEnvironmentApiKey => "create_agent_environment_api_key",
                AuditLogOperation.CreateAgentFederatedLogin => "create_agent_federated_login",
                AuditLogOperation.CreateAgentPolicy => "create_agent_policy",
                AuditLogOperation.CreateAgentRuntimeBinding => "create_agent_runtime_binding",
                AuditLogOperation.CreateAlertRule => "create_alert_rule",
                AuditLogOperation.CreateAnnotationQueue => "create_annotation_queue",
                AuditLogOperation.CreateAnnotationQueueItemStatus => "create_annotation_queue_item_status",
                AuditLogOperation.CreateAnnotationQueueRunStatus => "create_annotation_queue_run_status",
                AuditLogOperation.CreateApiKey => "create_api_key",
                AuditLogOperation.CreateApprovalRule => "create_approval_rule",
                AuditLogOperation.CreateBulkExport => "create_bulk_export",
                AuditLogOperation.CreateBulkExportDestination => "create_bulk_export_destination",
                AuditLogOperation.CreateChannelSubscription => "create_channel_subscription",
                AuditLogOperation.CreateChart => "create_chart",
                AuditLogOperation.CreateChartSection => "create_chart_section",
                AuditLogOperation.CreateCommit => "create_commit",
                AuditLogOperation.CreateComparativeExperiment => "create_comparative_experiment",
                AuditLogOperation.CreateComputerEnvironment => "create_computer_environment",
                AuditLogOperation.CreateConnection => "create_connection",
                AuditLogOperation.CreateCredential => "create_credential",
                AuditLogOperation.CreateCsvDataset => "create_csv_dataset",
                AuditLogOperation.CreateCustomApp => "create_custom_app",
                AuditLogOperation.CreateCustomAppEditingCredential => "create_custom_app_editing_credential",
                AuditLogOperation.CreateCustomAppEditingSandbox => "create_custom_app_editing_sandbox",
                AuditLogOperation.CreateCustomView => "create_custom_view",
                AuditLogOperation.CreateDataPlane => "create_data_plane",
                AuditLogOperation.CreateDataset => "create_dataset",
                AuditLogOperation.CreateDeployment => "create_deployment",
                AuditLogOperation.CreateDeploymentsGithubRepository => "create_deployments_github_repository",
                AuditLogOperation.CreateDirectoryCommit => "create_directory_commit",
                AuditLogOperation.CreateEvaluator => "create_evaluator",
                AuditLogOperation.CreateExample => "create_example",
                AuditLogOperation.CreateExamples => "create_examples",
                AuditLogOperation.CreateExperimentViaUpload => "create_experiment_via_upload",
                AuditLogOperation.CreateExperimentViewOverride => "create_experiment_view_override",
                AuditLogOperation.CreateFederationRule => "create_federation_rule",
                AuditLogOperation.CreateFeedback => "create_feedback",
                AuditLogOperation.CreateFeedbackConfig => "create_feedback_config",
                AuditLogOperation.CreateFeedbackFormula => "create_feedback_formula",
                AuditLogOperation.CreateFilterView => "create_filter_view",
                AuditLogOperation.CreateFleetUsageLimit => "create_fleet_usage_limit",
                AuditLogOperation.CreateFleetWebhook => "create_fleet_webhook",
                AuditLogOperation.CreateForgeConfiguration => "create_forge_configuration",
                AuditLogOperation.CreateGatewayPolicy => "create_gateway_policy",
                AuditLogOperation.CreateHubEnvironment => "create_hub_environment",
                AuditLogOperation.CreateInsightsJob => "create_insights_job",
                AuditLogOperation.CreateInsightsJobConfig => "create_insights_job_config",
                AuditLogOperation.CreateLicenseShareLink => "create_license_share_link",
                AuditLogOperation.CreateMcpCredentialSession => "create_mcp_credential_session",
                AuditLogOperation.CreateMcpGateway => "create_mcp_gateway",
                AuditLogOperation.CreateMcpProfile => "create_mcp_profile",
                AuditLogOperation.CreateMcpServer => "create_mcp_server",
                AuditLogOperation.CreateMcpVendorSettings => "create_mcp_vendor_settings",
                AuditLogOperation.CreateModelPriceMap => "create_model_price_map",
                AuditLogOperation.CreateOauthClient => "create_oauth_client",
                AuditLogOperation.CreateOauthProvider => "create_oauth_provider",
                AuditLogOperation.CreateOidcIntegration => "create_oidc_integration",
                AuditLogOperation.CreateOidcSsoSettings => "create_oidc_sso_settings",
                AuditLogOperation.CreateOnboardingState => "create_onboarding_state",
                AuditLogOperation.CreateOrgChart => "create_org_chart",
                AuditLogOperation.CreateOrgChartSection => "create_org_chart_section",
                AuditLogOperation.CreateOrganization => "create_organization",
                AuditLogOperation.CreatePaymentAccountLink => "create_payment_account_link",
                AuditLogOperation.CreatePaymentCheckoutSession => "create_payment_checkout_session",
                AuditLogOperation.CreatePaymentSetupIntent => "create_payment_setup_intent",
                AuditLogOperation.CreatePersonalAccessToken => "create_personal_access_token",
                AuditLogOperation.CreatePlaygroundExperiment => "create_playground_experiment",
                AuditLogOperation.CreatePlaygroundSettings => "create_playground_settings",
                AuditLogOperation.CreatePromptCanvasQuickAction => "create_prompt_canvas_quick_action",
                AuditLogOperation.CreatePromptWebhook => "create_prompt_webhook",
                AuditLogOperation.CreateProvisionedSaasOrg => "create_provisioned_saas_org",
                AuditLogOperation.CreateRedTeamRun => "create_red_team_run",
                AuditLogOperation.CreateRedTeamTarget => "create_red_team_target",
                AuditLogOperation.CreateRedactionRule => "create_redaction_rule",
                AuditLogOperation.CreateResourceGrant => "create_resource_grant",
                AuditLogOperation.CreateRole => "create_role",
                AuditLogOperation.CreateSandboxClaim => "create_sandbox_claim",
                AuditLogOperation.CreateSandboxFunction => "create_sandbox_function",
                AuditLogOperation.CreateSandboxPolicy => "create_sandbox_policy",
                AuditLogOperation.CreateSandboxProxyProfile => "create_sandbox_proxy_profile",
                AuditLogOperation.CreateSandboxRegistry => "create_sandbox_registry",
                AuditLogOperation.CreateSandboxSnapshot => "create_sandbox_snapshot",
                AuditLogOperation.CreateSandboxVolume => "create_sandbox_volume",
                AuditLogOperation.CreateScimGroup => "create_scim_group",
                AuditLogOperation.CreateScimToken => "create_scim_token",
                AuditLogOperation.CreateScimUser => "create_scim_user",
                AuditLogOperation.CreateSelfHostedCustomer => "create_self_hosted_customer",
                AuditLogOperation.CreateServiceAccount => "create_service_account",
                AuditLogOperation.CreateServiceKey => "create_service_key",
                AuditLogOperation.CreateSimulation => "create_simulation",
                AuditLogOperation.CreateSimulationBuildReply => "create_simulation_build_reply",
                AuditLogOperation.CreateSimulationFlagOrBlocker => "create_simulation_flag_or_blocker",
                AuditLogOperation.CreateSimulationRun => "create_simulation_run",
                AuditLogOperation.CreateSimulationVersion => "create_simulation_version",
                AuditLogOperation.CreateSnowflakeInstallation => "create_snowflake_installation",
                AuditLogOperation.CreateSsoSettings => "create_sso_settings",
                AuditLogOperation.CreateTagKey => "create_tag_key",
                AuditLogOperation.CreateTagValue => "create_tag_value",
                AuditLogOperation.CreateTagging => "create_tagging",
                AuditLogOperation.CreateTaskset => "create_taskset",
                AuditLogOperation.CreateTasksetBuildReply => "create_taskset_build_reply",
                AuditLogOperation.CreateTasksetRun => "create_taskset_run",
                AuditLogOperation.CreateTasksetTask => "create_taskset_task",
                AuditLogOperation.CreateTasksetTaskVersion => "create_taskset_task_version",
                AuditLogOperation.CreateTasksetVersion => "create_taskset_version",
                AuditLogOperation.CreateTasksetWorld => "create_taskset_world",
                AuditLogOperation.CreateTasksetWorldVersion => "create_taskset_world_version",
                AuditLogOperation.CreateTeam => "create_team",
                AuditLogOperation.CreateTeamWorkspaceGrant => "create_team_workspace_grant",
                AuditLogOperation.CreateTenant => "create_tenant",
                AuditLogOperation.CreateTool => "create_tool",
                AuditLogOperation.CreateTracerSession => "create_tracer_session",
                AuditLogOperation.CreateUserGroup => "create_user_group",
                AuditLogOperation.CreateUserGroupWorkspaceGrant => "create_user_group_workspace_grant",
                AuditLogOperation.CreateWebhookDestination => "create_webhook_destination",
                AuditLogOperation.CreateWorkspace => "create_workspace",
                AuditLogOperation.DecideApprovalRequest => "decide_approval_request",
                AuditLogOperation.DeleteAccessPolicy => "delete_access_policy",
                AuditLogOperation.DeleteAgent => "delete_agent",
                AuditLogOperation.DeleteAgentAuthApp => "delete_agent_auth_app",
                AuditLogOperation.DeleteAgentAuthAppInstallation => "delete_agent_auth_app_installation",
                AuditLogOperation.DeleteAgentAuthConnection => "delete_agent_auth_connection",
                AuditLogOperation.DeleteAgentAuthOidcIntegration => "delete_agent_auth_oidc_integration",
                AuditLogOperation.DeleteAgentAuthOutboundIdentity => "delete_agent_auth_outbound_identity",
                AuditLogOperation.DeleteAgentEnvironmentApiKey => "delete_agent_environment_api_key",
                AuditLogOperation.DeleteAgentFederatedLogin => "delete_agent_federated_login",
                AuditLogOperation.DeleteAgentPolicy => "delete_agent_policy",
                AuditLogOperation.DeleteAlertRule => "delete_alert_rule",
                AuditLogOperation.DeleteAnnotationQueue => "delete_annotation_queue",
                AuditLogOperation.DeleteAnnotationQueueItem => "delete_annotation_queue_item",
                AuditLogOperation.DeleteAnnotationQueueRun => "delete_annotation_queue_run",
                AuditLogOperation.DeleteAnnotationQueueRuns => "delete_annotation_queue_runs",
                AuditLogOperation.DeleteAnnotationQueues => "delete_annotation_queues",
                AuditLogOperation.DeleteApiKey => "delete_api_key",
                AuditLogOperation.DeleteApprovalRule => "delete_approval_rule",
                AuditLogOperation.DeleteBuiltinOauthApp => "delete_builtin_oauth_app",
                AuditLogOperation.DeleteBulkExportDestination => "delete_bulk_export_destination",
                AuditLogOperation.DeleteChannelSubscription => "delete_channel_subscription",
                AuditLogOperation.DeleteChart => "delete_chart",
                AuditLogOperation.DeleteChartSection => "delete_chart_section",
                AuditLogOperation.DeleteComparativeExperiment => "delete_comparative_experiment",
                AuditLogOperation.DeleteConnection => "delete_connection",
                AuditLogOperation.DeleteCredential => "delete_credential",
                AuditLogOperation.DeleteCustomApp => "delete_custom_app",
                AuditLogOperation.DeleteCustomAppEditingSandbox => "delete_custom_app_editing_sandbox",
                AuditLogOperation.DeleteCustomView => "delete_custom_view",
                AuditLogOperation.DeleteDataPlane => "delete_data_plane",
                AuditLogOperation.DeleteDataset => "delete_dataset",
                AuditLogOperation.DeleteDatasets => "delete_datasets",
                AuditLogOperation.DeleteDeployment => "delete_deployment",
                AuditLogOperation.DeleteDirectory => "delete_directory",
                AuditLogOperation.DeleteEntitlements => "delete_entitlements",
                AuditLogOperation.DeleteEvaluator => "delete_evaluator",
                AuditLogOperation.DeleteExample => "delete_example",
                AuditLogOperation.DeleteExamples => "delete_examples",
                AuditLogOperation.DeleteExperimentViewOverride => "delete_experiment_view_override",
                AuditLogOperation.DeleteFeatureDefaultModel => "delete_feature_default_model",
                AuditLogOperation.DeleteFeatureDisabledModel => "delete_feature_disabled_model",
                AuditLogOperation.DeleteFederationRule => "delete_federation_rule",
                AuditLogOperation.DeleteFeedbackConfig => "delete_feedback_config",
                AuditLogOperation.DeleteFeedbackFormula => "delete_feedback_formula",
                AuditLogOperation.DeleteFilterView => "delete_filter_view",
                AuditLogOperation.DeleteFleetFeedback => "delete_fleet_feedback",
                AuditLogOperation.DeleteFleetUsageLimit => "delete_fleet_usage_limit",
                AuditLogOperation.DeleteFleetWebhook => "delete_fleet_webhook",
                AuditLogOperation.DeleteForgeConfiguration => "delete_forge_configuration",
                AuditLogOperation.DeleteGatewayPolicy => "delete_gateway_policy",
                AuditLogOperation.DeleteGithubAppConfiguration => "delete_github_app_configuration",
                AuditLogOperation.DeleteGitlabConnection => "delete_gitlab_connection",
                AuditLogOperation.DeleteHubEnvironment => "delete_hub_environment",
                AuditLogOperation.DeleteInsightsJob => "delete_insights_job",
                AuditLogOperation.DeleteInsightsJobConfig => "delete_insights_job_config",
                AuditLogOperation.DeleteMcpGateway => "delete_mcp_gateway",
                AuditLogOperation.DeleteMcpOidcConnection => "delete_mcp_oidc_connection",
                AuditLogOperation.DeleteMcpProfile => "delete_mcp_profile",
                AuditLogOperation.DeleteMcpServer => "delete_mcp_server",
                AuditLogOperation.DeleteMcpVendorSettings => "delete_mcp_vendor_settings",
                AuditLogOperation.DeleteModelPriceMap => "delete_model_price_map",
                AuditLogOperation.DeleteOauthClient => "delete_oauth_client",
                AuditLogOperation.DeleteOauthProvider => "delete_oauth_provider",
                AuditLogOperation.DeleteOidcIntegration => "delete_oidc_integration",
                AuditLogOperation.DeleteOidcSsoLoginMethod => "delete_oidc_sso_login_method",
                AuditLogOperation.DeleteOidcSsoSettings => "delete_oidc_sso_settings",
                AuditLogOperation.DeleteOrgChart => "delete_org_chart",
                AuditLogOperation.DeleteOrgChartSection => "delete_org_chart_section",
                AuditLogOperation.DeleteOrgMember => "delete_org_member",
                AuditLogOperation.DeleteOrgPendingMember => "delete_org_pending_member",
                AuditLogOperation.DeleteOrganization => "delete_organization",
                AuditLogOperation.DeletePendingOrganizationInvite => "delete_pending_organization_invite",
                AuditLogOperation.DeletePendingWorkspaceInvite => "delete_pending_workspace_invite",
                AuditLogOperation.DeletePersonalAccessToken => "delete_personal_access_token",
                AuditLogOperation.DeletePlaygroundSettings => "delete_playground_settings",
                AuditLogOperation.DeletePromptCanvasQuickAction => "delete_prompt_canvas_quick_action",
                AuditLogOperation.DeletePromptWebhook => "delete_prompt_webhook",
                AuditLogOperation.DeleteRedactionRule => "delete_redaction_rule",
                AuditLogOperation.DeleteResourceGrant => "delete_resource_grant",
                AuditLogOperation.DeleteRole => "delete_role",
                AuditLogOperation.DeleteRuns => "delete_runs",
                AuditLogOperation.DeleteSandboxClaim => "delete_sandbox_claim",
                AuditLogOperation.DeleteSandboxFunction => "delete_sandbox_function",
                AuditLogOperation.DeleteSandboxPolicy => "delete_sandbox_policy",
                AuditLogOperation.DeleteSandboxProxyProfile => "delete_sandbox_proxy_profile",
                AuditLogOperation.DeleteSandboxRegistry => "delete_sandbox_registry",
                AuditLogOperation.DeleteSandboxSnapshot => "delete_sandbox_snapshot",
                AuditLogOperation.DeleteSandboxVolume => "delete_sandbox_volume",
                AuditLogOperation.DeleteScimGroup => "delete_scim_group",
                AuditLogOperation.DeleteScimToken => "delete_scim_token",
                AuditLogOperation.DeleteScimUser => "delete_scim_user",
                AuditLogOperation.DeleteServiceAccount => "delete_service_account",
                AuditLogOperation.DeleteServiceKey => "delete_service_key",
                AuditLogOperation.DeleteSimulation => "delete_simulation",
                AuditLogOperation.DeleteSimulationRunTask => "delete_simulation_run_task",
                AuditLogOperation.DeleteSimulationTask => "delete_simulation_task",
                AuditLogOperation.DeleteSlackAppConfiguration => "delete_slack_app_configuration",
                AuditLogOperation.DeleteSsoSettings => "delete_sso_settings",
                AuditLogOperation.DeleteTagKey => "delete_tag_key",
                AuditLogOperation.DeleteTagValue => "delete_tag_value",
                AuditLogOperation.DeleteTagging => "delete_tagging",
                AuditLogOperation.DeleteTaskset => "delete_taskset",
                AuditLogOperation.DeleteTasksetTask => "delete_taskset_task",
                AuditLogOperation.DeleteTeam => "delete_team",
                AuditLogOperation.DeleteTeamWorkspaceGrant => "delete_team_workspace_grant",
                AuditLogOperation.DeleteTool => "delete_tool",
                AuditLogOperation.DeleteTracerSession => "delete_tracer_session",
                AuditLogOperation.DeleteTracerSessions => "delete_tracer_sessions",
                AuditLogOperation.DeleteUsageLimit => "delete_usage_limit",
                AuditLogOperation.DeleteUserGroup => "delete_user_group",
                AuditLogOperation.DeleteUserGroupWorkspaceGrant => "delete_user_group_workspace_grant",
                AuditLogOperation.DeleteWebhookDestination => "delete_webhook_destination",
                AuditLogOperation.DeleteWorkspace => "delete_workspace",
                AuditLogOperation.DeleteWorkspaceMember => "delete_workspace_member",
                AuditLogOperation.DeleteWorkspacePendingMember => "delete_workspace_pending_member",
                AuditLogOperation.DeleteWorkspaceSecret => "delete_workspace_secret",
                AuditLogOperation.DeploySandboxFunction => "deploy_sandbox_function",
                AuditLogOperation.DetachAccessPolicies => "detach_access_policies",
                AuditLogOperation.DetachTeamAccessPolicy => "detach_team_access_policy",
                AuditLogOperation.DetachUserGroupAccessPolicy => "detach_user_group_access_policy",
                AuditLogOperation.DiffDatasetVersions => "diff_dataset_versions",
                AuditLogOperation.DisableAgentEnvironment => "disable_agent_environment",
                AuditLogOperation.DisableSnowflakeInstallation => "disable_snowflake_installation",
                AuditLogOperation.DisconnectGatewayVendorAdminKey => "disconnect_gateway_vendor_admin_key",
                AuditLogOperation.DownloadCustomAppSource => "download_custom_app_source",
                AuditLogOperation.DownloadDataset => "download_dataset",
                AuditLogOperation.DownloadSimulationBundle => "download_simulation_bundle",
                AuditLogOperation.DownloadSimulationRunArtifacts => "download_simulation_run_artifacts",
                AuditLogOperation.DownloadSimulationRunBundle => "download_simulation_run_bundle",
                AuditLogOperation.DownloadTasksetBundle => "download_taskset_bundle",
                AuditLogOperation.DownloadTasksetRunArtifacts => "download_taskset_run_artifacts",
                AuditLogOperation.EnableAgentEnvironment => "enable_agent_environment",
                AuditLogOperation.EvaluateExperiment => "evaluate_experiment",
                AuditLogOperation.ExchangeAgentAuthOutboundIdentityToken => "exchange_agent_auth_outbound_identity_token",
                AuditLogOperation.ExchangeWorkloadToken => "exchange_workload_token",
                AuditLogOperation.ExecuteCustomCode => "execute_custom_code",
                AuditLogOperation.ExportAnnotationQueue => "export_annotation_queue",
                AuditLogOperation.ExportGranularUsageDeploymentsCsv => "export_granular_usage_deployments_csv",
                AuditLogOperation.ExportGranularUsageTracesCsv => "export_granular_usage_traces_csv",
                AuditLogOperation.ExportUsageBackfillCsv => "export_usage_backfill_csv",
                AuditLogOperation.FinishSandboxClusterRotation => "finish_sandbox_cluster_rotation",
                AuditLogOperation.ForgetSandboxCluster => "forget_sandbox_cluster",
                AuditLogOperation.GenerateDataset => "generate_dataset",
                AuditLogOperation.GenerateInsightsJobConfig => "generate_insights_job_config",
                AuditLogOperation.GenerateRunsQuery => "generate_runs_query",
                AuditLogOperation.GenerateSandboxDownloadUrl => "generate_sandbox_download_url",
                AuditLogOperation.GenerateSandboxFunctionToken => "generate_sandbox_function_token",
                AuditLogOperation.GenerateSandboxServiceUrl => "generate_sandbox_service_url",
                AuditLogOperation.GenerateSharedDatasetQuery => "generate_shared_dataset_query",
                AuditLogOperation.GetAnnotationQueue => "get_annotation_queue",
                AuditLogOperation.GetAnnotationQueueArchivedSize => "get_annotation_queue_archived_size",
                AuditLogOperation.GetAnnotationQueueItemReviews => "get_annotation_queue_item_reviews",
                AuditLogOperation.GetAnnotationQueueItems => "get_annotation_queue_items",
                AuditLogOperation.GetAnnotationQueueReviewers => "get_annotation_queue_reviewers",
                AuditLogOperation.GetAnnotationQueueRun => "get_annotation_queue_run",
                AuditLogOperation.GetAnnotationQueueRuns => "get_annotation_queue_runs",
                AuditLogOperation.GetAnnotationQueueSize => "get_annotation_queue_size",
                AuditLogOperation.GetAnnotationQueueTotalSize => "get_annotation_queue_total_size",
                AuditLogOperation.GetAnnotationQueuesForRun => "get_annotation_queues_for_run",
                AuditLogOperation.GetAuditLogs => "get_audit_logs",
                AuditLogOperation.GetBulkExport => "get_bulk_export",
                AuditLogOperation.GetBulkExportRun => "get_bulk_export_run",
                AuditLogOperation.GetBulkExportRuns => "get_bulk_export_runs",
                AuditLogOperation.GetBulkExportRunsFiltered => "get_bulk_export_runs_filtered",
                AuditLogOperation.GetCompanyInfo => "get_company_info",
                AuditLogOperation.GetDatasetComparisonView => "get_dataset_comparison_view",
                AuditLogOperation.GetDatasetVersion => "get_dataset_version",
                AuditLogOperation.GetDatasetVersions => "get_dataset_versions",
                AuditLogOperation.GetEntitlements => "get_entitlements",
                AuditLogOperation.GetExample => "get_example",
                AuditLogOperation.GetExperimentViewOverride => "get_experiment_view_override",
                AuditLogOperation.GetExperimentViewOverrides => "get_experiment_view_overrides",
                AuditLogOperation.GetFeedbackFormula => "get_feedback_formula",
                AuditLogOperation.GetFilterView => "get_filter_view",
                AuditLogOperation.GetGranularUsageDeployments => "get_granular_usage_deployments",
                AuditLogOperation.GetGranularUsageTraces => "get_granular_usage_traces",
                AuditLogOperation.GetInsightsJob => "get_insights_job",
                AuditLogOperation.GetInsightsJobRuns => "get_insights_job_runs",
                AuditLogOperation.GetLoginMethods => "get_login_methods",
                AuditLogOperation.GetMcpTools => "get_mcp_tools",
                AuditLogOperation.GetOnboardingState => "get_onboarding_state",
                AuditLogOperation.GetOrgDashboard => "get_org_dashboard",
                AuditLogOperation.GetOrgUsage => "get_org_usage",
                AuditLogOperation.GetOrgUsageLimits => "get_org_usage_limits",
                AuditLogOperation.GetOrganizationBillingInfo => "get_organization_billing_info",
                AuditLogOperation.GetOrganizationInfo => "get_organization_info",
                AuditLogOperation.GetPairwiseQueue => "get_pairwise_queue",
                AuditLogOperation.GetProvisionedSaasOrg => "get_provisioned_saas_org",
                AuditLogOperation.GetRunCluster => "get_run_cluster",
                AuditLogOperation.GetRunUrl => "get_run_url",
                AuditLogOperation.GetSandboxClaim => "get_sandbox_claim",
                AuditLogOperation.GetSandboxClaimStatus => "get_sandbox_claim_status",
                AuditLogOperation.GetSandboxFunction => "get_sandbox_function",
                AuditLogOperation.GetSandboxFunctionLogs => "get_sandbox_function_logs",
                AuditLogOperation.GetSandboxRegistry => "get_sandbox_registry",
                AuditLogOperation.GetSandboxSnapshot => "get_sandbox_snapshot",
                AuditLogOperation.GetSandboxVolume => "get_sandbox_volume",
                AuditLogOperation.GetSelfHostedCustomer => "get_self_hosted_customer",
                AuditLogOperation.GetServiceAccount => "get_service_account",
                AuditLogOperation.GetSharedExamplesCount => "get_shared_examples_count",
                AuditLogOperation.GetSharedTokens => "get_shared_tokens",
                AuditLogOperation.GetSimulationFileContent => "get_simulation_file_content",
                AuditLogOperation.GetSsoSettings => "get_sso_settings",
                AuditLogOperation.GetSsoSettingsCurrent => "get_sso_settings_current",
                AuditLogOperation.GetTagKey => "get_tag_key",
                AuditLogOperation.GetTagValue => "get_tag_value",
                AuditLogOperation.GetTasksetTaskFileContent => "get_taskset_task_file_content",
                AuditLogOperation.GetTasksetWorldFileContent => "get_taskset_world_file_content",
                AuditLogOperation.GetUsageLimits => "get_usage_limits",
                AuditLogOperation.GetWorkspaceStats => "get_workspace_stats",
                AuditLogOperation.GetWorkspaceUsageLimitsInfo => "get_workspace_usage_limits_info",
                AuditLogOperation.InvalidateMcpToolsCache => "invalidate_mcp_tools_cache",
                AuditLogOperation.InviteProvisionedOrgMember => "invite_provisioned_org_member",
                AuditLogOperation.InviteUserToOrg => "invite_user_to_org",
                AuditLogOperation.InviteUsersToOrgBatch => "invite_users_to_org_batch",
                AuditLogOperation.InvokeGateway => "invoke_gateway",
                AuditLogOperation.InvokeMcpGateway => "invoke_mcp_gateway",
                AuditLogOperation.InvokeMcpServer => "invoke_mcp_server",
                AuditLogOperation.IssueAgentAuthOutboundIdentityToken => "issue_agent_auth_outbound_identity_token",
                AuditLogOperation.LinkAgentAuthPrincipalIdentity => "link_agent_auth_principal_identity",
                AuditLogOperation.ListAccessPolicies => "list_access_policies",
                AuditLogOperation.ListAllOrgPersonalAccessTokens => "list_all_org_personal_access_tokens",
                AuditLogOperation.ListAnnotationQueues => "list_annotation_queues",
                AuditLogOperation.ListBulkExportDestinations => "list_bulk_export_destinations",
                AuditLogOperation.ListBulkExports => "list_bulk_exports",
                AuditLogOperation.ListChartSections => "list_chart_sections",
                AuditLogOperation.ListCustomApps => "list_custom_apps",
                AuditLogOperation.ListDatasetVersions => "list_dataset_versions",
                AuditLogOperation.ListDatasets => "list_datasets",
                AuditLogOperation.ListExamples => "list_examples",
                AuditLogOperation.ListFeedbackConfigs => "list_feedback_configs",
                AuditLogOperation.ListFeedbackFormulas => "list_feedback_formulas",
                AuditLogOperation.ListFilterViews => "list_filter_views",
                AuditLogOperation.ListGithubThreadOutcomes => "list_github_thread_outcomes",
                AuditLogOperation.ListInsightsJobConfigs => "list_insights_job_configs",
                AuditLogOperation.ListInsightsJobs => "list_insights_jobs",
                AuditLogOperation.ListOrgMembers => "list_org_members",
                AuditLogOperation.ListOrgPersonalAccessTokens => "list_org_personal_access_tokens",
                AuditLogOperation.ListOrgResources => "list_org_resources",
                AuditLogOperation.ListOrgServiceKeys => "list_org_service_keys",
                AuditLogOperation.ListOrganizationRoles => "list_organization_roles",
                AuditLogOperation.ListOrganizations => "list_organizations",
                AuditLogOperation.ListPairwiseEntries => "list_pairwise_entries",
                AuditLogOperation.ListPairwiseQueues => "list_pairwise_queues",
                AuditLogOperation.ListPendingOrganizationInvites => "list_pending_organization_invites",
                AuditLogOperation.ListPendingWorkspaceInvites => "list_pending_workspace_invites",
                AuditLogOperation.ListPermissions => "list_permissions",
                AuditLogOperation.ListRules => "list_rules",
                AuditLogOperation.ListSandboxClaims => "list_sandbox_claims",
                AuditLogOperation.ListSandboxFunctions => "list_sandbox_functions",
                AuditLogOperation.ListSandboxRegistries => "list_sandbox_registries",
                AuditLogOperation.ListSandboxSnapshots => "list_sandbox_snapshots",
                AuditLogOperation.ListSandboxVolumes => "list_sandbox_volumes",
                AuditLogOperation.ListServiceAccounts => "list_service_accounts",
                AuditLogOperation.ListTagKeys => "list_tag_keys",
                AuditLogOperation.ListTagValues => "list_tag_values",
                AuditLogOperation.ListTaggings => "list_taggings",
                AuditLogOperation.ListTags => "list_tags",
                AuditLogOperation.ListTagsForResource => "list_tags_for_resource",
                AuditLogOperation.ListWorkspaceMembers => "list_workspace_members",
                AuditLogOperation.ListWorkspaces => "list_workspaces",
                AuditLogOperation.Login => "login",
                AuditLogOperation.MapSandboxWorkspaceCluster => "map_sandbox_workspace_cluster",
                AuditLogOperation.McpProxy => "mcp_proxy",
                AuditLogOperation.McpProxyGet => "mcp_proxy_get",
                AuditLogOperation.MintAgentAccessToken => "mint_agent_access_token",
                AuditLogOperation.MintSelfHostedLicense => "mint_self_hosted_license",
                AuditLogOperation.PopulateAnnotationQueue => "populate_annotation_queue",
                AuditLogOperation.PromoteOrgResource => "promote_org_resource",
                AuditLogOperation.ProvisionSsoUser => "provision_sso_user",
                AuditLogOperation.PublishSimulationVersion => "publish_simulation_version",
                AuditLogOperation.PurchasePrepaidGatewayProviderCredits => "purchase_prepaid_gateway_provider_credits",
                AuditLogOperation.QueryGithubThreadOutcomes => "query_github_thread_outcomes",
                AuditLogOperation.QueryRun => "query_run",
                AuditLogOperation.QueryRuns => "query_runs",
                AuditLogOperation.QuerySingleThreadStats => "query_single_thread_stats",
                AuditLogOperation.QueryThreadMessages => "query_thread_messages",
                AuditLogOperation.QueryThreadStats => "query_thread_stats",
                AuditLogOperation.QueryThreadTraces => "query_thread_traces",
                AuditLogOperation.QueryThreads => "query_threads",
                AuditLogOperation.QueryTrace => "query_trace",
                AuditLogOperation.QueryTraceMessages => "query_trace_messages",
                AuditLogOperation.QueryTraces => "query_traces",
                AuditLogOperation.ReadAccessPolicy => "read_access_policy",
                AuditLogOperation.ReadBulkExportDestination => "read_bulk_export_destination",
                AuditLogOperation.ReadChart => "read_chart",
                AuditLogOperation.ReadChartPreview => "read_chart_preview",
                AuditLogOperation.ReadChartSection => "read_chart_section",
                AuditLogOperation.ReadCharts => "read_charts",
                AuditLogOperation.ReadComparativeExperiments => "read_comparative_experiments",
                AuditLogOperation.ReadCredentialOauth2 => "read_credential_oauth2",
                AuditLogOperation.ReadCredentialSecret => "read_credential_secret",
                AuditLogOperation.ReadDatasetDelta => "read_dataset_delta",
                AuditLogOperation.ReadDatasetShareState => "read_dataset_share_state",
                AuditLogOperation.ReadExample => "read_example",
                AuditLogOperation.ReadExamples => "read_examples",
                AuditLogOperation.ReadFeedback => "read_feedback",
                AuditLogOperation.ReadFeedbacks => "read_feedbacks",
                AuditLogOperation.ReadModelPriceMap => "read_model_price_map",
                AuditLogOperation.ReadOrgEncryptedSecrets => "read_org_encrypted_secrets",
                AuditLogOperation.ReadRoleAccessPolicies => "read_role_access_policies",
                AuditLogOperation.ReadRun => "read_run",
                AuditLogOperation.ReadRuns => "read_runs",
                AuditLogOperation.ReadSharedDelta => "read_shared_delta",
                AuditLogOperation.ReadSharedDeltaStream => "read_shared_delta_stream",
                AuditLogOperation.ReadTeamAccessPolicies => "read_team_access_policies",
                AuditLogOperation.ReadTracerSession => "read_tracer_session",
                AuditLogOperation.ReadTracingDashboard => "read_tracing_dashboard",
                AuditLogOperation.ReadUserGroupAccessPolicies => "read_user_group_access_policies",
                AuditLogOperation.ReadWorkspaceEncryptedSecrets => "read_workspace_encrypted_secrets",
                AuditLogOperation.ReadWorkspaceSecrets => "read_workspace_secrets",
                AuditLogOperation.RefreshMcpGatewayTools => "refresh_mcp_gateway_tools",
                AuditLogOperation.RefreshRedTeamDiscovery => "refresh_red_team_discovery",
                AuditLogOperation.RegisterMcpServerOauth => "register_mcp_server_oauth",
                AuditLogOperation.RegisterSandboxCluster => "register_sandbox_cluster",
                AuditLogOperation.ReinstatePersonalAccessToken => "reinstate_personal_access_token",
                AuditLogOperation.RemoveAnnotationQueueReviewer => "remove_annotation_queue_reviewer",
                AuditLogOperation.RemoveOrgResource => "remove_org_resource",
                AuditLogOperation.RemoveTeamMember => "remove_team_member",
                AuditLogOperation.RemoveUserGroupMember => "remove_user_group_member",
                AuditLogOperation.RenameFilterView => "rename_filter_view",
                AuditLogOperation.ResolveAgentAuthAgent => "resolve_agent_auth_agent",
                AuditLogOperation.ResolveAnnotationQueueRun => "resolve_annotation_queue_run",
                AuditLogOperation.ResolveSimulationFlagOrBlocker => "resolve_simulation_flag_or_blocker",
                AuditLogOperation.ResolveTasksetBuildBlocker => "resolve_taskset_build_blocker",
                AuditLogOperation.ResolveTasksetBuildFlag => "resolve_taskset_build_flag",
                AuditLogOperation.ResumeSimulationBuild => "resume_simulation_build",
                AuditLogOperation.RetireSandboxCluster => "retire_sandbox_cluster",
                AuditLogOperation.RevokeOauthGrant => "revoke_oauth_grant",
                AuditLogOperation.RevokePersonalAccessToken => "revoke_personal_access_token",
                AuditLogOperation.RotateOauthClientSecret => "rotate_oauth_client_secret",
                AuditLogOperation.RotateSandboxClusterSecret => "rotate_sandbox_cluster_secret",
                AuditLogOperation.RunDeploymentOnBehalfOf => "run_deployment_on_behalf_of",
                AuditLogOperation.SendSsoEmailConfirmation => "send_sso_email_confirmation",
                AuditLogOperation.SetAnnotationQueueItemFinal => "set_annotation_queue_item_final",
                AuditLogOperation.SetSandboxClusterDefault => "set_sandbox_cluster_default",
                AuditLogOperation.SetTenantHandle => "set_tenant_handle",
                AuditLogOperation.ShareDataset => "share_dataset",
                AuditLogOperation.ShareRun => "share_run",
                AuditLogOperation.ShareThread => "share_thread",
                AuditLogOperation.StartAgentAuthSecretInput => "start_agent_auth_secret_input",
                AuditLogOperation.StartOauthConnection => "start_oauth_connection",
                AuditLogOperation.StartSandboxClaim => "start_sandbox_claim",
                AuditLogOperation.StartSimulationRun => "start_simulation_run",
                AuditLogOperation.StopSandboxClaim => "stop_sandbox_claim",
                AuditLogOperation.StreamDatasetComparisonView => "stream_dataset_comparison_view",
                AuditLogOperation.StreamFeedbackDelta => "stream_feedback_delta",
                AuditLogOperation.StreamGroupedExperiments => "stream_grouped_experiments",
                AuditLogOperation.SubmitNpsResponse => "submit_nps_response",
                AuditLogOperation.SubmitProductFeedback => "submit_product_feedback",
                AuditLogOperation.SyncExamples => "sync_examples",
                AuditLogOperation.TagSandboxSnapshot => "tag_sandbox_snapshot",
                AuditLogOperation.TestAlertRule => "test_alert_rule",
                AuditLogOperation.TestEvaluator => "test_evaluator",
                AuditLogOperation.TestFleetWebhook => "test_fleet_webhook",
                AuditLogOperation.TestOpGeneric => "test_op_generic",
                AuditLogOperation.TestPromptWebhook => "test_prompt_webhook",
                AuditLogOperation.TestRedTeamConnection => "test_red_team_connection",
                AuditLogOperation.TestWebhookDestination => "test_webhook_destination",
                AuditLogOperation.TriggerFleetManagedToolsMigration => "trigger_fleet_managed_tools_migration",
                AuditLogOperation.TriggerForgeConfiguration => "trigger_forge_configuration",
                AuditLogOperation.UnlinkAgentAuthPrincipalIdentity => "unlink_agent_auth_principal_identity",
                AuditLogOperation.UnmapSandboxWorkspaceCluster => "unmap_sandbox_workspace_cluster",
                AuditLogOperation.UnshareDataset => "unshare_dataset",
                AuditLogOperation.UnshareEntities => "unshare_entities",
                AuditLogOperation.UnshareRun => "unshare_run",
                AuditLogOperation.UnshareThread => "unshare_thread",
                AuditLogOperation.UpdateAccessPolicy => "update_access_policy",
                AuditLogOperation.UpdateAgent => "update_agent",
                AuditLogOperation.UpdateAgentAuthApp => "update_agent_auth_app",
                AuditLogOperation.UpdateAgentAuthConnection => "update_agent_auth_connection",
                AuditLogOperation.UpdateAgentAuthOidcIntegration => "update_agent_auth_oidc_integration",
                AuditLogOperation.UpdateAgentAuthOutboundIdentity => "update_agent_auth_outbound_identity",
                AuditLogOperation.UpdateAgentAuthSettings => "update_agent_auth_settings",
                AuditLogOperation.UpdateAgentPolicy => "update_agent_policy",
                AuditLogOperation.UpdateAgentRuntime => "update_agent_runtime",
                AuditLogOperation.UpdateAlertRule => "update_alert_rule",
                AuditLogOperation.UpdateAnnotationQueue => "update_annotation_queue",
                AuditLogOperation.UpdateAnnotationQueueItem => "update_annotation_queue_item",
                AuditLogOperation.UpdateAnnotationQueueItemReview => "update_annotation_queue_item_review",
                AuditLogOperation.UpdateAnnotationQueueRun => "update_annotation_queue_run",
                AuditLogOperation.UpdateApprovalRule => "update_approval_rule",
                AuditLogOperation.UpdateBasicAuthUser => "update_basic_auth_user",
                AuditLogOperation.UpdateBulkExportDestination => "update_bulk_export_destination",
                AuditLogOperation.UpdateBusinessInfo => "update_business_info",
                AuditLogOperation.UpdateChart => "update_chart",
                AuditLogOperation.UpdateChartSection => "update_chart_section",
                AuditLogOperation.UpdateComputerEnvironment => "update_computer_environment",
                AuditLogOperation.UpdateConnection => "update_connection",
                AuditLogOperation.UpdateCredential => "update_credential",
                AuditLogOperation.UpdateCustomApp => "update_custom_app",
                AuditLogOperation.UpdateCustomAppClaim => "update_custom_app_claim",
                AuditLogOperation.UpdateCustomAppShare => "update_custom_app_share",
                AuditLogOperation.UpdateCustomView => "update_custom_view",
                AuditLogOperation.UpdateDataPlane => "update_data_plane",
                AuditLogOperation.UpdateDataset => "update_dataset",
                AuditLogOperation.UpdateDatasetSplits => "update_dataset_splits",
                AuditLogOperation.UpdateDatasetVersion => "update_dataset_version",
                AuditLogOperation.UpdateDefaultSsoProvisionOrganization => "update_default_sso_provision_organization",
                AuditLogOperation.UpdateDeployment => "update_deployment",
                AuditLogOperation.UpdateDeploymentRunOnBehalfOf => "update_deployment_run_on_behalf_of",
                AuditLogOperation.UpdateEntitlements => "update_entitlements",
                AuditLogOperation.UpdateEvaluator => "update_evaluator",
                AuditLogOperation.UpdateExample => "update_example",
                AuditLogOperation.UpdateExamples => "update_examples",
                AuditLogOperation.UpdateExamplesMetadata => "update_examples_metadata",
                AuditLogOperation.UpdateExperimentViewOverride => "update_experiment_view_override",
                AuditLogOperation.UpdateFederationRule => "update_federation_rule",
                AuditLogOperation.UpdateFeedbackConfig => "update_feedback_config",
                AuditLogOperation.UpdateFeedbackFormula => "update_feedback_formula",
                AuditLogOperation.UpdateFilterView => "update_filter_view",
                AuditLogOperation.UpdateFleetFeedback => "update_fleet_feedback",
                AuditLogOperation.UpdateFleetUsageLimit => "update_fleet_usage_limit",
                AuditLogOperation.UpdateFleetWebhook => "update_fleet_webhook",
                AuditLogOperation.UpdateForgeConfiguration => "update_forge_configuration",
                AuditLogOperation.UpdateGatewayPolicy => "update_gateway_policy",
                AuditLogOperation.UpdateGithubAppConfiguration => "update_github_app_configuration",
                AuditLogOperation.UpdateHubEnvironment => "update_hub_environment",
                AuditLogOperation.UpdateInsightsJob => "update_insights_job",
                AuditLogOperation.UpdateInsightsJobConfig => "update_insights_job_config",
                AuditLogOperation.UpdateLoginMethods => "update_login_methods",
                AuditLogOperation.UpdateMcpGateway => "update_mcp_gateway",
                AuditLogOperation.UpdateMcpOidcConnection => "update_mcp_oidc_connection",
                AuditLogOperation.UpdateMcpProfile => "update_mcp_profile",
                AuditLogOperation.UpdateMcpServer => "update_mcp_server",
                AuditLogOperation.UpdateMcpVendorSettings => "update_mcp_vendor_settings",
                AuditLogOperation.UpdateModelPriceMap => "update_model_price_map",
                AuditLogOperation.UpdateOauthClient => "update_oauth_client",
                AuditLogOperation.UpdateOauthProvider => "update_oauth_provider",
                AuditLogOperation.UpdateOidcIntegration => "update_oidc_integration",
                AuditLogOperation.UpdateOidcSsoSettings => "update_oidc_sso_settings",
                AuditLogOperation.UpdateOnboardingState => "update_onboarding_state",
                AuditLogOperation.UpdateOrgChart => "update_org_chart",
                AuditLogOperation.UpdateOrgChartSection => "update_org_chart_section",
                AuditLogOperation.UpdateOrgMember => "update_org_member",
                AuditLogOperation.UpdateOrgPendingMember => "update_org_pending_member",
                AuditLogOperation.UpdateOrgSecrets => "update_org_secrets",
                AuditLogOperation.UpdateOrganizationInfo => "update_organization_info",
                AuditLogOperation.UpdatePaymentMethod => "update_payment_method",
                AuditLogOperation.UpdatePaymentPlan => "update_payment_plan",
                AuditLogOperation.UpdatePlaygroundSettings => "update_playground_settings",
                AuditLogOperation.UpdatePromptCanvasQuickAction => "update_prompt_canvas_quick_action",
                AuditLogOperation.UpdatePromptWebhook => "update_prompt_webhook",
                AuditLogOperation.UpdateProvisionedSaasOrg => "update_provisioned_saas_org",
                AuditLogOperation.UpdateRedTeamIssue => "update_red_team_issue",
                AuditLogOperation.UpdateRedTeamTarget => "update_red_team_target",
                AuditLogOperation.UpdateRedactionRule => "update_redaction_rule",
                AuditLogOperation.UpdateRedactionSettings => "update_redaction_settings",
                AuditLogOperation.UpdateResourceGrant => "update_resource_grant",
                AuditLogOperation.UpdateRole => "update_role",
                AuditLogOperation.UpdateSandboxClaim => "update_sandbox_claim",
                AuditLogOperation.UpdateSandboxClusterVolumeUuid => "update_sandbox_cluster_volume_uuid",
                AuditLogOperation.UpdateSandboxFunction => "update_sandbox_function",
                AuditLogOperation.UpdateSandboxPolicy => "update_sandbox_policy",
                AuditLogOperation.UpdateSandboxProxyProfile => "update_sandbox_proxy_profile",
                AuditLogOperation.UpdateSandboxRecreateRefusal => "update_sandbox_recreate_refusal",
                AuditLogOperation.UpdateSandboxRegistry => "update_sandbox_registry",
                AuditLogOperation.UpdateSandboxVolume => "update_sandbox_volume",
                AuditLogOperation.UpdateScimGroup => "update_scim_group",
                AuditLogOperation.UpdateScimToken => "update_scim_token",
                AuditLogOperation.UpdateScimUser => "update_scim_user",
                AuditLogOperation.UpdateSelfHostedCustomer => "update_self_hosted_customer",
                AuditLogOperation.UpdateSelfHostedLicense => "update_self_hosted_license",
                AuditLogOperation.UpdateServiceAccount => "update_service_account",
                AuditLogOperation.UpdateServiceKey => "update_service_key",
                AuditLogOperation.UpdateSimulation => "update_simulation",
                AuditLogOperation.UpdateSsoLoginProtocol => "update_sso_login_protocol",
                AuditLogOperation.UpdateSsoSettings => "update_sso_settings",
                AuditLogOperation.UpdateTagKey => "update_tag_key",
                AuditLogOperation.UpdateTagValue => "update_tag_value",
                AuditLogOperation.UpdateTaskset => "update_taskset",
                AuditLogOperation.UpdateTeam => "update_team",
                AuditLogOperation.UpdateTeamWorkspaceGrant => "update_team_workspace_grant",
                AuditLogOperation.UpdateTool => "update_tool",
                AuditLogOperation.UpdateTraceFlightScore => "update_trace_flight_score",
                AuditLogOperation.UpdateTracerSession => "update_tracer_session",
                AuditLogOperation.UpdateTtlSettings => "update_ttl_settings",
                AuditLogOperation.UpdateUsageLimit => "update_usage_limit",
                AuditLogOperation.UpdateUserGroup => "update_user_group",
                AuditLogOperation.UpdateUserGroupWorkspaceGrant => "update_user_group_workspace_grant",
                AuditLogOperation.UpdateWebhookDestination => "update_webhook_destination",
                AuditLogOperation.UpdateWorkspace => "update_workspace",
                AuditLogOperation.UpdateWorkspaceMember => "update_workspace_member",
                AuditLogOperation.UpdateWorkspacePatAccessPolicy => "update_workspace_pat_access_policy",
                AuditLogOperation.UpdateWorkspacePendingMember => "update_workspace_pending_member",
                AuditLogOperation.UpdateWorkspaceSecrets => "update_workspace_secrets",
                AuditLogOperation.UploadSimulationAgentServiceGraph => "upload_simulation_agent_service_graph",
                AuditLogOperation.UploadSimulationRunAgentServiceGraph => "upload_simulation_run_agent_service_graph",
                AuditLogOperation.UploadSimulationRunArtifacts => "upload_simulation_run_artifacts",
                AuditLogOperation.UploadSimulationRunTask => "upload_simulation_run_task",
                AuditLogOperation.UploadSimulationRunWorld => "upload_simulation_run_world",
                AuditLogOperation.UploadSimulationTask => "upload_simulation_task",
                AuditLogOperation.UploadSimulationWorld => "upload_simulation_world",
                AuditLogOperation.UploadTasksetRunArtifacts => "upload_taskset_run_artifacts",
                AuditLogOperation.UpsertBuiltinOauthApp => "upsert_builtin_oauth_app",
                AuditLogOperation.UpsertFeatureDefaultModel => "upsert_feature_default_model",
                AuditLogOperation.UpsertFeatureDisabledModel => "upsert_feature_disabled_model",
                AuditLogOperation.UpsertGithubAppConfiguration => "upsert_github_app_configuration",
                AuditLogOperation.UpsertGitlabConnection => "upsert_gitlab_connection",
                AuditLogOperation.UpsertRoleRestriction => "upsert_role_restriction",
                AuditLogOperation.UpsertSlackAppConfiguration => "upsert_slack_app_configuration",
                AuditLogOperation.UpsertWorkspaceSecret => "upsert_workspace_secret",
                AuditLogOperation.ValidateExample => "validate_example",
                AuditLogOperation.ValidateExamples => "validate_examples",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AuditLogOperation? ToEnum(string value)
        {
            return value switch
            {
                "access_resource_with_oversight" => AuditLogOperation.AccessResourceWithOversight,
                "act_on_deployment_on_behalf_of" => AuditLogOperation.ActOnDeploymentOnBehalfOf,
                "activate_sandbox_cluster" => AuditLogOperation.ActivateSandboxCluster,
                "add_annotation_queue_reviewer" => AuditLogOperation.AddAnnotationQueueReviewer,
                "add_basic_auth_users_to_org" => AuditLogOperation.AddBasicAuthUsersToOrg,
                "add_items_to_annotation_queue" => AuditLogOperation.AddItemsToAnnotationQueue,
                "add_member_to_workspace" => AuditLogOperation.AddMemberToWorkspace,
                "add_members_to_workspace_batch" => AuditLogOperation.AddMembersToWorkspaceBatch,
                "add_runs_to_annotation_queue" => AuditLogOperation.AddRunsToAnnotationQueue,
                "add_team_members" => AuditLogOperation.AddTeamMembers,
                "add_user_group_members" => AuditLogOperation.AddUserGroupMembers,
                "archive_computer_environment" => AuditLogOperation.ArchiveComputerEnvironment,
                "attach_access_policies" => AuditLogOperation.AttachAccessPolicies,
                "attach_team_access_policy" => AuditLogOperation.AttachTeamAccessPolicy,
                "attach_user_group_access_policy" => AuditLogOperation.AttachUserGroupAccessPolicy,
                "batch_delete_sandbox_claims" => AuditLogOperation.BatchDeleteSandboxClaims,
                "batch_query_runs" => AuditLogOperation.BatchQueryRuns,
                "batch_query_trace_messages" => AuditLogOperation.BatchQueryTraceMessages,
                "bulk_delete_custom_apps" => AuditLogOperation.BulkDeleteCustomApps,
                "bulk_delete_evaluators" => AuditLogOperation.BulkDeleteEvaluators,
                "cancel_bulk_export" => AuditLogOperation.CancelBulkExport,
                "cancel_deployment_runs" => AuditLogOperation.CancelDeploymentRuns,
                "cancel_red_team_run" => AuditLogOperation.CancelRedTeamRun,
                "cancel_simulation_build" => AuditLogOperation.CancelSimulationBuild,
                "cancel_simulation_run" => AuditLogOperation.CancelSimulationRun,
                "cancel_taskset_build" => AuditLogOperation.CancelTasksetBuild,
                "cancel_taskset_run" => AuditLogOperation.CancelTasksetRun,
                "capture_sandbox_snapshot" => AuditLogOperation.CaptureSandboxSnapshot,
                "claim_pending_organization_invite" => AuditLogOperation.ClaimPendingOrganizationInvite,
                "claim_pending_workspace_invite" => AuditLogOperation.ClaimPendingWorkspaceInvite,
                "clear_annotation_queue_item_final" => AuditLogOperation.ClearAnnotationQueueItemFinal,
                "clone_chart_section" => AuditLogOperation.CloneChartSection,
                "clone_dataset" => AuditLogOperation.CloneDataset,
                "clone_sandbox_volume" => AuditLogOperation.CloneSandboxVolume,
                "complete_oauth_connection" => AuditLogOperation.CompleteOauthConnection,
                "confirm_oauth_connection" => AuditLogOperation.ConfirmOauthConnection,
                "confirm_payment_checkout_session" => AuditLogOperation.ConfirmPaymentCheckoutSession,
                "confirm_sso_user_email" => AuditLogOperation.ConfirmSsoUserEmail,
                "connect_gateway_vendor_admin_key" => AuditLogOperation.ConnectGatewayVendorAdminKey,
                "cordon_sandbox_cluster" => AuditLogOperation.CordonSandboxCluster,
                "count_examples" => AuditLogOperation.CountExamples,
                "create_access_policy" => AuditLogOperation.CreateAccessPolicy,
                "create_agent" => AuditLogOperation.CreateAgent,
                "create_agent_auth_app" => AuditLogOperation.CreateAgentAuthApp,
                "create_agent_auth_app_installation" => AuditLogOperation.CreateAgentAuthAppInstallation,
                "create_agent_auth_connection" => AuditLogOperation.CreateAgentAuthConnection,
                "create_agent_auth_oidc_integration" => AuditLogOperation.CreateAgentAuthOidcIntegration,
                "create_agent_auth_outbound_identity" => AuditLogOperation.CreateAgentAuthOutboundIdentity,
                "create_agent_environment" => AuditLogOperation.CreateAgentEnvironment,
                "create_agent_environment_api_key" => AuditLogOperation.CreateAgentEnvironmentApiKey,
                "create_agent_federated_login" => AuditLogOperation.CreateAgentFederatedLogin,
                "create_agent_policy" => AuditLogOperation.CreateAgentPolicy,
                "create_agent_runtime_binding" => AuditLogOperation.CreateAgentRuntimeBinding,
                "create_alert_rule" => AuditLogOperation.CreateAlertRule,
                "create_annotation_queue" => AuditLogOperation.CreateAnnotationQueue,
                "create_annotation_queue_item_status" => AuditLogOperation.CreateAnnotationQueueItemStatus,
                "create_annotation_queue_run_status" => AuditLogOperation.CreateAnnotationQueueRunStatus,
                "create_api_key" => AuditLogOperation.CreateApiKey,
                "create_approval_rule" => AuditLogOperation.CreateApprovalRule,
                "create_bulk_export" => AuditLogOperation.CreateBulkExport,
                "create_bulk_export_destination" => AuditLogOperation.CreateBulkExportDestination,
                "create_channel_subscription" => AuditLogOperation.CreateChannelSubscription,
                "create_chart" => AuditLogOperation.CreateChart,
                "create_chart_section" => AuditLogOperation.CreateChartSection,
                "create_commit" => AuditLogOperation.CreateCommit,
                "create_comparative_experiment" => AuditLogOperation.CreateComparativeExperiment,
                "create_computer_environment" => AuditLogOperation.CreateComputerEnvironment,
                "create_connection" => AuditLogOperation.CreateConnection,
                "create_credential" => AuditLogOperation.CreateCredential,
                "create_csv_dataset" => AuditLogOperation.CreateCsvDataset,
                "create_custom_app" => AuditLogOperation.CreateCustomApp,
                "create_custom_app_editing_credential" => AuditLogOperation.CreateCustomAppEditingCredential,
                "create_custom_app_editing_sandbox" => AuditLogOperation.CreateCustomAppEditingSandbox,
                "create_custom_view" => AuditLogOperation.CreateCustomView,
                "create_data_plane" => AuditLogOperation.CreateDataPlane,
                "create_dataset" => AuditLogOperation.CreateDataset,
                "create_deployment" => AuditLogOperation.CreateDeployment,
                "create_deployments_github_repository" => AuditLogOperation.CreateDeploymentsGithubRepository,
                "create_directory_commit" => AuditLogOperation.CreateDirectoryCommit,
                "create_evaluator" => AuditLogOperation.CreateEvaluator,
                "create_example" => AuditLogOperation.CreateExample,
                "create_examples" => AuditLogOperation.CreateExamples,
                "create_experiment_via_upload" => AuditLogOperation.CreateExperimentViaUpload,
                "create_experiment_view_override" => AuditLogOperation.CreateExperimentViewOverride,
                "create_federation_rule" => AuditLogOperation.CreateFederationRule,
                "create_feedback" => AuditLogOperation.CreateFeedback,
                "create_feedback_config" => AuditLogOperation.CreateFeedbackConfig,
                "create_feedback_formula" => AuditLogOperation.CreateFeedbackFormula,
                "create_filter_view" => AuditLogOperation.CreateFilterView,
                "create_fleet_usage_limit" => AuditLogOperation.CreateFleetUsageLimit,
                "create_fleet_webhook" => AuditLogOperation.CreateFleetWebhook,
                "create_forge_configuration" => AuditLogOperation.CreateForgeConfiguration,
                "create_gateway_policy" => AuditLogOperation.CreateGatewayPolicy,
                "create_hub_environment" => AuditLogOperation.CreateHubEnvironment,
                "create_insights_job" => AuditLogOperation.CreateInsightsJob,
                "create_insights_job_config" => AuditLogOperation.CreateInsightsJobConfig,
                "create_license_share_link" => AuditLogOperation.CreateLicenseShareLink,
                "create_mcp_credential_session" => AuditLogOperation.CreateMcpCredentialSession,
                "create_mcp_gateway" => AuditLogOperation.CreateMcpGateway,
                "create_mcp_profile" => AuditLogOperation.CreateMcpProfile,
                "create_mcp_server" => AuditLogOperation.CreateMcpServer,
                "create_mcp_vendor_settings" => AuditLogOperation.CreateMcpVendorSettings,
                "create_model_price_map" => AuditLogOperation.CreateModelPriceMap,
                "create_oauth_client" => AuditLogOperation.CreateOauthClient,
                "create_oauth_provider" => AuditLogOperation.CreateOauthProvider,
                "create_oidc_integration" => AuditLogOperation.CreateOidcIntegration,
                "create_oidc_sso_settings" => AuditLogOperation.CreateOidcSsoSettings,
                "create_onboarding_state" => AuditLogOperation.CreateOnboardingState,
                "create_org_chart" => AuditLogOperation.CreateOrgChart,
                "create_org_chart_section" => AuditLogOperation.CreateOrgChartSection,
                "create_organization" => AuditLogOperation.CreateOrganization,
                "create_payment_account_link" => AuditLogOperation.CreatePaymentAccountLink,
                "create_payment_checkout_session" => AuditLogOperation.CreatePaymentCheckoutSession,
                "create_payment_setup_intent" => AuditLogOperation.CreatePaymentSetupIntent,
                "create_personal_access_token" => AuditLogOperation.CreatePersonalAccessToken,
                "create_playground_experiment" => AuditLogOperation.CreatePlaygroundExperiment,
                "create_playground_settings" => AuditLogOperation.CreatePlaygroundSettings,
                "create_prompt_canvas_quick_action" => AuditLogOperation.CreatePromptCanvasQuickAction,
                "create_prompt_webhook" => AuditLogOperation.CreatePromptWebhook,
                "create_provisioned_saas_org" => AuditLogOperation.CreateProvisionedSaasOrg,
                "create_red_team_run" => AuditLogOperation.CreateRedTeamRun,
                "create_red_team_target" => AuditLogOperation.CreateRedTeamTarget,
                "create_redaction_rule" => AuditLogOperation.CreateRedactionRule,
                "create_resource_grant" => AuditLogOperation.CreateResourceGrant,
                "create_role" => AuditLogOperation.CreateRole,
                "create_sandbox_claim" => AuditLogOperation.CreateSandboxClaim,
                "create_sandbox_function" => AuditLogOperation.CreateSandboxFunction,
                "create_sandbox_policy" => AuditLogOperation.CreateSandboxPolicy,
                "create_sandbox_proxy_profile" => AuditLogOperation.CreateSandboxProxyProfile,
                "create_sandbox_registry" => AuditLogOperation.CreateSandboxRegistry,
                "create_sandbox_snapshot" => AuditLogOperation.CreateSandboxSnapshot,
                "create_sandbox_volume" => AuditLogOperation.CreateSandboxVolume,
                "create_scim_group" => AuditLogOperation.CreateScimGroup,
                "create_scim_token" => AuditLogOperation.CreateScimToken,
                "create_scim_user" => AuditLogOperation.CreateScimUser,
                "create_self_hosted_customer" => AuditLogOperation.CreateSelfHostedCustomer,
                "create_service_account" => AuditLogOperation.CreateServiceAccount,
                "create_service_key" => AuditLogOperation.CreateServiceKey,
                "create_simulation" => AuditLogOperation.CreateSimulation,
                "create_simulation_build_reply" => AuditLogOperation.CreateSimulationBuildReply,
                "create_simulation_flag_or_blocker" => AuditLogOperation.CreateSimulationFlagOrBlocker,
                "create_simulation_run" => AuditLogOperation.CreateSimulationRun,
                "create_simulation_version" => AuditLogOperation.CreateSimulationVersion,
                "create_snowflake_installation" => AuditLogOperation.CreateSnowflakeInstallation,
                "create_sso_settings" => AuditLogOperation.CreateSsoSettings,
                "create_tag_key" => AuditLogOperation.CreateTagKey,
                "create_tag_value" => AuditLogOperation.CreateTagValue,
                "create_tagging" => AuditLogOperation.CreateTagging,
                "create_taskset" => AuditLogOperation.CreateTaskset,
                "create_taskset_build_reply" => AuditLogOperation.CreateTasksetBuildReply,
                "create_taskset_run" => AuditLogOperation.CreateTasksetRun,
                "create_taskset_task" => AuditLogOperation.CreateTasksetTask,
                "create_taskset_task_version" => AuditLogOperation.CreateTasksetTaskVersion,
                "create_taskset_version" => AuditLogOperation.CreateTasksetVersion,
                "create_taskset_world" => AuditLogOperation.CreateTasksetWorld,
                "create_taskset_world_version" => AuditLogOperation.CreateTasksetWorldVersion,
                "create_team" => AuditLogOperation.CreateTeam,
                "create_team_workspace_grant" => AuditLogOperation.CreateTeamWorkspaceGrant,
                "create_tenant" => AuditLogOperation.CreateTenant,
                "create_tool" => AuditLogOperation.CreateTool,
                "create_tracer_session" => AuditLogOperation.CreateTracerSession,
                "create_user_group" => AuditLogOperation.CreateUserGroup,
                "create_user_group_workspace_grant" => AuditLogOperation.CreateUserGroupWorkspaceGrant,
                "create_webhook_destination" => AuditLogOperation.CreateWebhookDestination,
                "create_workspace" => AuditLogOperation.CreateWorkspace,
                "decide_approval_request" => AuditLogOperation.DecideApprovalRequest,
                "delete_access_policy" => AuditLogOperation.DeleteAccessPolicy,
                "delete_agent" => AuditLogOperation.DeleteAgent,
                "delete_agent_auth_app" => AuditLogOperation.DeleteAgentAuthApp,
                "delete_agent_auth_app_installation" => AuditLogOperation.DeleteAgentAuthAppInstallation,
                "delete_agent_auth_connection" => AuditLogOperation.DeleteAgentAuthConnection,
                "delete_agent_auth_oidc_integration" => AuditLogOperation.DeleteAgentAuthOidcIntegration,
                "delete_agent_auth_outbound_identity" => AuditLogOperation.DeleteAgentAuthOutboundIdentity,
                "delete_agent_environment_api_key" => AuditLogOperation.DeleteAgentEnvironmentApiKey,
                "delete_agent_federated_login" => AuditLogOperation.DeleteAgentFederatedLogin,
                "delete_agent_policy" => AuditLogOperation.DeleteAgentPolicy,
                "delete_alert_rule" => AuditLogOperation.DeleteAlertRule,
                "delete_annotation_queue" => AuditLogOperation.DeleteAnnotationQueue,
                "delete_annotation_queue_item" => AuditLogOperation.DeleteAnnotationQueueItem,
                "delete_annotation_queue_run" => AuditLogOperation.DeleteAnnotationQueueRun,
                "delete_annotation_queue_runs" => AuditLogOperation.DeleteAnnotationQueueRuns,
                "delete_annotation_queues" => AuditLogOperation.DeleteAnnotationQueues,
                "delete_api_key" => AuditLogOperation.DeleteApiKey,
                "delete_approval_rule" => AuditLogOperation.DeleteApprovalRule,
                "delete_builtin_oauth_app" => AuditLogOperation.DeleteBuiltinOauthApp,
                "delete_bulk_export_destination" => AuditLogOperation.DeleteBulkExportDestination,
                "delete_channel_subscription" => AuditLogOperation.DeleteChannelSubscription,
                "delete_chart" => AuditLogOperation.DeleteChart,
                "delete_chart_section" => AuditLogOperation.DeleteChartSection,
                "delete_comparative_experiment" => AuditLogOperation.DeleteComparativeExperiment,
                "delete_connection" => AuditLogOperation.DeleteConnection,
                "delete_credential" => AuditLogOperation.DeleteCredential,
                "delete_custom_app" => AuditLogOperation.DeleteCustomApp,
                "delete_custom_app_editing_sandbox" => AuditLogOperation.DeleteCustomAppEditingSandbox,
                "delete_custom_view" => AuditLogOperation.DeleteCustomView,
                "delete_data_plane" => AuditLogOperation.DeleteDataPlane,
                "delete_dataset" => AuditLogOperation.DeleteDataset,
                "delete_datasets" => AuditLogOperation.DeleteDatasets,
                "delete_deployment" => AuditLogOperation.DeleteDeployment,
                "delete_directory" => AuditLogOperation.DeleteDirectory,
                "delete_entitlements" => AuditLogOperation.DeleteEntitlements,
                "delete_evaluator" => AuditLogOperation.DeleteEvaluator,
                "delete_example" => AuditLogOperation.DeleteExample,
                "delete_examples" => AuditLogOperation.DeleteExamples,
                "delete_experiment_view_override" => AuditLogOperation.DeleteExperimentViewOverride,
                "delete_feature_default_model" => AuditLogOperation.DeleteFeatureDefaultModel,
                "delete_feature_disabled_model" => AuditLogOperation.DeleteFeatureDisabledModel,
                "delete_federation_rule" => AuditLogOperation.DeleteFederationRule,
                "delete_feedback_config" => AuditLogOperation.DeleteFeedbackConfig,
                "delete_feedback_formula" => AuditLogOperation.DeleteFeedbackFormula,
                "delete_filter_view" => AuditLogOperation.DeleteFilterView,
                "delete_fleet_feedback" => AuditLogOperation.DeleteFleetFeedback,
                "delete_fleet_usage_limit" => AuditLogOperation.DeleteFleetUsageLimit,
                "delete_fleet_webhook" => AuditLogOperation.DeleteFleetWebhook,
                "delete_forge_configuration" => AuditLogOperation.DeleteForgeConfiguration,
                "delete_gateway_policy" => AuditLogOperation.DeleteGatewayPolicy,
                "delete_github_app_configuration" => AuditLogOperation.DeleteGithubAppConfiguration,
                "delete_gitlab_connection" => AuditLogOperation.DeleteGitlabConnection,
                "delete_hub_environment" => AuditLogOperation.DeleteHubEnvironment,
                "delete_insights_job" => AuditLogOperation.DeleteInsightsJob,
                "delete_insights_job_config" => AuditLogOperation.DeleteInsightsJobConfig,
                "delete_mcp_gateway" => AuditLogOperation.DeleteMcpGateway,
                "delete_mcp_oidc_connection" => AuditLogOperation.DeleteMcpOidcConnection,
                "delete_mcp_profile" => AuditLogOperation.DeleteMcpProfile,
                "delete_mcp_server" => AuditLogOperation.DeleteMcpServer,
                "delete_mcp_vendor_settings" => AuditLogOperation.DeleteMcpVendorSettings,
                "delete_model_price_map" => AuditLogOperation.DeleteModelPriceMap,
                "delete_oauth_client" => AuditLogOperation.DeleteOauthClient,
                "delete_oauth_provider" => AuditLogOperation.DeleteOauthProvider,
                "delete_oidc_integration" => AuditLogOperation.DeleteOidcIntegration,
                "delete_oidc_sso_login_method" => AuditLogOperation.DeleteOidcSsoLoginMethod,
                "delete_oidc_sso_settings" => AuditLogOperation.DeleteOidcSsoSettings,
                "delete_org_chart" => AuditLogOperation.DeleteOrgChart,
                "delete_org_chart_section" => AuditLogOperation.DeleteOrgChartSection,
                "delete_org_member" => AuditLogOperation.DeleteOrgMember,
                "delete_org_pending_member" => AuditLogOperation.DeleteOrgPendingMember,
                "delete_organization" => AuditLogOperation.DeleteOrganization,
                "delete_pending_organization_invite" => AuditLogOperation.DeletePendingOrganizationInvite,
                "delete_pending_workspace_invite" => AuditLogOperation.DeletePendingWorkspaceInvite,
                "delete_personal_access_token" => AuditLogOperation.DeletePersonalAccessToken,
                "delete_playground_settings" => AuditLogOperation.DeletePlaygroundSettings,
                "delete_prompt_canvas_quick_action" => AuditLogOperation.DeletePromptCanvasQuickAction,
                "delete_prompt_webhook" => AuditLogOperation.DeletePromptWebhook,
                "delete_redaction_rule" => AuditLogOperation.DeleteRedactionRule,
                "delete_resource_grant" => AuditLogOperation.DeleteResourceGrant,
                "delete_role" => AuditLogOperation.DeleteRole,
                "delete_runs" => AuditLogOperation.DeleteRuns,
                "delete_sandbox_claim" => AuditLogOperation.DeleteSandboxClaim,
                "delete_sandbox_function" => AuditLogOperation.DeleteSandboxFunction,
                "delete_sandbox_policy" => AuditLogOperation.DeleteSandboxPolicy,
                "delete_sandbox_proxy_profile" => AuditLogOperation.DeleteSandboxProxyProfile,
                "delete_sandbox_registry" => AuditLogOperation.DeleteSandboxRegistry,
                "delete_sandbox_snapshot" => AuditLogOperation.DeleteSandboxSnapshot,
                "delete_sandbox_volume" => AuditLogOperation.DeleteSandboxVolume,
                "delete_scim_group" => AuditLogOperation.DeleteScimGroup,
                "delete_scim_token" => AuditLogOperation.DeleteScimToken,
                "delete_scim_user" => AuditLogOperation.DeleteScimUser,
                "delete_service_account" => AuditLogOperation.DeleteServiceAccount,
                "delete_service_key" => AuditLogOperation.DeleteServiceKey,
                "delete_simulation" => AuditLogOperation.DeleteSimulation,
                "delete_simulation_run_task" => AuditLogOperation.DeleteSimulationRunTask,
                "delete_simulation_task" => AuditLogOperation.DeleteSimulationTask,
                "delete_slack_app_configuration" => AuditLogOperation.DeleteSlackAppConfiguration,
                "delete_sso_settings" => AuditLogOperation.DeleteSsoSettings,
                "delete_tag_key" => AuditLogOperation.DeleteTagKey,
                "delete_tag_value" => AuditLogOperation.DeleteTagValue,
                "delete_tagging" => AuditLogOperation.DeleteTagging,
                "delete_taskset" => AuditLogOperation.DeleteTaskset,
                "delete_taskset_task" => AuditLogOperation.DeleteTasksetTask,
                "delete_team" => AuditLogOperation.DeleteTeam,
                "delete_team_workspace_grant" => AuditLogOperation.DeleteTeamWorkspaceGrant,
                "delete_tool" => AuditLogOperation.DeleteTool,
                "delete_tracer_session" => AuditLogOperation.DeleteTracerSession,
                "delete_tracer_sessions" => AuditLogOperation.DeleteTracerSessions,
                "delete_usage_limit" => AuditLogOperation.DeleteUsageLimit,
                "delete_user_group" => AuditLogOperation.DeleteUserGroup,
                "delete_user_group_workspace_grant" => AuditLogOperation.DeleteUserGroupWorkspaceGrant,
                "delete_webhook_destination" => AuditLogOperation.DeleteWebhookDestination,
                "delete_workspace" => AuditLogOperation.DeleteWorkspace,
                "delete_workspace_member" => AuditLogOperation.DeleteWorkspaceMember,
                "delete_workspace_pending_member" => AuditLogOperation.DeleteWorkspacePendingMember,
                "delete_workspace_secret" => AuditLogOperation.DeleteWorkspaceSecret,
                "deploy_sandbox_function" => AuditLogOperation.DeploySandboxFunction,
                "detach_access_policies" => AuditLogOperation.DetachAccessPolicies,
                "detach_team_access_policy" => AuditLogOperation.DetachTeamAccessPolicy,
                "detach_user_group_access_policy" => AuditLogOperation.DetachUserGroupAccessPolicy,
                "diff_dataset_versions" => AuditLogOperation.DiffDatasetVersions,
                "disable_agent_environment" => AuditLogOperation.DisableAgentEnvironment,
                "disable_snowflake_installation" => AuditLogOperation.DisableSnowflakeInstallation,
                "disconnect_gateway_vendor_admin_key" => AuditLogOperation.DisconnectGatewayVendorAdminKey,
                "download_custom_app_source" => AuditLogOperation.DownloadCustomAppSource,
                "download_dataset" => AuditLogOperation.DownloadDataset,
                "download_simulation_bundle" => AuditLogOperation.DownloadSimulationBundle,
                "download_simulation_run_artifacts" => AuditLogOperation.DownloadSimulationRunArtifacts,
                "download_simulation_run_bundle" => AuditLogOperation.DownloadSimulationRunBundle,
                "download_taskset_bundle" => AuditLogOperation.DownloadTasksetBundle,
                "download_taskset_run_artifacts" => AuditLogOperation.DownloadTasksetRunArtifacts,
                "enable_agent_environment" => AuditLogOperation.EnableAgentEnvironment,
                "evaluate_experiment" => AuditLogOperation.EvaluateExperiment,
                "exchange_agent_auth_outbound_identity_token" => AuditLogOperation.ExchangeAgentAuthOutboundIdentityToken,
                "exchange_workload_token" => AuditLogOperation.ExchangeWorkloadToken,
                "execute_custom_code" => AuditLogOperation.ExecuteCustomCode,
                "export_annotation_queue" => AuditLogOperation.ExportAnnotationQueue,
                "export_granular_usage_deployments_csv" => AuditLogOperation.ExportGranularUsageDeploymentsCsv,
                "export_granular_usage_traces_csv" => AuditLogOperation.ExportGranularUsageTracesCsv,
                "export_usage_backfill_csv" => AuditLogOperation.ExportUsageBackfillCsv,
                "finish_sandbox_cluster_rotation" => AuditLogOperation.FinishSandboxClusterRotation,
                "forget_sandbox_cluster" => AuditLogOperation.ForgetSandboxCluster,
                "generate_dataset" => AuditLogOperation.GenerateDataset,
                "generate_insights_job_config" => AuditLogOperation.GenerateInsightsJobConfig,
                "generate_runs_query" => AuditLogOperation.GenerateRunsQuery,
                "generate_sandbox_download_url" => AuditLogOperation.GenerateSandboxDownloadUrl,
                "generate_sandbox_function_token" => AuditLogOperation.GenerateSandboxFunctionToken,
                "generate_sandbox_service_url" => AuditLogOperation.GenerateSandboxServiceUrl,
                "generate_shared_dataset_query" => AuditLogOperation.GenerateSharedDatasetQuery,
                "get_annotation_queue" => AuditLogOperation.GetAnnotationQueue,
                "get_annotation_queue_archived_size" => AuditLogOperation.GetAnnotationQueueArchivedSize,
                "get_annotation_queue_item_reviews" => AuditLogOperation.GetAnnotationQueueItemReviews,
                "get_annotation_queue_items" => AuditLogOperation.GetAnnotationQueueItems,
                "get_annotation_queue_reviewers" => AuditLogOperation.GetAnnotationQueueReviewers,
                "get_annotation_queue_run" => AuditLogOperation.GetAnnotationQueueRun,
                "get_annotation_queue_runs" => AuditLogOperation.GetAnnotationQueueRuns,
                "get_annotation_queue_size" => AuditLogOperation.GetAnnotationQueueSize,
                "get_annotation_queue_total_size" => AuditLogOperation.GetAnnotationQueueTotalSize,
                "get_annotation_queues_for_run" => AuditLogOperation.GetAnnotationQueuesForRun,
                "get_audit_logs" => AuditLogOperation.GetAuditLogs,
                "get_bulk_export" => AuditLogOperation.GetBulkExport,
                "get_bulk_export_run" => AuditLogOperation.GetBulkExportRun,
                "get_bulk_export_runs" => AuditLogOperation.GetBulkExportRuns,
                "get_bulk_export_runs_filtered" => AuditLogOperation.GetBulkExportRunsFiltered,
                "get_company_info" => AuditLogOperation.GetCompanyInfo,
                "get_dataset_comparison_view" => AuditLogOperation.GetDatasetComparisonView,
                "get_dataset_version" => AuditLogOperation.GetDatasetVersion,
                "get_dataset_versions" => AuditLogOperation.GetDatasetVersions,
                "get_entitlements" => AuditLogOperation.GetEntitlements,
                "get_example" => AuditLogOperation.GetExample,
                "get_experiment_view_override" => AuditLogOperation.GetExperimentViewOverride,
                "get_experiment_view_overrides" => AuditLogOperation.GetExperimentViewOverrides,
                "get_feedback_formula" => AuditLogOperation.GetFeedbackFormula,
                "get_filter_view" => AuditLogOperation.GetFilterView,
                "get_granular_usage_deployments" => AuditLogOperation.GetGranularUsageDeployments,
                "get_granular_usage_traces" => AuditLogOperation.GetGranularUsageTraces,
                "get_insights_job" => AuditLogOperation.GetInsightsJob,
                "get_insights_job_runs" => AuditLogOperation.GetInsightsJobRuns,
                "get_login_methods" => AuditLogOperation.GetLoginMethods,
                "get_mcp_tools" => AuditLogOperation.GetMcpTools,
                "get_onboarding_state" => AuditLogOperation.GetOnboardingState,
                "get_org_dashboard" => AuditLogOperation.GetOrgDashboard,
                "get_org_usage" => AuditLogOperation.GetOrgUsage,
                "get_org_usage_limits" => AuditLogOperation.GetOrgUsageLimits,
                "get_organization_billing_info" => AuditLogOperation.GetOrganizationBillingInfo,
                "get_organization_info" => AuditLogOperation.GetOrganizationInfo,
                "get_pairwise_queue" => AuditLogOperation.GetPairwiseQueue,
                "get_provisioned_saas_org" => AuditLogOperation.GetProvisionedSaasOrg,
                "get_run_cluster" => AuditLogOperation.GetRunCluster,
                "get_run_url" => AuditLogOperation.GetRunUrl,
                "get_sandbox_claim" => AuditLogOperation.GetSandboxClaim,
                "get_sandbox_claim_status" => AuditLogOperation.GetSandboxClaimStatus,
                "get_sandbox_function" => AuditLogOperation.GetSandboxFunction,
                "get_sandbox_function_logs" => AuditLogOperation.GetSandboxFunctionLogs,
                "get_sandbox_registry" => AuditLogOperation.GetSandboxRegistry,
                "get_sandbox_snapshot" => AuditLogOperation.GetSandboxSnapshot,
                "get_sandbox_volume" => AuditLogOperation.GetSandboxVolume,
                "get_self_hosted_customer" => AuditLogOperation.GetSelfHostedCustomer,
                "get_service_account" => AuditLogOperation.GetServiceAccount,
                "get_shared_examples_count" => AuditLogOperation.GetSharedExamplesCount,
                "get_shared_tokens" => AuditLogOperation.GetSharedTokens,
                "get_simulation_file_content" => AuditLogOperation.GetSimulationFileContent,
                "get_sso_settings" => AuditLogOperation.GetSsoSettings,
                "get_sso_settings_current" => AuditLogOperation.GetSsoSettingsCurrent,
                "get_tag_key" => AuditLogOperation.GetTagKey,
                "get_tag_value" => AuditLogOperation.GetTagValue,
                "get_taskset_task_file_content" => AuditLogOperation.GetTasksetTaskFileContent,
                "get_taskset_world_file_content" => AuditLogOperation.GetTasksetWorldFileContent,
                "get_usage_limits" => AuditLogOperation.GetUsageLimits,
                "get_workspace_stats" => AuditLogOperation.GetWorkspaceStats,
                "get_workspace_usage_limits_info" => AuditLogOperation.GetWorkspaceUsageLimitsInfo,
                "invalidate_mcp_tools_cache" => AuditLogOperation.InvalidateMcpToolsCache,
                "invite_provisioned_org_member" => AuditLogOperation.InviteProvisionedOrgMember,
                "invite_user_to_org" => AuditLogOperation.InviteUserToOrg,
                "invite_users_to_org_batch" => AuditLogOperation.InviteUsersToOrgBatch,
                "invoke_gateway" => AuditLogOperation.InvokeGateway,
                "invoke_mcp_gateway" => AuditLogOperation.InvokeMcpGateway,
                "invoke_mcp_server" => AuditLogOperation.InvokeMcpServer,
                "issue_agent_auth_outbound_identity_token" => AuditLogOperation.IssueAgentAuthOutboundIdentityToken,
                "link_agent_auth_principal_identity" => AuditLogOperation.LinkAgentAuthPrincipalIdentity,
                "list_access_policies" => AuditLogOperation.ListAccessPolicies,
                "list_all_org_personal_access_tokens" => AuditLogOperation.ListAllOrgPersonalAccessTokens,
                "list_annotation_queues" => AuditLogOperation.ListAnnotationQueues,
                "list_bulk_export_destinations" => AuditLogOperation.ListBulkExportDestinations,
                "list_bulk_exports" => AuditLogOperation.ListBulkExports,
                "list_chart_sections" => AuditLogOperation.ListChartSections,
                "list_custom_apps" => AuditLogOperation.ListCustomApps,
                "list_dataset_versions" => AuditLogOperation.ListDatasetVersions,
                "list_datasets" => AuditLogOperation.ListDatasets,
                "list_examples" => AuditLogOperation.ListExamples,
                "list_feedback_configs" => AuditLogOperation.ListFeedbackConfigs,
                "list_feedback_formulas" => AuditLogOperation.ListFeedbackFormulas,
                "list_filter_views" => AuditLogOperation.ListFilterViews,
                "list_github_thread_outcomes" => AuditLogOperation.ListGithubThreadOutcomes,
                "list_insights_job_configs" => AuditLogOperation.ListInsightsJobConfigs,
                "list_insights_jobs" => AuditLogOperation.ListInsightsJobs,
                "list_org_members" => AuditLogOperation.ListOrgMembers,
                "list_org_personal_access_tokens" => AuditLogOperation.ListOrgPersonalAccessTokens,
                "list_org_resources" => AuditLogOperation.ListOrgResources,
                "list_org_service_keys" => AuditLogOperation.ListOrgServiceKeys,
                "list_organization_roles" => AuditLogOperation.ListOrganizationRoles,
                "list_organizations" => AuditLogOperation.ListOrganizations,
                "list_pairwise_entries" => AuditLogOperation.ListPairwiseEntries,
                "list_pairwise_queues" => AuditLogOperation.ListPairwiseQueues,
                "list_pending_organization_invites" => AuditLogOperation.ListPendingOrganizationInvites,
                "list_pending_workspace_invites" => AuditLogOperation.ListPendingWorkspaceInvites,
                "list_permissions" => AuditLogOperation.ListPermissions,
                "list_rules" => AuditLogOperation.ListRules,
                "list_sandbox_claims" => AuditLogOperation.ListSandboxClaims,
                "list_sandbox_functions" => AuditLogOperation.ListSandboxFunctions,
                "list_sandbox_registries" => AuditLogOperation.ListSandboxRegistries,
                "list_sandbox_snapshots" => AuditLogOperation.ListSandboxSnapshots,
                "list_sandbox_volumes" => AuditLogOperation.ListSandboxVolumes,
                "list_service_accounts" => AuditLogOperation.ListServiceAccounts,
                "list_tag_keys" => AuditLogOperation.ListTagKeys,
                "list_tag_values" => AuditLogOperation.ListTagValues,
                "list_taggings" => AuditLogOperation.ListTaggings,
                "list_tags" => AuditLogOperation.ListTags,
                "list_tags_for_resource" => AuditLogOperation.ListTagsForResource,
                "list_workspace_members" => AuditLogOperation.ListWorkspaceMembers,
                "list_workspaces" => AuditLogOperation.ListWorkspaces,
                "login" => AuditLogOperation.Login,
                "map_sandbox_workspace_cluster" => AuditLogOperation.MapSandboxWorkspaceCluster,
                "mcp_proxy" => AuditLogOperation.McpProxy,
                "mcp_proxy_get" => AuditLogOperation.McpProxyGet,
                "mint_agent_access_token" => AuditLogOperation.MintAgentAccessToken,
                "mint_self_hosted_license" => AuditLogOperation.MintSelfHostedLicense,
                "populate_annotation_queue" => AuditLogOperation.PopulateAnnotationQueue,
                "promote_org_resource" => AuditLogOperation.PromoteOrgResource,
                "provision_sso_user" => AuditLogOperation.ProvisionSsoUser,
                "publish_simulation_version" => AuditLogOperation.PublishSimulationVersion,
                "purchase_prepaid_gateway_provider_credits" => AuditLogOperation.PurchasePrepaidGatewayProviderCredits,
                "query_github_thread_outcomes" => AuditLogOperation.QueryGithubThreadOutcomes,
                "query_run" => AuditLogOperation.QueryRun,
                "query_runs" => AuditLogOperation.QueryRuns,
                "query_single_thread_stats" => AuditLogOperation.QuerySingleThreadStats,
                "query_thread_messages" => AuditLogOperation.QueryThreadMessages,
                "query_thread_stats" => AuditLogOperation.QueryThreadStats,
                "query_thread_traces" => AuditLogOperation.QueryThreadTraces,
                "query_threads" => AuditLogOperation.QueryThreads,
                "query_trace" => AuditLogOperation.QueryTrace,
                "query_trace_messages" => AuditLogOperation.QueryTraceMessages,
                "query_traces" => AuditLogOperation.QueryTraces,
                "read_access_policy" => AuditLogOperation.ReadAccessPolicy,
                "read_bulk_export_destination" => AuditLogOperation.ReadBulkExportDestination,
                "read_chart" => AuditLogOperation.ReadChart,
                "read_chart_preview" => AuditLogOperation.ReadChartPreview,
                "read_chart_section" => AuditLogOperation.ReadChartSection,
                "read_charts" => AuditLogOperation.ReadCharts,
                "read_comparative_experiments" => AuditLogOperation.ReadComparativeExperiments,
                "read_credential_oauth2" => AuditLogOperation.ReadCredentialOauth2,
                "read_credential_secret" => AuditLogOperation.ReadCredentialSecret,
                "read_dataset_delta" => AuditLogOperation.ReadDatasetDelta,
                "read_dataset_share_state" => AuditLogOperation.ReadDatasetShareState,
                "read_example" => AuditLogOperation.ReadExample,
                "read_examples" => AuditLogOperation.ReadExamples,
                "read_feedback" => AuditLogOperation.ReadFeedback,
                "read_feedbacks" => AuditLogOperation.ReadFeedbacks,
                "read_model_price_map" => AuditLogOperation.ReadModelPriceMap,
                "read_org_encrypted_secrets" => AuditLogOperation.ReadOrgEncryptedSecrets,
                "read_role_access_policies" => AuditLogOperation.ReadRoleAccessPolicies,
                "read_run" => AuditLogOperation.ReadRun,
                "read_runs" => AuditLogOperation.ReadRuns,
                "read_shared_delta" => AuditLogOperation.ReadSharedDelta,
                "read_shared_delta_stream" => AuditLogOperation.ReadSharedDeltaStream,
                "read_team_access_policies" => AuditLogOperation.ReadTeamAccessPolicies,
                "read_tracer_session" => AuditLogOperation.ReadTracerSession,
                "read_tracing_dashboard" => AuditLogOperation.ReadTracingDashboard,
                "read_user_group_access_policies" => AuditLogOperation.ReadUserGroupAccessPolicies,
                "read_workspace_encrypted_secrets" => AuditLogOperation.ReadWorkspaceEncryptedSecrets,
                "read_workspace_secrets" => AuditLogOperation.ReadWorkspaceSecrets,
                "refresh_mcp_gateway_tools" => AuditLogOperation.RefreshMcpGatewayTools,
                "refresh_red_team_discovery" => AuditLogOperation.RefreshRedTeamDiscovery,
                "register_mcp_server_oauth" => AuditLogOperation.RegisterMcpServerOauth,
                "register_sandbox_cluster" => AuditLogOperation.RegisterSandboxCluster,
                "reinstate_personal_access_token" => AuditLogOperation.ReinstatePersonalAccessToken,
                "remove_annotation_queue_reviewer" => AuditLogOperation.RemoveAnnotationQueueReviewer,
                "remove_org_resource" => AuditLogOperation.RemoveOrgResource,
                "remove_team_member" => AuditLogOperation.RemoveTeamMember,
                "remove_user_group_member" => AuditLogOperation.RemoveUserGroupMember,
                "rename_filter_view" => AuditLogOperation.RenameFilterView,
                "resolve_agent_auth_agent" => AuditLogOperation.ResolveAgentAuthAgent,
                "resolve_annotation_queue_run" => AuditLogOperation.ResolveAnnotationQueueRun,
                "resolve_simulation_flag_or_blocker" => AuditLogOperation.ResolveSimulationFlagOrBlocker,
                "resolve_taskset_build_blocker" => AuditLogOperation.ResolveTasksetBuildBlocker,
                "resolve_taskset_build_flag" => AuditLogOperation.ResolveTasksetBuildFlag,
                "resume_simulation_build" => AuditLogOperation.ResumeSimulationBuild,
                "retire_sandbox_cluster" => AuditLogOperation.RetireSandboxCluster,
                "revoke_oauth_grant" => AuditLogOperation.RevokeOauthGrant,
                "revoke_personal_access_token" => AuditLogOperation.RevokePersonalAccessToken,
                "rotate_oauth_client_secret" => AuditLogOperation.RotateOauthClientSecret,
                "rotate_sandbox_cluster_secret" => AuditLogOperation.RotateSandboxClusterSecret,
                "run_deployment_on_behalf_of" => AuditLogOperation.RunDeploymentOnBehalfOf,
                "send_sso_email_confirmation" => AuditLogOperation.SendSsoEmailConfirmation,
                "set_annotation_queue_item_final" => AuditLogOperation.SetAnnotationQueueItemFinal,
                "set_sandbox_cluster_default" => AuditLogOperation.SetSandboxClusterDefault,
                "set_tenant_handle" => AuditLogOperation.SetTenantHandle,
                "share_dataset" => AuditLogOperation.ShareDataset,
                "share_run" => AuditLogOperation.ShareRun,
                "share_thread" => AuditLogOperation.ShareThread,
                "start_agent_auth_secret_input" => AuditLogOperation.StartAgentAuthSecretInput,
                "start_oauth_connection" => AuditLogOperation.StartOauthConnection,
                "start_sandbox_claim" => AuditLogOperation.StartSandboxClaim,
                "start_simulation_run" => AuditLogOperation.StartSimulationRun,
                "stop_sandbox_claim" => AuditLogOperation.StopSandboxClaim,
                "stream_dataset_comparison_view" => AuditLogOperation.StreamDatasetComparisonView,
                "stream_feedback_delta" => AuditLogOperation.StreamFeedbackDelta,
                "stream_grouped_experiments" => AuditLogOperation.StreamGroupedExperiments,
                "submit_nps_response" => AuditLogOperation.SubmitNpsResponse,
                "submit_product_feedback" => AuditLogOperation.SubmitProductFeedback,
                "sync_examples" => AuditLogOperation.SyncExamples,
                "tag_sandbox_snapshot" => AuditLogOperation.TagSandboxSnapshot,
                "test_alert_rule" => AuditLogOperation.TestAlertRule,
                "test_evaluator" => AuditLogOperation.TestEvaluator,
                "test_fleet_webhook" => AuditLogOperation.TestFleetWebhook,
                "test_op_generic" => AuditLogOperation.TestOpGeneric,
                "test_prompt_webhook" => AuditLogOperation.TestPromptWebhook,
                "test_red_team_connection" => AuditLogOperation.TestRedTeamConnection,
                "test_webhook_destination" => AuditLogOperation.TestWebhookDestination,
                "trigger_fleet_managed_tools_migration" => AuditLogOperation.TriggerFleetManagedToolsMigration,
                "trigger_forge_configuration" => AuditLogOperation.TriggerForgeConfiguration,
                "unlink_agent_auth_principal_identity" => AuditLogOperation.UnlinkAgentAuthPrincipalIdentity,
                "unmap_sandbox_workspace_cluster" => AuditLogOperation.UnmapSandboxWorkspaceCluster,
                "unshare_dataset" => AuditLogOperation.UnshareDataset,
                "unshare_entities" => AuditLogOperation.UnshareEntities,
                "unshare_run" => AuditLogOperation.UnshareRun,
                "unshare_thread" => AuditLogOperation.UnshareThread,
                "update_access_policy" => AuditLogOperation.UpdateAccessPolicy,
                "update_agent" => AuditLogOperation.UpdateAgent,
                "update_agent_auth_app" => AuditLogOperation.UpdateAgentAuthApp,
                "update_agent_auth_connection" => AuditLogOperation.UpdateAgentAuthConnection,
                "update_agent_auth_oidc_integration" => AuditLogOperation.UpdateAgentAuthOidcIntegration,
                "update_agent_auth_outbound_identity" => AuditLogOperation.UpdateAgentAuthOutboundIdentity,
                "update_agent_auth_settings" => AuditLogOperation.UpdateAgentAuthSettings,
                "update_agent_policy" => AuditLogOperation.UpdateAgentPolicy,
                "update_agent_runtime" => AuditLogOperation.UpdateAgentRuntime,
                "update_alert_rule" => AuditLogOperation.UpdateAlertRule,
                "update_annotation_queue" => AuditLogOperation.UpdateAnnotationQueue,
                "update_annotation_queue_item" => AuditLogOperation.UpdateAnnotationQueueItem,
                "update_annotation_queue_item_review" => AuditLogOperation.UpdateAnnotationQueueItemReview,
                "update_annotation_queue_run" => AuditLogOperation.UpdateAnnotationQueueRun,
                "update_approval_rule" => AuditLogOperation.UpdateApprovalRule,
                "update_basic_auth_user" => AuditLogOperation.UpdateBasicAuthUser,
                "update_bulk_export_destination" => AuditLogOperation.UpdateBulkExportDestination,
                "update_business_info" => AuditLogOperation.UpdateBusinessInfo,
                "update_chart" => AuditLogOperation.UpdateChart,
                "update_chart_section" => AuditLogOperation.UpdateChartSection,
                "update_computer_environment" => AuditLogOperation.UpdateComputerEnvironment,
                "update_connection" => AuditLogOperation.UpdateConnection,
                "update_credential" => AuditLogOperation.UpdateCredential,
                "update_custom_app" => AuditLogOperation.UpdateCustomApp,
                "update_custom_app_claim" => AuditLogOperation.UpdateCustomAppClaim,
                "update_custom_app_share" => AuditLogOperation.UpdateCustomAppShare,
                "update_custom_view" => AuditLogOperation.UpdateCustomView,
                "update_data_plane" => AuditLogOperation.UpdateDataPlane,
                "update_dataset" => AuditLogOperation.UpdateDataset,
                "update_dataset_splits" => AuditLogOperation.UpdateDatasetSplits,
                "update_dataset_version" => AuditLogOperation.UpdateDatasetVersion,
                "update_default_sso_provision_organization" => AuditLogOperation.UpdateDefaultSsoProvisionOrganization,
                "update_deployment" => AuditLogOperation.UpdateDeployment,
                "update_deployment_run_on_behalf_of" => AuditLogOperation.UpdateDeploymentRunOnBehalfOf,
                "update_entitlements" => AuditLogOperation.UpdateEntitlements,
                "update_evaluator" => AuditLogOperation.UpdateEvaluator,
                "update_example" => AuditLogOperation.UpdateExample,
                "update_examples" => AuditLogOperation.UpdateExamples,
                "update_examples_metadata" => AuditLogOperation.UpdateExamplesMetadata,
                "update_experiment_view_override" => AuditLogOperation.UpdateExperimentViewOverride,
                "update_federation_rule" => AuditLogOperation.UpdateFederationRule,
                "update_feedback_config" => AuditLogOperation.UpdateFeedbackConfig,
                "update_feedback_formula" => AuditLogOperation.UpdateFeedbackFormula,
                "update_filter_view" => AuditLogOperation.UpdateFilterView,
                "update_fleet_feedback" => AuditLogOperation.UpdateFleetFeedback,
                "update_fleet_usage_limit" => AuditLogOperation.UpdateFleetUsageLimit,
                "update_fleet_webhook" => AuditLogOperation.UpdateFleetWebhook,
                "update_forge_configuration" => AuditLogOperation.UpdateForgeConfiguration,
                "update_gateway_policy" => AuditLogOperation.UpdateGatewayPolicy,
                "update_github_app_configuration" => AuditLogOperation.UpdateGithubAppConfiguration,
                "update_hub_environment" => AuditLogOperation.UpdateHubEnvironment,
                "update_insights_job" => AuditLogOperation.UpdateInsightsJob,
                "update_insights_job_config" => AuditLogOperation.UpdateInsightsJobConfig,
                "update_login_methods" => AuditLogOperation.UpdateLoginMethods,
                "update_mcp_gateway" => AuditLogOperation.UpdateMcpGateway,
                "update_mcp_oidc_connection" => AuditLogOperation.UpdateMcpOidcConnection,
                "update_mcp_profile" => AuditLogOperation.UpdateMcpProfile,
                "update_mcp_server" => AuditLogOperation.UpdateMcpServer,
                "update_mcp_vendor_settings" => AuditLogOperation.UpdateMcpVendorSettings,
                "update_model_price_map" => AuditLogOperation.UpdateModelPriceMap,
                "update_oauth_client" => AuditLogOperation.UpdateOauthClient,
                "update_oauth_provider" => AuditLogOperation.UpdateOauthProvider,
                "update_oidc_integration" => AuditLogOperation.UpdateOidcIntegration,
                "update_oidc_sso_settings" => AuditLogOperation.UpdateOidcSsoSettings,
                "update_onboarding_state" => AuditLogOperation.UpdateOnboardingState,
                "update_org_chart" => AuditLogOperation.UpdateOrgChart,
                "update_org_chart_section" => AuditLogOperation.UpdateOrgChartSection,
                "update_org_member" => AuditLogOperation.UpdateOrgMember,
                "update_org_pending_member" => AuditLogOperation.UpdateOrgPendingMember,
                "update_org_secrets" => AuditLogOperation.UpdateOrgSecrets,
                "update_organization_info" => AuditLogOperation.UpdateOrganizationInfo,
                "update_payment_method" => AuditLogOperation.UpdatePaymentMethod,
                "update_payment_plan" => AuditLogOperation.UpdatePaymentPlan,
                "update_playground_settings" => AuditLogOperation.UpdatePlaygroundSettings,
                "update_prompt_canvas_quick_action" => AuditLogOperation.UpdatePromptCanvasQuickAction,
                "update_prompt_webhook" => AuditLogOperation.UpdatePromptWebhook,
                "update_provisioned_saas_org" => AuditLogOperation.UpdateProvisionedSaasOrg,
                "update_red_team_issue" => AuditLogOperation.UpdateRedTeamIssue,
                "update_red_team_target" => AuditLogOperation.UpdateRedTeamTarget,
                "update_redaction_rule" => AuditLogOperation.UpdateRedactionRule,
                "update_redaction_settings" => AuditLogOperation.UpdateRedactionSettings,
                "update_resource_grant" => AuditLogOperation.UpdateResourceGrant,
                "update_role" => AuditLogOperation.UpdateRole,
                "update_sandbox_claim" => AuditLogOperation.UpdateSandboxClaim,
                "update_sandbox_cluster_volume_uuid" => AuditLogOperation.UpdateSandboxClusterVolumeUuid,
                "update_sandbox_function" => AuditLogOperation.UpdateSandboxFunction,
                "update_sandbox_policy" => AuditLogOperation.UpdateSandboxPolicy,
                "update_sandbox_proxy_profile" => AuditLogOperation.UpdateSandboxProxyProfile,
                "update_sandbox_recreate_refusal" => AuditLogOperation.UpdateSandboxRecreateRefusal,
                "update_sandbox_registry" => AuditLogOperation.UpdateSandboxRegistry,
                "update_sandbox_volume" => AuditLogOperation.UpdateSandboxVolume,
                "update_scim_group" => AuditLogOperation.UpdateScimGroup,
                "update_scim_token" => AuditLogOperation.UpdateScimToken,
                "update_scim_user" => AuditLogOperation.UpdateScimUser,
                "update_self_hosted_customer" => AuditLogOperation.UpdateSelfHostedCustomer,
                "update_self_hosted_license" => AuditLogOperation.UpdateSelfHostedLicense,
                "update_service_account" => AuditLogOperation.UpdateServiceAccount,
                "update_service_key" => AuditLogOperation.UpdateServiceKey,
                "update_simulation" => AuditLogOperation.UpdateSimulation,
                "update_sso_login_protocol" => AuditLogOperation.UpdateSsoLoginProtocol,
                "update_sso_settings" => AuditLogOperation.UpdateSsoSettings,
                "update_tag_key" => AuditLogOperation.UpdateTagKey,
                "update_tag_value" => AuditLogOperation.UpdateTagValue,
                "update_taskset" => AuditLogOperation.UpdateTaskset,
                "update_team" => AuditLogOperation.UpdateTeam,
                "update_team_workspace_grant" => AuditLogOperation.UpdateTeamWorkspaceGrant,
                "update_tool" => AuditLogOperation.UpdateTool,
                "update_trace_flight_score" => AuditLogOperation.UpdateTraceFlightScore,
                "update_tracer_session" => AuditLogOperation.UpdateTracerSession,
                "update_ttl_settings" => AuditLogOperation.UpdateTtlSettings,
                "update_usage_limit" => AuditLogOperation.UpdateUsageLimit,
                "update_user_group" => AuditLogOperation.UpdateUserGroup,
                "update_user_group_workspace_grant" => AuditLogOperation.UpdateUserGroupWorkspaceGrant,
                "update_webhook_destination" => AuditLogOperation.UpdateWebhookDestination,
                "update_workspace" => AuditLogOperation.UpdateWorkspace,
                "update_workspace_member" => AuditLogOperation.UpdateWorkspaceMember,
                "update_workspace_pat_access_policy" => AuditLogOperation.UpdateWorkspacePatAccessPolicy,
                "update_workspace_pending_member" => AuditLogOperation.UpdateWorkspacePendingMember,
                "update_workspace_secrets" => AuditLogOperation.UpdateWorkspaceSecrets,
                "upload_simulation_agent_service_graph" => AuditLogOperation.UploadSimulationAgentServiceGraph,
                "upload_simulation_run_agent_service_graph" => AuditLogOperation.UploadSimulationRunAgentServiceGraph,
                "upload_simulation_run_artifacts" => AuditLogOperation.UploadSimulationRunArtifacts,
                "upload_simulation_run_task" => AuditLogOperation.UploadSimulationRunTask,
                "upload_simulation_run_world" => AuditLogOperation.UploadSimulationRunWorld,
                "upload_simulation_task" => AuditLogOperation.UploadSimulationTask,
                "upload_simulation_world" => AuditLogOperation.UploadSimulationWorld,
                "upload_taskset_run_artifacts" => AuditLogOperation.UploadTasksetRunArtifacts,
                "upsert_builtin_oauth_app" => AuditLogOperation.UpsertBuiltinOauthApp,
                "upsert_feature_default_model" => AuditLogOperation.UpsertFeatureDefaultModel,
                "upsert_feature_disabled_model" => AuditLogOperation.UpsertFeatureDisabledModel,
                "upsert_github_app_configuration" => AuditLogOperation.UpsertGithubAppConfiguration,
                "upsert_gitlab_connection" => AuditLogOperation.UpsertGitlabConnection,
                "upsert_role_restriction" => AuditLogOperation.UpsertRoleRestriction,
                "upsert_slack_app_configuration" => AuditLogOperation.UpsertSlackAppConfiguration,
                "upsert_workspace_secret" => AuditLogOperation.UpsertWorkspaceSecret,
                "validate_example" => AuditLogOperation.ValidateExample,
                "validate_examples" => AuditLogOperation.ValidateExamples,
                _ => null,
            };
        }
    }
}