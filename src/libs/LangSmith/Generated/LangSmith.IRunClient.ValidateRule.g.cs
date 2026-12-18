#nullable enable

namespace LangSmith
{
    public partial interface IRunClient
    {
        /// <summary>
        /// Validate Rule<br/>
        /// Validate a rule by executing it with test data without creating a saved rule.<br/>
        /// This endpoint allows testing LLM-as-judge evaluators before saving them. It accepts<br/>
        /// a rule configuration (same as rule creation) and test data, executes the evaluator,<br/>
        /// and returns the evaluation results in the same format as batch_invoke_evaluator.<br/>
        /// Only LLM-as-judge rules (evaluators) are supported. Code evaluators are not allowed.<br/>
        /// The evaluator execution traces are written to the database (in the "evaluators"<br/>
        /// project), which allows users to see the evaluator execution history.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.IList<object>> ValidateRuleAsync(

            global::LangSmith.RunRulesValidateSchema request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Validate Rule<br/>
        /// Validate a rule by executing it with test data without creating a saved rule.<br/>
        /// This endpoint allows testing LLM-as-judge evaluators before saving them. It accepts<br/>
        /// a rule configuration (same as rule creation) and test data, executes the evaluator,<br/>
        /// and returns the evaluation results in the same format as batch_invoke_evaluator.<br/>
        /// Only LLM-as-judge rules (evaluators) are supported. Code evaluators are not allowed.<br/>
        /// The evaluator execution traces are written to the database (in the "evaluators"<br/>
        /// project), which allows users to see the evaluator execution history.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::System.Collections.Generic.IList<object>>> ValidateRuleAsResponseAsync(

            global::LangSmith.RunRulesValidateSchema request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Validate Rule<br/>
        /// Validate a rule by executing it with test data without creating a saved rule.<br/>
        /// This endpoint allows testing LLM-as-judge evaluators before saving them. It accepts<br/>
        /// a rule configuration (same as rule creation) and test data, executes the evaluator,<br/>
        /// and returns the evaluation results in the same format as batch_invoke_evaluator.<br/>
        /// Only LLM-as-judge rules (evaluators) are supported. Code evaluators are not allowed.<br/>
        /// The evaluator execution traces are written to the database (in the "evaluators"<br/>
        /// project), which allows users to see the evaluator execution history.
        /// </summary>
        /// <param name="displayName">
        /// Name of the rule.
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
        /// <param name="samplingRate">
        /// Fraction of matching runs the rule processes, from 0 to 1. 1 processes every matching run; 0 processes none.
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.IList<object>> ValidateRuleAsync(
            string displayName,
            double samplingRate,
            global::System.Guid? sessionId = default,
            bool? isEnabled = default,
            global::System.Guid? datasetId = default,
            string? filter = default,
            string? traceFilter = default,
            string? treeFilter = default,
            string? threadFilter = default,
            global::System.DateTime? backfillFrom = default,
            bool? useCorrectionsDataset = default,
            int? numFewShotExamples = default,
            bool? extendOnly = default,
            bool? isTracingDisabled = default,
            bool? extendEvaluatorTraceRetention = default,
            bool? extendDatasetTraceRetention = default,
            bool? extendAnnotationQueueTraceRetention = default,
            bool? extendWebhookTraceRetention = default,
            bool? transient = default,
            global::System.Guid? addToAnnotationQueueId = default,
            global::System.Guid? addToDatasetId = default,
            bool? addToDatasetPreferCorrection = default,
            global::System.Collections.Generic.IList<global::LangSmith.EvaluatorTopLevel>? evaluators = default,
            global::System.Collections.Generic.IList<global::LangSmith.CodeEvaluatorTopLevel>? codeEvaluators = default,
            global::System.Guid? evaluatorId = default,
            global::System.Collections.Generic.IList<global::LangSmith.RunRulesPagerdutyAlertSchema>? alerts = default,
            global::System.Collections.Generic.IList<global::LangSmith.RunRulesWebhookSchema>? webhooks = default,
            int? evaluatorVersion = default,
            bool? createAlignmentQueue = default,
            bool? includeExtendedStats = default,
            global::LangSmith.RunRulesValidateSchemaGroupBy? groupBy = default,
            global::LangSmith.RunRuleSpendLimitSchemaInput? spendLimit = default,
            global::System.Guid? tracerSessionIssueId = default,
            object? testInputs = default,
            object? testOutputs = default,
            object? testReferenceOutputs = default,
            object? testAttachments = default,
            string? testThreadId = default,
            bool? validateProjectCompatibility = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}