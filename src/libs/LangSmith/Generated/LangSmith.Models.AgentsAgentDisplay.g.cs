
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentsAgentDisplay
    {
        /// <summary>
        /// Example: Rocket02
        /// </summary>
        /// <example>Rocket02</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("icon")]
        public string? Icon { get; set; }

        /// <summary>
        /// Example: blue
        /// </summary>
        /// <example>blue</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("icon_color")]
        public string? IconColor { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsAgentDisplay" /> class.
        /// </summary>
        /// <param name="icon">
        /// Example: Rocket02
        /// </param>
        /// <param name="iconColor">
        /// Example: blue
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentsAgentDisplay(
            string? icon,
            string? iconColor)
        {
            this.Icon = icon;
            this.IconColor = iconColor;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentsAgentDisplay" /> class.
        /// </summary>
        public AgentsAgentDisplay()
        {
        }

    }
}