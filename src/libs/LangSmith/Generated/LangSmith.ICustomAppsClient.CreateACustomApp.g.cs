#nullable enable

namespace LangSmith
{
    public partial interface ICustomAppsClient
    {
        /// <summary>
        /// Create a custom app<br/>
        /// Creates a custom app from an uploaded file bundle. The entrypoint must be one of the uploaded files. A name already used by another app in the workspace is refused with 409. On a plan limited to one app, a second app is refused with 403 and code custom_app_limit_reached.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.CustomappsCustomApp> CreateACustomAppAsync(

            global::LangSmith.CustomappsCreateCustomAppPayload request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a custom app<br/>
        /// Creates a custom app from an uploaded file bundle. The entrypoint must be one of the uploaded files. A name already used by another app in the workspace is refused with 409. On a plan limited to one app, a second app is refused with 403 and code custom_app_limit_reached.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.CustomappsCustomApp>> CreateACustomAppAsResponseAsync(

            global::LangSmith.CustomappsCreateCustomAppPayload request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a custom app<br/>
        /// Creates a custom app from an uploaded file bundle. The entrypoint must be one of the uploaded files. A name already used by another app in the workspace is refused with 409. On a plan limited to one app, a second app is refused with 403 and code custom_app_limit_reached.
        /// </summary>
        /// <param name="contextType">
        /// Where the app is shown. Defaults to none.
        /// </param>
        /// <param name="entrypoint">
        /// The path of the bundle file that renders the app. Must be one of files.
        /// </param>
        /// <param name="files">
        /// The app's bundle: file contents keyed by relative path, at most 5 MiB in<br/>
        /// total.
        /// </param>
        /// <param name="name"></param>
        /// <param name="sourceArchive">
        /// The app's source code, as a base64-encoded gzip tarball of at most 50 MiB.<br/>
        /// It is stored with the app; files is what runs.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.CustomappsCustomApp> CreateACustomAppAsync(
            string entrypoint,
            global::System.Collections.Generic.Dictionary<string, string> files,
            string name,
            global::LangSmith.CustomappsContextType? contextType = default,
            string? sourceArchive = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}