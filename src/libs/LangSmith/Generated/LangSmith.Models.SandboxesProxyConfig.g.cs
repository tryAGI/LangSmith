
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxesProxyConfig
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("access_control")]
        public global::LangSmith.SandboxesAccessControl? AccessControl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("callbacks")]
        public global::System.Collections.Generic.IList<global::LangSmith.SandboxesCallback>? Callbacks { get; set; }

        /// <summary>
        /// Description says what this configuration as a whole lets the sandbox reach, complementing the per-rule descriptions. At most 1024 characters.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("no_proxy")]
        public global::System.Collections.Generic.IList<string>? NoProxy { get; set; }

        /// <summary>
        /// Outbound is the sandbox's outbound handler: an endpoint the proxy asks what to do with HTTP(S) egress that no access list, rule or callback has decided. The handler answers tunnel, forward, inspect, respond or deny; it is never asked about LangSmith or the platform's own hosts.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outbound")]
        public global::LangSmith.SandboxesProxyOutbound? Outbound { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rules")]
        public global::System.Collections.Generic.IList<global::LangSmith.SandboxesProxyRule>? Rules { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesProxyConfig" /> class.
        /// </summary>
        /// <param name="accessControl"></param>
        /// <param name="callbacks"></param>
        /// <param name="description">
        /// Description says what this configuration as a whole lets the sandbox reach, complementing the per-rule descriptions. At most 1024 characters.
        /// </param>
        /// <param name="noProxy"></param>
        /// <param name="outbound">
        /// Outbound is the sandbox's outbound handler: an endpoint the proxy asks what to do with HTTP(S) egress that no access list, rule or callback has decided. The handler answers tunnel, forward, inspect, respond or deny; it is never asked about LangSmith or the platform's own hosts.
        /// </param>
        /// <param name="rules"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxesProxyConfig(
            global::LangSmith.SandboxesAccessControl? accessControl,
            global::System.Collections.Generic.IList<global::LangSmith.SandboxesCallback>? callbacks,
            string? description,
            global::System.Collections.Generic.IList<string>? noProxy,
            global::LangSmith.SandboxesProxyOutbound? outbound,
            global::System.Collections.Generic.IList<global::LangSmith.SandboxesProxyRule>? rules)
        {
            this.AccessControl = accessControl;
            this.Callbacks = callbacks;
            this.Description = description;
            this.NoProxy = noProxy;
            this.Outbound = outbound;
            this.Rules = rules;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxesProxyConfig" /> class.
        /// </summary>
        public SandboxesProxyConfig()
        {
        }

    }
}