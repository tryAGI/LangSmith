
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum DatasetsExampleFilterKeyOperator
    {
        /// <summary>
        ///
        /// </summary>
        ExampleFilterKeyOperatorContains,
        /// <summary>
        ///
        /// </summary>
        ExampleFilterKeyOperatorEq,
        /// <summary>
        ///
        /// </summary>
        ExampleFilterKeyOperatorIn,
        /// <summary>
        ///
        /// </summary>
        ExampleFilterKeyOperatorNeq,
        /// <summary>
        ///
        /// </summary>
        ExampleFilterKeyOperatorNotContains,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DatasetsExampleFilterKeyOperatorExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DatasetsExampleFilterKeyOperator value)
        {
            return value switch
            {
                DatasetsExampleFilterKeyOperator.ExampleFilterKeyOperatorContains => "contains",
                DatasetsExampleFilterKeyOperator.ExampleFilterKeyOperatorEq => "eq",
                DatasetsExampleFilterKeyOperator.ExampleFilterKeyOperatorIn => "in",
                DatasetsExampleFilterKeyOperator.ExampleFilterKeyOperatorNeq => "neq",
                DatasetsExampleFilterKeyOperator.ExampleFilterKeyOperatorNotContains => "not_contains",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DatasetsExampleFilterKeyOperator? ToEnum(string value)
        {
            return value switch
            {
                "contains" => DatasetsExampleFilterKeyOperator.ExampleFilterKeyOperatorContains,
                "eq" => DatasetsExampleFilterKeyOperator.ExampleFilterKeyOperatorEq,
                "in" => DatasetsExampleFilterKeyOperator.ExampleFilterKeyOperatorIn,
                "neq" => DatasetsExampleFilterKeyOperator.ExampleFilterKeyOperatorNeq,
                "not_contains" => DatasetsExampleFilterKeyOperator.ExampleFilterKeyOperatorNotContains,
                _ => null,
            };
        }
    }
}