#nullable enable

namespace LangSmith
{
    public partial interface IAlertRulesClient
    {
        /// <summary>
        /// Update an alert rule<br/>
        /// Replaces an alert rule and its actions. Send every rule field; actions not sent back are deleted, and an action resent with its ID is kept. Saving clears any suspended actions. Changing what the rule counts restarts the data a change rule needs before it can fire. To mute or unmute without changing the rule or actions, send only status (muted or active) and, for a timed mute, a future muted_until timestamp.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="alertRuleId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AlertsUpdateAlertRuleResponse> UpdateAnAlertRuleAsync(
            string sessionId,
            string alertRuleId,

            global::LangSmith.AlertsUpdateAlertRuleRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an alert rule<br/>
        /// Replaces an alert rule and its actions. Send every rule field; actions not sent back are deleted, and an action resent with its ID is kept. Saving clears any suspended actions. Changing what the rule counts restarts the data a change rule needs before it can fire. To mute or unmute without changing the rule or actions, send only status (muted or active) and, for a timed mute, a future muted_until timestamp.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="alertRuleId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.AlertsUpdateAlertRuleResponse>> UpdateAnAlertRuleAsResponseAsync(
            string sessionId,
            string alertRuleId,

            global::LangSmith.AlertsUpdateAlertRuleRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an alert rule<br/>
        /// Replaces an alert rule and its actions. Send every rule field; actions not sent back are deleted, and an action resent with its ID is kept. Saving clears any suspended actions. Changing what the rule counts restarts the data a change rule needs before it can fire. To mute or unmute without changing the rule or actions, send only status (muted or active) and, for a timed mute, a future muted_until timestamp.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="alertRuleId"></param>
        /// <param name="actions">
        /// The rule's actions. Replaces every current action; resend an action with its ID to keep it. At least one. Required unless the request only sets status.
        /// </param>
        /// <param name="mutedUntil">
        /// For a timed mute, when the mute ends. Must be in the future; omit for an indefinite mute.
        /// </param>
        /// <param name="rule">
        /// The full rule. Required unless the request only sets status.
        /// </param>
        /// <param name="status">
        /// Set to muted or active to mute or unmute the rule without changing it or its actions.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AlertsUpdateAlertRuleResponse> UpdateAnAlertRuleAsync(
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