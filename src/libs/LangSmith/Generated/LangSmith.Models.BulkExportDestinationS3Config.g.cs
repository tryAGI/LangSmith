
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BulkExportDestinationS3Config
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endpoint_url")]
        public string? EndpointUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prefix")]
        public string? Prefix { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bucket_name")]
        public string? BucketName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        public string? Region { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("s3_additional_kwargs")]
        public object? S3AdditionalKwargs { get; set; }

        /// <summary>
        /// Passed to botocore Config s3 parameter. Use {"addressing_style": "virtual"} for S3-compatible services that require virtual-hosted style addressing (e.g. Volcengine TOS), or {"addressing_style": "path"} for path-style.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("config_kwargs_s3")]
        public global::LangSmith.BotocoreS3Config? ConfigKwargsS3 { get; set; }

        /// <summary>
        /// Whether to prepend the bucket name to the S3 file path. Defaults to True. Set to False to skip prepending the bucket name if bucket name is already in the endpoint URL.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("include_bucket_in_prefix")]
        public bool? IncludeBucketInPrefix { get; set; }

        /// <summary>
        /// AWS IAM role ARN that LangSmith assumes instead of using static credentials.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aws_role_arn")]
        public string? AwsRoleArn { get; set; }

        /// <summary>
        /// Google Cloud Workload Identity Federation provider that trusts LangSmith's issuer, as //iam.googleapis.com/projects/&lt;number&gt;/locations/global/workloadIdentityPools/&lt;pool&gt;/providers/&lt;provider&gt;. LangSmith exchanges a token signed as outbound_identity_id for a short-lived Google access token instead of using HMAC keys. The provider must allow the identity's audience. Requires outbound_identity_id, endpoint_url https://storage.googleapis.com, bucket_name and include_bucket_in_prefix=true; not combinable with credentials or aws_role_arn.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gcp_workload_identity_provider")]
        public string? GcpWorkloadIdentityProvider { get; set; }

        /// <summary>
        /// Service account LangSmith impersonates after the workload identity exchange. Omit to use the federated principal's own access.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gcp_service_account_email")]
        public string? GcpServiceAccountEmail { get; set; }

        /// <summary>
        /// Outbound identity of this workspace that LangSmith signs tokens as for gcp_workload_identity_provider. Its subject, ws:&lt;workspace id&gt;:identity:&lt;identity id&gt;, is what the provider's attribute condition and IAM bindings should match. It must not be limited to agents.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outbound_identity_id")]
        public global::System.Guid? OutboundIdentityId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BulkExportDestinationS3Config" /> class.
        /// </summary>
        /// <param name="endpointUrl"></param>
        /// <param name="prefix"></param>
        /// <param name="bucketName"></param>
        /// <param name="region"></param>
        /// <param name="s3AdditionalKwargs"></param>
        /// <param name="configKwargsS3">
        /// Passed to botocore Config s3 parameter. Use {"addressing_style": "virtual"} for S3-compatible services that require virtual-hosted style addressing (e.g. Volcengine TOS), or {"addressing_style": "path"} for path-style.
        /// </param>
        /// <param name="includeBucketInPrefix">
        /// Whether to prepend the bucket name to the S3 file path. Defaults to True. Set to False to skip prepending the bucket name if bucket name is already in the endpoint URL.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="awsRoleArn">
        /// AWS IAM role ARN that LangSmith assumes instead of using static credentials.
        /// </param>
        /// <param name="gcpWorkloadIdentityProvider">
        /// Google Cloud Workload Identity Federation provider that trusts LangSmith's issuer, as //iam.googleapis.com/projects/&lt;number&gt;/locations/global/workloadIdentityPools/&lt;pool&gt;/providers/&lt;provider&gt;. LangSmith exchanges a token signed as outbound_identity_id for a short-lived Google access token instead of using HMAC keys. The provider must allow the identity's audience. Requires outbound_identity_id, endpoint_url https://storage.googleapis.com, bucket_name and include_bucket_in_prefix=true; not combinable with credentials or aws_role_arn.
        /// </param>
        /// <param name="gcpServiceAccountEmail">
        /// Service account LangSmith impersonates after the workload identity exchange. Omit to use the federated principal's own access.
        /// </param>
        /// <param name="outboundIdentityId">
        /// Outbound identity of this workspace that LangSmith signs tokens as for gcp_workload_identity_provider. Its subject, ws:&lt;workspace id&gt;:identity:&lt;identity id&gt;, is what the provider's attribute condition and IAM bindings should match. It must not be limited to agents.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BulkExportDestinationS3Config(
            string? endpointUrl,
            string? prefix,
            string? bucketName,
            string? region,
            object? s3AdditionalKwargs,
            global::LangSmith.BotocoreS3Config? configKwargsS3,
            bool? includeBucketInPrefix,
            string? awsRoleArn,
            string? gcpWorkloadIdentityProvider,
            string? gcpServiceAccountEmail,
            global::System.Guid? outboundIdentityId)
        {
            this.EndpointUrl = endpointUrl;
            this.Prefix = prefix;
            this.BucketName = bucketName;
            this.Region = region;
            this.S3AdditionalKwargs = s3AdditionalKwargs;
            this.ConfigKwargsS3 = configKwargsS3;
            this.IncludeBucketInPrefix = includeBucketInPrefix;
            this.AwsRoleArn = awsRoleArn;
            this.GcpWorkloadIdentityProvider = gcpWorkloadIdentityProvider;
            this.GcpServiceAccountEmail = gcpServiceAccountEmail;
            this.OutboundIdentityId = outboundIdentityId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BulkExportDestinationS3Config" /> class.
        /// </summary>
        public BulkExportDestinationS3Config()
        {
        }

    }
}