
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaResponseContextToolDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        ApplyPatch,
        /// <summary>
        ///
        /// </summary>
        Clock,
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
    public static class BetaResponseContextToolDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaResponseContextToolDiscriminatorType value)
        {
            return value switch
            {
                BetaResponseContextToolDiscriminatorType.ApplyPatch => "apply_patch",
                BetaResponseContextToolDiscriminatorType.Clock => "clock",
                BetaResponseContextToolDiscriminatorType.CodeInterpreter => "code_interpreter",
                BetaResponseContextToolDiscriminatorType.Computer => "computer",
                BetaResponseContextToolDiscriminatorType.ComputerUsePreview => "computer_use_preview",
                BetaResponseContextToolDiscriminatorType.Custom => "custom",
                BetaResponseContextToolDiscriminatorType.FileSearch => "file_search",
                BetaResponseContextToolDiscriminatorType.Function => "function",
                BetaResponseContextToolDiscriminatorType.ImageGeneration => "image_generation",
                BetaResponseContextToolDiscriminatorType.Mcp => "mcp",
                BetaResponseContextToolDiscriminatorType.Namespace => "namespace",
                BetaResponseContextToolDiscriminatorType.ProgrammaticToolCalling => "programmatic_tool_calling",
                BetaResponseContextToolDiscriminatorType.Shell => "shell",
                BetaResponseContextToolDiscriminatorType.ToolSearch => "tool_search",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaResponseContextToolDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "apply_patch" => BetaResponseContextToolDiscriminatorType.ApplyPatch,
                "clock" => BetaResponseContextToolDiscriminatorType.Clock,
                "code_interpreter" => BetaResponseContextToolDiscriminatorType.CodeInterpreter,
                "computer" => BetaResponseContextToolDiscriminatorType.Computer,
                "computer_use_preview" => BetaResponseContextToolDiscriminatorType.ComputerUsePreview,
                "custom" => BetaResponseContextToolDiscriminatorType.Custom,
                "file_search" => BetaResponseContextToolDiscriminatorType.FileSearch,
                "function" => BetaResponseContextToolDiscriminatorType.Function,
                "image_generation" => BetaResponseContextToolDiscriminatorType.ImageGeneration,
                "mcp" => BetaResponseContextToolDiscriminatorType.Mcp,
                "namespace" => BetaResponseContextToolDiscriminatorType.Namespace,
                "programmatic_tool_calling" => BetaResponseContextToolDiscriminatorType.ProgrammaticToolCalling,
                "shell" => BetaResponseContextToolDiscriminatorType.Shell,
                "tool_search" => BetaResponseContextToolDiscriminatorType.ToolSearch,
                _ => null,
            };
        }
    }
}