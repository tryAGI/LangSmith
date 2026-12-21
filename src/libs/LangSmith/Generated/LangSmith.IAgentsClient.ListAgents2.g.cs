#nullable enable

namespace LangSmith
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// List agents<br/>
        /// Returns the agents the authenticated user has access to. The<br/>
        /// default `audience=user` view returns the agents the caller owns<br/>
        /// plus any agents that have been directly shared with the caller<br/>
        /// via `permissions.shared_users`. With per-resource grants enabled,<br/>
        /// this view also includes available agents shared from other workspaces<br/>
        /// in the same organization; these appear with `access_level=read`.<br/>
        /// The alternate `audience=tenant`<br/>
        /// view returns only the workspace-shared agents (those whose<br/>
        /// `permissions.visibility` is `tenant`). The `audience=workspace_admin` view<br/>
        /// returns every agent in the workspace, including private agents<br/>
        /// the caller can't otherwise see. It requires `fleet-agents:read`<br/>
        /// and `workspaces:resources:read-metadata`. This access is audited.<br/>
        /// System-created defaults are always excluded.<br/>
        /// Each item carries two caller-relative fields that describe the<br/>
        /// authenticated user's relationship to that agent:<br/>
        /// * `is_owner` — `true` if the caller is the agent's owner.<br/>
        /// * `access_level` — one of `read`, `run`, or `write`. Owners<br/>
        /// get `write`. Direct shares get the level matching the<br/>
        /// `shared_users` list they appear in. Tenant-shared rows get<br/>
        /// the agent's `tenant_access_level`. The maximum applicable<br/>
        /// level always wins. Empty in the `audience=workspace_admin` view<br/>
        /// when the caller has no access to the agent.<br/>
        /// Results are cursor-paginated. Pass the `cursor` value from the<br/>
        /// previous response to fetch the next page; `next_cursor` is<br/>
        /// omitted when no further pages exist.<br/>
        /// Known limit: a list returns at most 500 agents across all pages<br/>
        /// and scans at most 5,000 agents in the workspace to find them.<br/>
        /// Agents past those limits are not returned, even when the caller<br/>
        /// has access to them. Narrow the list with `name` or `id`.<br/>
        /// Cross-workspace discovery is best effort and checks at most<br/>
        /// 5,000 shared agents for list details.
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="cursor"></param>
        /// <param name="name"></param>
        /// <param name="audience">
        /// Default Value: user
        /// </param>
        /// <param name="sortBy">
        /// Default Value: updated_at
        /// </param>
        /// <param name="sortOrder">
        /// Default Value: desc
        /// </param>
        /// <param name="isArchived">
        /// Default Value: false
        /// </param>
        /// <param name="include"></param>
        /// <param name="id"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AgentsListAgentsResponse> ListAgents2Async(
            int? pageSize = default,
            string? cursor = default,
            string? name = default,
            global::LangSmith.GetFleetAgentsAudience? audience = default,
            global::LangSmith.GetFleetAgentsSortBy? sortBy = default,
            global::LangSmith.GetFleetAgentsSortOrder? sortOrder = default,
            bool? isArchived = default,
            global::LangSmith.GetFleetAgentsInclude? include = default,
            global::System.Collections.Generic.IList<string>? id = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List agents<br/>
        /// Returns the agents the authenticated user has access to. The<br/>
        /// default `audience=user` view returns the agents the caller owns<br/>
        /// plus any agents that have been directly shared with the caller<br/>
        /// via `permissions.shared_users`. With per-resource grants enabled,<br/>
        /// this view also includes available agents shared from other workspaces<br/>
        /// in the same organization; these appear with `access_level=read`.<br/>
        /// The alternate `audience=tenant`<br/>
        /// view returns only the workspace-shared agents (those whose<br/>
        /// `permissions.visibility` is `tenant`). The `audience=workspace_admin` view<br/>
        /// returns every agent in the workspace, including private agents<br/>
        /// the caller can't otherwise see. It requires `fleet-agents:read`<br/>
        /// and `workspaces:resources:read-metadata`. This access is audited.<br/>
        /// System-created defaults are always excluded.<br/>
        /// Each item carries two caller-relative fields that describe the<br/>
        /// authenticated user's relationship to that agent:<br/>
        /// * `is_owner` — `true` if the caller is the agent's owner.<br/>
        /// * `access_level` — one of `read`, `run`, or `write`. Owners<br/>
        /// get `write`. Direct shares get the level matching the<br/>
        /// `shared_users` list they appear in. Tenant-shared rows get<br/>
        /// the agent's `tenant_access_level`. The maximum applicable<br/>
        /// level always wins. Empty in the `audience=workspace_admin` view<br/>
        /// when the caller has no access to the agent.<br/>
        /// Results are cursor-paginated. Pass the `cursor` value from the<br/>
        /// previous response to fetch the next page; `next_cursor` is<br/>
        /// omitted when no further pages exist.<br/>
        /// Known limit: a list returns at most 500 agents across all pages<br/>
        /// and scans at most 5,000 agents in the workspace to find them.<br/>
        /// Agents past those limits are not returned, even when the caller<br/>
        /// has access to them. Narrow the list with `name` or `id`.<br/>
        /// Cross-workspace discovery is best effort and checks at most<br/>
        /// 5,000 shared agents for list details.
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="cursor"></param>
        /// <param name="name"></param>
        /// <param name="audience">
        /// Default Value: user
        /// </param>
        /// <param name="sortBy">
        /// Default Value: updated_at
        /// </param>
        /// <param name="sortOrder">
        /// Default Value: desc
        /// </param>
        /// <param name="isArchived">
        /// Default Value: false
        /// </param>
        /// <param name="include"></param>
        /// <param name="id"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.AgentsListAgentsResponse>> ListAgents2AsResponseAsync(
            int? pageSize = default,
            string? cursor = default,
            string? name = default,
            global::LangSmith.GetFleetAgentsAudience? audience = default,
            global::LangSmith.GetFleetAgentsSortBy? sortBy = default,
            global::LangSmith.GetFleetAgentsSortOrder? sortOrder = default,
            bool? isArchived = default,
            global::LangSmith.GetFleetAgentsInclude? include = default,
            global::System.Collections.Generic.IList<string>? id = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}