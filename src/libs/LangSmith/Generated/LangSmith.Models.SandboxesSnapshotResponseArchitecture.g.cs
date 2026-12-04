
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Architecture is the CPU architecture the snapshot is built for, which sandboxes created from it run on. A snapshot<br/>
    /// captured from a sandbox takes that sandbox's. Absent on snapshots that predate recording it.
    /// </summary>
    public enum SandboxesSnapshotResponseArchitecture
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
    public static class SandboxesSnapshotResponseArchitectureExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SandboxesSnapshotResponseArchitecture value)
        {
            return value switch
            {
                SandboxesSnapshotResponseArchitecture.Amd64 => "amd64",
                SandboxesSnapshotResponseArchitecture.Arm64 => "arm64",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SandboxesSnapshotResponseArchitecture? ToEnum(string value)
        {
            return value switch
            {
                "amd64" => SandboxesSnapshotResponseArchitecture.Amd64,
                "arm64" => SandboxesSnapshotResponseArchitecture.Arm64,
                _ => null,
            };
        }
    }
}