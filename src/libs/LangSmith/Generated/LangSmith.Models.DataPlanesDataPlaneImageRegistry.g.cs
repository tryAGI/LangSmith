
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DataPlanesDataPlaneImageRegistry
    {
        /// <summary>
        /// Location is the repository's location, such as us-central1.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("location")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Location { get; set; }

        /// <summary>
        /// RepositoryID is the repository's ID: 1 to 63 lowercase letters, digits or hyphens, starting with a letter and ending with a letter or digit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repository_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RepositoryId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesDataPlaneImageRegistry" /> class.
        /// </summary>
        /// <param name="location">
        /// Location is the repository's location, such as us-central1.
        /// </param>
        /// <param name="repositoryId">
        /// RepositoryID is the repository's ID: 1 to 63 lowercase letters, digits or hyphens, starting with a letter and ending with a letter or digit.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DataPlanesDataPlaneImageRegistry(
            string location,
            string repositoryId)
        {
            this.Location = location ?? throw new global::System.ArgumentNullException(nameof(location));
            this.RepositoryId = repositoryId ?? throw new global::System.ArgumentNullException(nameof(repositoryId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataPlanesDataPlaneImageRegistry" /> class.
        /// </summary>
        public DataPlanesDataPlaneImageRegistry()
        {
        }

    }
}