
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DataPlanesCreateDataPlaneRequestAzure
    {
        /// <summary>
        /// AdditionalTags are added to every Azure resource that LangSmith creates.<br/>
        /// Azure allows only 15 tags on DNS resources, so the limit is 14 plus the<br/>
        /// managed_by system tag.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("additional_tags")]
        public global::System.Collections.Generic.IList<global::LangSmith.AzureResourceTag>? AdditionalTags { get; set; }

        /// <summary>
        /// EntraTenantID is the Microsoft Entra tenant of the resource group.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("azure_entra_tenant_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AzureEntraTenantId { get; set; }

        /// <summary>
        /// Use customer-managed identities created by the LangSmith BYOC Terraform<br/>
        /// module with byo_iam = true. LangSmith then needs no User Access<br/>
        /// Administrator assignment on the resource group.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("byoiam")]
        public global::LangSmith.DataPlanesDataPlaneBYOIAMSettings? Byoiam { get; set; }

        /// <summary>
        /// CustomHostname is the data plane hostname, such as langsmith.example.com.<br/>
        /// Write the certificate chain and the unencrypted PKCS#8 key as one PEM<br/>
        /// secret, langsmith-tls, in the data plane Key Vault. Point the hostname and<br/>
        /// *.hostname at the ingress address. LangSmith makes no DNS records and no<br/>
        /// certificates for it. It cannot change after creation. Omit it for<br/>
        /// &lt;data plane ID&gt;.&lt;LangSmith BYOC zone&gt;.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_hostname")]
        public string? CustomHostname { get; set; }

        /// <summary>
        /// Name is 1 to 24 lowercase letters, digits or hyphens, starting and ending with a letter or digit, not starting with internal, and unique in the organization. On GCP: at most 21 characters, starting with a letter.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// PrivateLink adds an Azure Private Link Service, so private endpoints in other VNets reach the data plane without peering. Requires a private load balancer. Defaults to false.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("private_link")]
        public bool? PrivateLink { get; set; }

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
        /// ResourceGroupID is /subscriptions/&lt;subscription ID&gt;/resourceGroups/&lt;name&gt;:<br/>
        /// the group that the LangSmith BYOC Terraform module created for this data<br/>
        /// plane. It must contain only the data plane Key Vault. LangSmith deletes the<br/>
        /// group when the data plane is deleted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource_group_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ResourceGroupId { get; set; }

        /// <summary>
        /// SandboxesEnabled deploys LangSmith sandboxes in the data plane. Defaults<br/>
        /// to false: an idle sandbox host is one node that runs all the time.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandboxes_enabled")]
        public bool? SandboxesEnabled { get; set; }

        /// <summary>
        /// Tier selects the initial size and availability of the data plane. PROD adds a zone-redundant PostgreSQL standby where the region supports it. DEV is smaller and not highly available. Defaults to PROD. The tier applies only at creation and is not returned when the data plane is read.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tier")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.DataPlanesDataPlaneTierJsonConverter))]
        public global::LangSmith.DataPlanesDataPlaneTier? Tier { get; set; }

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
        /// Initializes a new instance of the <see cref="DataPlanesCreateDataPlaneRequestAzure" /> class.
        /// </summary>
        /// <param name="azureEntraTenantId">
        /// EntraTenantID is the Microsoft Entra tenant of the resource group.
        /// </param>
        /// <param name="name">
        /// Name is 1 to 24 lowercase letters, digits or hyphens, starting and ending with a letter or digit, not starting with internal, and unique in the organization. On GCP: at most 21 characters, starting with a letter.
        /// </param>
        /// <param name="region">
        /// Region must be a region that this control plane allows. On AWS it needs at least 2 availability zones.
        /// </param>
        /// <param name="resourceGroupId">
        /// ResourceGroupID is /subscriptions/&lt;subscription ID&gt;/resourceGroups/&lt;name&gt;:<br/>
        /// the group that the LangSmith BYOC Terraform module created for this data<br/>
        /// plane. It must contain only the data plane Key Vault. LangSmith deletes the<br/>
        /// group when the data plane is deleted.
        /// </param>
        /// <param name="vpcCidr">
        /// VPCCIDR is the IPv4 range of the network that LangSmith creates: a /16 to /18 inside 10.0.0.0/8, 172.16.0.0/12 or 192.168.0.0/16. Required, except on AWS with byovpc, where it must be omitted. On GCP a /18 must not overlap 192.168.0.0/18.
        /// </param>
        /// <param name="additionalTags">
        /// AdditionalTags are added to every Azure resource that LangSmith creates.<br/>
        /// Azure allows only 15 tags on DNS resources, so the limit is 14 plus the<br/>
        /// managed_by system tag.
        /// </param>
        /// <param name="byoiam">
        /// Use customer-managed identities created by the LangSmith BYOC Terraform<br/>
        /// module with byo_iam = true. LangSmith then needs no User Access<br/>
        /// Administrator assignment on the resource group.
        /// </param>
        /// <param name="customHostname">
        /// CustomHostname is the data plane hostname, such as langsmith.example.com.<br/>
        /// Write the certificate chain and the unencrypted PKCS#8 key as one PEM<br/>
        /// secret, langsmith-tls, in the data plane Key Vault. Point the hostname and<br/>
        /// *.hostname at the ingress address. LangSmith makes no DNS records and no<br/>
        /// certificates for it. It cannot change after creation. Omit it for<br/>
        /// &lt;data plane ID&gt;.&lt;LangSmith BYOC zone&gt;.
        /// </param>
        /// <param name="privateLink">
        /// PrivateLink adds an Azure Private Link Service, so private endpoints in other VNets reach the data plane without peering. Requires a private load balancer. Defaults to false.
        /// </param>
        /// <param name="publicLoadBalancer">
        /// PublicLoadBalancer makes the load balancer internet-facing. Defaults to false. When true on AWS with byovpc, public_subnet_ids is required.
        /// </param>
        /// <param name="sandboxesEnabled">
        /// SandboxesEnabled deploys LangSmith sandboxes in the data plane. Defaults<br/>
        /// to false: an idle sandbox host is one node that runs all the time.
        /// </param>
        /// <param name="tier">
        /// Tier selects the initial size and availability of the data plane. PROD adds a zone-redundant PostgreSQL standby where the region supports it. DEV is smaller and not highly available. Defaults to PROD. The tier applies only at creation and is not returned when the data plane is read.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DataPlanesCreateDataPlaneRequestAzure(
            string azureEntraTenantId,
            string name,
            string region,
            string resourceGroupId,
            string vpcCidr,
            global::System.Collections.Generic.IList<global::LangSmith.AzureResourceTag>? additionalTags,
            global::LangSmith.DataPlanesDataPlaneBYOIAMSettings? byoiam,
            string? customHostname,
            bool? privateLink,
            bool? publicLoadBalancer,
            bool? sandboxesEnabled,
            global::LangSmith.DataPlanesDataPlaneTier? tier)
        {
            this.AdditionalTags = additionalTags;
            this.AzureEntraTenantId = azureEntraTenantId ?? throw new global::System.ArgumentNullException(nameof(azureEntraTenantId));
            this.Byoiam = byoiam;
            this.CustomHostname = customHostname;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.PrivateLink = privateLink;
            this.PublicLoadBalancer = publicLoadBalancer;
            this.Region = region ?? throw new global::System.ArgumentNullException(nameof(region));
            this.ResourceGroupId = resourceGroupId ?? throw new global::System.ArgumentNullException(nameof(resourceGroupId));
            this.SandboxesEnabled = sandboxesEnabled;
            this.Tier = tier;
            this.VpcCidr = vpcCidr ?? throw new global::System.ArgumentNullException(nameof(vpcCidr));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesCreateDataPlaneRequestAzure" /> class.
        /// </summary>
        public DataPlanesCreateDataPlaneRequestAzure()
        {
        }

    }
}