
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DataPlanesCreateDataPlaneRequestGCP
    {
        /// <summary>
        /// Use customer-managed service accounts created by the LangSmith GCP BYOC Terraform module with byo_iam = true.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("byoiam_enabled")]
        public bool? ByoiamEnabled { get; set; }

        /// <summary>
        /// CertificateSecretID is a Secret Manager secret in gcp_project_id, whose ID<br/>
        /// starts with ls- and is at most 100 characters, with the customer's<br/>
        /// certificate for custom_hostname and *.custom_hostname: the certificate<br/>
        /// chain and the unencrypted private key as one PEM. The data plane reads its<br/>
        /// latest version every hour, so the customer renews it by adding a version.<br/>
        /// The data plane does not wait for it. Required with custom_hostname. It<br/>
        /// cannot change after creation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("certificate_secret_id")]
        public string? CertificateSecretId { get; set; }

        /// <summary>
        /// CustomHostname is the data plane hostname, such as langsmith.example.com.<br/>
        /// Requires certificate_secret_id. The data plane lists the DNS records to<br/>
        /// add: the hostname, and *.hostname for scale-to-zero deployments, to the<br/>
        /// ingress address. LangSmith makes no public DNS records and no certificate<br/>
        /// for it. It cannot change after creation. Omit it for<br/>
        /// &lt;data plane ID&gt;.&lt;LangSmith BYOC zone&gt;.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_hostname")]
        public string? CustomHostname { get; set; }

        /// <summary>
        /// ProjectID is the customer project that hosts the data plane.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gcp_project_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string GcpProjectId { get; set; }

        /// <summary>
        /// ImageRegistry is an Artifact Registry Docker repository in gcp_project_id<br/>
        /// that LangSmith copies its images into, for the data plane to pull them<br/>
        /// from. The customer creates it. With byoiam_enabled, the customer also<br/>
        /// creates the langsmith-image-mirror service account and gives it<br/>
        /// roles/artifactregistry.writer on the repository; otherwise LangSmith<br/>
        /// grants that. LangSmith never deletes images from it. Until a rollout<br/>
        /// first copies the images, the data plane pulls them from LangSmith's<br/>
        /// registry. Omit it to always pull from LangSmith's registry.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("image_registry")]
        public global::LangSmith.DataPlanesDataPlaneImageRegistry? ImageRegistry { get; set; }

        /// <summary>
        /// MTUBytes is the VPC network's MTU, 1300 to 8896, for example 1440 to match<br/>
        /// a peered network or interconnect. Defaults to GCP's 1460.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mtu_bytes")]
        public long? MtuBytes { get; set; }

        /// <summary>
        /// Name is 1 to 24 lowercase letters, digits or hyphens, starting and ending with a letter or digit, not starting with internal, and unique in the organization. On GCP: at most 21 characters, starting with a letter.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// ProvisionerServiceAccount is the customer service account that the<br/>
        /// control plane impersonates to create the data plane resources. It must be<br/>
        /// in the project, and its description must be the organization's external ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provisioner_service_account")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProvisionerServiceAccount { get; set; }

        /// <summary>
        /// PublicLoadBalancer makes the load balancer internet-facing. Defaults to false. When true on AWS with byovpc, public_subnet_ids is required.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("public_load_balancer")]
        public bool? PublicLoadBalancer { get; set; }

        /// <summary>
        /// Region must be a region that this control plane allows. On AWS it needs at least 2 availability zones.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Region { get; set; }

        /// <summary>
        /// Deploy LangSmith sandboxes in the data plane. Defaults to false.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandboxes_enabled")]
        public bool? SandboxesEnabled { get; set; }

        /// <summary>
        /// VPCCIDR is the IPv4 range of the network that LangSmith creates: a /16 to /18 inside 10.0.0.0/8, 172.16.0.0/12 or 192.168.0.0/16. Required, except on AWS with byovpc, where it must be omitted. On GCP a /18 must not overlap 192.168.0.0/18.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("vpc_cidr")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string VpcCidr { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesCreateDataPlaneRequestGCP" /> class.
        /// </summary>
        /// <param name="gcpProjectId">
        /// ProjectID is the customer project that hosts the data plane.
        /// </param>
        /// <param name="name">
        /// Name is 1 to 24 lowercase letters, digits or hyphens, starting and ending with a letter or digit, not starting with internal, and unique in the organization. On GCP: at most 21 characters, starting with a letter.
        /// </param>
        /// <param name="provisionerServiceAccount">
        /// ProvisionerServiceAccount is the customer service account that the<br/>
        /// control plane impersonates to create the data plane resources. It must be<br/>
        /// in the project, and its description must be the organization's external ID.
        /// </param>
        /// <param name="region">
        /// Region must be a region that this control plane allows. On AWS it needs at least 2 availability zones.
        /// </param>
        /// <param name="vpcCidr">
        /// VPCCIDR is the IPv4 range of the network that LangSmith creates: a /16 to /18 inside 10.0.0.0/8, 172.16.0.0/12 or 192.168.0.0/16. Required, except on AWS with byovpc, where it must be omitted. On GCP a /18 must not overlap 192.168.0.0/18.
        /// </param>
        /// <param name="byoiamEnabled">
        /// Use customer-managed service accounts created by the LangSmith GCP BYOC Terraform module with byo_iam = true.
        /// </param>
        /// <param name="certificateSecretId">
        /// CertificateSecretID is a Secret Manager secret in gcp_project_id, whose ID<br/>
        /// starts with ls- and is at most 100 characters, with the customer's<br/>
        /// certificate for custom_hostname and *.custom_hostname: the certificate<br/>
        /// chain and the unencrypted private key as one PEM. The data plane reads its<br/>
        /// latest version every hour, so the customer renews it by adding a version.<br/>
        /// The data plane does not wait for it. Required with custom_hostname. It<br/>
        /// cannot change after creation.
        /// </param>
        /// <param name="customHostname">
        /// CustomHostname is the data plane hostname, such as langsmith.example.com.<br/>
        /// Requires certificate_secret_id. The data plane lists the DNS records to<br/>
        /// add: the hostname, and *.hostname for scale-to-zero deployments, to the<br/>
        /// ingress address. LangSmith makes no public DNS records and no certificate<br/>
        /// for it. It cannot change after creation. Omit it for<br/>
        /// &lt;data plane ID&gt;.&lt;LangSmith BYOC zone&gt;.
        /// </param>
        /// <param name="imageRegistry">
        /// ImageRegistry is an Artifact Registry Docker repository in gcp_project_id<br/>
        /// that LangSmith copies its images into, for the data plane to pull them<br/>
        /// from. The customer creates it. With byoiam_enabled, the customer also<br/>
        /// creates the langsmith-image-mirror service account and gives it<br/>
        /// roles/artifactregistry.writer on the repository; otherwise LangSmith<br/>
        /// grants that. LangSmith never deletes images from it. Until a rollout<br/>
        /// first copies the images, the data plane pulls them from LangSmith's<br/>
        /// registry. Omit it to always pull from LangSmith's registry.
        /// </param>
        /// <param name="mtuBytes">
        /// MTUBytes is the VPC network's MTU, 1300 to 8896, for example 1440 to match<br/>
        /// a peered network or interconnect. Defaults to GCP's 1460.
        /// </param>
        /// <param name="publicLoadBalancer">
        /// PublicLoadBalancer makes the load balancer internet-facing. Defaults to false. When true on AWS with byovpc, public_subnet_ids is required.
        /// </param>
        /// <param name="sandboxesEnabled">
        /// Deploy LangSmith sandboxes in the data plane. Defaults to false.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DataPlanesCreateDataPlaneRequestGCP(
            string gcpProjectId,
            string name,
            string provisionerServiceAccount,
            string region,
            string vpcCidr,
            bool? byoiamEnabled,
            string? certificateSecretId,
            string? customHostname,
            global::LangSmith.DataPlanesDataPlaneImageRegistry? imageRegistry,
            long? mtuBytes,
            bool? publicLoadBalancer,
            bool? sandboxesEnabled)
        {
            this.ByoiamEnabled = byoiamEnabled;
            this.CertificateSecretId = certificateSecretId;
            this.CustomHostname = customHostname;
            this.GcpProjectId = gcpProjectId ?? throw new global::System.ArgumentNullException(nameof(gcpProjectId));
            this.ImageRegistry = imageRegistry;
            this.MtuBytes = mtuBytes;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.ProvisionerServiceAccount = provisionerServiceAccount ?? throw new global::System.ArgumentNullException(nameof(provisionerServiceAccount));
            this.PublicLoadBalancer = publicLoadBalancer;
            this.Region = region ?? throw new global::System.ArgumentNullException(nameof(region));
            this.SandboxesEnabled = sandboxesEnabled;
            this.VpcCidr = vpcCidr ?? throw new global::System.ArgumentNullException(nameof(vpcCidr));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesCreateDataPlaneRequestGCP" /> class.
        /// </summary>
        public DataPlanesCreateDataPlaneRequestGCP()
        {
        }

    }
}