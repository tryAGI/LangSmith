
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RunsanalyticsQueryUsersRequest
    {
        /// <summary>
        /// Opaque cursor from a previous response's next_cursor; omit for the first page.<br/>
        /// The activity window stays fixed, but activity that changes between pages can cause skipped or repeated users.<br/>
        /// Maximum encoded length is 65536 bytes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cursor")]
        public string? Cursor { get; set; }

        /// <summary>
        /// LangSmith filter expression evaluated against each finished root run; only matching root runs count toward a user,<br/>
        /// and users with no matching root run are not returned. For example: status:error.<br/>
        /// See https://docs.langchain.com/langsmith/filter-traces#query-syntax for syntax.<br/>
        /// Example: status:error
        /// </summary>
        /// <example>status:error</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("filter")]
        public string? Filter { get; set; }

        /// <summary>
        /// Exclusive upper bound on root run start time, in RFC 3339 format. Defaults to the current time on the first page; continuation pages keep the original window.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_start_time")]
        public global::System.DateTime? MaxStartTime { get; set; }

        /// <summary>
        /// Inclusive lower bound on root run start time, in RFC 3339 format. Defaults to seven days before max_start_time. The window must not exceed 31 days.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("min_start_time")]
        public global::System.DateTime? MinStartTime { get; set; }

        /// <summary>
        /// Number of users per page, from 1 to 100. Defaults to 20. Changing it between pages keeps the cursor's position and activity window.<br/>
        /// Default Value: 20
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("page_size")]
        public int? PageSize { get; set; }

        /// <summary>
        /// ID of the tracing project whose users to query.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid ProjectId { get; set; }

        /// <summary>
        /// Milliseconds to wait for user statistics, from 1 to 60000. When the limit passes, users are returned<br/>
        /// with stats_status=pending and null statistics. To get them, query again with the same project_id,<br/>
        /// filters, min_start_time and max_start_time; set max_start_time explicitly, because it otherwise<br/>
        /// defaults to the current time and the window moves. Omit to wait for statistics until the request deadline.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stats_wait_ms")]
        public int? StatsWaitMs { get; set; }

        /// <summary>
        /// LangSmith filter expression that restricts the traces used to find users and compute their statistics. Project and trace access restrictions always apply.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trace_filter")]
        public string? TraceFilter { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RunsanalyticsQueryUsersRequest" /> class.
        /// </summary>
        /// <param name="projectId">
        /// ID of the tracing project whose users to query.
        /// </param>
        /// <param name="cursor">
        /// Opaque cursor from a previous response's next_cursor; omit for the first page.<br/>
        /// The activity window stays fixed, but activity that changes between pages can cause skipped or repeated users.<br/>
        /// Maximum encoded length is 65536 bytes.
        /// </param>
        /// <param name="filter">
        /// LangSmith filter expression evaluated against each finished root run; only matching root runs count toward a user,<br/>
        /// and users with no matching root run are not returned. For example: status:error.<br/>
        /// See https://docs.langchain.com/langsmith/filter-traces#query-syntax for syntax.<br/>
        /// Example: status:error
        /// </param>
        /// <param name="maxStartTime">
        /// Exclusive upper bound on root run start time, in RFC 3339 format. Defaults to the current time on the first page; continuation pages keep the original window.
        /// </param>
        /// <param name="minStartTime">
        /// Inclusive lower bound on root run start time, in RFC 3339 format. Defaults to seven days before max_start_time. The window must not exceed 31 days.
        /// </param>
        /// <param name="pageSize">
        /// Number of users per page, from 1 to 100. Defaults to 20. Changing it between pages keeps the cursor's position and activity window.<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="statsWaitMs">
        /// Milliseconds to wait for user statistics, from 1 to 60000. When the limit passes, users are returned<br/>
        /// with stats_status=pending and null statistics. To get them, query again with the same project_id,<br/>
        /// filters, min_start_time and max_start_time; set max_start_time explicitly, because it otherwise<br/>
        /// defaults to the current time and the window moves. Omit to wait for statistics until the request deadline.
        /// </param>
        /// <param name="traceFilter">
        /// LangSmith filter expression that restricts the traces used to find users and compute their statistics. Project and trace access restrictions always apply.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RunsanalyticsQueryUsersRequest(
            global::System.Guid projectId,
            string? cursor,
            string? filter,
            global::System.DateTime? maxStartTime,
            global::System.DateTime? minStartTime,
            int? pageSize,
            int? statsWaitMs,
            string? traceFilter)
        {
            this.Cursor = cursor;
            this.Filter = filter;
            this.MaxStartTime = maxStartTime;
            this.MinStartTime = minStartTime;
            this.PageSize = pageSize;
            this.ProjectId = projectId;
            this.StatsWaitMs = statsWaitMs;
            this.TraceFilter = traceFilter;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RunsanalyticsQueryUsersRequest" /> class.
        /// </summary>
        public RunsanalyticsQueryUsersRequest()
        {
        }

    }
}