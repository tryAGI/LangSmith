#nullable enable

namespace LangSmith
{
    public partial interface IBulkExportsClient
    {
        /// <summary>
        /// Create Bulk Export<br/>
        /// Create a new bulk export
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.BulkExport> CreateBulkExportAsync(

            global::LangSmith.BulkExportCreate request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Bulk Export<br/>
        /// Create a new bulk export
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.BulkExport>> CreateBulkExportAsResponseAsync(

            global::LangSmith.BulkExportCreate request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Bulk Export<br/>
        /// Create a new bulk export
        /// </summary>
        /// <param name="bulkExportDestinationId"></param>
        /// <param name="sessionId"></param>
        /// <param name="allExperiments">
        /// Default Value: false
        /// </param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="filter">
        /// LangSmith filter expression that selects the runs to export. On LangSmith Cloud and supported self-hosted installations, use v2 syntax, for example run_type:llm. See https://docs.langchain.com/langsmith/filter-traces#query-syntax. On self-hosted installations without v2 export filters, use function-style syntax, for example eq(run_type, "llm"). See https://docs.langchain.com/langsmith/trace-query-syntax#filter-query-language.
        /// </param>
        /// <param name="format">
        /// Default Value: Parquet
        /// </param>
        /// <param name="formatVersion">
        /// Enum for bulk export format versions.<br/>
        /// Default Value: v1
        /// </param>
        /// <param name="compression">
        /// Default Value: zstandard
        /// </param>
        /// <param name="isRollupDisabled">
        /// Default Value: false
        /// </param>
        /// <param name="intervalHours"></param>
        /// <param name="exportFields"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.BulkExport> CreateBulkExportAsync(
            global::System.Guid bulkExportDestinationId,
            global::System.DateTime startTime,
            global::System.Guid? sessionId = default,
            bool? allExperiments = default,
            global::System.DateTime? endTime = default,
            string? filter = default,
            global::LangSmith.BulkExportFormat? format = default,
            global::LangSmith.BulkExportFormatVersion? formatVersion = default,
            global::LangSmith.BulkExportCompression? compression = default,
            bool? isRollupDisabled = default,
            int? intervalHours = default,
            global::System.Collections.Generic.IList<string>? exportFields = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}