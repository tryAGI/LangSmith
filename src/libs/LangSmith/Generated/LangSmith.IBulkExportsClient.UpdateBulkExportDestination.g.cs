#nullable enable

namespace LangSmith
{
    public partial interface IBulkExportsClient
    {
        /// <summary>
        /// Update Bulk Export Destination<br/>
        /// Update a bulk export destination
        /// </summary>
        /// <param name="destinationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.BulkExportDestination> UpdateBulkExportDestinationAsync(
            global::System.Guid destinationId,

            global::LangSmith.BulkExportDestinationUpdate request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Bulk Export Destination<br/>
        /// Update a bulk export destination
        /// </summary>
        /// <param name="destinationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.BulkExportDestination>> UpdateBulkExportDestinationAsResponseAsync(
            global::System.Guid destinationId,

            global::LangSmith.BulkExportDestinationUpdate request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Bulk Export Destination<br/>
        /// Update a bulk export destination
        /// </summary>
        /// <param name="destinationId"></param>
        /// <param name="credentials"></param>
        /// <param name="awsRoleArn">
        /// AWS IAM role ARN that LangSmith assumes instead of using static credentials.
        /// </param>
        /// <param name="gcpWorkloadIdentityProvider">
        /// Switch a GCS destination to LangSmith workload identity; see the destination config field of the same name.
        /// </param>
        /// <param name="gcpServiceAccountEmail">
        /// Service account to impersonate with gcp_workload_identity_provider.
        /// </param>
        /// <param name="outboundIdentityId">
        /// Outbound identity to sign tokens as; required with gcp_workload_identity_provider.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.BulkExportDestination> UpdateBulkExportDestinationAsync(
            global::System.Guid destinationId,
            global::LangSmith.BulkExportDestinationS3Credentials? credentials = default,
            string? awsRoleArn = default,
            string? gcpWorkloadIdentityProvider = default,
            string? gcpServiceAccountEmail = default,
            global::System.Guid? outboundIdentityId = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}