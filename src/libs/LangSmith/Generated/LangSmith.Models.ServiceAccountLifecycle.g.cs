
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// What deleting the account's last key does.<br/>
    /// key_managed: the account is deleted with its key.<br/>
    /// independent: the account is kept until it is deleted itself.
    /// </summary>
    public enum ServiceAccountLifecycle
    {
        /// <summary>
        ///
        /// </summary>
        Independent,
        /// <summary>
        ///
        /// </summary>
        KeyManaged,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ServiceAccountLifecycleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ServiceAccountLifecycle value)
        {
            return value switch
            {
                ServiceAccountLifecycle.Independent => "INDEPENDENT",
                ServiceAccountLifecycle.KeyManaged => "KEY_MANAGED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ServiceAccountLifecycle? ToEnum(string value)
        {
            return value switch
            {
                "INDEPENDENT" => ServiceAccountLifecycle.Independent,
                "KEY_MANAGED" => ServiceAccountLifecycle.KeyManaged,
                _ => null,
            };
        }
    }
}