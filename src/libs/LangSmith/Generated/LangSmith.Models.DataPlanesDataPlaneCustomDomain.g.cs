
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DataPlanesDataPlaneCustomDomain
    {
        /// <summary>
        /// CertificateSecretID is the Secret Manager secret with the customer's<br/>
        /// certificate.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("certificate_secret_id")]
        public string? CertificateSecretId { get; set; }

        /// <summary>
        /// DNSRecords are the records to add in the hostname's DNS zone. Each appears<br/>
        /// once its value is known, so the list fills in during provisioning.<br/>
        /// Omitted when the data plane's live state cannot be read.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dns_records")]
        public global::System.Collections.Generic.IList<global::LangSmith.DataPlanesDataPlaneDNSRecord>? DnsRecords { get; set; }

        /// <summary>
        /// Hostname is the customer hostname, such as langsmith.example.com.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hostname")]
        public string? Hostname { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesDataPlaneCustomDomain" /> class.
        /// </summary>
        /// <param name="certificateSecretId">
        /// CertificateSecretID is the Secret Manager secret with the customer's<br/>
        /// certificate.
        /// </param>
        /// <param name="dnsRecords">
        /// DNSRecords are the records to add in the hostname's DNS zone. Each appears<br/>
        /// once its value is known, so the list fills in during provisioning.<br/>
        /// Omitted when the data plane's live state cannot be read.
        /// </param>
        /// <param name="hostname">
        /// Hostname is the customer hostname, such as langsmith.example.com.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DataPlanesDataPlaneCustomDomain(
            string? certificateSecretId,
            global::System.Collections.Generic.IList<global::LangSmith.DataPlanesDataPlaneDNSRecord>? dnsRecords,
            string? hostname)
        {
            this.CertificateSecretId = certificateSecretId;
            this.DnsRecords = dnsRecords;
            this.Hostname = hostname;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesDataPlaneCustomDomain" /> class.
        /// </summary>
        public DataPlanesDataPlaneCustomDomain()
        {
        }

    }
}