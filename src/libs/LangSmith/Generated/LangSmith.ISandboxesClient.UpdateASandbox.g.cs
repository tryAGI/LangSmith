#nullable enable

namespace LangSmith
{
    public partial interface ISandboxesClient
    {
        /// <summary>
        /// Update a sandbox<br/>
        /// Update a sandbox's display name, retention, resources, tags, or proxy configuration. The name must be unique within the tenant. Proxy configuration sent to a sandbox that is not running is stored and applied when it next starts.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.SandboxesSandboxResponse> UpdateASandboxAsync(
            string name,

            global::LangSmith.SandboxesUpdateSandboxPayload request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a sandbox<br/>
        /// Update a sandbox's display name, retention, resources, tags, or proxy configuration. The name must be unique within the tenant. Proxy configuration sent to a sandbox that is not running is stored and applied when it next starts.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.SandboxesSandboxResponse>> UpdateASandboxAsResponseAsync(
            string name,

            global::LangSmith.SandboxesUpdateSandboxPayload request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a sandbox<br/>
        /// Update a sandbox's display name, retention, resources, tags, or proxy configuration. The name must be unique within the tenant. Proxy configuration sent to a sandbox that is not running is stored and applied when it next starts.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="cpuMillicores"></param>
        /// <param name="deleteAfterStopSeconds"></param>
        /// <param name="fsCapacityBytes"></param>
        /// <param name="idleTtlSeconds"></param>
        /// <param name="memBytes">
        /// New memory for the sandbox, in bytes. The 4 GiB per vCPU ratio applies when the sandbox is created; a resize enforces only the maximum of 64 GiB.
        /// </param>
        /// <param name="requestName"></param>
        /// <param name="proxyConfig"></param>
        /// <param name="runConfig">
        /// RunConfig changes what subsequent commands run with: user and work_dir<br/>
        /// replace the current values, env_vars merge over them. Commands already<br/>
        /// running are unaffected.
        /// </param>
        /// <param name="startupCommand">
        /// StartupCommand replaces the command the sandbox keeps running, from its next start: that start stops the old command and starts the<br/>
        /// new one, even when it restores memory. An empty string or array removes it. The running sandbox is unaffected until then.<br/>
        /// Anyone who can read the sandbox sees it, so pass credentials in run_config.env_vars, not on its command line.
        /// </param>
        /// <param name="tagValueIds"></param>
        /// <param name="vcpus"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.SandboxesSandboxResponse> UpdateASandboxAsync(
            string name,
            int? cpuMillicores = default,
            int? deleteAfterStopSeconds = default,
            long? fsCapacityBytes = default,
            int? idleTtlSeconds = default,
            long? memBytes = default,
            string? requestName = default,
            global::LangSmith.SandboxesProxyConfig? proxyConfig = default,
            global::LangSmith.SandboxapiRunConfig? runConfig = default,
            global::LangSmith.OneOf<string, global::System.Collections.Generic.IList<string>>? startupCommand = default,
            global::System.Collections.Generic.IList<string>? tagValueIds = default,
            int? vcpus = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}