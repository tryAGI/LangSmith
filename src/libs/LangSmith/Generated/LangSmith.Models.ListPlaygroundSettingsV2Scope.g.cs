
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum ListPlaygroundSettingsV2Scope
    {
        /// <summary>
        /// workspace for the current workspace's, organization for those shared with every workspace in the organization. Omit to list both.
        /// </summary>
        Organization,
        /// <summary>
        /// workspace for the current workspace's, organization for those shared with every workspace in the organization. Omit to list both.
        /// </summary>
        Workspace,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListPlaygroundSettingsV2ScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListPlaygroundSettingsV2Scope value)
        {
            return value switch
            {
                ListPlaygroundSettingsV2Scope.Organization => "organization",
                ListPlaygroundSettingsV2Scope.Workspace => "workspace",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListPlaygroundSettingsV2Scope? ToEnum(string value)
        {
            return value switch
            {
                "organization" => ListPlaygroundSettingsV2Scope.Organization,
                "workspace" => ListPlaygroundSettingsV2Scope.Workspace,
                _ => null,
            };
        }
    }
}