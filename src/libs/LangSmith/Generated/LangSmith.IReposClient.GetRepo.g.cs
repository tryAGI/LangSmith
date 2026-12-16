#nullable enable

namespace LangSmith
{
    public partial interface IReposClient
    {
        /// <summary>
        /// Get Repo<br/>
        /// Get a repo by owner and handle, with its likes, downloads and latest commit hash.
        /// </summary>
        /// <param name="owner">
        /// Handle of the workspace that owns the repo, or - for the current workspace.
        /// </param>
        /// <param name="repo">
        /// Handle of the repo.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.GetRepoResponse> GetRepoAsync(
            string owner,
            string repo,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Repo<br/>
        /// Get a repo by owner and handle, with its likes, downloads and latest commit hash.
        /// </summary>
        /// <param name="owner">
        /// Handle of the workspace that owns the repo, or - for the current workspace.
        /// </param>
        /// <param name="repo">
        /// Handle of the repo.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.GetRepoResponse>> GetRepoAsResponseAsync(
            string owner,
            string repo,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}