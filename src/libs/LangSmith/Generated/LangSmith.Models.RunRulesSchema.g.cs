
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Run rules schema.
    /// </summary>
    public sealed partial class RunRulesSchema
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tenant_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid TenantId { get; set; }

        /// <summary>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_enabled")]
        public bool? IsEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disabled_reason")]
        public string? DisabledReason { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_id")]
        public global::System.Guid? SessionId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_name")]
        public string? SessionName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dataset_id")]
        public global::System.Guid? DatasetId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dataset_name")]
        public string? DatasetName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("display_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DisplayName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sampling_rate")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double SamplingRate { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filter")]
        public string? Filter { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trace_filter")]
        public string? TraceFilter { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tree_filter")]
        public string? TreeFilter { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("thread_filter")]
        public string? ThreadFilter { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("add_to_annotation_queue_id")]
        public global::System.Guid? AddToAnnotationQueueId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("add_to_annotation_queue_name")]
        public string? AddToAnnotationQueueName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("add_to_dataset_id")]
        public global::System.Guid? AddToDatasetId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("add_to_dataset_name")]
        public string? AddToDatasetName { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("add_to_dataset_prefer_correction")]
        public bool? AddToDatasetPreferCorrection { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("corrections_dataset_id")]
        public global::System.Guid? CorrectionsDatasetId { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("use_corrections_dataset")]
        public bool? UseCorrectionsDataset { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("num_few_shot_examples")]
        public int? NumFewShotExamples { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluators")]
        public global::System.Collections.Generic.IList<global::LangSmith.EvaluatorTopLevel>? Evaluators { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code_evaluators")]
        public global::System.Collections.Generic.IList<global::LangSmith.CodeEvaluatorTopLevel>? CodeEvaluators { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alerts")]
        public global::System.Collections.Generic.IList<global::LangSmith.RunRulesPagerdutyAlertSchema>? Alerts { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhooks")]
        public global::System.Collections.Generic.IList<global::LangSmith.RunRulesWebhookSchema>? Webhooks { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extend_only")]
        public bool? ExtendOnly { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_managed_evaluator")]
        public bool? IsManagedEvaluator { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_tracing_disabled")]
        public bool? IsTracingDisabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extend_evaluator_trace_retention")]
        public bool? ExtendEvaluatorTraceRetention { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extend_dataset_trace_retention")]
        public bool? ExtendDatasetTraceRetention { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extend_annotation_queue_trace_retention")]
        public bool? ExtendAnnotationQueueTraceRetention { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extend_webhook_trace_retention")]
        public bool? ExtendWebhookTraceRetention { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("include_extended_stats")]
        public bool? IncludeExtendedStats { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("backfill_from")]
        public global::System.DateTime? BackfillFrom { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("backfill_id")]
        public global::System.Guid? BackfillId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("backfill_status")]
        public string? BackfillStatus { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("backfill_progress")]
        public double? BackfillProgress { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("backfill_error")]
        public string? BackfillError { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("backfill_completed_at")]
        public global::System.DateTime? BackfillCompletedAt { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transient")]
        public bool? Transient { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluator_version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int EvaluatorVersion { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluator_id")]
        public global::System.Guid? EvaluatorId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluator_name")]
        public string? EvaluatorName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluator_type")]
        public string? EvaluatorType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alignment_annotation_queue_id")]
        public global::System.Guid? AlignmentAnnotationQueueId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("group_by")]
        public global::LangSmith.RunRulesSchemaGroupBy? GroupBy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spend_limit")]
        public global::LangSmith.RunRuleSpendLimitSchemaOutput? SpendLimit { get; set; }

        /// <summary>
        /// spend_limit if set; otherwise the organization's default evaluator spend limit, once the rule has made its first evaluator call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("effective_spend_limit")]
        public global::LangSmith.RunRuleSpendLimitSchemaOutput? EffectiveSpendLimit { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trace_count")]
        public int? TraceCount { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spend_usd")]
        public double? SpendUsd { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RunRulesSchema" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="tenantId"></param>
        /// <param name="displayName"></param>
        /// <param name="samplingRate"></param>
        /// <param name="createdAt"></param>
        /// <param name="updatedAt"></param>
        /// <param name="evaluatorVersion"></param>
        /// <param name="isEnabled">
        /// Default Value: true
        /// </param>
        /// <param name="disabledReason"></param>
        /// <param name="sessionId"></param>
        /// <param name="sessionName"></param>
        /// <param name="datasetId"></param>
        /// <param name="datasetName"></param>
        /// <param name="filter"></param>
        /// <param name="traceFilter"></param>
        /// <param name="treeFilter"></param>
        /// <param name="threadFilter"></param>
        /// <param name="addToAnnotationQueueId"></param>
        /// <param name="addToAnnotationQueueName"></param>
        /// <param name="addToDatasetId"></param>
        /// <param name="addToDatasetName"></param>
        /// <param name="addToDatasetPreferCorrection">
        /// Default Value: false
        /// </param>
        /// <param name="correctionsDatasetId"></param>
        /// <param name="useCorrectionsDataset">
        /// Default Value: false
        /// </param>
        /// <param name="numFewShotExamples"></param>
        /// <param name="evaluators"></param>
        /// <param name="codeEvaluators"></param>
        /// <param name="alerts"></param>
        /// <param name="webhooks"></param>
        /// <param name="extendOnly">
        /// Default Value: false
        /// </param>
        /// <param name="isManagedEvaluator">
        /// Default Value: false
        /// </param>
        /// <param name="isTracingDisabled">
        /// Default Value: false
        /// </param>
        /// <param name="extendEvaluatorTraceRetention"></param>
        /// <param name="extendDatasetTraceRetention"></param>
        /// <param name="extendAnnotationQueueTraceRetention"></param>
        /// <param name="extendWebhookTraceRetention"></param>
        /// <param name="includeExtendedStats">
        /// Default Value: false
        /// </param>
        /// <param name="backfillFrom"></param>
        /// <param name="backfillId"></param>
        /// <param name="backfillStatus"></param>
        /// <param name="backfillProgress"></param>
        /// <param name="backfillError"></param>
        /// <param name="backfillCompletedAt"></param>
        /// <param name="transient">
        /// Default Value: false
        /// </param>
        /// <param name="evaluatorId"></param>
        /// <param name="evaluatorName"></param>
        /// <param name="evaluatorType"></param>
        /// <param name="alignmentAnnotationQueueId"></param>
        /// <param name="groupBy"></param>
        /// <param name="spendLimit"></param>
        /// <param name="effectiveSpendLimit">
        /// spend_limit if set; otherwise the organization's default evaluator spend limit, once the rule has made its first evaluator call.
        /// </param>
        /// <param name="traceCount"></param>
        /// <param name="spendUsd"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RunRulesSchema(
            global::System.Guid id,
            global::System.Guid tenantId,
            string displayName,
            double samplingRate,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            int evaluatorVersion,
            bool? isEnabled,
            string? disabledReason,
            global::System.Guid? sessionId,
            string? sessionName,
            global::System.Guid? datasetId,
            string? datasetName,
            string? filter,
            string? traceFilter,
            string? treeFilter,
            string? threadFilter,
            global::System.Guid? addToAnnotationQueueId,
            string? addToAnnotationQueueName,
            global::System.Guid? addToDatasetId,
            string? addToDatasetName,
            bool? addToDatasetPreferCorrection,
            global::System.Guid? correctionsDatasetId,
            bool? useCorrectionsDataset,
            int? numFewShotExamples,
            global::System.Collections.Generic.IList<global::LangSmith.EvaluatorTopLevel>? evaluators,
            global::System.Collections.Generic.IList<global::LangSmith.CodeEvaluatorTopLevel>? codeEvaluators,
            global::System.Collections.Generic.IList<global::LangSmith.RunRulesPagerdutyAlertSchema>? alerts,
            global::System.Collections.Generic.IList<global::LangSmith.RunRulesWebhookSchema>? webhooks,
            bool? extendOnly,
            bool? isManagedEvaluator,
            bool? isTracingDisabled,
            bool? extendEvaluatorTraceRetention,
            bool? extendDatasetTraceRetention,
            bool? extendAnnotationQueueTraceRetention,
            bool? extendWebhookTraceRetention,
            bool? includeExtendedStats,
            global::System.DateTime? backfillFrom,
            global::System.Guid? backfillId,
            string? backfillStatus,
            double? backfillProgress,
            string? backfillError,
            global::System.DateTime? backfillCompletedAt,
            bool? transient,
            global::System.Guid? evaluatorId,
            string? evaluatorName,
            string? evaluatorType,
            global::System.Guid? alignmentAnnotationQueueId,
            global::LangSmith.RunRulesSchemaGroupBy? groupBy,
            global::LangSmith.RunRuleSpendLimitSchemaOutput? spendLimit,
            global::LangSmith.RunRuleSpendLimitSchemaOutput? effectiveSpendLimit,
            int? traceCount,
            double? spendUsd)
        {
            this.Id = id;
            this.TenantId = tenantId;
            this.IsEnabled = isEnabled;
            this.DisabledReason = disabledReason;
            this.SessionId = sessionId;
            this.SessionName = sessionName;
            this.DatasetId = datasetId;
            this.DatasetName = datasetName;
            this.DisplayName = displayName ?? throw new global::System.ArgumentNullException(nameof(displayName));
            this.SamplingRate = samplingRate;
            this.Filter = filter;
            this.TraceFilter = traceFilter;
            this.TreeFilter = treeFilter;
            this.ThreadFilter = threadFilter;
            this.AddToAnnotationQueueId = addToAnnotationQueueId;
            this.AddToAnnotationQueueName = addToAnnotationQueueName;
            this.AddToDatasetId = addToDatasetId;
            this.AddToDatasetName = addToDatasetName;
            this.AddToDatasetPreferCorrection = addToDatasetPreferCorrection;
            this.CorrectionsDatasetId = correctionsDatasetId;
            this.UseCorrectionsDataset = useCorrectionsDataset;
            this.NumFewShotExamples = numFewShotExamples;
            this.Evaluators = evaluators;
            this.CodeEvaluators = codeEvaluators;
            this.Alerts = alerts;
            this.Webhooks = webhooks;
            this.ExtendOnly = extendOnly;
            this.IsManagedEvaluator = isManagedEvaluator;
            this.IsTracingDisabled = isTracingDisabled;
            this.ExtendEvaluatorTraceRetention = extendEvaluatorTraceRetention;
            this.ExtendDatasetTraceRetention = extendDatasetTraceRetention;
            this.ExtendAnnotationQueueTraceRetention = extendAnnotationQueueTraceRetention;
            this.ExtendWebhookTraceRetention = extendWebhookTraceRetention;
            this.IncludeExtendedStats = includeExtendedStats;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.BackfillFrom = backfillFrom;
            this.BackfillId = backfillId;
            this.BackfillStatus = backfillStatus;
            this.BackfillProgress = backfillProgress;
            this.BackfillError = backfillError;
            this.BackfillCompletedAt = backfillCompletedAt;
            this.Transient = transient;
            this.EvaluatorVersion = evaluatorVersion;
            this.EvaluatorId = evaluatorId;
            this.EvaluatorName = evaluatorName;
            this.EvaluatorType = evaluatorType;
            this.AlignmentAnnotationQueueId = alignmentAnnotationQueueId;
            this.GroupBy = groupBy;
            this.SpendLimit = spendLimit;
            this.EffectiveSpendLimit = effectiveSpendLimit;
            this.TraceCount = traceCount;
            this.SpendUsd = spendUsd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RunRulesSchema" /> class.
        /// </summary>
        public RunRulesSchema()
        {
        }

    }
}