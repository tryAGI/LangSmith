#nullable enable

namespace LangSmith
{
    public partial interface IPlaygroundSettingsClient
    {
        /// <summary>
        /// List playground settings<br/>
        /// List the saved model configurations (playground settings) the caller can use, in ascending creation order: the current workspace's and its organization's, or only one of them with scope. With an X-Tenant-Id header this requires prompts:read in the workspace. Without one, only scope=organization is allowed, and it requires organization:read. OAuth client secrets are always masked, and OAuth header values are masked for callers without permission to manage model configurations. Simple configurations are returned as LangChain constructors. Pass next_cursor as cursor to get the next page, keeping scope unchanged. Each page reflects the current settings rather than a snapshot.
        /// </summary>
        /// <param name="scope"></param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.ListPlaygroundSettingsResponse> ListPlaygroundSettings2Async(
            global::LangSmith.ListPlaygroundSettingsV2Scope? scope = default,
            int? pageSize = default,
            string? cursor = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List playground settings<br/>
        /// List the saved model configurations (playground settings) the caller can use, in ascending creation order: the current workspace's and its organization's, or only one of them with scope. With an X-Tenant-Id header this requires prompts:read in the workspace. Without one, only scope=organization is allowed, and it requires organization:read. OAuth client secrets are always masked, and OAuth header values are masked for callers without permission to manage model configurations. Simple configurations are returned as LangChain constructors. Pass next_cursor as cursor to get the next page, keeping scope unchanged. Each page reflects the current settings rather than a snapshot.
        /// </summary>
        /// <param name="scope"></param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.ListPlaygroundSettingsResponse>> ListPlaygroundSettings2AsResponseAsync(
            global::LangSmith.ListPlaygroundSettingsV2Scope? scope = default,
            int? pageSize = default,
            string? cursor = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}