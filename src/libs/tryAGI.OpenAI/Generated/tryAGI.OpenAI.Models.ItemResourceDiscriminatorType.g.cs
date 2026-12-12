
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ItemResourceDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        AdditionalTools,
        /// <summary>
        ///
        /// </summary>
        ApplyPatchCall,
        /// <summary>
        ///
        /// </summary>
        ApplyPatchCallOutput,
        /// <summary>
        ///
        /// </summary>
        ClockCall,
        /// <summary>
        ///
        /// </summary>
        ClockCallOutput,
        /// <summary>
        ///
        /// </summary>
        CodeInterpreterCall,
        /// <summary>
        ///
        /// </summary>
        Compaction,
        /// <summary>
        ///
        /// </summary>
        ComputerCall,
        /// <summary>
        ///
        /// </summary>
        ConfigurationUpdate,
        /// <summary>
        ///
        /// </summary>
        CurrentTimeReminder,
        /// <summary>
        ///
        /// </summary>
        FileSearchCall,
        /// <summary>
        ///
        /// </summary>
        ImageGenerationCall,
        /// <summary>
        ///
        /// </summary>
        McpApprovalRequest,
        /// <summary>
        ///
        /// </summary>
        McpApprovalResponse,
        /// <summary>
        ///
        /// </summary>
        McpCall,
        /// <summary>
        ///
        /// </summary>
        McpListTools,
        /// <summary>
        ///
        /// </summary>
        Message,
        /// <summary>
        ///
        /// </summary>
        Program,
        /// <summary>
        ///
        /// </summary>
        ProgramOutput,
        /// <summary>
        ///
        /// </summary>
        Reasoning,
        /// <summary>
        ///
        /// </summary>
        ReasoningDeadline,
        /// <summary>
        ///
        /// </summary>
        ShellCall,
        /// <summary>
        ///
        /// </summary>
        ShellCallOutput,
        /// <summary>
        ///
        /// </summary>
        ToolSearchCall,
        /// <summary>
        ///
        /// </summary>
        ToolSearchOutput,
        /// <summary>
        ///
        /// </summary>
        VideoMetadataCall,
        /// <summary>
        ///
        /// </summary>
        VideoMetadataCallOutput,
        /// <summary>
        ///
        /// </summary>
        VideoReadCall,
        /// <summary>
        ///
        /// </summary>
        VideoReadCallOutput,
        /// <summary>
        ///
        /// </summary>
        WebSearchCall,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ItemResourceDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ItemResourceDiscriminatorType value)
        {
            return value switch
            {
                ItemResourceDiscriminatorType.AdditionalTools => "additional_tools",
                ItemResourceDiscriminatorType.ApplyPatchCall => "apply_patch_call",
                ItemResourceDiscriminatorType.ApplyPatchCallOutput => "apply_patch_call_output",
                ItemResourceDiscriminatorType.ClockCall => "clock_call",
                ItemResourceDiscriminatorType.ClockCallOutput => "clock_call_output",
                ItemResourceDiscriminatorType.CodeInterpreterCall => "code_interpreter_call",
                ItemResourceDiscriminatorType.Compaction => "compaction",
                ItemResourceDiscriminatorType.ComputerCall => "computer_call",
                ItemResourceDiscriminatorType.ConfigurationUpdate => "configuration_update",
                ItemResourceDiscriminatorType.CurrentTimeReminder => "current_time_reminder",
                ItemResourceDiscriminatorType.FileSearchCall => "file_search_call",
                ItemResourceDiscriminatorType.ImageGenerationCall => "image_generation_call",
                ItemResourceDiscriminatorType.McpApprovalRequest => "mcp_approval_request",
                ItemResourceDiscriminatorType.McpApprovalResponse => "mcp_approval_response",
                ItemResourceDiscriminatorType.McpCall => "mcp_call",
                ItemResourceDiscriminatorType.McpListTools => "mcp_list_tools",
                ItemResourceDiscriminatorType.Message => "message",
                ItemResourceDiscriminatorType.Program => "program",
                ItemResourceDiscriminatorType.ProgramOutput => "program_output",
                ItemResourceDiscriminatorType.Reasoning => "reasoning",
                ItemResourceDiscriminatorType.ReasoningDeadline => "reasoning_deadline",
                ItemResourceDiscriminatorType.ShellCall => "shell_call",
                ItemResourceDiscriminatorType.ShellCallOutput => "shell_call_output",
                ItemResourceDiscriminatorType.ToolSearchCall => "tool_search_call",
                ItemResourceDiscriminatorType.ToolSearchOutput => "tool_search_output",
                ItemResourceDiscriminatorType.VideoMetadataCall => "video_metadata_call",
                ItemResourceDiscriminatorType.VideoMetadataCallOutput => "video_metadata_call_output",
                ItemResourceDiscriminatorType.VideoReadCall => "video_read_call",
                ItemResourceDiscriminatorType.VideoReadCallOutput => "video_read_call_output",
                ItemResourceDiscriminatorType.WebSearchCall => "web_search_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ItemResourceDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "additional_tools" => ItemResourceDiscriminatorType.AdditionalTools,
                "apply_patch_call" => ItemResourceDiscriminatorType.ApplyPatchCall,
                "apply_patch_call_output" => ItemResourceDiscriminatorType.ApplyPatchCallOutput,
                "clock_call" => ItemResourceDiscriminatorType.ClockCall,
                "clock_call_output" => ItemResourceDiscriminatorType.ClockCallOutput,
                "code_interpreter_call" => ItemResourceDiscriminatorType.CodeInterpreterCall,
                "compaction" => ItemResourceDiscriminatorType.Compaction,
                "computer_call" => ItemResourceDiscriminatorType.ComputerCall,
                "configuration_update" => ItemResourceDiscriminatorType.ConfigurationUpdate,
                "current_time_reminder" => ItemResourceDiscriminatorType.CurrentTimeReminder,
                "file_search_call" => ItemResourceDiscriminatorType.FileSearchCall,
                "image_generation_call" => ItemResourceDiscriminatorType.ImageGenerationCall,
                "mcp_approval_request" => ItemResourceDiscriminatorType.McpApprovalRequest,
                "mcp_approval_response" => ItemResourceDiscriminatorType.McpApprovalResponse,
                "mcp_call" => ItemResourceDiscriminatorType.McpCall,
                "mcp_list_tools" => ItemResourceDiscriminatorType.McpListTools,
                "message" => ItemResourceDiscriminatorType.Message,
                "program" => ItemResourceDiscriminatorType.Program,
                "program_output" => ItemResourceDiscriminatorType.ProgramOutput,
                "reasoning" => ItemResourceDiscriminatorType.Reasoning,
                "reasoning_deadline" => ItemResourceDiscriminatorType.ReasoningDeadline,
                "shell_call" => ItemResourceDiscriminatorType.ShellCall,
                "shell_call_output" => ItemResourceDiscriminatorType.ShellCallOutput,
                "tool_search_call" => ItemResourceDiscriminatorType.ToolSearchCall,
                "tool_search_output" => ItemResourceDiscriminatorType.ToolSearchOutput,
                "video_metadata_call" => ItemResourceDiscriminatorType.VideoMetadataCall,
                "video_metadata_call_output" => ItemResourceDiscriminatorType.VideoMetadataCallOutput,
                "video_read_call" => ItemResourceDiscriminatorType.VideoReadCall,
                "video_read_call_output" => ItemResourceDiscriminatorType.VideoReadCallOutput,
                "web_search_call" => ItemResourceDiscriminatorType.WebSearchCall,
                _ => null,
            };
        }
    }
}