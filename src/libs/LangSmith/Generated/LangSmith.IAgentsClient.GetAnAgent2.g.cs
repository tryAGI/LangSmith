#nullable enable

namespace LangSmith
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// Get an agent<br/>
        /// Returns the specified agent: its metadata (name, description,<br/>
        /// permissions, runtime, extras) plus the parsed<br/>
        /// file tree (system prompt, tools, subagents, skills) at the<br/>
        /// latest commit. Pass `include=owner` to resolve `owner_id` into<br/>
        /// an `owner` object, and/or `include=files` to also receive the<br/>
        /// raw file map. For agents shared from another workspace, the<br/>
        /// response is read-only and contains only files stored directly<br/>
        /// in the home workspace's agent repository, not linked files.<br/>
        /// Responses include `system_prompt` and `instructions` with the<br/>
        /// same value; `instructions` is deprecated.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="include"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.LangchainComSmithFleetAgentsAgent> GetAnAgent2Async(
            global::System.Guid agentId,
            global::LangSmith.GetFleetAgentsInclude2? include = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get an agent<br/>
        /// Returns the specified agent: its metadata (name, description,<br/>
        /// permissions, runtime, extras) plus the parsed<br/>
        /// file tree (system prompt, tools, subagents, skills) at the<br/>
        /// latest commit. Pass `include=owner` to resolve `owner_id` into<br/>
        /// an `owner` object, and/or `include=files` to also receive the<br/>
        /// raw file map. For agents shared from another workspace, the<br/>
        /// response is read-only and contains only files stored directly<br/>
        /// in the home workspace's agent repository, not linked files.<br/>
        /// Responses include `system_prompt` and `instructions` with the<br/>
        /// same value; `instructions` is deprecated.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="include"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.LangchainComSmithFleetAgentsAgent>> GetAnAgent2AsResponseAsync(
            global::System.Guid agentId,
            global::LangSmith.GetFleetAgentsInclude2? include = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}