#nullable enable

namespace LangSmith
{
    public partial interface IAlertRulesClient
    {
        /// <summary>
        /// Send a test alert<br/>
        /// Sends a test notification to each action in the request body, with [Test] before the rule's name and description, so you can check the configuration before saving. Nothing is saved, and Engine is never notified. Requires runs:read on the project; a Dynatrace or PagerDuty action that uses a workspace secret also requires workspaces:manage-secrets.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> SendATestAlertAsync(
            string sessionId,

            global::LangSmith.AlertsCreateAlertRuleRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Send a test alert<br/>
        /// Sends a test notification to each action in the request body, with [Test] before the rule's name and description, so you can check the configuration before saving. Nothing is saved, and Engine is never notified. Requires runs:read on the project; a Dynatrace or PagerDuty action that uses a workspace secret also requires workspaces:manage-secrets.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<string>> SendATestAlertAsResponseAsync(
            string sessionId,

            global::LangSmith.AlertsCreateAlertRuleRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Send a test alert<br/>
        /// Sends a test notification to each action in the request body, with [Test] before the rule's name and description, so you can check the configuration before saving. Nothing is saved, and Engine is never notified. Requires runs:read on the project; a Dynatrace or PagerDuty action that uses a workspace secret also requires workspaces:manage-secrets.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="actions">
        /// Notifications sent when the rule fires. At least one.
        /// </param>
        /// <param name="rule"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> SendATestAlertAsync(
            string sessionId,
            global::System.Collections.Generic.IList<global::LangSmith.AlertsAlertActionBase> actions,
            global::LangSmith.AlertsAlertRuleBase rule,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}