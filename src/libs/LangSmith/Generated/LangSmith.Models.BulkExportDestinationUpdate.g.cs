
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BulkExportDestinationUpdate
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credentials")]
        public global::LangSmith.BulkExportDestinationS3Credentials? Credentials { get; set; }

        /// <summary>
        /// AWS IAM role ARN that LangSmith assumes instead of using static credentials.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aws_role_arn")]
        public string? AwsRoleArn { get; set; }

        /// <summary>
        /// Switch a GCS destination to LangSmith workload identity; see the destination config field of the same name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gcp_workload_identity_provider")]
        public string? GcpWorkloadIdentityProvider { get; set; }

        /// <summary>
        /// Service account to impersonate with gcp_workload_identity_provider.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gcp_service_account_email")]
        public string? GcpServiceAccountEmail { get; set; }

        /// <summary>
        /// Outbound identity to sign tokens as; required with gcp_workload_identity_provider.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outbound_identity_id")]
        public global::System.Guid? OutboundIdentityId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BulkExportDestinationUpdate" /> class.
        /// </summary>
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BulkExportDestinationUpdate(
            global::LangSmith.BulkExportDestinationS3Credentials? credentials,
            string? awsRoleArn,
            string? gcpWorkloadIdentityProvider,
            string? gcpServiceAccountEmail,
            global::System.Guid? outboundIdentityId)
        {
            this.Credentials = credentials;
            this.AwsRoleArn = awsRoleArn;
            this.GcpWorkloadIdentityProvider = gcpWorkloadIdentityProvider;
            this.GcpServiceAccountEmail = gcpServiceAccountEmail;
            this.OutboundIdentityId = outboundIdentityId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BulkExportDestinationUpdate" /> class.
        /// </summary>
        public BulkExportDestinationUpdate()
        {
        }

    }
}