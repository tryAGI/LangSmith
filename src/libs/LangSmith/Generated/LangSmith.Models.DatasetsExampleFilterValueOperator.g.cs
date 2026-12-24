
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum DatasetsExampleFilterValueOperator
    {
        /// <summary>
        ///
        /// </summary>
        ExampleFilterValueOperatorContains,
        /// <summary>
        ///
        /// </summary>
        ExampleFilterValueOperatorNotContains,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DatasetsExampleFilterValueOperatorExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DatasetsExampleFilterValueOperator value)
        {
            return value switch
            {
                DatasetsExampleFilterValueOperator.ExampleFilterValueOperatorContains => "contains",
                DatasetsExampleFilterValueOperator.ExampleFilterValueOperatorNotContains => "not_contains",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DatasetsExampleFilterValueOperator? ToEnum(string value)
        {
            return value switch
            {
                "contains" => DatasetsExampleFilterValueOperator.ExampleFilterValueOperatorContains,
                "not_contains" => DatasetsExampleFilterValueOperator.ExampleFilterValueOperatorNotContains,
                _ => null,
            };
        }
    }
}