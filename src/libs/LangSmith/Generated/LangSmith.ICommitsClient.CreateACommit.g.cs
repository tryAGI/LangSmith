#nullable enable

namespace LangSmith
{
    public partial interface ICommitsClient
    {
        /// <summary>
        /// Create a commit<br/>
        /// Creates a new commit in a repository.<br/>
        /// Requires authentication and write access to the repository.
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="repo"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.CommitsCreateCommitResponse> CreateACommitAsync(
            string owner,
            string repo,

            global::LangSmith.CommitsCreateCommitReq request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a commit<br/>
        /// Creates a new commit in a repository.<br/>
        /// Requires authentication and write access to the repository.
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="repo"></param>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the declared base64 payload is decoded into incrementally, without materializing the response model or a payload array. Array payloads concatenate in document order; a missing or null payload writes nothing. If the call fails after some payload was decoded, the destination may already contain a partial payload.</param>
        /// <returns>The number of payload bytes written to <paramref name="destination"/>.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> CreateACommitWriteToAsync(
            string owner,
            string repo,

            global::LangSmith.CommitsCreateCommitReq request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a commit<br/>
        /// Creates a new commit in a repository.<br/>
        /// Requires authentication and write access to the repository.
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="repo"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.CommitsCreateCommitResponse>> CreateACommitAsResponseAsync(
            string owner,
            string repo,

            global::LangSmith.CommitsCreateCommitReq request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a commit<br/>
        /// Creates a new commit in a repository.<br/>
        /// Requires authentication and write access to the repository.
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="repo"></param>
        /// <param name="description">
        /// Description is an optional human-readable note stored with the commit.
        /// </param>
        /// <param name="manifest">
        /// Manifest is the serialized prompt object (LangChain JSON) to store as the new commit. A manifest identical to the latest commit is rejected with 409.
        /// </param>
        /// <param name="parentCommit">
        /// ParentCommit is the hash (8 to 64 characters) of the repository's latest commit. Omit it only for the first commit; any other value is rejected with 409.
        /// </param>
        /// <param name="skipWebhooks">
        /// SkipWebhooks allows skipping webhook notifications. Can be true (boolean) to skip all, or an array of webhook UUIDs to skip specific ones.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.CommitsCreateCommitResponse> CreateACommitAsync(
            string owner,
            string repo,
            object manifest,
            string? description = default,
            string? parentCommit = default,
            object? skipWebhooks = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}