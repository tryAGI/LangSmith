
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace LangSmith
{
    public partial class ReposClient
    {

        private static readonly global::LangSmith.AutoSDKServer[] s_ListReposServers = new global::LangSmith.AutoSDKServer[]
        {            new global::LangSmith.AutoSDKServer(
                id: "https-api-smith-langchain-com",
                name: "api.smith.langchain.com",
                url: "https://api.smith.langchain.com/",
                description: ""),
            new global::LangSmith.AutoSDKServer(
                id: "file",
                name: "",
                url: "file:///",
                description: ""),
        };


        private static readonly global::LangSmith.EndPointSecurityRequirement s_ListReposSecurityRequirement0 =
            new global::LangSmith.EndPointSecurityRequirement
            {
                Authorizations = new global::LangSmith.EndPointAuthorizationRequirement[]
                {                    new global::LangSmith.EndPointAuthorizationRequirement
                    {
                        Type = "ApiKey",
                        SchemeId = "ApikeyXApiKey",
                        Location = "Header",
                        Name = "X-API-Key",
                        FriendlyName = "ApiKeyInHeader",
                    },
                },
            };
        private static readonly global::LangSmith.EndPointSecurityRequirement[] s_ListReposSecurityRequirements =
            new global::LangSmith.EndPointSecurityRequirement[]
            {                s_ListReposSecurityRequirement0,
            };
        partial void PrepareListReposArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref int? limit,
            ref int? offset,
            ref int? pageSize,
            ref string? cursor,
            ref bool? withLatestManifest,
            ref bool? includeOwners,
            ref string? tenantHandle,
            global::System.Guid? tenantId,
            ref string? query,
            bool? hasCommits,
            global::System.Collections.Generic.IList<string>? tags,
            ref global::LangSmith.ListReposApiV1ReposGetIsArchived? isArchived,
            ref global::LangSmith.TrueFalseLiteral? isPublic,
            ref string? upstreamRepoOwner,
            ref string? upstreamRepoHandle,
            global::System.Collections.Generic.IList<global::System.Guid>? tagValueId,
            ref global::LangSmith.ListReposApiV1ReposGetRepoType? repoType,
            global::System.Collections.Generic.IList<global::LangSmith.ListReposApiV1ReposGetRepoTypesVariant1Item>? repoTypes,
            ref global::LangSmith.ListReposApiV1ReposGetSource? source,
            ref global::LangSmith.ListReposApiV1ReposGetSortField? sortField,
            ref string? sortDirection);
        partial void PrepareListReposRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            int? limit,
            int? offset,
            int? pageSize,
            string? cursor,
            bool? withLatestManifest,
            bool? includeOwners,
            string? tenantHandle,
            global::System.Guid? tenantId,
            string? query,
            bool? hasCommits,
            global::System.Collections.Generic.IList<string>? tags,
            global::LangSmith.ListReposApiV1ReposGetIsArchived? isArchived,
            global::LangSmith.TrueFalseLiteral? isPublic,
            string? upstreamRepoOwner,
            string? upstreamRepoHandle,
            global::System.Collections.Generic.IList<global::System.Guid>? tagValueId,
            global::LangSmith.ListReposApiV1ReposGetRepoType? repoType,
            global::System.Collections.Generic.IList<global::LangSmith.ListReposApiV1ReposGetRepoTypesVariant1Item>? repoTypes,
            global::LangSmith.ListReposApiV1ReposGetSource? source,
            global::LangSmith.ListReposApiV1ReposGetSortField? sortField,
            string? sortDirection);
        partial void ProcessListReposResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessListReposResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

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
        public async global::System.Threading.Tasks.Task<global::LangSmith.ListReposResponse> ListReposAsync(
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
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await ListReposAsResponseAsync(
                limit: limit,
                offset: offset,
                pageSize: pageSize,
                cursor: cursor,
                withLatestManifest: withLatestManifest,
                includeOwners: includeOwners,
                tenantHandle: tenantHandle,
                tenantId: tenantId,
                query: query,
                hasCommits: hasCommits,
                tags: tags,
                isArchived: isArchived,
                isPublic: isPublic,
                upstreamRepoOwner: upstreamRepoOwner,
                upstreamRepoHandle: upstreamRepoHandle,
                tagValueId: tagValueId,
                repoType: repoType,
                repoTypes: repoTypes,
                source: source,
                sortField: sortField,
                sortDirection: sortDirection,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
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
        public async global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.ListReposResponse>> ListReposAsResponseAsync(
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
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareListReposArguments(
                httpClient: HttpClient,
                limit: ref limit,
                offset: ref offset,
                pageSize: ref pageSize,
                cursor: ref cursor,
                withLatestManifest: ref withLatestManifest,
                includeOwners: ref includeOwners,
                tenantHandle: ref tenantHandle,
                tenantId: tenantId,
                query: ref query,
                hasCommits: hasCommits,
                tags: tags,
                isArchived: ref isArchived,
                isPublic: ref isPublic,
                upstreamRepoOwner: ref upstreamRepoOwner,
                upstreamRepoHandle: ref upstreamRepoHandle,
                tagValueId: tagValueId,
                repoType: ref repoType,
                repoTypes: repoTypes,
                source: ref source,
                sortField: ref sortField,
                sortDirection: ref sortDirection);


            var __authorizations = global::LangSmith.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_ListReposSecurityRequirements,
                operationName: "ListReposAsync");

            using var __timeoutCancellationTokenSource = global::LangSmith.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::LangSmith.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::LangSmith.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::LangSmith.PathBuilder(
                                path: "/api/v1/repos",
                                baseUri: ResolveBaseUri(
                                servers: s_ListReposServers,
                                defaultBaseUrl: "https://api.smith.langchain.com/"));
                            __pathBuilder
                                .AddOptionalParameter("limit", limit?.ToString())
                                .AddOptionalParameter("offset", offset?.ToString())
                                .AddOptionalParameter("page_size", pageSize?.ToString())
                                .AddOptionalParameter("cursor", cursor)
                                .AddOptionalParameter("with_latest_manifest", withLatestManifest?.ToString().ToLowerInvariant())
                                .AddOptionalParameter("include_owners", includeOwners?.ToString().ToLowerInvariant())
                                .AddOptionalParameter("tenant_handle", tenantHandle)
                                .AddOptionalParameter("tenant_id", tenantId?.ToString())
                                .AddOptionalParameter("query", query)
                                .AddOptionalParameter("has_commits", hasCommits?.ToString().ToLowerInvariant())
                                .AddOptionalParameter("tags", tags, delimiter: ",", explode: true)
                                .AddOptionalParameter("is_archived", isArchived?.ToValueString())
                                .AddOptionalParameter("is_public", isPublic?.ToValueString())
                                .AddOptionalParameter("upstream_repo_owner", upstreamRepoOwner)
                                .AddOptionalParameter("upstream_repo_handle", upstreamRepoHandle)
                                .AddOptionalParameter("tag_value_id", tagValueId, selector: static x => x.ToString() ?? throw new global::System.InvalidOperationException("A required query parameter returned null from ToString()."), delimiter: ",", explode: true)
                                .AddOptionalParameter("repo_type", repoType?.ToValueString())
                                .AddOptionalParameter("repo_types", repoTypes, selector: static x => x.ToValueString(), delimiter: ",", explode: true)
                                .AddOptionalParameter("source", source?.ToValueString())
                                .AddOptionalParameter("sort_field", sortField?.ToValueString())
                                .AddOptionalParameter("sort_direction", sortDirection)
                                ;
                            var __path = __pathBuilder.ToString();
                __path = global::LangSmith.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Get,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }
                global::LangSmith.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareListReposRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    limit: limit,
                    offset: offset,
                    pageSize: pageSize,
                    cursor: cursor,
                    withLatestManifest: withLatestManifest,
                    includeOwners: includeOwners,
                    tenantHandle: tenantHandle,
                    tenantId: tenantId,
                    query: query,
                    hasCommits: hasCommits,
                    tags: tags,
                    isArchived: isArchived,
                    isPublic: isPublic,
                    upstreamRepoOwner: upstreamRepoOwner,
                    upstreamRepoHandle: upstreamRepoHandle,
                    tagValueId: tagValueId,
                    repoType: repoType,
                    repoTypes: repoTypes,
                    source: source,
                    sortField: sortField,
                    sortDirection: sortDirection);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::LangSmith.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::LangSmith.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ListRepos",
                                methodName: "ListReposAsync",
                                pathTemplate: "\"/api/v1/repos\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::LangSmith.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::LangSmith.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::LangSmith.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::LangSmith.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ListRepos",
                                methodName: "ListReposAsync",
                                pathTemplate: "\"/api/v1/repos\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::LangSmith.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::LangSmith.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::LangSmith.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::LangSmith.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::LangSmith.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::LangSmith.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ListRepos",
                                methodName: "ListReposAsync",
                                pathTemplate: "\"/api/v1/repos\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::LangSmith.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessListReposResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::LangSmith.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::LangSmith.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ListRepos",
                                methodName: "ListReposAsync",
                                pathTemplate: "\"/api/v1/repos\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::LangSmith.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::LangSmith.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ListRepos",
                                methodName: "ListReposAsync",
                                pathTemplate: "\"/api/v1/repos\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // The request has an invalid path, query, header, or body parameter.
                            if ((int)__response.StatusCode == 422)
                            {
                                string? __content_422 = null;
                                global::System.Exception? __exception_422 = null;
                                global::LangSmith.AllOf<global::LangSmith.ProblemDetails, global::LangSmith.ListReposApiV1ReposGetResponse2>? __value_422 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::LangSmith.AllOf<global::LangSmith.ProblemDetails, global::LangSmith.ListReposApiV1ReposGetResponse2>.FromJson(__content_422, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::LangSmith.AllOf<global::LangSmith.ProblemDetails, global::LangSmith.ListReposApiV1ReposGetResponse2>.FromJson(__content_422, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_422 = __ex;
                                }


                                throw global::LangSmith.ApiException<global::LangSmith.AllOf<global::LangSmith.ProblemDetails, global::LangSmith.ListReposApiV1ReposGetResponse2>?>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_422 is { Length: > 0 } ? __content_422 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_422,
                                    responseBody: __content_422,
                                    responseObject: __value_422,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessListReposResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::LangSmith.ListReposResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::LangSmith.AutoSDKHttpResponse<global::LangSmith.ListReposResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::LangSmith.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::LangSmith.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::LangSmith.ListReposResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::LangSmith.AutoSDKHttpResponse<global::LangSmith.ListReposResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::LangSmith.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::LangSmith.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
    }
}