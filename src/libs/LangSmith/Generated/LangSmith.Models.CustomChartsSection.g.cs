
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomChartsSection
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Title { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("index")]
        public int? Index { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LangSmith.JsonConverters.AnyOfJsonConverter<global::System.Guid?, string>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LangSmith.AnyOf<global::System.Guid?, string> Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_id")]
        public global::System.Guid? SessionId { get; set; }

        /// <summary>
        /// Display name of the dashboard creator, when visible.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by")]
        public string? CreatedBy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("charts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::LangSmith.ChartsItem> Charts { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sub_sections")]
        public global::System.Collections.Generic.IList<global::LangSmith.SingleCustomChartSubSectionResponse>? SubSections { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("layout")]
        public global::LangSmith.DashboardLayoutOutput? Layout { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomChartsSection" /> class.
        /// </summary>
        /// <param name="title"></param>
        /// <param name="id"></param>
        /// <param name="charts"></param>
        /// <param name="description"></param>
        /// <param name="index"></param>
        /// <param name="sessionId"></param>
        /// <param name="createdBy">
        /// Display name of the dashboard creator, when visible.
        /// </param>
        /// <param name="subSections"></param>
        /// <param name="layout"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomChartsSection(
            string title,
            global::LangSmith.AnyOf<global::System.Guid?, string> id,
            global::System.Collections.Generic.IList<global::LangSmith.ChartsItem> charts,
            string? description,
            int? index,
            global::System.Guid? sessionId,
            string? createdBy,
            global::System.Collections.Generic.IList<global::LangSmith.SingleCustomChartSubSectionResponse>? subSections,
            global::LangSmith.DashboardLayoutOutput? layout)
        {
            this.Title = title ?? throw new global::System.ArgumentNullException(nameof(title));
            this.Description = description;
            this.Index = index;
            this.Id = id;
            this.SessionId = sessionId;
            this.CreatedBy = createdBy;
            this.Charts = charts ?? throw new global::System.ArgumentNullException(nameof(charts));
            this.SubSections = subSections;
            this.Layout = layout;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomChartsSection" /> class.
        /// </summary>
        public CustomChartsSection()
        {
        }

    }
}