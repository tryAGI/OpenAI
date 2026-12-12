
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ConversationInputItemDiscriminatorType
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
        CodeInterpreterCall,
        /// <summary>
        ///
        /// </summary>
        Compaction,
        /// <summary>
        ///
        /// </summary>
        CompactionTrigger,
        /// <summary>
        ///
        /// </summary>
        ComputerCall,
        /// <summary>
        ///
        /// </summary>
        ComputerCallOutput,
        /// <summary>
        ///
        /// </summary>
        CustomToolCall,
        /// <summary>
        ///
        /// </summary>
        CustomToolCallOutput,
        /// <summary>
        ///
        /// </summary>
        FileSearchCall,
        /// <summary>
        ///
        /// </summary>
        FunctionCall,
        /// <summary>
        ///
        /// </summary>
        FunctionCallOutput,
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
        WebSearchCall,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ConversationInputItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ConversationInputItemDiscriminatorType value)
        {
            return value switch
            {
                ConversationInputItemDiscriminatorType.AdditionalTools => "additional_tools",
                ConversationInputItemDiscriminatorType.ApplyPatchCall => "apply_patch_call",
                ConversationInputItemDiscriminatorType.ApplyPatchCallOutput => "apply_patch_call_output",
                ConversationInputItemDiscriminatorType.CodeInterpreterCall => "code_interpreter_call",
                ConversationInputItemDiscriminatorType.Compaction => "compaction",
                ConversationInputItemDiscriminatorType.CompactionTrigger => "compaction_trigger",
                ConversationInputItemDiscriminatorType.ComputerCall => "computer_call",
                ConversationInputItemDiscriminatorType.ComputerCallOutput => "computer_call_output",
                ConversationInputItemDiscriminatorType.CustomToolCall => "custom_tool_call",
                ConversationInputItemDiscriminatorType.CustomToolCallOutput => "custom_tool_call_output",
                ConversationInputItemDiscriminatorType.FileSearchCall => "file_search_call",
                ConversationInputItemDiscriminatorType.FunctionCall => "function_call",
                ConversationInputItemDiscriminatorType.FunctionCallOutput => "function_call_output",
                ConversationInputItemDiscriminatorType.ImageGenerationCall => "image_generation_call",
                ConversationInputItemDiscriminatorType.McpApprovalRequest => "mcp_approval_request",
                ConversationInputItemDiscriminatorType.McpApprovalResponse => "mcp_approval_response",
                ConversationInputItemDiscriminatorType.McpCall => "mcp_call",
                ConversationInputItemDiscriminatorType.McpListTools => "mcp_list_tools",
                ConversationInputItemDiscriminatorType.Message => "message",
                ConversationInputItemDiscriminatorType.Program => "program",
                ConversationInputItemDiscriminatorType.ProgramOutput => "program_output",
                ConversationInputItemDiscriminatorType.Reasoning => "reasoning",
                ConversationInputItemDiscriminatorType.ShellCall => "shell_call",
                ConversationInputItemDiscriminatorType.ShellCallOutput => "shell_call_output",
                ConversationInputItemDiscriminatorType.ToolSearchCall => "tool_search_call",
                ConversationInputItemDiscriminatorType.ToolSearchOutput => "tool_search_output",
                ConversationInputItemDiscriminatorType.WebSearchCall => "web_search_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ConversationInputItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "additional_tools" => ConversationInputItemDiscriminatorType.AdditionalTools,
                "apply_patch_call" => ConversationInputItemDiscriminatorType.ApplyPatchCall,
                "apply_patch_call_output" => ConversationInputItemDiscriminatorType.ApplyPatchCallOutput,
                "code_interpreter_call" => ConversationInputItemDiscriminatorType.CodeInterpreterCall,
                "compaction" => ConversationInputItemDiscriminatorType.Compaction,
                "compaction_trigger" => ConversationInputItemDiscriminatorType.CompactionTrigger,
                "computer_call" => ConversationInputItemDiscriminatorType.ComputerCall,
                "computer_call_output" => ConversationInputItemDiscriminatorType.ComputerCallOutput,
                "custom_tool_call" => ConversationInputItemDiscriminatorType.CustomToolCall,
                "custom_tool_call_output" => ConversationInputItemDiscriminatorType.CustomToolCallOutput,
                "file_search_call" => ConversationInputItemDiscriminatorType.FileSearchCall,
                "function_call" => ConversationInputItemDiscriminatorType.FunctionCall,
                "function_call_output" => ConversationInputItemDiscriminatorType.FunctionCallOutput,
                "image_generation_call" => ConversationInputItemDiscriminatorType.ImageGenerationCall,
                "mcp_approval_request" => ConversationInputItemDiscriminatorType.McpApprovalRequest,
                "mcp_approval_response" => ConversationInputItemDiscriminatorType.McpApprovalResponse,
                "mcp_call" => ConversationInputItemDiscriminatorType.McpCall,
                "mcp_list_tools" => ConversationInputItemDiscriminatorType.McpListTools,
                "message" => ConversationInputItemDiscriminatorType.Message,
                "program" => ConversationInputItemDiscriminatorType.Program,
                "program_output" => ConversationInputItemDiscriminatorType.ProgramOutput,
                "reasoning" => ConversationInputItemDiscriminatorType.Reasoning,
                "shell_call" => ConversationInputItemDiscriminatorType.ShellCall,
                "shell_call_output" => ConversationInputItemDiscriminatorType.ShellCallOutput,
                "tool_search_call" => ConversationInputItemDiscriminatorType.ToolSearchCall,
                "tool_search_output" => ConversationInputItemDiscriminatorType.ToolSearchOutput,
                "web_search_call" => ConversationInputItemDiscriminatorType.WebSearchCall,
                _ => null,
            };
        }
    }
}