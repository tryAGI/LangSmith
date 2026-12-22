#nullable enable

namespace LangSmith
{
    public partial interface IAlertRulesClient
    {
        /// <summary>
        /// List alert rules<br/>
        /// Lists the workspace's alert rules, newest first, each with its actions. Only rules on tracing projects the caller can read are listed.<br/>
        /// Page with page_size and cursor: pass next_cursor from the previous response as cursor, until next_cursor is null.<br/>
        /// The limit and offset parameters are still accepted but cannot be combined with page_size or cursor.
        /// </summary>
        /// <param name="actionTarget"></param>
        /// <param name="cursor"></param>
        /// <param name="hasSuspendedActions"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="nameContains"></param>
        /// <param name="offset">
        /// Default Value: 0
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="sessionId"></param>
        /// <param name="tagValueId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AlertsListAlertRulesResponse> ListAlertRulesAsync(
            global::System.Collections.Generic.IList<string>? actionTarget = default,
            string? cursor = default,
            bool? hasSuspendedActions = default,
            int? limit = default,
            string? nameContains = default,
            int? offset = default,
            int? pageSize = default,
            global::System.Collections.Generic.IList<string>? sessionId = default,
            global::System.Collections.Generic.IList<string>? tagValueId = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List alert rules<br/>
        /// Lists the workspace's alert rules, newest first, each with its actions. Only rules on tracing projects the caller can read are listed.<br/>
        /// Page with page_size and cursor: pass next_cursor from the previous response as cursor, until next_cursor is null.<br/>
        /// The limit and offset parameters are still accepted but cannot be combined with page_size or cursor.
        /// </summary>
        /// <param name="actionTarget"></param>
        /// <param name="cursor"></param>
        /// <param name="hasSuspendedActions"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="nameContains"></param>
        /// <param name="offset">
        /// Default Value: 0
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="sessionId"></param>
        /// <param name="tagValueId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.AlertsListAlertRulesResponse>> ListAlertRulesAsResponseAsync(
            global::System.Collections.Generic.IList<string>? actionTarget = default,
            string? cursor = default,
            bool? hasSuspendedActions = default,
            int? limit = default,
            string? nameContains = default,
            int? offset = default,
            int? pageSize = default,
            global::System.Collections.Generic.IList<string>? sessionId = default,
            global::System.Collections.Generic.IList<string>? tagValueId = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}