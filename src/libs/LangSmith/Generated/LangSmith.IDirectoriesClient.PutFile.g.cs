#nullable enable

namespace LangSmith
{
    public partial interface IDirectoriesClient
    {
        /// <summary>
        /// Put file<br/>
        /// Creates or replaces one file of an agent or skill repository with the request body's bytes, as a new commit. Any content is accepted as is, text or binary, up to 25 MiB. Write to "latest", or to the commit the change is based on, which fails with 409 if the repository has moved past it.
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="repo"></param>
        /// <param name="commit"></param>
        /// <param name="filePath"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.DirectoryCommitResponse> PutFileAsync(
            string owner,
            string repo,
            string commit,
            string filePath,

            byte[] request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Put file<br/>
        /// Creates or replaces one file of an agent or skill repository with the request body's bytes, as a new commit. Any content is accepted as is, text or binary, up to 25 MiB. Write to "latest", or to the commit the change is based on, which fails with 409 if the repository has moved past it.
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="repo"></param>
        /// <param name="commit"></param>
        /// <param name="filePath"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.DirectoryCommitResponse>> PutFileAsResponseAsync(
            string owner,
            string repo,
            string commit,
            string filePath,

            byte[] request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Put file<br/>
        /// Creates or replaces one file of an agent or skill repository with the request body's bytes, as a new commit. Any content is accepted as is, text or binary, up to 25 MiB. Write to "latest", or to the commit the change is based on, which fails with 409 if the repository has moved past it.
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="repo"></param>
        /// <param name="commit"></param>
        /// <param name="filePath"></param>
        /// <param name="request">The request body bytes. The memory is sent without copying it into an array and is resent as-is on retries; keep it valid and unmodified until the call completes.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.DirectoryCommitResponse> PutFileAsync(
            string owner,
            string repo,
            string commit,
            string filePath,

            global::System.ReadOnlyMemory<byte> request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}