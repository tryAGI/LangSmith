#nullable enable

namespace LangSmith
{
    public partial interface IRunClient
    {
        /// <summary>
        /// Create Trajectory Model Rule<br/>
        /// Create a raven-1 trajectory model evaluator from its questions, and attach<br/>
        /// it to a project to evaluate each thread's trajectory once the thread goes<br/>
        /// idle. Each question's key becomes a feedback key. Requires an organization<br/>
        /// admin to turn on raven-1.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.RunRulesSchema> CreateTrajectoryModelRuleAsync(

            global::LangSmith.TrajectoryModelRuleCreateSchema request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Trajectory Model Rule<br/>
        /// Create a raven-1 trajectory model evaluator from its questions, and attach<br/>
        /// it to a project to evaluate each thread's trajectory once the thread goes<br/>
        /// idle. Each question's key becomes a feedback key. Requires an organization<br/>
        /// admin to turn on raven-1.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.RunRulesSchema>> CreateTrajectoryModelRuleAsResponseAsync(

            global::LangSmith.TrajectoryModelRuleCreateSchema request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Trajectory Model Rule<br/>
        /// Create a raven-1 trajectory model evaluator from its questions, and attach<br/>
        /// it to a project to evaluate each thread's trajectory once the thread goes<br/>
        /// idle. Each question's key becomes a feedback key. Requires an organization<br/>
        /// admin to turn on raven-1.
        /// </summary>
        /// <param name="displayName">
        /// The evaluator's name.
        /// </param>
        /// <param name="sessionId">
        /// The tracing project whose threads to evaluate.
        /// </param>
        /// <param name="questions">
        /// The questions, keyed by feedback key, in the order to ask them. Choice questions take up to 16 options.
        /// </param>
        /// <param name="samplingRate">
        /// The fraction of threads to evaluate.<br/>
        /// Default Value: 1F
        /// </param>
        /// <param name="filter">
        /// Only evaluate threads whose runs match this filter.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.RunRulesSchema> CreateTrajectoryModelRuleAsync(
            string displayName,
            global::System.Guid sessionId,
            global::System.Collections.Generic.Dictionary<string, global::LangSmith.DecisionModelQuestion> questions,
            double? samplingRate = default,
            string? filter = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}