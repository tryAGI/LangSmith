
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Metadata is an optional JSON object echoed back in the webhook payload<br/>
    /// for caller correlation (at most 4 KiB JSON-encoded).
    /// </summary>
    public sealed partial class SandboxesCommandExitWebhookMetadata
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}