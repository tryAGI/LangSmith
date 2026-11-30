#nullable enable

namespace LangSmith
{
    public partial interface ICustomAppsClient
    {
        /// <summary>
        /// List custom apps<br/>
        /// Lists the workspace's own custom apps and the apps shared with its whole organization, newest first. Items never include files; get an app with include_files=true to read them.
        /// </summary>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="contextType"></param>
        /// <param name="tagValueId"></param>
        /// <param name="includeUndeployed">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.CustomappsListCustomAppsResponse> ListCustomAppsAsync(
            int? pageSize = default,
            string? cursor = default,
            global::LangSmith.GetCustomAppsContextType? contextType = default,
            global::System.Collections.Generic.IList<string>? tagValueId = default,
            bool? includeUndeployed = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List custom apps<br/>
        /// Lists the workspace's own custom apps and the apps shared with its whole organization, newest first. Items never include files; get an app with include_files=true to read them.
        /// </summary>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="contextType"></param>
        /// <param name="tagValueId"></param>
        /// <param name="includeUndeployed">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.CustomappsListCustomAppsResponse>> ListCustomAppsAsResponseAsync(
            int? pageSize = default,
            string? cursor = default,
            global::LangSmith.GetCustomAppsContextType? contextType = default,
            global::System.Collections.Generic.IList<string>? tagValueId = default,
            bool? includeUndeployed = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}