#nullable enable

namespace LangSmith
{
    public partial interface IReposClient
    {
        /// <summary>
        /// Delete Repo<br/>
        /// Delete a repo with all its commits and tags.<br/>
        /// Deleting a repo that does not exist succeeds. In restricted mode only the<br/>
        /// repo's owners can delete it.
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
        global::System.Threading.Tasks.Task<string> DeleteRepoAsync(
            string owner,
            string repo,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Repo<br/>
        /// Delete a repo with all its commits and tags.<br/>
        /// Deleting a repo that does not exist succeeds. In restricted mode only the<br/>
        /// repo's owners can delete it.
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
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<string>> DeleteRepoAsResponseAsync(
            string owner,
            string repo,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}