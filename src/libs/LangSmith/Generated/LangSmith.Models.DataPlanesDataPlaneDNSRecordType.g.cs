
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Type is the record type: A or CNAME.
    /// </summary>
    public enum DataPlanesDataPlaneDNSRecordType
    {
        /// <summary>
        /// A or CNAME.
        /// </summary>
        A,
        /// <summary>
        /// A or CNAME.
        /// </summary>
        Cname,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DataPlanesDataPlaneDNSRecordTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DataPlanesDataPlaneDNSRecordType value)
        {
            return value switch
            {
                DataPlanesDataPlaneDNSRecordType.A => "A",
                DataPlanesDataPlaneDNSRecordType.Cname => "CNAME",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DataPlanesDataPlaneDNSRecordType? ToEnum(string value)
        {
            return value switch
            {
                "A" => DataPlanesDataPlaneDNSRecordType.A,
                "CNAME" => DataPlanesDataPlaneDNSRecordType.Cname,
                _ => null,
            };
        }
    }
}