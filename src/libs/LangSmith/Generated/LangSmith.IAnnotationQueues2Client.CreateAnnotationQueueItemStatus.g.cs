#nullable enable

namespace LangSmith
{
    public partial interface IAnnotationQueues2Client
    {
        /// <summary>
        /// Create annotation queue item status<br/>
        /// Log the caller's reviewer status for a RUN or THREAD annotation queue item. A null status re-shows the item for this reviewer. `is_archived` in the response is true when this status closed the item. Service accounts are not reviewers. A service account's `completed` closes the item only in a queue with 1 review per item and no assigned reviewers. In every other queue, only people's completions count, and a service account's `completed` returns 409 and records nothing.
        /// </summary>
        /// <param name="queueItemId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AnnotationqueuesCreateAnnotationQueueItemStatusResponse> CreateAnnotationQueueItemStatusAsync(
            string queueItemId,

            global::LangSmith.AnnotationqueuesCreateAnnotationQueueItemStatusRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create annotation queue item status<br/>
        /// Log the caller's reviewer status for a RUN or THREAD annotation queue item. A null status re-shows the item for this reviewer. `is_archived` in the response is true when this status closed the item. Service accounts are not reviewers. A service account's `completed` closes the item only in a queue with 1 review per item and no assigned reviewers. In every other queue, only people's completions count, and a service account's `completed` returns 409 and records nothing.
        /// </summary>
        /// <param name="queueItemId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.AnnotationqueuesCreateAnnotationQueueItemStatusResponse>> CreateAnnotationQueueItemStatusAsResponseAsync(
            string queueItemId,

            global::LangSmith.AnnotationqueuesCreateAnnotationQueueItemStatusRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create annotation queue item status<br/>
        /// Log the caller's reviewer status for a RUN or THREAD annotation queue item. A null status re-shows the item for this reviewer. `is_archived` in the response is true when this status closed the item. Service accounts are not reviewers. A service account's `completed` closes the item only in a queue with 1 review per item and no assigned reviewers. In every other queue, only people's completions count, and a service account's `completed` returns 409 and records nothing.
        /// </summary>
        /// <param name="queueItemId"></param>
        /// <param name="overrideAddedAt"></param>
        /// <param name="status"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AnnotationqueuesCreateAnnotationQueueItemStatusResponse> CreateAnnotationQueueItemStatusAsync(
            string queueItemId,
            string? overrideAddedAt = default,
            global::LangSmith.AnnotationqueuesAnnotationQueueReviewStatus? status = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}