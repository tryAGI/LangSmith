#nullable enable

namespace LangSmith
{
    public partial interface IBulkExportsClient
    {
        /// <summary>
        /// List a bulk export's runs<br/>
        /// Lists the runs of one bulk export in the order of their partitions, by start_time. A run exports one partition of the export's time range. Pass next_cursor as cursor to read the next page, until next_cursor is null.
        /// </summary>
        /// <param name="bulkExportId"></param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.ListingListBulkExportRunsResponse> ListABulkExportsRunsAsync(
            global::System.Guid bulkExportId,
            int? pageSize = default,
            string? cursor = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List a bulk export's runs<br/>
        /// Lists the runs of one bulk export in the order of their partitions, by start_time. A run exports one partition of the export's time range. Pass next_cursor as cursor to read the next page, until next_cursor is null.
        /// </summary>
        /// <param name="bulkExportId"></param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.ListingListBulkExportRunsResponse>> ListABulkExportsRunsAsResponseAsync(
            global::System.Guid bulkExportId,
            int? pageSize = default,
            string? cursor = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}