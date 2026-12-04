
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Architecture is the CPU architecture to run the sandbox on: amd64 (x86-64) or arm64. With no snapshot named, or a<br/>
    /// system/ snapshot, the sandbox boots that architecture's build of it; any other snapshot must be built for it.<br/>
    /// Omitted, the sandbox runs on the architecture of its snapshot, or the deployment's default for a system snapshot.<br/>
    /// A deployment with no hosts of the architecture rejects the request.
    /// </summary>
    public enum SandboxesCreateSandboxPayloadArchitecture
    {
        /// <summary>
        /// amd64 (x86-64) or arm64. With no snapshot named, or a
        /// </summary>
        Amd64,
        /// <summary>
        /// amd64 (x86-64) or arm64. With no snapshot named, or a
        /// </summary>
        Arm64,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SandboxesCreateSandboxPayloadArchitectureExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SandboxesCreateSandboxPayloadArchitecture value)
        {
            return value switch
            {
                SandboxesCreateSandboxPayloadArchitecture.Amd64 => "amd64",
                SandboxesCreateSandboxPayloadArchitecture.Arm64 => "arm64",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SandboxesCreateSandboxPayloadArchitecture? ToEnum(string value)
        {
            return value switch
            {
                "amd64" => SandboxesCreateSandboxPayloadArchitecture.Amd64,
                "arm64" => SandboxesCreateSandboxPayloadArchitecture.Arm64,
                _ => null,
            };
        }
    }
}