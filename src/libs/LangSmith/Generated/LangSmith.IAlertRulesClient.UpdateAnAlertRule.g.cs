#nullable enable

namespace LangSmith
{
    public partial interface IAlertRulesClient
    {
        /// <summary>
        /// Update an alert rule<br/>
        /// Updates an alert rule. To mute or unmute without changing the rule or actions, send only status (muted or active) and, for a timed mute, a future muted_until timestamp.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="alertRuleId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> UpdateAnAlertRuleAsync(
            string sessionId,
            string alertRuleId,

            global::LangSmith.AlertsUpdateAlertRuleRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an alert rule<br/>
        /// Updates an alert rule. To mute or unmute without changing the rule or actions, send only status (muted or active) and, for a timed mute, a future muted_until timestamp.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="alertRuleId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<string>> UpdateAnAlertRuleAsResponseAsync(
            string sessionId,
            string alertRuleId,

            global::LangSmith.AlertsUpdateAlertRuleRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an alert rule<br/>
        /// Updates an alert rule. To mute or unmute without changing the rule or actions, send only status (muted or active) and, for a timed mute, a future muted_until timestamp.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="alertRuleId"></param>
        /// <param name="actions"></param>
        /// <param name="mutedUntil"></param>
        /// <param name="rule"></param>
        /// <param name="status"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> UpdateAnAlertRuleAsync(
            string sessionId,
            string alertRuleId,
            global::System.Collections.Generic.IList<global::LangSmith.AlertsAlertActionBase>? actions = default,
            string? mutedUntil = default,
            global::LangSmith.AlertsAlertRuleBase? rule = default,
            global::LangSmith.AlertsUpdateAlertRuleRequestStatus? status = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}