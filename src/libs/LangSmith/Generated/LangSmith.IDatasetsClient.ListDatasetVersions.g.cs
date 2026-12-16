#nullable enable

namespace LangSmith
{
    public partial interface IDatasetsClient
    {
        /// <summary>
        /// List dataset versions<br/>
        /// Returns one page of the versions of a dataset, newest first. A version is the state of the dataset after a change to its examples; its as_of is the time of that change, and its tags are the tags pointing at it.<br/>
        /// Pass the next_cursor of a response as cursor, with the same search and example_id, to get the next page. next_cursor is null on the last page.<br/>
        /// Requires permission to read the dataset.
        /// </summary>
        /// <param name="datasetId"></param>
        /// <param name="search"></param>
        /// <param name="exampleId"></param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.DatasetsListDatasetVersionsV2Response> ListDatasetVersionsAsync(
            global::System.Guid datasetId,
            string? search = default,
            global::System.Guid? exampleId = default,
            int? pageSize = default,
            string? cursor = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List dataset versions<br/>
        /// Returns one page of the versions of a dataset, newest first. A version is the state of the dataset after a change to its examples; its as_of is the time of that change, and its tags are the tags pointing at it.<br/>
        /// Pass the next_cursor of a response as cursor, with the same search and example_id, to get the next page. next_cursor is null on the last page.<br/>
        /// Requires permission to read the dataset.
        /// </summary>
        /// <param name="datasetId"></param>
        /// <param name="search"></param>
        /// <param name="exampleId"></param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.DatasetsListDatasetVersionsV2Response>> ListDatasetVersionsAsResponseAsync(
            global::System.Guid datasetId,
            string? search = default,
            global::System.Guid? exampleId = default,
            int? pageSize = default,
            string? cursor = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}