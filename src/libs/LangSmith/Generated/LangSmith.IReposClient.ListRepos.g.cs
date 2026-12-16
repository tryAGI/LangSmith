#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace LangSmith
{
    public partial interface IReposClient
    {
        /// <summary>
        /// List Repos<br/>
        /// List the prompt, file, agent and skill repos the caller can read.<br/>
        /// Returns the current workspace's repos and public repos, sorted by likes<br/>
        /// by default. Only prompt repos are returned unless repo_types is set, and<br/>
        /// archived repos are hidden unless is_archived is set.<br/>
        /// Page with page_size and cursor: pass next_cursor from the previous response<br/>
        /// as cursor until next_cursor is null. The limit and offset parameters are<br/>
        /// still accepted but cannot be combined with cursor.
        /// </summary>
        /// <param name="limit">
        /// Deprecated: use page_size and cursor.<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="offset">
        /// Deprecated: use page_size and cursor.<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="pageSize">
        /// Number of repos per page. Max 100.<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="cursor">
        /// Opaque cursor from the previous response's next_cursor. Omit for the first page. Cannot be combined with offset.
        /// </param>
        /// <param name="withLatestManifest">
        /// Include each repo's latest commit manifest.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="includeOwners">
        /// Include each repo's owners.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="tenantHandle">
        /// Only repos owned by the workspace with this handle. Ignored when tenant_id is set.
        /// </param>
        /// <param name="tenantId">
        /// Only repos owned by this workspace ID.
        /// </param>
        /// <param name="query">
        /// Search text matched against the repo handle, description and owner handle. An owner/repo value searches that owner's repos by name.
        /// </param>
        /// <param name="hasCommits">
        /// When true, only repos with at least one published commit.
        /// </param>
        /// <param name="tags">
        /// Only repos that have every one of these tags (the repo's tags field, not resource tags).
        /// </param>
        /// <param name="isArchived">
        /// true returns only archived repos, allow returns archived and active repos, and false (the default) only active ones.
        /// </param>
        /// <param name="isPublic">
        /// true returns only public repos and false only private ones. Omit for both.
        /// </param>
        /// <param name="upstreamRepoOwner">
        /// Owner handle of the repo given in upstream_repo_handle. Defaults to the current workspace.
        /// </param>
        /// <param name="upstreamRepoHandle">
        /// Only repos forked from the repo with this handle.
        /// </param>
        /// <param name="tagValueId">
        /// Only repos with these resource tag value IDs.
        /// </param>
        /// <param name="repoType">
        /// Single repo type to include. Use repo_types to pass several.
        /// </param>
        /// <param name="repoTypes">
        /// Repo types to include: prompt, file, agent or skill. Defaults to prompt only.
        /// </param>
        /// <param name="source">
        /// Only repos with this source: internal or external.
        /// </param>
        /// <param name="sortField">
        /// Field to sort by: num_likes (the default), num_downloads, num_views, updated_at or relevance.
        /// </param>
        /// <param name="sortDirection">
        /// Sort direction: asc or desc (the default).
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.ListReposResponse> ListReposAsync(
            int? limit = default,
            int? offset = default,
            int? pageSize = default,
            string? cursor = default,
            bool? withLatestManifest = default,
            bool? includeOwners = default,
            string? tenantHandle = default,
            global::System.Guid? tenantId = default,
            string? query = default,
            bool? hasCommits = default,
            global::System.Collections.Generic.IList<string>? tags = default,
            global::LangSmith.ListReposApiV1ReposGetIsArchived? isArchived = default,
            global::LangSmith.TrueFalseLiteral? isPublic = default,
            string? upstreamRepoOwner = default,
            string? upstreamRepoHandle = default,
            global::System.Collections.Generic.IList<global::System.Guid>? tagValueId = default,
            global::LangSmith.ListReposApiV1ReposGetRepoType? repoType = default,
            global::System.Collections.Generic.IList<global::LangSmith.ListReposApiV1ReposGetRepoTypesVariant1Item>? repoTypes = default,
            global::LangSmith.ListReposApiV1ReposGetSource? source = default,
            global::LangSmith.ListReposApiV1ReposGetSortField? sortField = default,
            string? sortDirection = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Repos<br/>
        /// List the prompt, file, agent and skill repos the caller can read.<br/>
        /// Returns the current workspace's repos and public repos, sorted by likes<br/>
        /// by default. Only prompt repos are returned unless repo_types is set, and<br/>
        /// archived repos are hidden unless is_archived is set.<br/>
        /// Page with page_size and cursor: pass next_cursor from the previous response<br/>
        /// as cursor until next_cursor is null. The limit and offset parameters are<br/>
        /// still accepted but cannot be combined with cursor.
        /// </summary>
        /// <param name="limit">
        /// Deprecated: use page_size and cursor.<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="offset">
        /// Deprecated: use page_size and cursor.<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="pageSize">
        /// Number of repos per page. Max 100.<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="cursor">
        /// Opaque cursor from the previous response's next_cursor. Omit for the first page. Cannot be combined with offset.
        /// </param>
        /// <param name="withLatestManifest">
        /// Include each repo's latest commit manifest.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="includeOwners">
        /// Include each repo's owners.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="tenantHandle">
        /// Only repos owned by the workspace with this handle. Ignored when tenant_id is set.
        /// </param>
        /// <param name="tenantId">
        /// Only repos owned by this workspace ID.
        /// </param>
        /// <param name="query">
        /// Search text matched against the repo handle, description and owner handle. An owner/repo value searches that owner's repos by name.
        /// </param>
        /// <param name="hasCommits">
        /// When true, only repos with at least one published commit.
        /// </param>
        /// <param name="tags">
        /// Only repos that have every one of these tags (the repo's tags field, not resource tags).
        /// </param>
        /// <param name="isArchived">
        /// true returns only archived repos, allow returns archived and active repos, and false (the default) only active ones.
        /// </param>
        /// <param name="isPublic">
        /// true returns only public repos and false only private ones. Omit for both.
        /// </param>
        /// <param name="upstreamRepoOwner">
        /// Owner handle of the repo given in upstream_repo_handle. Defaults to the current workspace.
        /// </param>
        /// <param name="upstreamRepoHandle">
        /// Only repos forked from the repo with this handle.
        /// </param>
        /// <param name="tagValueId">
        /// Only repos with these resource tag value IDs.
        /// </param>
        /// <param name="repoType">
        /// Single repo type to include. Use repo_types to pass several.
        /// </param>
        /// <param name="repoTypes">
        /// Repo types to include: prompt, file, agent or skill. Defaults to prompt only.
        /// </param>
        /// <param name="source">
        /// Only repos with this source: internal or external.
        /// </param>
        /// <param name="sortField">
        /// Field to sort by: num_likes (the default), num_downloads, num_views, updated_at or relevance.
        /// </param>
        /// <param name="sortDirection">
        /// Sort direction: asc or desc (the default).
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.ListReposResponse>> ListReposAsResponseAsync(
            int? limit = default,
            int? offset = default,
            int? pageSize = default,
            string? cursor = default,
            bool? withLatestManifest = default,
            bool? includeOwners = default,
            string? tenantHandle = default,
            global::System.Guid? tenantId = default,
            string? query = default,
            bool? hasCommits = default,
            global::System.Collections.Generic.IList<string>? tags = default,
            global::LangSmith.ListReposApiV1ReposGetIsArchived? isArchived = default,
            global::LangSmith.TrueFalseLiteral? isPublic = default,
            string? upstreamRepoOwner = default,
            string? upstreamRepoHandle = default,
            global::System.Collections.Generic.IList<global::System.Guid>? tagValueId = default,
            global::LangSmith.ListReposApiV1ReposGetRepoType? repoType = default,
            global::System.Collections.Generic.IList<global::LangSmith.ListReposApiV1ReposGetRepoTypesVariant1Item>? repoTypes = default,
            global::LangSmith.ListReposApiV1ReposGetSource? source = default,
            global::LangSmith.ListReposApiV1ReposGetSortField? sortField = default,
            string? sortDirection = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}