
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GatewayPoliciesSpendUsage
    {
        /// <summary>
        /// EndTime is when a custom window closes; set only for window "custom".
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_time")]
        public global::System.DateTime? EndTime { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("providers")]
        public global::System.Collections.Generic.IList<string>? Providers { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        public string? Scope { get; set; }

        /// <summary>
        /// SpendUSD is the spend recorded in this window.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spend_usd")]
        public double? SpendUsd { get; set; }

        /// <summary>
        /// StartTime is when a custom window opens; set only for window "custom".
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_time")]
        public global::System.DateTime? StartTime { get; set; }

        /// <summary>
        /// Window is the spend limit period.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("window")]
        public string? Window { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GatewayPoliciesSpendUsage" /> class.
        /// </summary>
        /// <param name="endTime">
        /// EndTime is when a custom window closes; set only for window "custom".
        /// </param>
        /// <param name="providers"></param>
        /// <param name="scope"></param>
        /// <param name="spendUsd">
        /// SpendUSD is the spend recorded in this window.
        /// </param>
        /// <param name="startTime">
        /// StartTime is when a custom window opens; set only for window "custom".
        /// </param>
        /// <param name="window">
        /// Window is the spend limit period.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GatewayPoliciesSpendUsage(
            global::System.DateTime? endTime,
            global::System.Collections.Generic.IList<string>? providers,
            string? scope,
            double? spendUsd,
            global::System.DateTime? startTime,
            string? window)
        {
            this.EndTime = endTime;
            this.Providers = providers;
            this.Scope = scope;
            this.SpendUsd = spendUsd;
            this.StartTime = startTime;
            this.Window = window;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GatewayPoliciesSpendUsage" /> class.
        /// </summary>
        public GatewayPoliciesSpendUsage()
        {
        }

    }
}