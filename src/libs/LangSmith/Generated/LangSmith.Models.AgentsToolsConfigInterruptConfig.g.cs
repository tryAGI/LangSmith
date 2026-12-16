
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Per-tool interrupt rules keyed by tool name. Each value is `true` (require<br/>
    /// approval before the tool runs) / `false` (run automatically), or an object<br/>
    /// with `allowed_decisions` (subset of approve/edit/reject/respond),<br/>
    /// `description`, and `args_schema`. `{}` = no interrupts.
    /// </summary>
    public sealed partial class AgentsToolsConfigInterruptConfig
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}