#nullable enable

namespace LangSmith
{
    public partial interface IWorkspacesClient
    {
        /// <summary>
        /// List workspaces<br/>
        /// List the workspaces in the current organization where the caller has a role, with the caller's role and permissions in each. Workspaces are sorted by sort_by, then by id. Pass next_cursor as cursor to retrieve the next page, keeping the other query parameters unchanged. Pagination reflects the current workspaces on each request, rather than a snapshot.
        /// </summary>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="includeDeleted">
        /// Default Value: false
        /// </param>
        /// <param name="sortBy">
        /// Default Value: display_name
        /// </param>
        /// <param name="sortOrder">
        /// Default Value: asc
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.WorkspacesListWorkspacesResponse> ListWorkspaces2Async(
            int? pageSize = default,
            string? cursor = default,
            bool? includeDeleted = default,
            global::LangSmith.ListWorkspacesV2SortBy? sortBy = default,
            global::LangSmith.ListWorkspacesV2SortOrder? sortOrder = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List workspaces<br/>
        /// List the workspaces in the current organization where the caller has a role, with the caller's role and permissions in each. Workspaces are sorted by sort_by, then by id. Pass next_cursor as cursor to retrieve the next page, keeping the other query parameters unchanged. Pagination reflects the current workspaces on each request, rather than a snapshot.
        /// </summary>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="includeDeleted">
        /// Default Value: false
        /// </param>
        /// <param name="sortBy">
        /// Default Value: display_name
        /// </param>
        /// <param name="sortOrder">
        /// Default Value: asc
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.WorkspacesListWorkspacesResponse>> ListWorkspaces2AsResponseAsync(
            int? pageSize = default,
            string? cursor = default,
            bool? includeDeleted = default,
            global::LangSmith.ListWorkspacesV2SortBy? sortBy = default,
            global::LangSmith.ListWorkspacesV2SortOrder? sortOrder = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}