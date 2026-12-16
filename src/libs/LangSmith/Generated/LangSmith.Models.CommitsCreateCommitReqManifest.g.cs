
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Manifest is the serialized prompt object (LangChain JSON) to store as the new commit. A manifest identical to the latest commit is rejected with 409.
    /// </summary>
    public sealed partial class CommitsCreateCommitReqManifest
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}