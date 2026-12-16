#nullable enable

namespace LangSmith
{
    public partial interface IReposClient
    {
        /// <summary>
        /// Create Repo<br/>
        /// Create an empty repo in the current workspace.<br/>
        /// Push content to it with a commit. Returns 409 when the workspace already<br/>
        /// has a repo with the same handle.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.CreateRepoResponse> CreateRepoAsync(

            global::LangSmith.CreateRepoRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Repo<br/>
        /// Create an empty repo in the current workspace.<br/>
        /// Push content to it with a commit. Returns 409 when the workspace already<br/>
        /// has a repo with the same handle.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.CreateRepoResponse>> CreateRepoAsResponseAsync(

            global::LangSmith.CreateRepoRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Repo<br/>
        /// Create an empty repo in the current workspace.<br/>
        /// Push content to it with a commit. Returns 409 when the workspace already<br/>
        /// has a repo with the same handle.
        /// </summary>
        /// <param name="tagValueIds">
        /// IDs of resource tag values to apply to the new repo. At most 100.
        /// </param>
        /// <param name="repoHandle">
        /// Name of the repo, unique in the workspace: lowercase letters, digits, hyphens and underscores, starting with a letter.
        /// </param>
        /// <param name="description">
        /// Short description of the repo.
        /// </param>
        /// <param name="readme">
        /// Markdown readme shown on the repo page.
        /// </param>
        /// <param name="isPublic">
        /// Whether anyone can read the repo. Public repos are refused when the organization disables public sharing.
        /// </param>
        /// <param name="tags">
        /// Free-form labels stored on the repo, for example a use case or model.
        /// </param>
        /// <param name="repoType">
        /// Kind of repo: prompt (the default), file, agent or skill.<br/>
        /// Default Value: prompt
        /// </param>
        /// <param name="source">
        /// Where the repo comes from: internal or external.
        /// </param>
        /// <param name="restrictedMode">
        /// When true, only the repo's owners can manage its tags and owners or delete it. The creator becomes the first owner.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.CreateRepoResponse> CreateRepoAsync(
            string repoHandle,
            bool isPublic,
            global::System.Collections.Generic.IList<global::System.Guid>? tagValueIds = default,
            string? description = default,
            string? readme = default,
            global::System.Collections.Generic.IList<string>? tags = default,
            global::LangSmith.CreateRepoRequestRepoType? repoType = default,
            global::LangSmith.CreateRepoRequestSource? source = default,
            bool? restrictedMode = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}