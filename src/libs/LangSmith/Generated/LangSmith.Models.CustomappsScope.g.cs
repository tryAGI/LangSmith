
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum CustomappsScope
    {
        /// <summary>
        ///
        /// </summary>
        ScopeOrganization,
        /// <summary>
        ///
        /// </summary>
        ScopeWorkspace,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CustomappsScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CustomappsScope value)
        {
            return value switch
            {
                CustomappsScope.ScopeOrganization => "organization",
                CustomappsScope.ScopeWorkspace => "workspace",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CustomappsScope? ToEnum(string value)
        {
            return value switch
            {
                "organization" => CustomappsScope.ScopeOrganization,
                "workspace" => CustomappsScope.ScopeWorkspace,
                _ => null,
            };
        }
    }
}