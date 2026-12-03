
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxapiNetworkHistoryQuery
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_verdicts")]
        public global::System.Collections.Generic.IList<string>? AuthVerdicts { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cursor")]
        public string? Cursor { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("destination")]
        public string? Destination { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("destination_ports")]
        public global::System.Collections.Generic.IList<int>? DestinationPorts { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("directions")]
        public global::System.Collections.Generic.IList<string>? Directions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("from")]
        public global::System.DateTime? From { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("http_statuses")]
        public global::System.Collections.Generic.IList<int>? HttpStatuses { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("methods")]
        public global::System.Collections.Generic.IList<string>? Methods { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcomes")]
        public global::System.Collections.Generic.IList<string>? Outcomes { get; set; }

        /// <summary>
        /// Maximum activities per page.<br/>
        /// Default Value: 20
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("page_size")]
        public int? PageSize { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parent_activity_id")]
        public string? ParentActivityId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("policy_verdicts")]
        public global::System.Collections.Generic.IList<string>? PolicyVerdicts { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("protocols")]
        public global::System.Collections.Generic.IList<string>? Protocols { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("search")]
        public string? Search { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("service_ports")]
        public global::System.Collections.Generic.IList<int>? ServicePorts { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("since")]
        public string? Since { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sources")]
        public global::System.Collections.Generic.IList<string>? Sources { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("to")]
        public global::System.DateTime? To { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("visibility")]
        public global::System.Collections.Generic.IList<string>? Visibility { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiNetworkHistoryQuery" /> class.
        /// </summary>
        /// <param name="authVerdicts"></param>
        /// <param name="cursor"></param>
        /// <param name="destination"></param>
        /// <param name="destinationPorts"></param>
        /// <param name="directions"></param>
        /// <param name="from"></param>
        /// <param name="httpStatuses"></param>
        /// <param name="methods"></param>
        /// <param name="outcomes"></param>
        /// <param name="pageSize">
        /// Maximum activities per page.<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="parentActivityId"></param>
        /// <param name="policyVerdicts"></param>
        /// <param name="protocols"></param>
        /// <param name="search"></param>
        /// <param name="servicePorts"></param>
        /// <param name="since"></param>
        /// <param name="sources"></param>
        /// <param name="to"></param>
        /// <param name="visibility"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxapiNetworkHistoryQuery(
            global::System.Collections.Generic.IList<string>? authVerdicts,
            string? cursor,
            string? destination,
            global::System.Collections.Generic.IList<int>? destinationPorts,
            global::System.Collections.Generic.IList<string>? directions,
            global::System.DateTime? from,
            global::System.Collections.Generic.IList<int>? httpStatuses,
            global::System.Collections.Generic.IList<string>? methods,
            global::System.Collections.Generic.IList<string>? outcomes,
            int? pageSize,
            string? parentActivityId,
            global::System.Collections.Generic.IList<string>? policyVerdicts,
            global::System.Collections.Generic.IList<string>? protocols,
            string? search,
            global::System.Collections.Generic.IList<int>? servicePorts,
            string? since,
            global::System.Collections.Generic.IList<string>? sources,
            global::System.DateTime? to,
            global::System.Collections.Generic.IList<string>? visibility)
        {
            this.AuthVerdicts = authVerdicts;
            this.Cursor = cursor;
            this.Destination = destination;
            this.DestinationPorts = destinationPorts;
            this.Directions = directions;
            this.From = from;
            this.HttpStatuses = httpStatuses;
            this.Methods = methods;
            this.Outcomes = outcomes;
            this.PageSize = pageSize;
            this.ParentActivityId = parentActivityId;
            this.PolicyVerdicts = policyVerdicts;
            this.Protocols = protocols;
            this.Search = search;
            this.ServicePorts = servicePorts;
            this.Since = since;
            this.Sources = sources;
            this.To = to;
            this.Visibility = visibility;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiNetworkHistoryQuery" /> class.
        /// </summary>
        public SandboxapiNetworkHistoryQuery()
        {
        }

    }
}