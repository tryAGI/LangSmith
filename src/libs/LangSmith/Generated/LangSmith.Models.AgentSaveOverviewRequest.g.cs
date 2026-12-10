
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentSaveOverviewRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        public string? Content { get; set; }

        /// <summary>
        /// Commit the content was based on. When set and no longer the latest, the save fails with 409.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parent_commit")]
        public string? ParentCommit { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSaveOverviewRequest" /> class.
        /// </summary>
        /// <param name="content"></param>
        /// <param name="parentCommit">
        /// Commit the content was based on. When set and no longer the latest, the save fails with 409.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentSaveOverviewRequest(
            string? content,
            string? parentCommit)
        {
            this.Content = content;
            this.ParentCommit = parentCommit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSaveOverviewRequest" /> class.
        /// </summary>
        public AgentSaveOverviewRequest()
        {
        }

    }
}