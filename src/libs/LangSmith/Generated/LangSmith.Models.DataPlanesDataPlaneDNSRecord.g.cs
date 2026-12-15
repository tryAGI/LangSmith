
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DataPlanesDataPlaneDNSRecord
    {
        /// <summary>
        /// Name is the record's fully qualified name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Type is the record type: A or CNAME.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.DataPlanesDataPlaneDNSRecordTypeJsonConverter))]
        public global::LangSmith.DataPlanesDataPlaneDNSRecordType? Type { get; set; }

        /// <summary>
        /// Value is the IP address of an A record, or the target of a CNAME record.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        public string? Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesDataPlaneDNSRecord" /> class.
        /// </summary>
        /// <param name="name">
        /// Name is the record's fully qualified name.
        /// </param>
        /// <param name="type">
        /// Type is the record type: A or CNAME.
        /// </param>
        /// <param name="value">
        /// Value is the IP address of an A record, or the target of a CNAME record.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DataPlanesDataPlaneDNSRecord(
            string? name,
            global::LangSmith.DataPlanesDataPlaneDNSRecordType? type,
            string? value)
        {
            this.Name = name;
            this.Type = type;
            this.Value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesDataPlaneDNSRecord" /> class.
        /// </summary>
        public DataPlanesDataPlaneDNSRecord()
        {
        }

    }
}