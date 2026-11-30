
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// The app's bundle: file contents keyed by relative path. Only create, get<br/>
    /// and update return it, and the v2 get returns it only when include_files is<br/>
    /// true.
    /// </summary>
    public sealed partial class CustomappsCustomAppFiles
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}