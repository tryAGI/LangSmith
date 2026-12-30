
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Headers are optional static HTTP headers sent on the webhook request.<br/>
    /// Reserved headers (Content-Type, Host, Content-Length, Transfer-Encoding,<br/>
    /// and X-LangSmith-Signature-JWT) are rejected.
    /// </summary>
    public sealed partial class SandboxesCommandExitWebhookHeaders
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}