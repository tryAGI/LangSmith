
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RunsanalyticsProjectUser
    {
        /// <summary>
        /// Number of finished root runs that failed. Null while statistics<br/>
        /// are pending, or when no error rate is available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_count")]
        public int? ErrorCount { get; set; }

        /// <summary>
        /// Fraction of finished root runs that failed, from 0 to 1. Omitted while statistics are pending or when the user has no finished root runs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_rate")]
        public double? ErrorRate { get; set; }

        /// <summary>
        /// Latest start time among matching root runs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_seen")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime LastSeen { get; set; }

        /// <summary>
        /// Median latency of the user's root runs, in seconds. Omitted while statistics are pending or when unavailable.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("latency_p50_seconds")]
        public double? LatencyP50Seconds { get; set; }

        /// <summary>
        /// 99th percentile latency of the user's root runs, in seconds. Omitted while statistics are pending or when unavailable.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("latency_p99_seconds")]
        public double? LatencyP99Seconds { get; set; }

        /// <summary>
        /// Whether statistics were returned: pending when none are available yet, or ready when<br/>
        /// they were returned. Ready statistics may still lag recent activity.<br/>
        /// Query again with the same activity window and filters to retrieve statistics that were pending.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stats_status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.RunsanalyticsProjectUserStatsStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.RunsanalyticsProjectUserStatsStatus StatsStatus { get; set; }

        /// <summary>
        /// Total cost in US dollars of the same runs as total_tokens. Omitted while statistics are pending or when unavailable.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_cost")]
        public double? TotalCost { get; set; }

        /// <summary>
        /// Total tokens of the window's runs that carry this user's metadata.user_id.<br/>
        /// That is not the total for the user's traces: a run tagged with a different<br/>
        /// user is not counted here, and an untagged run counts for no user at all.<br/>
        /// Omitted while statistics are pending.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_tokens")]
        public int? TotalTokens { get; set; }

        /// <summary>
        /// Number of finished root runs; runs that have not finished are not<br/>
        /// counted. Null while statistics are pending.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trace_count")]
        public int? TraceCount { get; set; }

        /// <summary>
        /// Application-defined user identity from a root run's metadata.user_id,<br/>
        /// returned as a string. Values need not be UUIDs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UserId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RunsanalyticsProjectUser" /> class.
        /// </summary>
        /// <param name="lastSeen">
        /// Latest start time among matching root runs.
        /// </param>
        /// <param name="statsStatus">
        /// Whether statistics were returned: pending when none are available yet, or ready when<br/>
        /// they were returned. Ready statistics may still lag recent activity.<br/>
        /// Query again with the same activity window and filters to retrieve statistics that were pending.
        /// </param>
        /// <param name="userId">
        /// Application-defined user identity from a root run's metadata.user_id,<br/>
        /// returned as a string. Values need not be UUIDs.
        /// </param>
        /// <param name="errorCount">
        /// Number of finished root runs that failed. Null while statistics<br/>
        /// are pending, or when no error rate is available.
        /// </param>
        /// <param name="errorRate">
        /// Fraction of finished root runs that failed, from 0 to 1. Omitted while statistics are pending or when the user has no finished root runs.
        /// </param>
        /// <param name="latencyP50Seconds">
        /// Median latency of the user's root runs, in seconds. Omitted while statistics are pending or when unavailable.
        /// </param>
        /// <param name="latencyP99Seconds">
        /// 99th percentile latency of the user's root runs, in seconds. Omitted while statistics are pending or when unavailable.
        /// </param>
        /// <param name="totalCost">
        /// Total cost in US dollars of the same runs as total_tokens. Omitted while statistics are pending or when unavailable.
        /// </param>
        /// <param name="totalTokens">
        /// Total tokens of the window's runs that carry this user's metadata.user_id.<br/>
        /// That is not the total for the user's traces: a run tagged with a different<br/>
        /// user is not counted here, and an untagged run counts for no user at all.<br/>
        /// Omitted while statistics are pending.
        /// </param>
        /// <param name="traceCount">
        /// Number of finished root runs; runs that have not finished are not<br/>
        /// counted. Null while statistics are pending.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RunsanalyticsProjectUser(
            global::System.DateTime lastSeen,
            global::LangSmith.RunsanalyticsProjectUserStatsStatus statsStatus,
            string userId,
            int? errorCount,
            double? errorRate,
            double? latencyP50Seconds,
            double? latencyP99Seconds,
            double? totalCost,
            int? totalTokens,
            int? traceCount)
        {
            this.ErrorCount = errorCount;
            this.ErrorRate = errorRate;
            this.LastSeen = lastSeen;
            this.LatencyP50Seconds = latencyP50Seconds;
            this.LatencyP99Seconds = latencyP99Seconds;
            this.StatsStatus = statsStatus;
            this.TotalCost = totalCost;
            this.TotalTokens = totalTokens;
            this.TraceCount = traceCount;
            this.UserId = userId ?? throw new global::System.ArgumentNullException(nameof(userId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RunsanalyticsProjectUser" /> class.
        /// </summary>
        public RunsanalyticsProjectUser()
        {
        }

    }
}