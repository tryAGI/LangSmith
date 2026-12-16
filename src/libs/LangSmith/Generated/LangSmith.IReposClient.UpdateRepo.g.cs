#nullable enable

namespace LangSmith
{
    public partial interface IReposClient
    {
        /// <summary>
        /// Update Repo<br/>
        /// Update a repo's description, readme, tags, visibility, archive state or restricted mode.<br/>
        /// Only the fields sent change; send at least one. Only repos in the current<br/>
        /// workspace can be updated.
        /// </summary>
        /// <param name="owner">
        /// Handle of the workspace that owns the repo, or - for the current workspace.
        /// </param>
        /// <param name="repo">
        /// Handle of the repo.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.GetRepoResponse> UpdateRepoAsync(
            string owner,
            string repo,

            global::LangSmith.UpdateRepoRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Repo<br/>
        /// Update a repo's description, readme, tags, visibility, archive state or restricted mode.<br/>
        /// Only the fields sent change; send at least one. Only repos in the current<br/>
        /// workspace can be updated.
        /// </summary>
        /// <param name="owner">
        /// Handle of the workspace that owns the repo, or - for the current workspace.
        /// </param>
        /// <param name="repo">
        /// Handle of the repo.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.GetRepoResponse>> UpdateRepoAsResponseAsync(
            string owner,
            string repo,

            global::LangSmith.UpdateRepoRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Repo<br/>
        /// Update a repo's description, readme, tags, visibility, archive state or restricted mode.<br/>
        /// Only the fields sent change; send at least one. Only repos in the current<br/>
        /// workspace can be updated.
        /// </summary>
        /// <param name="owner">
        /// Handle of the workspace that owns the repo, or - for the current workspace.
        /// </param>
        /// <param name="repo">
        /// Handle of the repo.
        /// </param>
        /// <param name="description">
        /// New description. Omitted fields keep their current value.
        /// </param>
        /// <param name="readme">
        /// New markdown readme.
        /// </param>
        /// <param name="tags">
        /// Labels for the repo, replacing the current list.
        /// </param>
        /// <param name="isPublic">
        /// Make the repo public or private. Changing it requires the prompts:make-public permission.
        /// </param>
        /// <param name="isArchived">
        /// Archive the repo (true) or restore it (false). Archived repos are hidden from lists by default.
        /// </param>
        /// <param name="restrictedMode">
        /// Turn restricted mode on or off. Turning it on requires the prompts:tag permission; turning it off requires being an owner of the repo.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.GetRepoResponse> UpdateRepoAsync(
            string owner,
            string repo,
            string? description = default,
            string? readme = default,
            global::System.Collections.Generic.IList<string>? tags = default,
            bool? isPublic = default,
            bool? isArchived = default,
            bool? restrictedMode = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}