
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Default Value: asc
    /// </summary>
    public enum ListWorkspacesV2SortOrder
    {
        /// <summary>
        ///
        /// </summary>
        Asc,
        /// <summary>
        ///
        /// </summary>
        Desc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListWorkspacesV2SortOrderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListWorkspacesV2SortOrder value)
        {
            return value switch
            {
                ListWorkspacesV2SortOrder.Asc => "asc",
                ListWorkspacesV2SortOrder.Desc => "desc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListWorkspacesV2SortOrder? ToEnum(string value)
        {
            return value switch
            {
                "asc" => ListWorkspacesV2SortOrder.Asc,
                "desc" => ListWorkspacesV2SortOrder.Desc,
                _ => null,
            };
        }
    }
}