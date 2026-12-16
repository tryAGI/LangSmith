
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Current thread state. For chat agents this holds `messages`; the agent's<br/>
    /// latest reply is the last entry. Shape mirrors RunOutput.
    /// </summary>
    public sealed partial class ThreadsThreadDetailValues
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}