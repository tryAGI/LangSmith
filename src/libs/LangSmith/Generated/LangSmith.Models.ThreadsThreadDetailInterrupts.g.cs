
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Pending interrupts, keyed by interrupt ID (each ID maps to an array of<br/>
    /// Interrupt). Each Interrupt.value is agent-defined and polymorphic — branch on<br/>
    /// its shape: the built-in agents emit InterruptToolApproval or InterruptAuth<br/>
    /// (the latter may also arrive as an array), custom graphs may emit any JSON.<br/>
    /// Resume with a run carrying `command.resume`. See the Interrupts section of the<br/>
    /// API overview. Typed as an open object because the value shape is agent-defined.
    /// </summary>
    public sealed partial class ThreadsThreadDetailInterrupts
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}