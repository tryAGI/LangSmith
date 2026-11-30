#nullable enable

namespace LangSmith
{
    public partial interface ICustomAppsClient
    {
        /// <summary>
        /// Update a custom app<br/>
        /// Renames an app, changes its entrypoint, or publishes a new bundle. Sending files replaces the whole bundle: the new version goes live for every viewer at once, and the previous version is not kept. A request without files, such as a rename, does not publish. Files, when sent, must include the entrypoint. Without files, a changed entrypoint must name a file in the current bundle. A new name already used by another app in the same workspace, or by another organization-scoped app for an app shared with the organization, is refused with 409, as is an update that races another update of the same app. On a plan limited to one app, publishing files to an app that has never been deployed is refused with 403 and code custom_app_limit_reached when the organization already has a deployed app.
        /// </summary>
        /// <param name="customAppId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.CustomappsCustomApp> UpdateACustomAppAsync(
            global::System.Guid customAppId,

            global::LangSmith.CustomappsUpdateCustomAppPayload request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a custom app<br/>
        /// Renames an app, changes its entrypoint, or publishes a new bundle. Sending files replaces the whole bundle: the new version goes live for every viewer at once, and the previous version is not kept. A request without files, such as a rename, does not publish. Files, when sent, must include the entrypoint. Without files, a changed entrypoint must name a file in the current bundle. A new name already used by another app in the same workspace, or by another organization-scoped app for an app shared with the organization, is refused with 409, as is an update that races another update of the same app. On a plan limited to one app, publishing files to an app that has never been deployed is refused with 403 and code custom_app_limit_reached when the organization already has a deployed app.
        /// </summary>
        /// <param name="customAppId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.CustomappsCustomApp>> UpdateACustomAppAsResponseAsync(
            global::System.Guid customAppId,

            global::LangSmith.CustomappsUpdateCustomAppPayload request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a custom app<br/>
        /// Renames an app, changes its entrypoint, or publishes a new bundle. Sending files replaces the whole bundle: the new version goes live for every viewer at once, and the previous version is not kept. A request without files, such as a rename, does not publish. Files, when sent, must include the entrypoint. Without files, a changed entrypoint must name a file in the current bundle. A new name already used by another app in the same workspace, or by another organization-scoped app for an app shared with the organization, is refused with 409, as is an update that races another update of the same app. On a plan limited to one app, publishing files to an app that has never been deployed is refused with 403 and code custom_app_limit_reached when the organization already has a deployed app.
        /// </summary>
        /// <param name="customAppId"></param>
        /// <param name="entrypoint">
        /// A new entrypoint. When files is sent, it must be one of them; otherwise<br/>
        /// it must name a file in the current bundle.
        /// </param>
        /// <param name="files">
        /// A new bundle, replacing the whole current one: file contents keyed by<br/>
        /// relative path. Publishes a new version to every viewer.
        /// </param>
        /// <param name="name">
        /// A new name for the app.
        /// </param>
        /// <param name="sourceArchive">
        /// New source code for the app, replacing the stored source: a base64-encoded<br/>
        /// gzip tarball of at most 50 MiB.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.CustomappsCustomApp> UpdateACustomAppAsync(
            global::System.Guid customAppId,
            string? entrypoint = default,
            global::System.Collections.Generic.Dictionary<string, string>? files = default,
            string? name = default,
            string? sourceArchive = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}