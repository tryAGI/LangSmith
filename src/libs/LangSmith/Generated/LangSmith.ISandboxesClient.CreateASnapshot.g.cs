#nullable enable

namespace LangSmith
{
    public partial interface ISandboxesClient
    {
        /// <summary>
        /// Create a snapshot<br/>
        /// Create a snapshot from a Docker image (async build). Names use lowercase registry-style components separated by slashes, up to 255 characters. The system/ namespace is read-only.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.SandboxesSnapshotResponse> CreateASnapshotAsync(

            global::LangSmith.SandboxesCreateSnapshotPayload request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a snapshot<br/>
        /// Create a snapshot from a Docker image (async build). Names use lowercase registry-style components separated by slashes, up to 255 characters. The system/ namespace is read-only.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.SandboxesSnapshotResponse>> CreateASnapshotAsResponseAsync(

            global::LangSmith.SandboxesCreateSnapshotPayload request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a snapshot<br/>
        /// Create a snapshot from a Docker image (async build). Names use lowercase registry-style components separated by slashes, up to 255 characters. The system/ namespace is read-only.
        /// </summary>
        /// <param name="architecture">
        /// Architecture is the CPU architecture to build the snapshot for: amd64 (x86-64) or arm64. The image must have a<br/>
        /// build for it, and sandboxes created from the snapshot run on it. Omitted, the snapshot is built for the deployment's<br/>
        /// default architecture. A deployment with no hosts of the architecture rejects the request.
        /// </param>
        /// <param name="description">
        /// Description says what this snapshot's image can do, so a caller can hand it to an agent as a capability summary. At most 1024 characters.
        /// </param>
        /// <param name="dockerImage"></param>
        /// <param name="fsCapacityBytes"></param>
        /// <param name="labels">
        /// Labels seed the snapshot's labels, overriding any label of the same key derived from the Docker image.
        /// </param>
        /// <param name="name"></param>
        /// <param name="nestedVirtualization">
        /// NestedVirtualization, when true, makes sandboxes created from this snapshot ask to run virtual machines of their<br/>
        /// own, unless their create request says otherwise. Default false.
        /// </param>
        /// <param name="registryId"></param>
        /// <param name="runConfig">
        /// RunConfig overrides the runtime configuration taken from the Docker image.<br/>
        /// Every sandbox created from the snapshot runs as the image's USER, in its<br/>
        /// WORKDIR, with its ENV beneath the sandbox's own env_vars; user and<br/>
        /// work_dir given here replace the image's, and env_vars merge over it.
        /// </param>
        /// <param name="startupCommand">
        /// StartupCommand is what sandboxes created from the snapshot keep running in the background, unless their create request sets their<br/>
        /// own. A string runs through the sandbox's shell; an array is an argv. Unlike a Docker image's CMD, it runs in the<br/>
        /// background alongside the sandbox rather than as its main process.<br/>
        /// Anyone who can read the snapshot sees it, so pass credentials in run_config.env_vars, not on its command line.
        /// </param>
        /// <param name="tag">
        /// mutable Docker-style tag; defaults to "latest"
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.SandboxesSnapshotResponse> CreateASnapshotAsync(
            string dockerImage,
            long fsCapacityBytes,
            string name,
            global::LangSmith.SandboxesCreateSnapshotPayloadArchitecture? architecture = default,
            string? description = default,
            global::System.Collections.Generic.Dictionary<string, string>? labels = default,
            bool? nestedVirtualization = default,
            string? registryId = default,
            global::LangSmith.SandboxapiRunConfig? runConfig = default,
            global::LangSmith.OneOf<string, global::System.Collections.Generic.IList<string>>? startupCommand = default,
            string? tag = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}