
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DatasetsExampleFilterValueCondition
    {
        /// <summary>
        /// `operator` is `contains` or `not_contains`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("operator")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.DatasetsExampleFilterValueOperatorJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.DatasetsExampleFilterValueOperator Operator { get; set; }

        /// <summary>
        /// `value` is the text to look for, 1 to 512 characters. A string value is<br/>
        /// searched without its quotes; other values are searched as JSON, such as<br/>
        /// `true` or `42`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DatasetsExampleFilterValueCondition" /> class.
        /// </summary>
        /// <param name="operator">
        /// `operator` is `contains` or `not_contains`.
        /// </param>
        /// <param name="value">
        /// `value` is the text to look for, 1 to 512 characters. A string value is<br/>
        /// searched without its quotes; other values are searched as JSON, such as<br/>
        /// `true` or `42`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DatasetsExampleFilterValueCondition(
            global::LangSmith.DatasetsExampleFilterValueOperator @operator,
            string value)
        {
            this.Operator = @operator;
            this.Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DatasetsExampleFilterValueCondition" /> class.
        /// </summary>
        public DatasetsExampleFilterValueCondition()
        {
        }

    }
}