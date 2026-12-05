
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum OrganizationCostQuantityUnitEnum
    {
        /// <summary>
        ///
        /// </summary>
        x1000Tokens,
        /// <summary>
        ///
        /// </summary>
        Characters,
        /// <summary>
        ///
        /// </summary>
        DurationHours,
        /// <summary>
        ///
        /// </summary>
        DurationMinutes,
        /// <summary>
        ///
        /// </summary>
        DurationSeconds,
        /// <summary>
        ///
        /// </summary>
        GibibyteHours,
        /// <summary>
        ///
        /// </summary>
        Images,
        /// <summary>
        ///
        /// </summary>
        Tokens,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OrganizationCostQuantityUnitEnumExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OrganizationCostQuantityUnitEnum value)
        {
            return value switch
            {
                OrganizationCostQuantityUnitEnum.x1000Tokens => "1000_tokens",
                OrganizationCostQuantityUnitEnum.Characters => "characters",
                OrganizationCostQuantityUnitEnum.DurationHours => "duration_hours",
                OrganizationCostQuantityUnitEnum.DurationMinutes => "duration_minutes",
                OrganizationCostQuantityUnitEnum.DurationSeconds => "duration_seconds",
                OrganizationCostQuantityUnitEnum.GibibyteHours => "gibibyte_hours",
                OrganizationCostQuantityUnitEnum.Images => "images",
                OrganizationCostQuantityUnitEnum.Tokens => "tokens",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OrganizationCostQuantityUnitEnum? ToEnum(string value)
        {
            return value switch
            {
                "1000_tokens" => OrganizationCostQuantityUnitEnum.x1000Tokens,
                "characters" => OrganizationCostQuantityUnitEnum.Characters,
                "duration_hours" => OrganizationCostQuantityUnitEnum.DurationHours,
                "duration_minutes" => OrganizationCostQuantityUnitEnum.DurationMinutes,
                "duration_seconds" => OrganizationCostQuantityUnitEnum.DurationSeconds,
                "gibibyte_hours" => OrganizationCostQuantityUnitEnum.GibibyteHours,
                "images" => OrganizationCostQuantityUnitEnum.Images,
                "tokens" => OrganizationCostQuantityUnitEnum.Tokens,
                _ => null,
            };
        }
    }
}