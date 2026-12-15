#nullable enable

namespace LangSmith
{
    public partial interface IAnnotationQueues2Client
    {
        /// <summary>
        /// List annotation queue items<br/>
        /// List RUN and THREAD items in a single annotation queue for one review status section, with opaque cursor pagination. Optional item_type=RUN|THREAD filters the page. Optional min_start_time/max_start_time bound the item's trace start time; items with no start time are excluded when either bound is set. direction=backward returns the page before the supplied cursor, or the last page of the list when no cursor is given. Items in a page are always in list order; use previous_cursor to keep going backward. next_cursor marks the end of the page; pass it with direction=forward to get the page after it. SDK auto-paging sends next_cursor with your original direction, so to page backward, call list once per page and pass previous_cursor. open, waiting_on_others and needs_my_review list oldest first; needs_others_review and archived list newest first, so their last page holds the oldest items. The response contains item metadata only, not expanded run or thread payloads. status=open returns every open item in the queue, oldest first, whoever it waits on. status=waiting_on_others returns the active items outside the caller's needs_my_review, oldest first, including items dealt only to other reviewers. status=archived returns items whose queue review requirements have been satisfied, not merely items the caller personally marked completed.
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="status"></param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="itemType"></param>
        /// <param name="minStartTime"></param>
        /// <param name="maxStartTime"></param>
        /// <param name="sourceRuleId"></param>
        /// <param name="direction">
        /// Default Value: forward
        /// </param>
        /// <param name="agreement"></param>
        /// <param name="hasUnresolvedKeys"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AnnotationqueuesListAnnotationQueueItemsResponse> ListAnnotationQueueItemsAsync(
            string queueId,
            global::LangSmith.GetPlatformAnnotationQueuesItemsStatus status,
            int? pageSize = default,
            string? cursor = default,
            global::LangSmith.GetPlatformAnnotationQueuesItemsItemType? itemType = default,
            global::System.DateTime? minStartTime = default,
            global::System.DateTime? maxStartTime = default,
            global::System.Guid? sourceRuleId = default,
            global::LangSmith.GetPlatformAnnotationQueuesItemsDirection? direction = default,
            global::LangSmith.GetPlatformAnnotationQueuesItemsAgreement? agreement = default,
            bool? hasUnresolvedKeys = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List annotation queue items<br/>
        /// List RUN and THREAD items in a single annotation queue for one review status section, with opaque cursor pagination. Optional item_type=RUN|THREAD filters the page. Optional min_start_time/max_start_time bound the item's trace start time; items with no start time are excluded when either bound is set. direction=backward returns the page before the supplied cursor, or the last page of the list when no cursor is given. Items in a page are always in list order; use previous_cursor to keep going backward. next_cursor marks the end of the page; pass it with direction=forward to get the page after it. SDK auto-paging sends next_cursor with your original direction, so to page backward, call list once per page and pass previous_cursor. open, waiting_on_others and needs_my_review list oldest first; needs_others_review and archived list newest first, so their last page holds the oldest items. The response contains item metadata only, not expanded run or thread payloads. status=open returns every open item in the queue, oldest first, whoever it waits on. status=waiting_on_others returns the active items outside the caller's needs_my_review, oldest first, including items dealt only to other reviewers. status=archived returns items whose queue review requirements have been satisfied, not merely items the caller personally marked completed.
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="status"></param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="itemType"></param>
        /// <param name="minStartTime"></param>
        /// <param name="maxStartTime"></param>
        /// <param name="sourceRuleId"></param>
        /// <param name="direction">
        /// Default Value: forward
        /// </param>
        /// <param name="agreement"></param>
        /// <param name="hasUnresolvedKeys"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.AnnotationqueuesListAnnotationQueueItemsResponse>> ListAnnotationQueueItemsAsResponseAsync(
            string queueId,
            global::LangSmith.GetPlatformAnnotationQueuesItemsStatus status,
            int? pageSize = default,
            string? cursor = default,
            global::LangSmith.GetPlatformAnnotationQueuesItemsItemType? itemType = default,
            global::System.DateTime? minStartTime = default,
            global::System.DateTime? maxStartTime = default,
            global::System.Guid? sourceRuleId = default,
            global::LangSmith.GetPlatformAnnotationQueuesItemsDirection? direction = default,
            global::LangSmith.GetPlatformAnnotationQueuesItemsAgreement? agreement = default,
            bool? hasUnresolvedKeys = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}