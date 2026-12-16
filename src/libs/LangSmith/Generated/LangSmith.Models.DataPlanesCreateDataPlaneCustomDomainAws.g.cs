
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DataPlanesCreateDataPlaneCustomDomainAws
    {
        /// <summary>
        /// CertificateARN is an ISSUED ACM certificate for hostname and *.hostname, in the<br/>
        /// data plane region and role_arn account, tagged managed_by=langsmith.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("certificate_arn")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CertificateArn { get; set; }

        /// <summary>
        /// Hostname, such as langsmith.example.com. Point it and *.hostname at the load<br/>
        /// balancer. LangSmith creates no public DNS records.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hostname")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Hostname { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesCreateDataPlaneCustomDomainAws" /> class.
        /// </summary>
        /// <param name="certificateArn">
        /// CertificateARN is an ISSUED ACM certificate for hostname and *.hostname, in the<br/>
        /// data plane region and role_arn account, tagged managed_by=langsmith.
        /// </param>
        /// <param name="hostname">
        /// Hostname, such as langsmith.example.com. Point it and *.hostname at the load<br/>
        /// balancer. LangSmith creates no public DNS records.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DataPlanesCreateDataPlaneCustomDomainAws(
            string certificateArn,
            string hostname)
        {
            this.CertificateArn = certificateArn ?? throw new global::System.ArgumentNullException(nameof(certificateArn));
            this.Hostname = hostname ?? throw new global::System.ArgumentNullException(nameof(hostname));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesCreateDataPlaneCustomDomainAws" /> class.
        /// </summary>
        public DataPlanesCreateDataPlaneCustomDomainAws()
        {
        }

    }
}