#nullable enable

namespace LangSmith
{
    public partial interface IAnnotationQueues2Client
    {
        /// <summary>
        /// Add a reviewer to an annotation queue<br/>
        /// Adds a workspace member, by identity ID, to the queue's assigned reviewers. Adding someone who is already a reviewer changes nothing and still returns 201. Requires permission to update the queue. When multi-reviewer queues are on for the workspace and the queue is a single queue, the person must be an active workspace member who can update the queue and create feedback, or the request fails with 400; if the queue's reviews per item is set, the new reviewer can be given pending reviews nobody has opened (see should_redistribute).
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AnnotationqueuesAddReviewerResponse> AddAReviewerToAnAnnotationQueueAsync(
            string queueId,

            global::LangSmith.AnnotationqueuesAddReviewerRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add a reviewer to an annotation queue<br/>
        /// Adds a workspace member, by identity ID, to the queue's assigned reviewers. Adding someone who is already a reviewer changes nothing and still returns 201. Requires permission to update the queue. When multi-reviewer queues are on for the workspace and the queue is a single queue, the person must be an active workspace member who can update the queue and create feedback, or the request fails with 400; if the queue's reviews per item is set, the new reviewer can be given pending reviews nobody has opened (see should_redistribute).
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.AnnotationqueuesAddReviewerResponse>> AddAReviewerToAnAnnotationQueueAsResponseAsync(
            string queueId,

            global::LangSmith.AnnotationqueuesAddReviewerRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add a reviewer to an annotation queue<br/>
        /// Adds a workspace member, by identity ID, to the queue's assigned reviewers. Adding someone who is already a reviewer changes nothing and still returns 201. Requires permission to update the queue. When multi-reviewer queues are on for the workspace and the queue is a single queue, the person must be an active workspace member who can update the queue and create feedback, or the request fails with 400; if the queue's reviews per item is set, the new reviewer can be given pending reviews nobody has opened (see should_redistribute).
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="identityId">
        /// Identity ID of the workspace member to add: the id in a queue's assigned_reviewers, not a user ID.
        /// </param>
        /// <param name="shouldRedistribute">
        /// Give the new reviewer pending reviews nobody has opened. Defaults to true. Only applies when the queue's reviews per item is a number.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AnnotationqueuesAddReviewerResponse> AddAReviewerToAnAnnotationQueueAsync(
            string queueId,
            string identityId,
            bool? shouldRedistribute = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}