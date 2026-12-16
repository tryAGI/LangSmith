
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Kind of repo: prompt (the default), file, agent or skill.<br/>
    /// Default Value: prompt
    /// </summary>
    public enum CreateRepoRequestRepoType
    {
        /// <summary>
        /// prompt (the default), file, agent or skill.
        /// </summary>
        Agent,
        /// <summary>
        /// prompt (the default), file, agent or skill.
        /// </summary>
        File,
        /// <summary>
        /// prompt (the default), file, agent or skill.
        /// </summary>
        Prompt,
        /// <summary>
        /// prompt (the default), file, agent or skill.
        /// </summary>
        Skill,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateRepoRequestRepoTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateRepoRequestRepoType value)
        {
            return value switch
            {
                CreateRepoRequestRepoType.Agent => "agent",
                CreateRepoRequestRepoType.File => "file",
                CreateRepoRequestRepoType.Prompt => "prompt",
                CreateRepoRequestRepoType.Skill => "skill",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateRepoRequestRepoType? ToEnum(string value)
        {
            return value switch
            {
                "agent" => CreateRepoRequestRepoType.Agent,
                "file" => CreateRepoRequestRepoType.File,
                "prompt" => CreateRepoRequestRepoType.Prompt,
                "skill" => CreateRepoRequestRepoType.Skill,
                _ => null,
            };
        }
    }
}