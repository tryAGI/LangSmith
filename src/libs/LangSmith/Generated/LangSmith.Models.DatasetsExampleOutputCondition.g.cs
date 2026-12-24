
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DatasetsExampleOutputCondition
    {
        /// <summary>
        /// `key` matches the key path. A condition with only `key` keeps examples that<br/>
        /// have a matching key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        public global::LangSmith.DatasetsExampleFilterKeyCondition? Key { get; set; }

        /// <summary>
        /// `value` matches the value text. `contains` keeps examples with a value that<br/>
        /// contains the text, under a matching key when `key` is given. `not_contains`<br/>
        /// keeps examples where no value contains the text; with `key`, the example<br/>
        /// must have a matching key and no value under it may contain the text, so<br/>
        /// `{"labels": ["sales", "support"]}` fails "labels does not contain support".
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        public global::LangSmith.DatasetsExampleFilterValueCondition? Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DatasetsExampleOutputCondition" /> class.
        /// </summary>
        /// <param name="key">
        /// `key` matches the key path. A condition with only `key` keeps examples that<br/>
        /// have a matching key.
        /// </param>
        /// <param name="value">
        /// `value` matches the value text. `contains` keeps examples with a value that<br/>
        /// contains the text, under a matching key when `key` is given. `not_contains`<br/>
        /// keeps examples where no value contains the text; with `key`, the example<br/>
        /// must have a matching key and no value under it may contain the text, so<br/>
        /// `{"labels": ["sales", "support"]}` fails "labels does not contain support".
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DatasetsExampleOutputCondition(
            global::LangSmith.DatasetsExampleFilterKeyCondition? key,
            global::LangSmith.DatasetsExampleFilterValueCondition? value)
        {
            this.Key = key;
            this.Value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DatasetsExampleOutputCondition" /> class.
        /// </summary>
        public DatasetsExampleOutputCondition()
        {
        }

    }
}