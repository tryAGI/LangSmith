#nullable enable

namespace LangSmith
{
    public partial interface IAnnotationQueues2Client
    {
        /// <summary>
        /// Get annotation queue item placement<br/>
        /// Resolve a RUN or THREAD item to its current review section and zero-based position for deep linking. An active item outside the caller's needs_my_review and needs_others_review, such as one dealt only to other reviewers, resolves to waiting_on_others. The returned cursor counts RUN and THREAD items together, so it is only valid for a list request with no item_type or start-time filter.
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="itemId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AnnotationqueuesAnnotationQueueItemPlacementResponse> GetAnnotationQueueItemPlacementAsync(
            string queueId,
            string itemId,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get annotation queue item placement<br/>
        /// Resolve a RUN or THREAD item to its current review section and zero-based position for deep linking. An active item outside the caller's needs_my_review and needs_others_review, such as one dealt only to other reviewers, resolves to waiting_on_others. The returned cursor counts RUN and THREAD items together, so it is only valid for a list request with no item_type or start-time filter.
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="itemId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.AnnotationqueuesAnnotationQueueItemPlacementResponse>> GetAnnotationQueueItemPlacementAsResponseAsync(
            string queueId,
            string itemId,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}