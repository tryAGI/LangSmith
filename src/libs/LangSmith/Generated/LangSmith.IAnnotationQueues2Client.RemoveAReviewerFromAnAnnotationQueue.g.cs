#nullable enable

namespace LangSmith
{
    public partial interface IAnnotationQueues2Client
    {
        /// <summary>
        /// Remove a reviewer from an annotation queue<br/>
        /// Removes a person, by identity ID, from the queue's assigned reviewers. Removing someone who is not a reviewer changes nothing and still returns 204. Requires permission to update the queue. When multi-reviewer queues are on for the workspace and the queue is a single queue, their unfinished reviews go to the remaining reviewers, and the request fails with 400 if it would leave fewer reviewers than the queue's reviews per item.
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="identityId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task RemoveAReviewerFromAnAnnotationQueueAsync(
            string queueId,
            string identityId,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Remove a reviewer from an annotation queue<br/>
        /// Removes a person, by identity ID, from the queue's assigned reviewers. Removing someone who is not a reviewer changes nothing and still returns 204. Requires permission to update the queue. When multi-reviewer queues are on for the workspace and the queue is a single queue, their unfinished reviews go to the remaining reviewers, and the request fails with 400 if it would leave fewer reviewers than the queue's reviews per item.
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="identityId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse> RemoveAReviewerFromAnAnnotationQueueAsResponseAsync(
            string queueId,
            string identityId,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}