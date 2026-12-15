#nullable enable

namespace LangSmith
{
    public partial interface ISqlClient
    {
        /// <summary>
        /// Query tracing data with SQL<br/>
        /// GET with body payload — no resources created. Returns the rows matching the read-only SQL query passed as the request payload, limited to the given tracing projects. Results are limited to a configured number of rows, 1000 by default.<br/>
        /// **Beta:** This endpoint is in active development and may change without notice.
        /// </summary>
        /// <param name="schemaOnly"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.SqlqueryQueryResponse> QueryTracingDataWithSqlAsync(

            global::LangSmith.SqlqueryQueryRequest request,
            bool? schemaOnly = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Query tracing data with SQL<br/>
        /// GET with body payload — no resources created. Returns the rows matching the read-only SQL query passed as the request payload, limited to the given tracing projects. Results are limited to a configured number of rows, 1000 by default.<br/>
        /// **Beta:** This endpoint is in active development and may change without notice.
        /// </summary>
        /// <param name="schemaOnly"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.SqlqueryQueryResponse>> QueryTracingDataWithSqlAsResponseAsync(

            global::LangSmith.SqlqueryQueryRequest request,
            bool? schemaOnly = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Query tracing data with SQL<br/>
        /// GET with body payload — no resources created. Returns the rows matching the read-only SQL query passed as the request payload, limited to the given tracing projects. Results are limited to a configured number of rows, 1000 by default.<br/>
        /// **Beta:** This endpoint is in active development and may change without notice.
        /// </summary>
        /// <param name="schemaOnly"></param>
        /// <param name="projectIds">
        /// ProjectIDs are the tracing projects the query can read.
        /// </param>
        /// <param name="query">
        /// Query is a single read-only SQL statement in PostgreSQL-style syntax. Queries over runs need a `start_time` lower bound.<br/>
        /// Read JSON fields such as metadata with `-&gt;` and `-&gt;&gt;`, e.g. `metadata-&gt;&gt;'key'`; `-&gt;&gt;` also reads JSON stored as text,<br/>
        /// e.g. `(outputs-&gt;&gt;'content')-&gt;&gt;'status'`. Count conditionally with `count(*) FILTER (WHERE ...)`. inputs, outputs<br/>
        /// and error can be selected but not used in conditions; match text in them with `SEARCH(column, 'text')` in `WHERE`.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.SqlqueryQueryResponse> QueryTracingDataWithSqlAsync(
            global::System.Collections.Generic.IList<global::System.Guid> projectIds,
            string query,
            bool? schemaOnly = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}