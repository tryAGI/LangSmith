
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
        /// ProjectID is the customer project that hosts the data plane.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gcp_project_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string GcpProjectId { get; set; }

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
            long? mtuBytes,
            bool? publicLoadBalancer,
            bool? sandboxesEnabled)
        {
            this.ByoiamEnabled = byoiamEnabled;
            this.GcpProjectId = gcpProjectId ?? throw new global::System.ArgumentNullException(nameof(gcpProjectId));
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