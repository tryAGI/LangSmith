#nullable enable

namespace LangSmith
{
    public partial interface ICustomAppsClient
    {
        /// <summary>
        /// Get a custom app<br/>
        /// Returns a custom app without its files. Pass include_files=true to also return them; a bundle can be up to 5 MiB.
        /// </summary>
        /// <param name="customAppId"></param>
        /// <param name="includeFiles">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.CustomappsCustomApp> GetACustomAppAsync(
            global::System.Guid customAppId,
            bool? includeFiles = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a custom app<br/>
        /// Returns a custom app without its files. Pass include_files=true to also return them; a bundle can be up to 5 MiB.
        /// </summary>
        /// <param name="customAppId"></param>
        /// <param name="includeFiles">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.CustomappsCustomApp>> GetACustomAppAsResponseAsync(
            global::System.Guid customAppId,
            bool? includeFiles = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}