
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ModelIdsResponsesEnum
    {
        /// <summary>
        ///
        /// </summary>
        ComputerUsePreview,
        /// <summary>
        ///
        /// </summary>
        ComputerUsePreview20250311,
        /// <summary>
        ///
        /// </summary>
        Gpt5Codex,
        /// <summary>
        ///
        /// </summary>
        Gpt5Pro,
        /// <summary>
        ///
        /// </summary>
        Gpt5Pro20251006,
        /// <summary>
        ///
        /// </summary>
        Gpt51CodexMax,
        /// <summary>
        ///
        /// </summary>
        Gpt55Pro,
        /// <summary>
        ///
        /// </summary>
        Gpt55Pro20260423,
        /// <summary>
        ///
        /// </summary>
        Gpt56Cyber,
        /// <summary>
        ///
        /// </summary>
        Gpt6AstraHealthcare,
        /// <summary>
        ///
        /// </summary>
        Gpt6Cyber,
        /// <summary>
        ///
        /// </summary>
        Gpt6LunaHealthcare,
        /// <summary>
        ///
        /// </summary>
        Gpt6Rosalind,
        /// <summary>
        ///
        /// </summary>
        Gpt61SolHealthcare,
        /// <summary>
        ///
        /// </summary>
        Gpt61TerraHealthcare,
        /// <summary>
        ///
        /// </summary>
        Gpt62AstraHealthcare,
        /// <summary>
        ///
        /// </summary>
        Gpt62AstraLaw,
        /// <summary>
        ///
        /// </summary>
        Gpt62SolHealthcare,
        /// <summary>
        ///
        /// </summary>
        Gpt63AstraHealthcare,
        /// <summary>
        ///
        /// </summary>
        GptDaybreakBlueLatest,
        /// <summary>
        ///
        /// </summary>
        GptDaybreakRedLatest,
        /// <summary>
        ///
        /// </summary>
        GptRosalindResearch,
        /// <summary>
        ///
        /// </summary>
        O1Pro,
        /// <summary>
        ///
        /// </summary>
        O1Pro20250319,
        /// <summary>
        ///
        /// </summary>
        O3DeepResearch,
        /// <summary>
        ///
        /// </summary>
        O3DeepResearch20250626,
        /// <summary>
        ///
        /// </summary>
        O3Pro,
        /// <summary>
        ///
        /// </summary>
        O3Pro20250610,
        /// <summary>
        ///
        /// </summary>
        O4MiniDeepResearch,
        /// <summary>
        ///
        /// </summary>
        O4MiniDeepResearch20250626,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ModelIdsResponsesEnumExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ModelIdsResponsesEnum value)
        {
            return value switch
            {
                ModelIdsResponsesEnum.ComputerUsePreview => "computer-use-preview",
                ModelIdsResponsesEnum.ComputerUsePreview20250311 => "computer-use-preview-2025-03-11",
                ModelIdsResponsesEnum.Gpt5Codex => "gpt-5-codex",
                ModelIdsResponsesEnum.Gpt5Pro => "gpt-5-pro",
                ModelIdsResponsesEnum.Gpt5Pro20251006 => "gpt-5-pro-2025-10-06",
                ModelIdsResponsesEnum.Gpt51CodexMax => "gpt-5.1-codex-max",
                ModelIdsResponsesEnum.Gpt55Pro => "gpt-5.5-pro",
                ModelIdsResponsesEnum.Gpt55Pro20260423 => "gpt-5.5-pro-2026-04-23",
                ModelIdsResponsesEnum.Gpt56Cyber => "gpt-5.6-cyber",
                ModelIdsResponsesEnum.Gpt6AstraHealthcare => "gpt-6-astra-healthcare",
                ModelIdsResponsesEnum.Gpt6Cyber => "gpt-6-cyber",
                ModelIdsResponsesEnum.Gpt6LunaHealthcare => "gpt-6-luna-healthcare",
                ModelIdsResponsesEnum.Gpt6Rosalind => "gpt-6-rosalind",
                ModelIdsResponsesEnum.Gpt61SolHealthcare => "gpt-6.1-sol-healthcare",
                ModelIdsResponsesEnum.Gpt61TerraHealthcare => "gpt-6.1-terra-healthcare",
                ModelIdsResponsesEnum.Gpt62AstraHealthcare => "gpt-6.2-astra-healthcare",
                ModelIdsResponsesEnum.Gpt62AstraLaw => "gpt-6.2-astra-law",
                ModelIdsResponsesEnum.Gpt62SolHealthcare => "gpt-6.2-sol-healthcare",
                ModelIdsResponsesEnum.Gpt63AstraHealthcare => "gpt-6.3-astra-healthcare",
                ModelIdsResponsesEnum.GptDaybreakBlueLatest => "gpt-daybreak-blue-latest",
                ModelIdsResponsesEnum.GptDaybreakRedLatest => "gpt-daybreak-red-latest",
                ModelIdsResponsesEnum.GptRosalindResearch => "gpt-rosalind-research",
                ModelIdsResponsesEnum.O1Pro => "o1-pro",
                ModelIdsResponsesEnum.O1Pro20250319 => "o1-pro-2025-03-19",
                ModelIdsResponsesEnum.O3DeepResearch => "o3-deep-research",
                ModelIdsResponsesEnum.O3DeepResearch20250626 => "o3-deep-research-2025-06-26",
                ModelIdsResponsesEnum.O3Pro => "o3-pro",
                ModelIdsResponsesEnum.O3Pro20250610 => "o3-pro-2025-06-10",
                ModelIdsResponsesEnum.O4MiniDeepResearch => "o4-mini-deep-research",
                ModelIdsResponsesEnum.O4MiniDeepResearch20250626 => "o4-mini-deep-research-2025-06-26",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ModelIdsResponsesEnum? ToEnum(string value)
        {
            return value switch
            {
                "computer-use-preview" => ModelIdsResponsesEnum.ComputerUsePreview,
                "computer-use-preview-2025-03-11" => ModelIdsResponsesEnum.ComputerUsePreview20250311,
                "gpt-5-codex" => ModelIdsResponsesEnum.Gpt5Codex,
                "gpt-5-pro" => ModelIdsResponsesEnum.Gpt5Pro,
                "gpt-5-pro-2025-10-06" => ModelIdsResponsesEnum.Gpt5Pro20251006,
                "gpt-5.1-codex-max" => ModelIdsResponsesEnum.Gpt51CodexMax,
                "gpt-5.5-pro" => ModelIdsResponsesEnum.Gpt55Pro,
                "gpt-5.5-pro-2026-04-23" => ModelIdsResponsesEnum.Gpt55Pro20260423,
                "gpt-5.6-cyber" => ModelIdsResponsesEnum.Gpt56Cyber,
                "gpt-6-astra-healthcare" => ModelIdsResponsesEnum.Gpt6AstraHealthcare,
                "gpt-6-cyber" => ModelIdsResponsesEnum.Gpt6Cyber,
                "gpt-6-luna-healthcare" => ModelIdsResponsesEnum.Gpt6LunaHealthcare,
                "gpt-6-rosalind" => ModelIdsResponsesEnum.Gpt6Rosalind,
                "gpt-6.1-sol-healthcare" => ModelIdsResponsesEnum.Gpt61SolHealthcare,
                "gpt-6.1-terra-healthcare" => ModelIdsResponsesEnum.Gpt61TerraHealthcare,
                "gpt-6.2-astra-healthcare" => ModelIdsResponsesEnum.Gpt62AstraHealthcare,
                "gpt-6.2-astra-law" => ModelIdsResponsesEnum.Gpt62AstraLaw,
                "gpt-6.2-sol-healthcare" => ModelIdsResponsesEnum.Gpt62SolHealthcare,
                "gpt-6.3-astra-healthcare" => ModelIdsResponsesEnum.Gpt63AstraHealthcare,
                "gpt-daybreak-blue-latest" => ModelIdsResponsesEnum.GptDaybreakBlueLatest,
                "gpt-daybreak-red-latest" => ModelIdsResponsesEnum.GptDaybreakRedLatest,
                "gpt-rosalind-research" => ModelIdsResponsesEnum.GptRosalindResearch,
                "o1-pro" => ModelIdsResponsesEnum.O1Pro,
                "o1-pro-2025-03-19" => ModelIdsResponsesEnum.O1Pro20250319,
                "o3-deep-research" => ModelIdsResponsesEnum.O3DeepResearch,
                "o3-deep-research-2025-06-26" => ModelIdsResponsesEnum.O3DeepResearch20250626,
                "o3-pro" => ModelIdsResponsesEnum.O3Pro,
                "o3-pro-2025-06-10" => ModelIdsResponsesEnum.O3Pro20250610,
                "o4-mini-deep-research" => ModelIdsResponsesEnum.O4MiniDeepResearch,
                "o4-mini-deep-research-2025-06-26" => ModelIdsResponsesEnum.O4MiniDeepResearch20250626,
                _ => null,
            };
        }
    }
}