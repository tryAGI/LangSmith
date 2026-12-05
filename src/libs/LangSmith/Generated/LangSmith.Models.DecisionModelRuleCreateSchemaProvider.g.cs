
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// typesafe for Jev and SemIf, typesafe_compatible for a TypeSafe-compatible endpoint, openai_decisions, or azure_openai_decisions for the Decisions API on an Azure OpenAI resource.<br/>
    /// Default Value: typesafe
    /// </summary>
    public enum DecisionModelRuleCreateSchemaProvider
    {
        /// <summary>
        ///
        /// </summary>
        AzureOpenaiDecisions,
        /// <summary>
        ///
        /// </summary>
        OpenaiDecisions,
        /// <summary>
        ///
        /// </summary>
        Typesafe,
        /// <summary>
        ///
        /// </summary>
        TypesafeCompatible,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionModelRuleCreateSchemaProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionModelRuleCreateSchemaProvider value)
        {
            return value switch
            {
                DecisionModelRuleCreateSchemaProvider.AzureOpenaiDecisions => "azure_openai_decisions",
                DecisionModelRuleCreateSchemaProvider.OpenaiDecisions => "openai_decisions",
                DecisionModelRuleCreateSchemaProvider.Typesafe => "typesafe",
                DecisionModelRuleCreateSchemaProvider.TypesafeCompatible => "typesafe_compatible",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionModelRuleCreateSchemaProvider? ToEnum(string value)
        {
            return value switch
            {
                "azure_openai_decisions" => DecisionModelRuleCreateSchemaProvider.AzureOpenaiDecisions,
                "openai_decisions" => DecisionModelRuleCreateSchemaProvider.OpenaiDecisions,
                "typesafe" => DecisionModelRuleCreateSchemaProvider.Typesafe,
                "typesafe_compatible" => DecisionModelRuleCreateSchemaProvider.TypesafeCompatible,
                _ => null,
            };
        }
    }
}