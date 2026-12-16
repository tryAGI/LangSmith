
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ThreadsCreateThreadOptions
    {
        /// <summary>
        /// ShouldProvisionSandbox overrides whether to provision a sandbox. When omitted,<br/>
        /// provisioning follows the assistant configuration.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("should_provision_sandbox")]
        public bool? ShouldProvisionSandbox { get; set; }

        /// <summary>
        /// TestRun marks the thread as a test run; filtered out of usage and analytics.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("test_run")]
        public bool? TestRun { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ThreadsCreateThreadOptions" /> class.
        /// </summary>
        /// <param name="shouldProvisionSandbox">
        /// ShouldProvisionSandbox overrides whether to provision a sandbox. When omitted,<br/>
        /// provisioning follows the assistant configuration.
        /// </param>
        /// <param name="testRun">
        /// TestRun marks the thread as a test run; filtered out of usage and analytics.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ThreadsCreateThreadOptions(
            bool? shouldProvisionSandbox,
            bool? testRun)
        {
            this.ShouldProvisionSandbox = shouldProvisionSandbox;
            this.TestRun = testRun;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ThreadsCreateThreadOptions" /> class.
        /// </summary>
        public ThreadsCreateThreadOptions()
        {
        }

    }
}