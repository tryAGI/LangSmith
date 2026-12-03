
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxapiNetworkActivity
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("activity_id")]
        public string? ActivityId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("activity_version")]
        public int? ActivityVersion { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aggregation_count")]
        public int? AggregationCount { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aggregation_unit")]
        public string? AggregationUnit { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_verdict")]
        public string? AuthVerdict { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("byte_scope")]
        public string? ByteScope { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bytes_received")]
        public long? BytesReceived { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bytes_sent")]
        public long? BytesSent { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decisions")]
        public global::System.Collections.Generic.IList<global::LangSmith.SandboxapiNetworkDecision>? Decisions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("destination_host")]
        public string? DestinationHost { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("destination_ip")]
        public string? DestinationIp { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("destination_port")]
        public int? DestinationPort { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("direction")]
        public string? Direction { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dns_query_type")]
        public int? DnsQueryType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dns_response_code")]
        public int? DnsResponseCode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ended_at")]
        public global::System.DateTime? EndedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_id")]
        public string? EventId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failure_reason")]
        public string? FailureReason { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("guest_reported")]
        public bool? GuestReported { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("http_status")]
        public int? HttpStatus { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("method")]
        public string? Method { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("observed_at")]
        public global::System.DateTime? ObservedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcome")]
        public string? Outcome { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parent_activity_id")]
        public string? ParentActivityId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("policy_verdict")]
        public string? PolicyVerdict { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("producer_id")]
        public string? ProducerId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("producer_sequence")]
        public int? ProducerSequence { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("protocol")]
        public string? Protocol { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("response_origin")]
        public string? ResponseOrigin { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("service_port")]
        public int? ServicePort { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        public string? Source { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sources")]
        public global::System.Collections.Generic.IList<string>? Sources { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("started_at")]
        public global::System.DateTime? StartedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("visibility")]
        public string? Visibility { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiNetworkActivity" /> class.
        /// </summary>
        /// <param name="activityId"></param>
        /// <param name="activityVersion"></param>
        /// <param name="aggregationCount"></param>
        /// <param name="aggregationUnit"></param>
        /// <param name="authVerdict"></param>
        /// <param name="byteScope"></param>
        /// <param name="bytesReceived"></param>
        /// <param name="bytesSent"></param>
        /// <param name="decisions"></param>
        /// <param name="destinationHost"></param>
        /// <param name="destinationIp"></param>
        /// <param name="destinationPort"></param>
        /// <param name="direction"></param>
        /// <param name="dnsQueryType"></param>
        /// <param name="dnsResponseCode"></param>
        /// <param name="endedAt"></param>
        /// <param name="eventId"></param>
        /// <param name="failureReason"></param>
        /// <param name="guestReported"></param>
        /// <param name="httpStatus"></param>
        /// <param name="method"></param>
        /// <param name="observedAt"></param>
        /// <param name="outcome"></param>
        /// <param name="parentActivityId"></param>
        /// <param name="policyVerdict"></param>
        /// <param name="producerId"></param>
        /// <param name="producerSequence"></param>
        /// <param name="protocol"></param>
        /// <param name="responseOrigin"></param>
        /// <param name="servicePort"></param>
        /// <param name="source"></param>
        /// <param name="sources"></param>
        /// <param name="startedAt"></param>
        /// <param name="visibility"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxapiNetworkActivity(
            string? activityId,
            int? activityVersion,
            int? aggregationCount,
            string? aggregationUnit,
            string? authVerdict,
            string? byteScope,
            long? bytesReceived,
            long? bytesSent,
            global::System.Collections.Generic.IList<global::LangSmith.SandboxapiNetworkDecision>? decisions,
            string? destinationHost,
            string? destinationIp,
            int? destinationPort,
            string? direction,
            int? dnsQueryType,
            int? dnsResponseCode,
            global::System.DateTime? endedAt,
            string? eventId,
            string? failureReason,
            bool? guestReported,
            int? httpStatus,
            string? method,
            global::System.DateTime? observedAt,
            string? outcome,
            string? parentActivityId,
            string? policyVerdict,
            string? producerId,
            int? producerSequence,
            string? protocol,
            string? responseOrigin,
            int? servicePort,
            string? source,
            global::System.Collections.Generic.IList<string>? sources,
            global::System.DateTime? startedAt,
            string? visibility)
        {
            this.ActivityId = activityId;
            this.ActivityVersion = activityVersion;
            this.AggregationCount = aggregationCount;
            this.AggregationUnit = aggregationUnit;
            this.AuthVerdict = authVerdict;
            this.ByteScope = byteScope;
            this.BytesReceived = bytesReceived;
            this.BytesSent = bytesSent;
            this.Decisions = decisions;
            this.DestinationHost = destinationHost;
            this.DestinationIp = destinationIp;
            this.DestinationPort = destinationPort;
            this.Direction = direction;
            this.DnsQueryType = dnsQueryType;
            this.DnsResponseCode = dnsResponseCode;
            this.EndedAt = endedAt;
            this.EventId = eventId;
            this.FailureReason = failureReason;
            this.GuestReported = guestReported;
            this.HttpStatus = httpStatus;
            this.Method = method;
            this.ObservedAt = observedAt;
            this.Outcome = outcome;
            this.ParentActivityId = parentActivityId;
            this.PolicyVerdict = policyVerdict;
            this.ProducerId = producerId;
            this.ProducerSequence = producerSequence;
            this.Protocol = protocol;
            this.ResponseOrigin = responseOrigin;
            this.ServicePort = servicePort;
            this.Source = source;
            this.Sources = sources;
            this.StartedAt = startedAt;
            this.Visibility = visibility;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxapiNetworkActivity" /> class.
        /// </summary>
        public SandboxapiNetworkActivity()
        {
        }

    }
}