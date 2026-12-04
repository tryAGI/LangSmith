
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Architecture is the CPU architecture the sandbox runs on, that of the snapshot it was created from. Absent when that<br/>
    /// snapshot predates recording its architecture or no longer exists.
    /// </summary>
    public enum SandboxesSandboxResponseArchitecture
    {
        /// <summary>
        ///
        /// </summary>
        Amd64,
        /// <summary>
        ///
        /// </summary>
        Arm64,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SandboxesSandboxResponseArchitectureExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SandboxesSandboxResponseArchitecture value)
        {
            return value switch
            {
                SandboxesSandboxResponseArchitecture.Amd64 => "amd64",
                SandboxesSandboxResponseArchitecture.Arm64 => "arm64",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SandboxesSandboxResponseArchitecture? ToEnum(string value)
        {
            return value switch
            {
                "amd64" => SandboxesSandboxResponseArchitecture.Amd64,
                "arm64" => SandboxesSandboxResponseArchitecture.Arm64,
                _ => null,
            };
        }
    }
}