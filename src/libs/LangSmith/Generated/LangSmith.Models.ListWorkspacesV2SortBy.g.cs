
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Default Value: display_name
    /// </summary>
    public enum ListWorkspacesV2SortBy
    {
        /// <summary>
        ///
        /// </summary>
        CreatedAt,
        /// <summary>
        ///
        /// </summary>
        DisplayName,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListWorkspacesV2SortByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListWorkspacesV2SortBy value)
        {
            return value switch
            {
                ListWorkspacesV2SortBy.CreatedAt => "created_at",
                ListWorkspacesV2SortBy.DisplayName => "display_name",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListWorkspacesV2SortBy? ToEnum(string value)
        {
            return value switch
            {
                "created_at" => ListWorkspacesV2SortBy.CreatedAt,
                "display_name" => ListWorkspacesV2SortBy.DisplayName,
                _ => null,
            };
        }
    }
}