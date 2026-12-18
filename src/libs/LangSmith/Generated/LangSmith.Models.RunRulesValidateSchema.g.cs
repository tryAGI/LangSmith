
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Schema for validating rules without creating them.<br/>
    /// Extends RunRulesCreateSchema with test data fields for validation.<br/>
    /// Only LLM-as-judge rules (evaluators) are supported, not code_evaluators.<br/>
    /// For trace-level evaluators, provide test_inputs / test_outputs.<br/>
    /// For thread evaluators (group_by="thread_id"), provide test_thread_id +<br/>
    /// session_id instead; the backend fetches and assembles all turns automatically.
    /// </summary>
    public sealed partial class RunRulesValidateSchema
    {
        /// <summary>
        /// Name of the rule.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("display_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DisplayName { get; set; }

        /// <summary>
        /// ID of the tracing project whose runs the rule processes. Set exactly one of session_id and dataset_id.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_id")]
        public global::System.Guid? SessionId { get; set; }

        /// <summary>
        /// Whether the rule processes new runs. A disabled rule does nothing.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_enabled")]
        public bool? IsEnabled { get; set; }

        /// <summary>
        /// ID of the dataset whose experiment runs the rule processes. Set exactly one of session_id and dataset_id.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dataset_id")]
        public global::System.Guid? DatasetId { get; set; }

        /// <summary>
        /// Fraction of matching runs the rule processes, from 0 to 1. 1 processes every matching run; 0 processes none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sampling_rate")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double SamplingRate { get; set; }

        /// <summary>
        /// Run filter in the LangSmith filter query language, for example eq(is_root, true). Only runs that match are processed. Empty matches every run.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filter")]
        public string? Filter { get; set; }

        /// <summary>
        /// Filter applied to the root run of each run's trace. Only runs whose trace root matches are processed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trace_filter")]
        public string? TraceFilter { get; set; }

        /// <summary>
        /// Filter applied to the other runs in each run's trace. Only runs whose trace contains a matching run are processed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tree_filter")]
        public string? TreeFilter { get; set; }

        /// <summary>
        /// Filter applied to threads. Only for rules with group_by set to thread_id or trajectory_id.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("thread_filter")]
        public string? ThreadFilter { get; set; }

        /// <summary>
        /// Start time (RFC 3339) of a one-time backfill over runs that already exist. Unset processes only runs that arrive after the rule is created. A backfill starts only when the rule is created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("backfill_from")]
        public global::System.DateTime? BackfillFrom { get; set; }

        /// <summary>
        /// Whether to store human corrections of the evaluator's feedback in a corrections dataset and use them as few-shot examples. Needs an LLM evaluator with a single feedback key.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("use_corrections_dataset")]
        public bool? UseCorrectionsDataset { get; set; }

        /// <summary>
        /// How many examples from the corrections dataset to include in the evaluator prompt. Used with use_corrections_dataset.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("num_few_shot_examples")]
        public int? NumFewShotExamples { get; set; }

        /// <summary>
        /// Whether the rule upgrades matching traces to extended retention. With no evaluator or other action set, that is all it does.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extend_only")]
        public bool? ExtendOnly { get; set; }

        /// <summary>
        /// Whether to skip tracing the evaluator's own runs. Set to false to record each evaluation as a trace.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_tracing_disabled")]
        public bool? IsTracingDisabled { get; set; }

        /// <summary>
        /// Whether traces the evaluator scores upgrade to extended retention. Needs an evaluator; not allowed on dataset rules. On a project rule with an evaluator, omitting it turns it on.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extend_evaluator_trace_retention")]
        public bool? ExtendEvaluatorTraceRetention { get; set; }

        /// <summary>
        /// Whether traces the rule adds to a dataset upgrade to extended retention. Unset means false.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extend_dataset_trace_retention")]
        public bool? ExtendDatasetTraceRetention { get; set; }

        /// <summary>
        /// Whether traces the rule adds to an annotation queue upgrade to extended retention. Unset means true, or false on a transient rule.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extend_annotation_queue_trace_retention")]
        public bool? ExtendAnnotationQueueTraceRetention { get; set; }

        /// <summary>
        /// Whether traces the rule sends to a webhook upgrade to extended retention. Unset means false.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extend_webhook_trace_retention")]
        public bool? ExtendWebhookTraceRetention { get; set; }

        /// <summary>
        /// Whether the rule is a one-off backfill, deleted once it has processed the runs up to its creation time.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transient")]
        public bool? Transient { get; set; }

        /// <summary>
        /// ID of an annotation queue to add matching runs to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("add_to_annotation_queue_id")]
        public global::System.Guid? AddToAnnotationQueueId { get; set; }

        /// <summary>
        /// ID of a dataset to add matching runs to as examples.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("add_to_dataset_id")]
        public global::System.Guid? AddToDatasetId { get; set; }

        /// <summary>
        /// Whether examples added to add_to_dataset_id use a run's corrected output when it has one. Needs add_to_dataset_id.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("add_to_dataset_prefer_correction")]
        public bool? AddToDatasetPreferCorrection { get; set; }

        /// <summary>
        /// An inline LLM-as-judge evaluator for the rule, as a list of one item with a structured key (prompt, model, schema, variable_mapping). A rule has at most one evaluator across evaluators, code_evaluators and evaluator_id.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluators")]
        public global::System.Collections.Generic.IList<global::LangSmith.EvaluatorTopLevel>? Evaluators { get; set; }

        /// <summary>
        /// An inline code evaluator for the rule, as a list of one item with code and language (python or javascript).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code_evaluators")]
        public global::System.Collections.Generic.IList<global::LangSmith.CodeEvaluatorTopLevel>? CodeEvaluators { get; set; }

        /// <summary>
        /// ID of an existing evaluator to attach to the rule, instead of an inline evaluator.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluator_id")]
        public global::System.Guid? EvaluatorId { get; set; }

        /// <summary>
        /// No longer supported. A non-empty list is rejected.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alerts")]
        public global::System.Collections.Generic.IList<global::LangSmith.RunRulesPagerdutyAlertSchema>? Alerts { get; set; }

        /// <summary>
        /// Webhooks to POST matching runs to, each with a url and optional headers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhooks")]
        public global::System.Collections.Generic.IList<global::LangSmith.RunRulesWebhookSchema>? Webhooks { get; set; }

        /// <summary>
        /// Version of the evaluator format. Ignored on create, where the server picks the version; on update, unset keeps the stored version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluator_version")]
        public int? EvaluatorVersion { get; set; }

        /// <summary>
        /// Whether to create an annotation queue for aligning the evaluator with human judgments. Needs an LLM evaluator.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("create_alignment_queue")]
        public bool? CreateAlignmentQueue { get; set; }

        /// <summary>
        /// Whether to give the evaluator and webhooks per-type token and cost details for each run. Not for thread or trajectory rules.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("include_extended_stats")]
        public bool? IncludeExtendedStats { get; set; }

        /// <summary>
        /// Process whole threads (thread_id) or agent trajectories (trajectory_id) instead of each run. Unset processes each run. Ignored on dataset rules.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("group_by")]
        public global::LangSmith.RunRulesValidateSchemaGroupBy? GroupBy { get; set; }

        /// <summary>
        /// Model spend cap for the rule's evaluator, with limit_usd and window (weekly).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spend_limit")]
        public global::LangSmith.RunRuleSpendLimitSchemaInput? SpendLimit { get; set; }

        /// <summary>
        /// ID of an issue in the project that this rule's evaluator was created for. Records the evaluator on the issue. Needs session_id.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tracer_session_issue_id")]
        public global::System.Guid? TracerSessionIssueId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("test_inputs")]
        public object? TestInputs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("test_outputs")]
        public object? TestOutputs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("test_reference_outputs")]
        public object? TestReferenceOutputs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("test_attachments")]
        public object? TestAttachments { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("test_thread_id")]
        public string? TestThreadId { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("validate_project_compatibility")]
        public bool? ValidateProjectCompatibility { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RunRulesValidateSchema" /> class.
        /// </summary>
        /// <param name="displayName">
        /// Name of the rule.
        /// </param>
        /// <param name="samplingRate">
        /// Fraction of matching runs the rule processes, from 0 to 1. 1 processes every matching run; 0 processes none.
        /// </param>
        /// <param name="sessionId">
        /// ID of the tracing project whose runs the rule processes. Set exactly one of session_id and dataset_id.
        /// </param>
        /// <param name="isEnabled">
        /// Whether the rule processes new runs. A disabled rule does nothing.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="datasetId">
        /// ID of the dataset whose experiment runs the rule processes. Set exactly one of session_id and dataset_id.
        /// </param>
        /// <param name="filter">
        /// Run filter in the LangSmith filter query language, for example eq(is_root, true). Only runs that match are processed. Empty matches every run.
        /// </param>
        /// <param name="traceFilter">
        /// Filter applied to the root run of each run's trace. Only runs whose trace root matches are processed.
        /// </param>
        /// <param name="treeFilter">
        /// Filter applied to the other runs in each run's trace. Only runs whose trace contains a matching run are processed.
        /// </param>
        /// <param name="threadFilter">
        /// Filter applied to threads. Only for rules with group_by set to thread_id or trajectory_id.
        /// </param>
        /// <param name="backfillFrom">
        /// Start time (RFC 3339) of a one-time backfill over runs that already exist. Unset processes only runs that arrive after the rule is created. A backfill starts only when the rule is created.
        /// </param>
        /// <param name="useCorrectionsDataset">
        /// Whether to store human corrections of the evaluator's feedback in a corrections dataset and use them as few-shot examples. Needs an LLM evaluator with a single feedback key.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="numFewShotExamples">
        /// How many examples from the corrections dataset to include in the evaluator prompt. Used with use_corrections_dataset.
        /// </param>
        /// <param name="extendOnly">
        /// Whether the rule upgrades matching traces to extended retention. With no evaluator or other action set, that is all it does.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="isTracingDisabled">
        /// Whether to skip tracing the evaluator's own runs. Set to false to record each evaluation as a trace.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="extendEvaluatorTraceRetention">
        /// Whether traces the evaluator scores upgrade to extended retention. Needs an evaluator; not allowed on dataset rules. On a project rule with an evaluator, omitting it turns it on.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="extendDatasetTraceRetention">
        /// Whether traces the rule adds to a dataset upgrade to extended retention. Unset means false.
        /// </param>
        /// <param name="extendAnnotationQueueTraceRetention">
        /// Whether traces the rule adds to an annotation queue upgrade to extended retention. Unset means true, or false on a transient rule.
        /// </param>
        /// <param name="extendWebhookTraceRetention">
        /// Whether traces the rule sends to a webhook upgrade to extended retention. Unset means false.
        /// </param>
        /// <param name="transient">
        /// Whether the rule is a one-off backfill, deleted once it has processed the runs up to its creation time.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="addToAnnotationQueueId">
        /// ID of an annotation queue to add matching runs to.
        /// </param>
        /// <param name="addToDatasetId">
        /// ID of a dataset to add matching runs to as examples.
        /// </param>
        /// <param name="addToDatasetPreferCorrection">
        /// Whether examples added to add_to_dataset_id use a run's corrected output when it has one. Needs add_to_dataset_id.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="evaluators">
        /// An inline LLM-as-judge evaluator for the rule, as a list of one item with a structured key (prompt, model, schema, variable_mapping). A rule has at most one evaluator across evaluators, code_evaluators and evaluator_id.
        /// </param>
        /// <param name="codeEvaluators">
        /// An inline code evaluator for the rule, as a list of one item with code and language (python or javascript).
        /// </param>
        /// <param name="evaluatorId">
        /// ID of an existing evaluator to attach to the rule, instead of an inline evaluator.
        /// </param>
        /// <param name="alerts">
        /// No longer supported. A non-empty list is rejected.
        /// </param>
        /// <param name="webhooks">
        /// Webhooks to POST matching runs to, each with a url and optional headers.
        /// </param>
        /// <param name="evaluatorVersion">
        /// Version of the evaluator format. Ignored on create, where the server picks the version; on update, unset keeps the stored version.
        /// </param>
        /// <param name="createAlignmentQueue">
        /// Whether to create an annotation queue for aligning the evaluator with human judgments. Needs an LLM evaluator.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="includeExtendedStats">
        /// Whether to give the evaluator and webhooks per-type token and cost details for each run. Not for thread or trajectory rules.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="groupBy">
        /// Process whole threads (thread_id) or agent trajectories (trajectory_id) instead of each run. Unset processes each run. Ignored on dataset rules.
        /// </param>
        /// <param name="spendLimit">
        /// Model spend cap for the rule's evaluator, with limit_usd and window (weekly).
        /// </param>
        /// <param name="tracerSessionIssueId">
        /// ID of an issue in the project that this rule's evaluator was created for. Records the evaluator on the issue. Needs session_id.
        /// </param>
        /// <param name="testInputs"></param>
        /// <param name="testOutputs"></param>
        /// <param name="testReferenceOutputs"></param>
        /// <param name="testAttachments"></param>
        /// <param name="testThreadId"></param>
        /// <param name="validateProjectCompatibility">
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RunRulesValidateSchema(
            string displayName,
            double samplingRate,
            global::System.Guid? sessionId,
            bool? isEnabled,
            global::System.Guid? datasetId,
            string? filter,
            string? traceFilter,
            string? treeFilter,
            string? threadFilter,
            global::System.DateTime? backfillFrom,
            bool? useCorrectionsDataset,
            int? numFewShotExamples,
            bool? extendOnly,
            bool? isTracingDisabled,
            bool? extendEvaluatorTraceRetention,
            bool? extendDatasetTraceRetention,
            bool? extendAnnotationQueueTraceRetention,
            bool? extendWebhookTraceRetention,
            bool? transient,
            global::System.Guid? addToAnnotationQueueId,
            global::System.Guid? addToDatasetId,
            bool? addToDatasetPreferCorrection,
            global::System.Collections.Generic.IList<global::LangSmith.EvaluatorTopLevel>? evaluators,
            global::System.Collections.Generic.IList<global::LangSmith.CodeEvaluatorTopLevel>? codeEvaluators,
            global::System.Guid? evaluatorId,
            global::System.Collections.Generic.IList<global::LangSmith.RunRulesPagerdutyAlertSchema>? alerts,
            global::System.Collections.Generic.IList<global::LangSmith.RunRulesWebhookSchema>? webhooks,
            int? evaluatorVersion,
            bool? createAlignmentQueue,
            bool? includeExtendedStats,
            global::LangSmith.RunRulesValidateSchemaGroupBy? groupBy,
            global::LangSmith.RunRuleSpendLimitSchemaInput? spendLimit,
            global::System.Guid? tracerSessionIssueId,
            object? testInputs,
            object? testOutputs,
            object? testReferenceOutputs,
            object? testAttachments,
            string? testThreadId,
            bool? validateProjectCompatibility)
        {
            this.DisplayName = displayName ?? throw new global::System.ArgumentNullException(nameof(displayName));
            this.SessionId = sessionId;
            this.IsEnabled = isEnabled;
            this.DatasetId = datasetId;
            this.SamplingRate = samplingRate;
            this.Filter = filter;
            this.TraceFilter = traceFilter;
            this.TreeFilter = treeFilter;
            this.ThreadFilter = threadFilter;
            this.BackfillFrom = backfillFrom;
            this.UseCorrectionsDataset = useCorrectionsDataset;
            this.NumFewShotExamples = numFewShotExamples;
            this.ExtendOnly = extendOnly;
            this.IsTracingDisabled = isTracingDisabled;
            this.ExtendEvaluatorTraceRetention = extendEvaluatorTraceRetention;
            this.ExtendDatasetTraceRetention = extendDatasetTraceRetention;
            this.ExtendAnnotationQueueTraceRetention = extendAnnotationQueueTraceRetention;
            this.ExtendWebhookTraceRetention = extendWebhookTraceRetention;
            this.Transient = transient;
            this.AddToAnnotationQueueId = addToAnnotationQueueId;
            this.AddToDatasetId = addToDatasetId;
            this.AddToDatasetPreferCorrection = addToDatasetPreferCorrection;
            this.Evaluators = evaluators;
            this.CodeEvaluators = codeEvaluators;
            this.EvaluatorId = evaluatorId;
            this.Alerts = alerts;
            this.Webhooks = webhooks;
            this.EvaluatorVersion = evaluatorVersion;
            this.CreateAlignmentQueue = createAlignmentQueue;
            this.IncludeExtendedStats = includeExtendedStats;
            this.GroupBy = groupBy;
            this.SpendLimit = spendLimit;
            this.TracerSessionIssueId = tracerSessionIssueId;
            this.TestInputs = testInputs;
            this.TestOutputs = testOutputs;
            this.TestReferenceOutputs = testReferenceOutputs;
            this.TestAttachments = testAttachments;
            this.TestThreadId = testThreadId;
            this.ValidateProjectCompatibility = validateProjectCompatibility;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RunRulesValidateSchema" /> class.
        /// </summary>
        public RunRulesValidateSchema()
        {
        }

    }
}