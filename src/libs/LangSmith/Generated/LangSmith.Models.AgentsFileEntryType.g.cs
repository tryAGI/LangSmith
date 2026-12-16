
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Entry kind. `file` (default) carries inline `content`; `skill` links a<br/>
    /// shared workspace skill repo via `repo_handle`.<br/>
    /// Example: file
    /// </summary>
    public enum AgentsFileEntryType
    {
        /// <summary>
        ///
        /// </summary>
        File,
        /// <summary>
        ///
        /// </summary>
        Skill,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsFileEntryTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsFileEntryType value)
        {
            return value switch
            {
                AgentsFileEntryType.File => "file",
                AgentsFileEntryType.Skill => "skill",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsFileEntryType? ToEnum(string value)
        {
            return value switch
            {
                "file" => AgentsFileEntryType.File,
                "skill" => AgentsFileEntryType.Skill,
                _ => null,
            };
        }
    }
}