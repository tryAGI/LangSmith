
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum AuthzInternalAbacAttributeName
    {
        /// <summary>
        ///
        /// </summary>
        AbacAttributeNameResourceTagKey,
        /// <summary>
        ///
        /// </summary>
        AbacAttributeNameRootRunLSUserID,
        /// <summary>
        ///
        /// </summary>
        AbacAttributeNameRootRunMetadata,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AuthzInternalAbacAttributeNameExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AuthzInternalAbacAttributeName value)
        {
            return value switch
            {
                AuthzInternalAbacAttributeName.AbacAttributeNameResourceTagKey => "resource_tag_key",
                AuthzInternalAbacAttributeName.AbacAttributeNameRootRunLSUserID => "root_run_ls_user_id",
                AuthzInternalAbacAttributeName.AbacAttributeNameRootRunMetadata => "root_run_metadata",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AuthzInternalAbacAttributeName? ToEnum(string value)
        {
            return value switch
            {
                "resource_tag_key" => AuthzInternalAbacAttributeName.AbacAttributeNameResourceTagKey,
                "root_run_ls_user_id" => AuthzInternalAbacAttributeName.AbacAttributeNameRootRunLSUserID,
                "root_run_metadata" => AuthzInternalAbacAttributeName.AbacAttributeNameRootRunMetadata,
                _ => null,
            };
        }
    }
}