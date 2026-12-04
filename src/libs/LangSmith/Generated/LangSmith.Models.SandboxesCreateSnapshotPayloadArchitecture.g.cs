
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Architecture is the CPU architecture to build the snapshot for: amd64 (x86-64) or arm64. The image must have a<br/>
    /// build for it, and sandboxes created from the snapshot run on it. Omitted, the snapshot is built for the deployment's<br/>
    /// default architecture. A deployment with no hosts of the architecture rejects the request.
    /// </summary>
    public enum SandboxesCreateSnapshotPayloadArchitecture
    {
        /// <summary>
        /// amd64 (x86-64) or arm64. The image must have a
        /// </summary>
        Amd64,
        /// <summary>
        /// amd64 (x86-64) or arm64. The image must have a
        /// </summary>
        Arm64,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SandboxesCreateSnapshotPayloadArchitectureExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SandboxesCreateSnapshotPayloadArchitecture value)
        {
            return value switch
            {
                SandboxesCreateSnapshotPayloadArchitecture.Amd64 => "amd64",
                SandboxesCreateSnapshotPayloadArchitecture.Arm64 => "arm64",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SandboxesCreateSnapshotPayloadArchitecture? ToEnum(string value)
        {
            return value switch
            {
                "amd64" => SandboxesCreateSnapshotPayloadArchitecture.Amd64,
                "arm64" => SandboxesCreateSnapshotPayloadArchitecture.Arm64,
                _ => null,
            };
        }
    }
}