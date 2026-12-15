
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// A raven-1 trajectory model evaluator to create and attach to a project.
    /// </summary>
    public sealed partial class TrajectoryModelRuleCreateSchema
    {
        /// <summary>
        /// The evaluator's name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("display_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DisplayName { get; set; }

        /// <summary>
        /// The tracing project whose threads to evaluate.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid SessionId { get; set; }

        /// <summary>
        /// The questions, keyed by feedback key, in the order to ask them. Choice questions take up to 16 options.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("questions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::LangSmith.DecisionModelQuestion> Questions { get; set; }

        /// <summary>
        /// The fraction of threads to evaluate.<br/>
        /// Default Value: 1F
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sampling_rate")]
        public double? SamplingRate { get; set; }

        /// <summary>
        /// Only evaluate threads whose runs match this filter.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filter")]
        public string? Filter { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TrajectoryModelRuleCreateSchema" /> class.
        /// </summary>
        /// <param name="displayName">
        /// The evaluator's name.
        /// </param>
        /// <param name="sessionId">
        /// The tracing project whose threads to evaluate.
        /// </param>
        /// <param name="questions">
        /// The questions, keyed by feedback key, in the order to ask them. Choice questions take up to 16 options.
        /// </param>
        /// <param name="samplingRate">
        /// The fraction of threads to evaluate.<br/>
        /// Default Value: 1F
        /// </param>
        /// <param name="filter">
        /// Only evaluate threads whose runs match this filter.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TrajectoryModelRuleCreateSchema(
            string displayName,
            global::System.Guid sessionId,
            global::System.Collections.Generic.Dictionary<string, global::LangSmith.DecisionModelQuestion> questions,
            double? samplingRate,
            string? filter)
        {
            this.DisplayName = displayName ?? throw new global::System.ArgumentNullException(nameof(displayName));
            this.SessionId = sessionId;
            this.Questions = questions ?? throw new global::System.ArgumentNullException(nameof(questions));
            this.SamplingRate = samplingRate;
            this.Filter = filter;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TrajectoryModelRuleCreateSchema" /> class.
        /// </summary>
        public TrajectoryModelRuleCreateSchema()
        {
        }

    }
}