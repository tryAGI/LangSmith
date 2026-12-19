#nullable enable

namespace LangSmith
{
    public partial interface ISessionsClient
    {
        /// <summary>
        /// Update a project<br/>
        /// Updates the supplied fields of a tracing project or experiment and returns the refreshed project without optional run statistics. Omitted fields remain unchanged. Null clears description, default_dataset_id, end_time, or extra. Extra merges top-level keys; null values remove keys.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.Session> UpdateAProjectAsync(
            global::System.Guid sessionId,

            global::LangSmith.TracerSessionsUpdateSessionRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a project<br/>
        /// Updates the supplied fields of a tracing project or experiment and returns the refreshed project without optional run statistics. Omitted fields remain unchanged. Null clears description, default_dataset_id, end_time, or extra. Extra merges top-level keys; null values remove keys.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.Session>> UpdateAProjectAsResponseAsync(
            global::System.Guid sessionId,

            global::LangSmith.TracerSessionsUpdateSessionRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a project<br/>
        /// Updates the supplied fields of a tracing project or experiment and returns the refreshed project without optional run statistics. Omitted fields remain unchanged. Null clears description, default_dataset_id, end_time, or extra. Extra merges top-level keys; null values remove keys.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="defaultDatasetId">
        /// The project's default dataset, used when adding its runs to a dataset. Null clears it.
        /// </param>
        /// <param name="description">
        /// Project description. Null clears it.
        /// </param>
        /// <param name="endTime">
        /// When the project ended, as an ISO 8601 timestamp. Null clears it.
        /// </param>
        /// <param name="extra">
        /// Project metadata. Its top-level keys are merged into the existing value; a key set to null is removed. Null clears all of it.
        /// </param>
        /// <param name="longlivedTtlDays">
        /// Retention in days for traces while trace_tier is LONG_LIVED. One of the deployment's allowed values (allowed_longlived_ttl_days in /info). The value is kept while trace_tier is SHORT_LIVED. Null means the project uses the workspace retention.
        /// </param>
        /// <param name="name">
        /// New project name. Cannot be null.
        /// </param>
        /// <param name="traceTier">
        /// Retention tier for new traces: LONG_LIVED or SHORT_LIVED. Changing it requires the permission to increase or decrease the project's trace tier.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.Session> UpdateAProjectAsync(
            global::System.Guid sessionId,
            global::System.Guid? defaultDatasetId = default,
            string? description = default,
            global::System.DateTime? endTime = default,
            object? extra = default,
            int? longlivedTtlDays = default,
            string? name = default,
            global::LangSmith.TracerSessionsUpdateSessionRequestTraceTier? traceTier = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}