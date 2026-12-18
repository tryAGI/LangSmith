#nullable enable

namespace LangSmith
{
    public partial interface IAnnotationQueues2Client
    {
        /// <summary>
        /// Delete annotation queue items<br/>
        /// Remove RUN or THREAD items from a single annotation queue by item ID, or remove RUN items by run ID. Provide item_ids or run_ids, not both. Both active and completed items can be removed. With run_ids, every item of each run is removed.
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.Dictionary<string, string>> DeleteAnnotationQueueItemsAsync(
            string queueId,

            global::LangSmith.AnnotationqueuesDeleteAnnotationQueueItemsRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete annotation queue items<br/>
        /// Remove RUN or THREAD items from a single annotation queue by item ID, or remove RUN items by run ID. Provide item_ids or run_ids, not both. Both active and completed items can be removed. With run_ids, every item of each run is removed.
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::System.Collections.Generic.Dictionary<string, string>>> DeleteAnnotationQueueItemsAsResponseAsync(
            string queueId,

            global::LangSmith.AnnotationqueuesDeleteAnnotationQueueItemsRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete annotation queue items<br/>
        /// Remove RUN or THREAD items from a single annotation queue by item ID, or remove RUN items by run ID. Provide item_ids or run_ids, not both. Both active and completed items can be removed. With run_ids, every item of each run is removed.
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="itemIds"></param>
        /// <param name="runIds"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.Dictionary<string, string>> DeleteAnnotationQueueItemsAsync(
            string queueId,
            global::System.Collections.Generic.IList<string>? itemIds = default,
            global::System.Collections.Generic.IList<string>? runIds = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}