
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DataPlanesCreateDataPlaneRequestAws
    {
        /// <summary>
        /// AdditionalTags go on every AWS resource that LangSmith creates. At most 40, with unique case-insensitive keys. Reserved keys such as Name, managed_by and aws:* are refused.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("additional_tags")]
        public global::System.Collections.Generic.IList<global::LangSmith.AwsResourceTag>? AdditionalTags { get; set; }

        /// <summary>
        /// BYOIAM uses IAM roles from the LangSmith BYOIAM Terraform module instead of roles that LangSmith creates. Off by default.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("byoiam")]
        public global::LangSmith.DataPlanesCreateDataPlaneBYOIAMSettings? Byoiam { get; set; }

        /// <summary>
        /// BYOVPC deploys into an existing customer VPC instead of creating one. vpc_cidr must then be omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("byovpc")]
        public global::LangSmith.DataPlanesDataPlaneBYOVPCSettings? Byovpc { get; set; }

        /// <summary>
        /// CustomDomain serves the data plane at a customer hostname. It cannot change after creation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_domain")]
        public global::LangSmith.DataPlanesCreateDataPlaneCustomDomainAws? CustomDomain { get; set; }

        /// <summary>
        /// CustomerManagedKeys encrypts data plane storage with customer-managed KMS keys.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("customer_managed_keys")]
        public global::LangSmith.DataPlanesCreateDataPlaneCMKSettings? CustomerManagedKeys { get; set; }

        /// <summary>
        /// Use a public EKS API endpoint restricted to LangSmith control-plane egress IPs instead of creating a managed PrivateLink endpoint service. Defaults to false.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("eks_api_privatelink_disabled")]
        public bool? EksApiPrivatelinkDisabled { get; set; }

        /// <summary>
        /// Ingress restricts inbound access to the data plane load balancer.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ingress")]
        public global::LangSmith.DataPlanesDataPlaneIngressSettings? Ingress { get; set; }

        /// <summary>
        /// SandboxesEnabled turns on sandboxes when the data plane is created. Defaults to false.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_sandboxes_enabled")]
        public bool? IsSandboxesEnabled { get; set; }

        /// <summary>
        /// LoadBalancerType is NLB (default) or ALB. Choose ALB to attach your own AWS WAF web ACL.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("load_balancer_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.DataPlanesDataPlaneLoadBalancerTypeJsonConverter))]
        public global::LangSmith.DataPlanesDataPlaneLoadBalancerType? LoadBalancerType { get; set; }

        /// <summary>
        /// Name is 1 to 24 lowercase letters, digits or hyphens, starting and ending with a letter or digit, not starting with internal, and unique in the organization. On GCP: at most 21 characters, starting with a letter.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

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
        /// RoleARN is the customer IAM role that LangSmith assumes to create the data plane: arn:aws:iam::&lt;account ID&gt;:role/&lt;name&gt;.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role_arn")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RoleArn { get; set; }

        /// <summary>
        /// Tier selects the initial size and availability of the data plane. DEV is smaller and not highly available. Defaults to PROD. The tier applies only at creation and is not returned when the data plane is read.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tier")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.DataPlanesDataPlaneTierJsonConverter))]
        public global::LangSmith.DataPlanesDataPlaneTier? Tier { get; set; }

        /// <summary>
        /// TraceStorage selects the run and trace store. Defaults to SMITHDB.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trace_storage")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.DataPlanesDataPlaneTraceStorageJsonConverter))]
        public global::LangSmith.DataPlanesDataPlaneTraceStorage? TraceStorage { get; set; }

        /// <summary>
        /// VPCCIDR is the IPv4 range of the network that LangSmith creates: a /16 to /18 inside 10.0.0.0/8, 172.16.0.0/12 or 192.168.0.0/16. Required, except on AWS with byovpc, where it must be omitted. On GCP a /18 must not overlap 192.168.0.0/18.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("vpc_cidr")]
        public string? VpcCidr { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesCreateDataPlaneRequestAws" /> class.
        /// </summary>
        /// <param name="name">
        /// Name is 1 to 24 lowercase letters, digits or hyphens, starting and ending with a letter or digit, not starting with internal, and unique in the organization. On GCP: at most 21 characters, starting with a letter.
        /// </param>
        /// <param name="region">
        /// Region must be a region that this control plane allows. On AWS it needs at least 2 availability zones.
        /// </param>
        /// <param name="roleArn">
        /// RoleARN is the customer IAM role that LangSmith assumes to create the data plane: arn:aws:iam::&lt;account ID&gt;:role/&lt;name&gt;.
        /// </param>
        /// <param name="additionalTags">
        /// AdditionalTags go on every AWS resource that LangSmith creates. At most 40, with unique case-insensitive keys. Reserved keys such as Name, managed_by and aws:* are refused.
        /// </param>
        /// <param name="byoiam">
        /// BYOIAM uses IAM roles from the LangSmith BYOIAM Terraform module instead of roles that LangSmith creates. Off by default.
        /// </param>
        /// <param name="byovpc">
        /// BYOVPC deploys into an existing customer VPC instead of creating one. vpc_cidr must then be omitted.
        /// </param>
        /// <param name="customDomain">
        /// CustomDomain serves the data plane at a customer hostname. It cannot change after creation.
        /// </param>
        /// <param name="customerManagedKeys">
        /// CustomerManagedKeys encrypts data plane storage with customer-managed KMS keys.
        /// </param>
        /// <param name="eksApiPrivatelinkDisabled">
        /// Use a public EKS API endpoint restricted to LangSmith control-plane egress IPs instead of creating a managed PrivateLink endpoint service. Defaults to false.
        /// </param>
        /// <param name="ingress">
        /// Ingress restricts inbound access to the data plane load balancer.
        /// </param>
        /// <param name="isSandboxesEnabled">
        /// SandboxesEnabled turns on sandboxes when the data plane is created. Defaults to false.
        /// </param>
        /// <param name="loadBalancerType">
        /// LoadBalancerType is NLB (default) or ALB. Choose ALB to attach your own AWS WAF web ACL.
        /// </param>
        /// <param name="publicLoadBalancer">
        /// PublicLoadBalancer makes the load balancer internet-facing. Defaults to false. When true on AWS with byovpc, public_subnet_ids is required.
        /// </param>
        /// <param name="tier">
        /// Tier selects the initial size and availability of the data plane. DEV is smaller and not highly available. Defaults to PROD. The tier applies only at creation and is not returned when the data plane is read.
        /// </param>
        /// <param name="traceStorage">
        /// TraceStorage selects the run and trace store. Defaults to SMITHDB.
        /// </param>
        /// <param name="vpcCidr">
        /// VPCCIDR is the IPv4 range of the network that LangSmith creates: a /16 to /18 inside 10.0.0.0/8, 172.16.0.0/12 or 192.168.0.0/16. Required, except on AWS with byovpc, where it must be omitted. On GCP a /18 must not overlap 192.168.0.0/18.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DataPlanesCreateDataPlaneRequestAws(
            string name,
            string region,
            string roleArn,
            global::System.Collections.Generic.IList<global::LangSmith.AwsResourceTag>? additionalTags,
            global::LangSmith.DataPlanesCreateDataPlaneBYOIAMSettings? byoiam,
            global::LangSmith.DataPlanesDataPlaneBYOVPCSettings? byovpc,
            global::LangSmith.DataPlanesCreateDataPlaneCustomDomainAws? customDomain,
            global::LangSmith.DataPlanesCreateDataPlaneCMKSettings? customerManagedKeys,
            bool? eksApiPrivatelinkDisabled,
            global::LangSmith.DataPlanesDataPlaneIngressSettings? ingress,
            bool? isSandboxesEnabled,
            global::LangSmith.DataPlanesDataPlaneLoadBalancerType? loadBalancerType,
            bool? publicLoadBalancer,
            global::LangSmith.DataPlanesDataPlaneTier? tier,
            global::LangSmith.DataPlanesDataPlaneTraceStorage? traceStorage,
            string? vpcCidr)
        {
            this.AdditionalTags = additionalTags;
            this.Byoiam = byoiam;
            this.Byovpc = byovpc;
            this.CustomDomain = customDomain;
            this.CustomerManagedKeys = customerManagedKeys;
            this.EksApiPrivatelinkDisabled = eksApiPrivatelinkDisabled;
            this.Ingress = ingress;
            this.IsSandboxesEnabled = isSandboxesEnabled;
            this.LoadBalancerType = loadBalancerType;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.PublicLoadBalancer = publicLoadBalancer;
            this.Region = region ?? throw new global::System.ArgumentNullException(nameof(region));
            this.RoleArn = roleArn ?? throw new global::System.ArgumentNullException(nameof(roleArn));
            this.Tier = tier;
            this.TraceStorage = traceStorage;
            this.VpcCidr = vpcCidr;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesCreateDataPlaneRequestAws" /> class.
        /// </summary>
        public DataPlanesCreateDataPlaneRequestAws()
        {
        }

    }
}