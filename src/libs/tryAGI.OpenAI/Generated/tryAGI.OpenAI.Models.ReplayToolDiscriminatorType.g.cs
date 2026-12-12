
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ReplayToolDiscriminatorType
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
    public static class ReplayToolDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ReplayToolDiscriminatorType value)
        {
            return value switch
            {
                ReplayToolDiscriminatorType.ApplyPatch => "apply_patch",
                ReplayToolDiscriminatorType.CodeInterpreter => "code_interpreter",
                ReplayToolDiscriminatorType.Computer => "computer",
                ReplayToolDiscriminatorType.ComputerUsePreview => "computer_use_preview",
                ReplayToolDiscriminatorType.Custom => "custom",
                ReplayToolDiscriminatorType.FileSearch => "file_search",
                ReplayToolDiscriminatorType.Function => "function",
                ReplayToolDiscriminatorType.ImageGeneration => "image_generation",
                ReplayToolDiscriminatorType.Mcp => "mcp",
                ReplayToolDiscriminatorType.Namespace => "namespace",
                ReplayToolDiscriminatorType.ProgrammaticToolCalling => "programmatic_tool_calling",
                ReplayToolDiscriminatorType.Shell => "shell",
                ReplayToolDiscriminatorType.ToolSearch => "tool_search",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ReplayToolDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "apply_patch" => ReplayToolDiscriminatorType.ApplyPatch,
                "code_interpreter" => ReplayToolDiscriminatorType.CodeInterpreter,
                "computer" => ReplayToolDiscriminatorType.Computer,
                "computer_use_preview" => ReplayToolDiscriminatorType.ComputerUsePreview,
                "custom" => ReplayToolDiscriminatorType.Custom,
                "file_search" => ReplayToolDiscriminatorType.FileSearch,
                "function" => ReplayToolDiscriminatorType.Function,
                "image_generation" => ReplayToolDiscriminatorType.ImageGeneration,
                "mcp" => ReplayToolDiscriminatorType.Mcp,
                "namespace" => ReplayToolDiscriminatorType.Namespace,
                "programmatic_tool_calling" => ReplayToolDiscriminatorType.ProgrammaticToolCalling,
                "shell" => ReplayToolDiscriminatorType.Shell,
                "tool_search" => ReplayToolDiscriminatorType.ToolSearch,
                _ => null,
            };
        }
    }
}