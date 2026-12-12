
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponseContextToolDiscriminatorType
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
    public static class ResponseContextToolDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponseContextToolDiscriminatorType value)
        {
            return value switch
            {
                ResponseContextToolDiscriminatorType.ApplyPatch => "apply_patch",
                ResponseContextToolDiscriminatorType.Clock => "clock",
                ResponseContextToolDiscriminatorType.CodeInterpreter => "code_interpreter",
                ResponseContextToolDiscriminatorType.Computer => "computer",
                ResponseContextToolDiscriminatorType.ComputerUsePreview => "computer_use_preview",
                ResponseContextToolDiscriminatorType.Custom => "custom",
                ResponseContextToolDiscriminatorType.FileSearch => "file_search",
                ResponseContextToolDiscriminatorType.Function => "function",
                ResponseContextToolDiscriminatorType.ImageGeneration => "image_generation",
                ResponseContextToolDiscriminatorType.Mcp => "mcp",
                ResponseContextToolDiscriminatorType.Namespace => "namespace",
                ResponseContextToolDiscriminatorType.ProgrammaticToolCalling => "programmatic_tool_calling",
                ResponseContextToolDiscriminatorType.Shell => "shell",
                ResponseContextToolDiscriminatorType.ToolSearch => "tool_search",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponseContextToolDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "apply_patch" => ResponseContextToolDiscriminatorType.ApplyPatch,
                "clock" => ResponseContextToolDiscriminatorType.Clock,
                "code_interpreter" => ResponseContextToolDiscriminatorType.CodeInterpreter,
                "computer" => ResponseContextToolDiscriminatorType.Computer,
                "computer_use_preview" => ResponseContextToolDiscriminatorType.ComputerUsePreview,
                "custom" => ResponseContextToolDiscriminatorType.Custom,
                "file_search" => ResponseContextToolDiscriminatorType.FileSearch,
                "function" => ResponseContextToolDiscriminatorType.Function,
                "image_generation" => ResponseContextToolDiscriminatorType.ImageGeneration,
                "mcp" => ResponseContextToolDiscriminatorType.Mcp,
                "namespace" => ResponseContextToolDiscriminatorType.Namespace,
                "programmatic_tool_calling" => ResponseContextToolDiscriminatorType.ProgrammaticToolCalling,
                "shell" => ResponseContextToolDiscriminatorType.Shell,
                "tool_search" => ResponseContextToolDiscriminatorType.ToolSearch,
                _ => null,
            };
        }
    }
}