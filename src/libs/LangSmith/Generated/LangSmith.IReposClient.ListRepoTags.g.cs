#nullable enable

namespace LangSmith
{
    public partial interface IReposClient
    {
        /// <summary>
        /// List Repo Tags<br/>
        /// Get all repo tags.
        /// </summary>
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
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="offset">
        /// Default Value: 0
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.ListTagsResponse> ListRepoTagsAsync(
            string? tenantHandle = default,
            global::System.Guid? tenantId = default,
            string? query = default,
            bool? hasCommits = default,
            global::System.Collections.Generic.IList<string>? tags = default,
            global::LangSmith.ListRepoTagsApiV1ReposTagsGetIsArchived? isArchived = default,
            global::LangSmith.TrueFalseLiteral? isPublic = default,
            string? upstreamRepoOwner = default,
            string? upstreamRepoHandle = default,
            global::System.Collections.Generic.IList<global::System.Guid>? tagValueId = default,
            global::LangSmith.ListRepoTagsApiV1ReposTagsGetRepoType? repoType = default,
            global::System.Collections.Generic.IList<global::LangSmith.ListRepoTagsApiV1ReposTagsGetRepoTypesVariant1Item>? repoTypes = default,
            global::LangSmith.ListRepoTagsApiV1ReposTagsGetSource? source = default,
            int? limit = default,
            int? offset = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Repo Tags<br/>
        /// Get all repo tags.
        /// </summary>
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
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="offset">
        /// Default Value: 0
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.ListTagsResponse>> ListRepoTagsAsResponseAsync(
            string? tenantHandle = default,
            global::System.Guid? tenantId = default,
            string? query = default,
            bool? hasCommits = default,
            global::System.Collections.Generic.IList<string>? tags = default,
            global::LangSmith.ListRepoTagsApiV1ReposTagsGetIsArchived? isArchived = default,
            global::LangSmith.TrueFalseLiteral? isPublic = default,
            string? upstreamRepoOwner = default,
            string? upstreamRepoHandle = default,
            global::System.Collections.Generic.IList<global::System.Guid>? tagValueId = default,
            global::LangSmith.ListRepoTagsApiV1ReposTagsGetRepoType? repoType = default,
            global::System.Collections.Generic.IList<global::LangSmith.ListRepoTagsApiV1ReposTagsGetRepoTypesVariant1Item>? repoTypes = default,
            global::LangSmith.ListRepoTagsApiV1ReposTagsGetSource? source = default,
            int? limit = default,
            int? offset = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}