
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListingS3Config
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aws_role_arn")]
        public string? AwsRoleArn { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bucket_name")]
        public string? BucketName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("config_kwargs_s3")]
        public global::LangSmith.ListingBotocoreS3Config? ConfigKwargsS3 { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endpoint_url")]
        public string? EndpointUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("include_bucket_in_prefix")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IncludeBucketInPrefix { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prefix")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Prefix { get; set; }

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
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListingS3Config" /> class.
        /// </summary>
        /// <param name="includeBucketInPrefix"></param>
        /// <param name="prefix"></param>
        /// <param name="awsRoleArn"></param>
        /// <param name="bucketName"></param>
        /// <param name="configKwargsS3"></param>
        /// <param name="endpointUrl"></param>
        /// <param name="region"></param>
        /// <param name="s3AdditionalKwargs"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListingS3Config(
            bool includeBucketInPrefix,
            string prefix,
            string? awsRoleArn,
            string? bucketName,
            global::LangSmith.ListingBotocoreS3Config? configKwargsS3,
            string? endpointUrl,
            string? region,
            object? s3AdditionalKwargs)
        {
            this.AwsRoleArn = awsRoleArn;
            this.BucketName = bucketName;
            this.ConfigKwargsS3 = configKwargsS3;
            this.EndpointUrl = endpointUrl;
            this.IncludeBucketInPrefix = includeBucketInPrefix;
            this.Prefix = prefix ?? throw new global::System.ArgumentNullException(nameof(prefix));
            this.Region = region;
            this.S3AdditionalKwargs = s3AdditionalKwargs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListingS3Config" /> class.
        /// </summary>
        public ListingS3Config()
        {
        }

    }
}