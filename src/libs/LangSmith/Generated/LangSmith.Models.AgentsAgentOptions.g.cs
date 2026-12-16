
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentsAgentOptions
    {
        /// <summary>
        /// Whether the agent records run inputs/outputs to its tracing project.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trace_inputs_outputs")]
        public bool? TraceInputsOutputs { get; set; }

        /// <summary>
        /// Default IANA timezone for runs that don't supply one (e.g. trigger-fired<br/>
        /// runs with no browser). Interactive runs inject the live timezone per-run<br/>
        /// and override this. Defaults to UTC on create when omitted.<br/>
        /// Example: America/New_York
        /// </summary>
        /// <example>America/New_York</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_timezone")]
        public string? UserTimezone { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsAgentOptions" /> class.
        /// </summary>
        /// <param name="traceInputsOutputs">
        /// Whether the agent records run inputs/outputs to its tracing project.
        /// </param>
        /// <param name="userTimezone">
        /// Default IANA timezone for runs that don't supply one (e.g. trigger-fired<br/>
        /// runs with no browser). Interactive runs inject the live timezone per-run<br/>
        /// and override this. Defaults to UTC on create when omitted.<br/>
        /// Example: America/New_York
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsAgentOptions(
            bool? traceInputsOutputs,
            string? userTimezone)
        {
            this.TraceInputsOutputs = traceInputsOutputs;
            this.UserTimezone = userTimezone;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsAgentOptions" /> class.
        /// </summary>
        public AgentsAgentOptions()
        {
        }

    }
}