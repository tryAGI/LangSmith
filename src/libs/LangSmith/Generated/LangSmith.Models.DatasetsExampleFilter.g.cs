
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DatasetsExampleFilter
    {
        /// <summary>
        /// `outputs` lists 1 to 20 conditions on the example's reference outputs. An<br/>
        /// example is kept only when it matches all of them.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outputs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::LangSmith.DatasetsExampleOutputCondition> Outputs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DatasetsExampleFilter" /> class.
        /// </summary>
        /// <param name="outputs">
        /// `outputs` lists 1 to 20 conditions on the example's reference outputs. An<br/>
        /// example is kept only when it matches all of them.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DatasetsExampleFilter(
            global::System.Collections.Generic.IList<global::LangSmith.DatasetsExampleOutputCondition> outputs)
        {
            this.Outputs = outputs ?? throw new global::System.ArgumentNullException(nameof(outputs));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DatasetsExampleFilter" /> class.
        /// </summary>
        public DatasetsExampleFilter()
        {
        }

    }
}