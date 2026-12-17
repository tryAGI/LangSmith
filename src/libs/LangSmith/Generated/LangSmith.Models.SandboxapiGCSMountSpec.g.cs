
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxapiGCSMountSpec
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bucket")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Bucket { get; set; }

        /// <summary>
        /// Location sends the mount's requests to the regional endpoint `https://storage.&lt;location&gt;.rep.googleapis.com` instead of the global storage.googleapis.com. Set it to the bucket's region, such as europe-west1 or asia-southeast1: a regional endpoint serves only buckets in its location, and is faster for a bucket far from the sandbox. Leave it unset for a multi-region (US, EU, ASIA) or dual-region bucket.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("location")]
        public string? Location { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prefix")]
        public string? Prefix { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiGCSMountSpec" /> class.
        /// </summary>
        /// <param name="bucket"></param>
        /// <param name="location">
        /// Location sends the mount's requests to the regional endpoint `https://storage.&lt;location&gt;.rep.googleapis.com` instead of the global storage.googleapis.com. Set it to the bucket's region, such as europe-west1 or asia-southeast1: a regional endpoint serves only buckets in its location, and is faster for a bucket far from the sandbox. Leave it unset for a multi-region (US, EU, ASIA) or dual-region bucket.
        /// </param>
        /// <param name="prefix"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxapiGCSMountSpec(
            string bucket,
            string? location,
            string? prefix)
        {
            this.Bucket = bucket ?? throw new global::System.ArgumentNullException(nameof(bucket));
            this.Location = location;
            this.Prefix = prefix;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiGCSMountSpec" /> class.
        /// </summary>
        public SandboxapiGCSMountSpec()
        {
        }

    }
}