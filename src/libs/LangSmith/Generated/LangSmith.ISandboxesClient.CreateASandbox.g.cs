#nullable enable

namespace LangSmith
{
    public partial interface ISandboxesClient
    {
        /// <summary>
        /// Create a sandbox<br/>
        /// Create a new sandbox from a snapshot. Provide at most one of `snapshot_id` or `snapshot_name`; if neither is provided, the server uses the default snapshot. `snapshot_name` accepts a Docker-style `name` or `name:tag` reference (a bare name resolves to `name:latest`).
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.SandboxesSandboxResponse> CreateASandboxAsync(

            global::LangSmith.SandboxesCreateSandboxPayload request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a sandbox<br/>
        /// Create a new sandbox from a snapshot. Provide at most one of `snapshot_id` or `snapshot_name`; if neither is provided, the server uses the default snapshot. `snapshot_name` accepts a Docker-style `name` or `name:tag` reference (a bare name resolves to `name:latest`).
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.SandboxesSandboxResponse>> CreateASandboxAsResponseAsync(

            global::LangSmith.SandboxesCreateSandboxPayload request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a sandbox<br/>
        /// Create a new sandbox from a snapshot. Provide at most one of `snapshot_id` or `snapshot_name`; if neither is provided, the server uses the default snapshot. `snapshot_name` accepts a Docker-style `name` or `name:tag` reference (a bare name resolves to `name:latest`).
        /// </summary>
        /// <param name="accessDelegation">
        /// AccessDelegation lets code inside the sandbox call the LangSmith API as you, with at most the permissions granted here. Omit for no access.
        /// </param>
        /// <param name="architecture">
        /// Architecture is the CPU architecture to run the sandbox on: amd64 (x86-64) or arm64. With no snapshot named, or a<br/>
        /// system/ snapshot, the sandbox boots that architecture's build of it; any other snapshot must be built for it.<br/>
        /// Omitted, the sandbox runs on the architecture of its snapshot, or the deployment's default for a system snapshot.<br/>
        /// A deployment with no hosts of the architecture rejects the request.
        /// </param>
        /// <param name="cpuMillicores">
        /// CPUMillicores optionally requests CPU at millicore granularity (e.g. 500 = 0.5 vCPU); takes precedence over VCPUs. Fractional (sub-vCPU) values are not available for every sandbox.
        /// </param>
        /// <param name="deleteAfterStopSeconds"></param>
        /// <param name="envVars"></param>
        /// <param name="fsCapacityBytes">
        /// Disk for the sandbox, in bytes; defaults to the snapshot's and cannot be smaller. A sandbox with persistent=false gets at most 16 GiB of disk per vCPU, so at most 256 GiB: omit CPU and it is derived from the disk, set it and a larger disk is rejected.
        /// </param>
        /// <param name="idleTtlSeconds"></param>
        /// <param name="labels">
        /// Labels are free-form key/value metadata persisted with the sandbox and returned on reads. Labels from the source snapshot are inherited unless overridden here.
        /// </param>
        /// <param name="memBytes">
        /// Memory for the sandbox, in bytes. Memory is tied to CPU at 4 GiB per vCPU: omit it and it follows that ratio; set it and it must stay within 50% of the ratio for the requested CPU, so a 1 vCPU sandbox accepts 2-6 GiB. Setting memory without CPU derives the CPU from the same ratio. Maximum 64 GiB.
        /// </param>
        /// <param name="mountConfig"></param>
        /// <param name="name"></param>
        /// <param name="nestedVirtualization">
        /// NestedVirtualization, when true, lets the sandbox run virtual machines of its own, for example with KVM.<br/>
        /// It requires an organization with nested virtualization enabled; a create that asks for it without that is<br/>
        /// rejected. When omitted, the sandbox takes its snapshot's setting, which defaults to false.
        /// </param>
        /// <param name="persistent">
        /// Persistent keeps the sandbox's filesystem across stops (the default, true). Set it to false for a disposable sandbox: its writes are discarded whenever it stops, the next start boots it fresh from its snapshot, and it is never charged for storage. A sandbox that is not persistent cannot preserve memory on stop or have its filesystem captured as a snapshot (exporting a Docker image from it with docker_image still works), and some snapshots captured from other sandboxes cannot start one; such a create is rejected.
        /// </param>
        /// <param name="preserveMemoryOnStop">
        /// PreserveMemoryOnStop, when true, suspends the sandbox's memory on a<br/>
        /// voluntary stop (idle timeout or explicit stop) so the next start resumes<br/>
        /// from where it left off. Default false discards memory and keeps only the<br/>
        /// filesystem, so the next start is a cold boot. Restarts triggered by<br/>
        /// infrastructure maintenance always preserve memory regardless of this setting.<br/>
        /// Saved memory is deleted 7 days after the stop; a later start cold-boots.
        /// </param>
        /// <param name="proxyConfig"></param>
        /// <param name="restoreMemory">
        /// RestoreMemory selects how the sandbox handles a snapshot's captured memory:<br/>
        ///   nil   → if-present: resume from memory when the snapshot has it, else cold-boot (default).<br/>
        ///   true  → always: resume from memory; rejected if the snapshot has none.<br/>
        ///   false → never: always cold-boot.<br/>
        /// A snapshot's memory is deleted 7 days after capture and then counts as<br/>
        /// none: the default cold-boots, and true is rejected.<br/>
        /// Applies to this request only.
        /// </param>
        /// <param name="runConfig">
        /// RunConfig overrides the snapshot's run config for this sandbox: user and<br/>
        /// work_dir replace the snapshot's, env_vars merge over it. The result is<br/>
        /// what the sandbox boots with, and what a snapshot captured from it carries.
        /// </param>
        /// <param name="snapshot">
        /// Snapshot is a Docker-style name or name:tag reference to boot from. A bare name resolves to name:latest.
        /// </param>
        /// <param name="snapshotId"></param>
        /// <param name="snapshotName">
        /// SnapshotName is a synonym for Snapshot, accepted for compatibility with clients that predate it. Set one or the other.
        /// </param>
        /// <param name="startupCommand">
        /// StartupCommand is a command the sandbox keeps running in the background, as its run_config user and in its work_dir. It starts at<br/>
        /// create and at every start after a stop that discarded memory, and again whenever it exits: a second later at first, waiting twice as<br/>
        /// long after each quick exit, up to five minutes. It must stay in the foreground, as a container's main process does: once it exits,<br/>
        /// whatever it left running (`cmd &amp;`, a daemon that forked) is killed before it restarts. A start that restores memory keeps it running<br/>
        /// as it was. A string runs through the sandbox's shell; an array is an argv. Omitted, the sandbox takes its snapshot's; an empty<br/>
        /// string or array sets none.<br/>
        /// Anyone who can read the sandbox sees it, so pass credentials in run_config.env_vars, not on its command line.
        /// </param>
        /// <param name="tagValueIds"></param>
        /// <param name="vcpus"></param>
        /// <param name="volumes">
        /// Volumes (beta) attaches existing volumes at mount paths inside the sandbox. At most 4; requires sandbox volumes to be enabled for your workspace. Attaching a volume requires being its creator or holding sandboxes:exec.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.SandboxesSandboxResponse> CreateASandboxAsync(
            global::LangSmith.SandboxesAccessDelegation? accessDelegation = default,
            global::LangSmith.SandboxesCreateSandboxPayloadArchitecture? architecture = default,
            int? cpuMillicores = default,
            int? deleteAfterStopSeconds = default,
            global::System.Collections.Generic.Dictionary<string, string>? envVars = default,
            long? fsCapacityBytes = default,
            int? idleTtlSeconds = default,
            global::System.Collections.Generic.Dictionary<string, string>? labels = default,
            long? memBytes = default,
            global::LangSmith.SandboxesSandboxMountConfig? mountConfig = default,
            string? name = default,
            bool? nestedVirtualization = default,
            bool? persistent = default,
            bool? preserveMemoryOnStop = default,
            global::LangSmith.SandboxesProxyConfig? proxyConfig = default,
            bool? restoreMemory = default,
            global::LangSmith.SandboxapiRunConfig? runConfig = default,
            string? snapshot = default,
            string? snapshotId = default,
            string? snapshotName = default,
            global::LangSmith.OneOf<string, global::System.Collections.Generic.IList<string>>? startupCommand = default,
            global::System.Collections.Generic.IList<string>? tagValueIds = default,
            int? vcpus = default,
            global::System.Collections.Generic.IList<global::LangSmith.SandboxesVolumeMountRequest>? volumes = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}