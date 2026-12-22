#nullable enable

namespace LangSmith
{
    public partial interface IAlertRulesClient
    {
        /// <summary>
        /// Create an alert rule<br/>
        /// Creates an alert rule on a tracing project, with the actions it notifies when it fires. A project can have at most 30 rules by default. Requires runs:read on the project; a Dynatrace or PagerDuty action that uses a workspace secret also requires workspaces:manage-secrets.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AlertsAlertRuleResponse> CreateAnAlertRuleAsync(
            string sessionId,

            global::LangSmith.AlertsCreateAlertRuleRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create an alert rule<br/>
        /// Creates an alert rule on a tracing project, with the actions it notifies when it fires. A project can have at most 30 rules by default. Requires runs:read on the project; a Dynatrace or PagerDuty action that uses a workspace secret also requires workspaces:manage-secrets.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.AlertsAlertRuleResponse>> CreateAnAlertRuleAsResponseAsync(
            string sessionId,

            global::LangSmith.AlertsCreateAlertRuleRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create an alert rule<br/>
        /// Creates an alert rule on a tracing project, with the actions it notifies when it fires. A project can have at most 30 rules by default. Requires runs:read on the project; a Dynatrace or PagerDuty action that uses a workspace secret also requires workspaces:manage-secrets.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="actions">
        /// Notifications sent when the rule fires. At least one.
        /// </param>
        /// <param name="rule"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AlertsAlertRuleResponse> CreateAnAlertRuleAsync(
            string sessionId,
            global::System.Collections.Generic.IList<global::LangSmith.AlertsAlertActionBase> actions,
            global::LangSmith.AlertsAlertRuleBase rule,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}