
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DatasetsExampleFilterKeyCondition
    {
        /// <summary>
        /// `operator` is how the key path is compared with `value`: `eq` is the same<br/>
        /// path, `neq` a different path, `contains` and `not_contains` test whether the<br/>
        /// path contains `value`, and `in` is any of the paths in `value`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("operator")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.DatasetsExampleFilterKeyOperatorJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.DatasetsExampleFilterKeyOperator Operator { get; set; }

        /// <summary>
        /// `value` is a key path of 1 to 256 characters, such as `shouldDelegate` or<br/>
        /// `answer.text`. For `in`, it is an array of 1 to 100 key paths.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DatasetsExampleFilterKeyCondition" /> class.
        /// </summary>
        /// <param name="operator">
        /// `operator` is how the key path is compared with `value`: `eq` is the same<br/>
        /// path, `neq` a different path, `contains` and `not_contains` test whether the<br/>
        /// path contains `value`, and `in` is any of the paths in `value`.
        /// </param>
        /// <param name="value">
        /// `value` is a key path of 1 to 256 characters, such as `shouldDelegate` or<br/>
        /// `answer.text`. For `in`, it is an array of 1 to 100 key paths.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DatasetsExampleFilterKeyCondition(
            global::LangSmith.DatasetsExampleFilterKeyOperator @operator,
            object value)
        {
            this.Operator = @operator;
            this.Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DatasetsExampleFilterKeyCondition" /> class.
        /// </summary>
        public DatasetsExampleFilterKeyCondition()
        {
        }

    }
}