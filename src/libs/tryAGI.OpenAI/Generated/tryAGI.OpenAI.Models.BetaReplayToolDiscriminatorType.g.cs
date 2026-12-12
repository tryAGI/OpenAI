
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaReplayToolDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        ApplyPatch,
        /// <summary>
        ///
        /// </summary>
        CodeInterpreter,
        /// <summary>
        ///
        /// </summary>
        Computer,
        /// <summary>
        ///
        /// </summary>
        ComputerUsePreview,
        /// <summary>
        ///
        /// </summary>
        Custom,
        /// <summary>
        ///
        /// </summary>
        FileSearch,
        /// <summary>
        ///
        /// </summary>
        Function,
        /// <summary>
        ///
        /// </summary>
        ImageGeneration,
        /// <summary>
        ///
        /// </summary>
        Mcp,
        /// <summary>
        ///
        /// </summary>
        Namespace,
        /// <summary>
        ///
        /// </summary>
        ProgrammaticToolCalling,
        /// <summary>
        ///
        /// </summary>
        Shell,
        /// <summary>
        ///
        /// </summary>
        ToolSearch,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaReplayToolDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaReplayToolDiscriminatorType value)
        {
            return value switch
            {
                BetaReplayToolDiscriminatorType.ApplyPatch => "apply_patch",
                BetaReplayToolDiscriminatorType.CodeInterpreter => "code_interpreter",
                BetaReplayToolDiscriminatorType.Computer => "computer",
                BetaReplayToolDiscriminatorType.ComputerUsePreview => "computer_use_preview",
                BetaReplayToolDiscriminatorType.Custom => "custom",
                BetaReplayToolDiscriminatorType.FileSearch => "file_search",
                BetaReplayToolDiscriminatorType.Function => "function",
                BetaReplayToolDiscriminatorType.ImageGeneration => "image_generation",
                BetaReplayToolDiscriminatorType.Mcp => "mcp",
                BetaReplayToolDiscriminatorType.Namespace => "namespace",
                BetaReplayToolDiscriminatorType.ProgrammaticToolCalling => "programmatic_tool_calling",
                BetaReplayToolDiscriminatorType.Shell => "shell",
                BetaReplayToolDiscriminatorType.ToolSearch => "tool_search",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaReplayToolDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "apply_patch" => BetaReplayToolDiscriminatorType.ApplyPatch,
                "code_interpreter" => BetaReplayToolDiscriminatorType.CodeInterpreter,
                "computer" => BetaReplayToolDiscriminatorType.Computer,
                "computer_use_preview" => BetaReplayToolDiscriminatorType.ComputerUsePreview,
                "custom" => BetaReplayToolDiscriminatorType.Custom,
                "file_search" => BetaReplayToolDiscriminatorType.FileSearch,
                "function" => BetaReplayToolDiscriminatorType.Function,
                "image_generation" => BetaReplayToolDiscriminatorType.ImageGeneration,
                "mcp" => BetaReplayToolDiscriminatorType.Mcp,
                "namespace" => BetaReplayToolDiscriminatorType.Namespace,
                "programmatic_tool_calling" => BetaReplayToolDiscriminatorType.ProgrammaticToolCalling,
                "shell" => BetaReplayToolDiscriminatorType.Shell,
                "tool_search" => BetaReplayToolDiscriminatorType.ToolSearch,
                _ => null,
            };
        }
    }
}