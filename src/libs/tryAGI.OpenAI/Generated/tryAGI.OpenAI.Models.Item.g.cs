#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Content item used to generate a response.
    /// </summary>
    public readonly partial struct Item : global::System.IEquatable<Item>
    {
        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ItemDiscriminatorType? Type { get; }

        /// <summary>
        /// A message input to the model with a role indicating instruction following<br/>
        /// hierarchy. Instructions given with the `developer` or `system` role take<br/>
        /// precedence over instructions given with the `user` role.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.InputMessage? Message1 { get; init; }
#else
        public global::tryAGI.OpenAI.InputMessage? Message1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Message1))]
#endif
        public bool IsMessage1 => Message1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMessage1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.InputMessage? value)
        {
            value = Message1;
            return IsMessage1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.InputMessage PickMessage1() => Message1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Message1' but the value was {ToString()}.");

        /// <summary>
        /// An output message from the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.OutputMessage? Message2 { get; init; }
#else
        public global::tryAGI.OpenAI.OutputMessage? Message2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Message2))]
#endif
        public bool IsMessage2 => Message2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMessage2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.OutputMessage? value)
        {
            value = Message2;
            return IsMessage2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.OutputMessage PickMessage2() => Message2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Message2' but the value was {ToString()}.");

        /// <summary>
        /// The results of a file search tool call. See the<br/>
        /// [file search guide](https://developers.openai.com/api/docs/guides/tools-file-search) for more information.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.FileSearchToolCall? FileSearchCall { get; init; }
#else
        public global::tryAGI.OpenAI.FileSearchToolCall? FileSearchCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FileSearchCall))]
#endif
        public bool IsFileSearchCall => FileSearchCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFileSearchCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.FileSearchToolCall? value)
        {
            value = FileSearchCall;
            return IsFileSearchCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.FileSearchToolCall PickFileSearchCall() => FileSearchCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FileSearchCall' but the value was {ToString()}.");

        /// <summary>
        /// A tool call to a computer use tool. See the<br/>
        /// [computer use guide](https://developers.openai.com/api/docs/guides/tools-computer-use) for more information.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ComputerToolCall? ComputerCall { get; init; }
#else
        public global::tryAGI.OpenAI.ComputerToolCall? ComputerCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ComputerCall))]
#endif
        public bool IsComputerCall => ComputerCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickComputerCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ComputerToolCall? value)
        {
            value = ComputerCall;
            return IsComputerCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ComputerToolCall PickComputerCall() => ComputerCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ComputerCall' but the value was {ToString()}.");

        /// <summary>
        /// The output of a computer tool call.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ComputerCallOutputItemParam? ComputerCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.ComputerCallOutputItemParam? ComputerCallOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ComputerCallOutput))]
#endif
        public bool IsComputerCallOutput => ComputerCallOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickComputerCallOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ComputerCallOutputItemParam? value)
        {
            value = ComputerCallOutput;
            return IsComputerCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ComputerCallOutputItemParam PickComputerCallOutput() => ComputerCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ComputerCallOutput' but the value was {ToString()}.");

        /// <summary>
        /// The results of a web search tool call. See the<br/>
        /// [web search guide](https://developers.openai.com/api/docs/guides/tools-web-search) for more information.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.WebSearchToolCall? WebSearchCall { get; init; }
#else
        public global::tryAGI.OpenAI.WebSearchToolCall? WebSearchCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WebSearchCall))]
#endif
        public bool IsWebSearchCall => WebSearchCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebSearchCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.WebSearchToolCall? value)
        {
            value = WebSearchCall;
            return IsWebSearchCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.WebSearchToolCall PickWebSearchCall() => WebSearchCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebSearchCall' but the value was {ToString()}.");

        /// <summary>
        /// A tool call to run a function. See the<br/>
        /// [function calling guide](https://developers.openai.com/api/docs/guides/function-calling) for more information.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.FunctionToolCall? FunctionCall { get; init; }
#else
        public global::tryAGI.OpenAI.FunctionToolCall? FunctionCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FunctionCall))]
#endif
        public bool IsFunctionCall => FunctionCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFunctionCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.FunctionToolCall? value)
        {
            value = FunctionCall;
            return IsFunctionCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.FunctionToolCall PickFunctionCall() => FunctionCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FunctionCall' but the value was {ToString()}.");

        /// <summary>
        /// The output of a function tool call.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.FunctionCallOutputItemParam? FunctionCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.FunctionCallOutputItemParam? FunctionCallOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FunctionCallOutput))]
#endif
        public bool IsFunctionCallOutput => FunctionCallOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFunctionCallOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.FunctionCallOutputItemParam? value)
        {
            value = FunctionCallOutput;
            return IsFunctionCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.FunctionCallOutputItemParam PickFunctionCallOutput() => FunctionCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FunctionCallOutput' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ToolSearchCallItemParam? ToolSearchCall { get; init; }
#else
        public global::tryAGI.OpenAI.ToolSearchCallItemParam? ToolSearchCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ToolSearchCall))]
#endif
        public bool IsToolSearchCall => ToolSearchCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickToolSearchCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ToolSearchCallItemParam? value)
        {
            value = ToolSearchCall;
            return IsToolSearchCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ToolSearchCallItemParam PickToolSearchCall() => ToolSearchCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolSearchCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ToolSearchOutputItemParam? ToolSearchOutput { get; init; }
#else
        public global::tryAGI.OpenAI.ToolSearchOutputItemParam? ToolSearchOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ToolSearchOutput))]
#endif
        public bool IsToolSearchOutput => ToolSearchOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickToolSearchOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ToolSearchOutputItemParam? value)
        {
            value = ToolSearchOutput;
            return IsToolSearchOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ToolSearchOutputItemParam PickToolSearchOutput() => ToolSearchOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolSearchOutput' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.AdditionalToolsItemParam? AdditionalTools { get; init; }
#else
        public global::tryAGI.OpenAI.AdditionalToolsItemParam? AdditionalTools { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AdditionalTools))]
#endif
        public bool IsAdditionalTools => AdditionalTools != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAdditionalTools(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.AdditionalToolsItemParam? value)
        {
            value = AdditionalTools;
            return IsAdditionalTools;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.AdditionalToolsItemParam PickAdditionalTools() => AdditionalTools is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AdditionalTools' but the value was {ToString()}.");

        /// <summary>
        /// An update to the conversation's response configuration. Supply reasoning,<br/>
        /// text, or both. Each setting stays in effect until a later update replaces it.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ResponseConfigurationUpdateItemParam? ConfigurationUpdate { get; init; }
#else
        public global::tryAGI.OpenAI.ResponseConfigurationUpdateItemParam? ConfigurationUpdate { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ConfigurationUpdate))]
#endif
        public bool IsConfigurationUpdate => ConfigurationUpdate != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickConfigurationUpdate(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ResponseConfigurationUpdateItemParam? value)
        {
            value = ConfigurationUpdate;
            return IsConfigurationUpdate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ResponseConfigurationUpdateItemParam PickConfigurationUpdate() => ConfigurationUpdate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ConfigurationUpdate' but the value was {ToString()}.");

        /// <summary>
        /// A description of the chain of thought used by a reasoning model while generating<br/>
        /// a response. Be sure to include these items in your `input` to the Responses API<br/>
        /// for subsequent turns of a conversation if you are manually<br/>
        /// [managing context](https://developers.openai.com/api/docs/guides/conversation-state).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ReasoningItem? Reasoning { get; init; }
#else
        public global::tryAGI.OpenAI.ReasoningItem? Reasoning { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Reasoning))]
#endif
        public bool IsReasoning => Reasoning != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickReasoning(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ReasoningItem? value)
        {
            value = Reasoning;
            return IsReasoning;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ReasoningItem PickReasoning() => Reasoning is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Reasoning' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ReasoningDeadlineItemParam? ReasoningDeadline { get; init; }
#else
        public global::tryAGI.OpenAI.ReasoningDeadlineItemParam? ReasoningDeadline { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ReasoningDeadline))]
#endif
        public bool IsReasoningDeadline => ReasoningDeadline != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickReasoningDeadline(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ReasoningDeadlineItemParam? value)
        {
            value = ReasoningDeadline;
            return IsReasoningDeadline;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ReasoningDeadlineItemParam PickReasoningDeadline() => ReasoningDeadline is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ReasoningDeadline' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.CurrentTimeReminderItemParam? CurrentTimeReminder { get; init; }
#else
        public global::tryAGI.OpenAI.CurrentTimeReminderItemParam? CurrentTimeReminder { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CurrentTimeReminder))]
#endif
        public bool IsCurrentTimeReminder => CurrentTimeReminder != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCurrentTimeReminder(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.CurrentTimeReminderItemParam? value)
        {
            value = CurrentTimeReminder;
            return IsCurrentTimeReminder;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.CurrentTimeReminderItemParam PickCurrentTimeReminder() => CurrentTimeReminder is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CurrentTimeReminder' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ClockCallItemParam? ClockCall { get; init; }
#else
        public global::tryAGI.OpenAI.ClockCallItemParam? ClockCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ClockCall))]
#endif
        public bool IsClockCall => ClockCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickClockCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ClockCallItemParam? value)
        {
            value = ClockCall;
            return IsClockCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ClockCallItemParam PickClockCall() => ClockCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ClockCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ClockCallOutputItemParam? ClockCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.ClockCallOutputItemParam? ClockCallOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ClockCallOutput))]
#endif
        public bool IsClockCallOutput => ClockCallOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickClockCallOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ClockCallOutputItemParam? value)
        {
            value = ClockCallOutput;
            return IsClockCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ClockCallOutputItemParam PickClockCallOutput() => ClockCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ClockCallOutput' but the value was {ToString()}.");

        /// <summary>
        /// A compaction item generated by the [`v1/responses/compact` API](https://developers.openai.com/api/reference/resources/responses/methods/compact).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.CompactionSummaryItemParam? Compaction { get; init; }
#else
        public global::tryAGI.OpenAI.CompactionSummaryItemParam? Compaction { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Compaction))]
#endif
        public bool IsCompaction => Compaction != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCompaction(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.CompactionSummaryItemParam? value)
        {
            value = Compaction;
            return IsCompaction;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.CompactionSummaryItemParam PickCompaction() => Compaction is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Compaction' but the value was {ToString()}.");

        /// <summary>
        /// An image generation request made by the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ImageGenToolCall? ImageGenerationCall { get; init; }
#else
        public global::tryAGI.OpenAI.ImageGenToolCall? ImageGenerationCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ImageGenerationCall))]
#endif
        public bool IsImageGenerationCall => ImageGenerationCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickImageGenerationCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ImageGenToolCall? value)
        {
            value = ImageGenerationCall;
            return IsImageGenerationCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ImageGenToolCall PickImageGenerationCall() => ImageGenerationCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ImageGenerationCall' but the value was {ToString()}.");

        /// <summary>
        /// A tool call to run code.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.CodeInterpreterToolCall? CodeInterpreterCall { get; init; }
#else
        public global::tryAGI.OpenAI.CodeInterpreterToolCall? CodeInterpreterCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CodeInterpreterCall))]
#endif
        public bool IsCodeInterpreterCall => CodeInterpreterCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCodeInterpreterCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.CodeInterpreterToolCall? value)
        {
            value = CodeInterpreterCall;
            return IsCodeInterpreterCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.CodeInterpreterToolCall PickCodeInterpreterCall() => CodeInterpreterCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CodeInterpreterCall' but the value was {ToString()}.");

        /// <summary>
        /// A tool representing a request to execute one or more shell commands.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.FunctionShellCallItemParam? ShellCall { get; init; }
#else
        public global::tryAGI.OpenAI.FunctionShellCallItemParam? ShellCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ShellCall))]
#endif
        public bool IsShellCall => ShellCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickShellCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.FunctionShellCallItemParam? value)
        {
            value = ShellCall;
            return IsShellCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.FunctionShellCallItemParam PickShellCall() => ShellCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ShellCall' but the value was {ToString()}.");

        /// <summary>
        /// The streamed output items emitted by a shell tool call.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.FunctionShellCallOutputItemParam? ShellCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.FunctionShellCallOutputItemParam? ShellCallOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ShellCallOutput))]
#endif
        public bool IsShellCallOutput => ShellCallOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickShellCallOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.FunctionShellCallOutputItemParam? value)
        {
            value = ShellCallOutput;
            return IsShellCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.FunctionShellCallOutputItemParam PickShellCallOutput() => ShellCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ShellCallOutput' but the value was {ToString()}.");

        /// <summary>
        /// A tool call representing a request to create, delete, or update files using diff patches.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ApplyPatchToolCallItemParam? ApplyPatchCall { get; init; }
#else
        public global::tryAGI.OpenAI.ApplyPatchToolCallItemParam? ApplyPatchCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ApplyPatchCall))]
#endif
        public bool IsApplyPatchCall => ApplyPatchCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickApplyPatchCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ApplyPatchToolCallItemParam? value)
        {
            value = ApplyPatchCall;
            return IsApplyPatchCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ApplyPatchToolCallItemParam PickApplyPatchCall() => ApplyPatchCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ApplyPatchCall' but the value was {ToString()}.");

        /// <summary>
        /// The streamed output emitted by an apply patch tool call.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ApplyPatchToolCallOutputItemParam? ApplyPatchCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.ApplyPatchToolCallOutputItemParam? ApplyPatchCallOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ApplyPatchCallOutput))]
#endif
        public bool IsApplyPatchCallOutput => ApplyPatchCallOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickApplyPatchCallOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ApplyPatchToolCallOutputItemParam? value)
        {
            value = ApplyPatchCallOutput;
            return IsApplyPatchCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ApplyPatchToolCallOutputItemParam PickApplyPatchCallOutput() => ApplyPatchCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ApplyPatchCallOutput' but the value was {ToString()}.");

        /// <summary>
        /// A list of tools available on an MCP server.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.MCPListTools? McpListTools { get; init; }
#else
        public global::tryAGI.OpenAI.MCPListTools? McpListTools { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(McpListTools))]
#endif
        public bool IsMcpListTools => McpListTools != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMcpListTools(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.MCPListTools? value)
        {
            value = McpListTools;
            return IsMcpListTools;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.MCPListTools PickMcpListTools() => McpListTools is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpListTools' but the value was {ToString()}.");

        /// <summary>
        /// A request for human approval of a tool invocation.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.MCPApprovalRequest? McpApprovalRequest { get; init; }
#else
        public global::tryAGI.OpenAI.MCPApprovalRequest? McpApprovalRequest { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(McpApprovalRequest))]
#endif
        public bool IsMcpApprovalRequest => McpApprovalRequest != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMcpApprovalRequest(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.MCPApprovalRequest? value)
        {
            value = McpApprovalRequest;
            return IsMcpApprovalRequest;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.MCPApprovalRequest PickMcpApprovalRequest() => McpApprovalRequest is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpApprovalRequest' but the value was {ToString()}.");

        /// <summary>
        /// A response to an MCP approval request.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.MCPApprovalResponse? McpApprovalResponse { get; init; }
#else
        public global::tryAGI.OpenAI.MCPApprovalResponse? McpApprovalResponse { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(McpApprovalResponse))]
#endif
        public bool IsMcpApprovalResponse => McpApprovalResponse != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMcpApprovalResponse(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.MCPApprovalResponse? value)
        {
            value = McpApprovalResponse;
            return IsMcpApprovalResponse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.MCPApprovalResponse PickMcpApprovalResponse() => McpApprovalResponse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpApprovalResponse' but the value was {ToString()}.");

        /// <summary>
        /// An invocation of a tool on an MCP server.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.MCPToolCall? McpCall { get; init; }
#else
        public global::tryAGI.OpenAI.MCPToolCall? McpCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(McpCall))]
#endif
        public bool IsMcpCall => McpCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMcpCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.MCPToolCall? value)
        {
            value = McpCall;
            return IsMcpCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.MCPToolCall PickMcpCall() => McpCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpCall' but the value was {ToString()}.");

        /// <summary>
        /// The output of a custom tool call from your code, being sent back to the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.CustomToolCallOutput? CustomToolCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.CustomToolCallOutput? CustomToolCallOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CustomToolCallOutput))]
#endif
        public bool IsCustomToolCallOutput => CustomToolCallOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCustomToolCallOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.CustomToolCallOutput? value)
        {
            value = CustomToolCallOutput;
            return IsCustomToolCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.CustomToolCallOutput PickCustomToolCallOutput() => CustomToolCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CustomToolCallOutput' but the value was {ToString()}.");

        /// <summary>
        /// A call to a custom tool created by the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.CustomToolCall? CustomToolCall { get; init; }
#else
        public global::tryAGI.OpenAI.CustomToolCall? CustomToolCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CustomToolCall))]
#endif
        public bool IsCustomToolCall => CustomToolCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCustomToolCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.CustomToolCall? value)
        {
            value = CustomToolCall;
            return IsCustomToolCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.CustomToolCall PickCustomToolCall() => CustomToolCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CustomToolCall' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.InputMessage value) => new Item((global::tryAGI.OpenAI.InputMessage?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.InputMessage?(Item @this) => @this.Message1;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.InputMessage? value)
        {
            Message1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromMessage1(global::tryAGI.OpenAI.InputMessage? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.OutputMessage value) => new Item((global::tryAGI.OpenAI.OutputMessage?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.OutputMessage?(Item @this) => @this.Message2;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.OutputMessage? value)
        {
            Message2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromMessage2(global::tryAGI.OpenAI.OutputMessage? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.FileSearchToolCall value) => new Item((global::tryAGI.OpenAI.FileSearchToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.FileSearchToolCall?(Item @this) => @this.FileSearchCall;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.FileSearchToolCall? value)
        {
            FileSearchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromFileSearchCall(global::tryAGI.OpenAI.FileSearchToolCall? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.ComputerToolCall value) => new Item((global::tryAGI.OpenAI.ComputerToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ComputerToolCall?(Item @this) => @this.ComputerCall;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.ComputerToolCall? value)
        {
            ComputerCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromComputerCall(global::tryAGI.OpenAI.ComputerToolCall? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.ComputerCallOutputItemParam value) => new Item((global::tryAGI.OpenAI.ComputerCallOutputItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ComputerCallOutputItemParam?(Item @this) => @this.ComputerCallOutput;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.ComputerCallOutputItemParam? value)
        {
            ComputerCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromComputerCallOutput(global::tryAGI.OpenAI.ComputerCallOutputItemParam? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.WebSearchToolCall value) => new Item((global::tryAGI.OpenAI.WebSearchToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.WebSearchToolCall?(Item @this) => @this.WebSearchCall;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.WebSearchToolCall? value)
        {
            WebSearchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromWebSearchCall(global::tryAGI.OpenAI.WebSearchToolCall? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.FunctionToolCall value) => new Item((global::tryAGI.OpenAI.FunctionToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.FunctionToolCall?(Item @this) => @this.FunctionCall;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.FunctionToolCall? value)
        {
            FunctionCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromFunctionCall(global::tryAGI.OpenAI.FunctionToolCall? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.FunctionCallOutputItemParam value) => new Item((global::tryAGI.OpenAI.FunctionCallOutputItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.FunctionCallOutputItemParam?(Item @this) => @this.FunctionCallOutput;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.FunctionCallOutputItemParam? value)
        {
            FunctionCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromFunctionCallOutput(global::tryAGI.OpenAI.FunctionCallOutputItemParam? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.ToolSearchCallItemParam value) => new Item((global::tryAGI.OpenAI.ToolSearchCallItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ToolSearchCallItemParam?(Item @this) => @this.ToolSearchCall;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.ToolSearchCallItemParam? value)
        {
            ToolSearchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromToolSearchCall(global::tryAGI.OpenAI.ToolSearchCallItemParam? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.ToolSearchOutputItemParam value) => new Item((global::tryAGI.OpenAI.ToolSearchOutputItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ToolSearchOutputItemParam?(Item @this) => @this.ToolSearchOutput;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.ToolSearchOutputItemParam? value)
        {
            ToolSearchOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromToolSearchOutput(global::tryAGI.OpenAI.ToolSearchOutputItemParam? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.AdditionalToolsItemParam value) => new Item((global::tryAGI.OpenAI.AdditionalToolsItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.AdditionalToolsItemParam?(Item @this) => @this.AdditionalTools;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.AdditionalToolsItemParam? value)
        {
            AdditionalTools = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromAdditionalTools(global::tryAGI.OpenAI.AdditionalToolsItemParam? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.ResponseConfigurationUpdateItemParam value) => new Item((global::tryAGI.OpenAI.ResponseConfigurationUpdateItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ResponseConfigurationUpdateItemParam?(Item @this) => @this.ConfigurationUpdate;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.ResponseConfigurationUpdateItemParam? value)
        {
            ConfigurationUpdate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromConfigurationUpdate(global::tryAGI.OpenAI.ResponseConfigurationUpdateItemParam? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.ReasoningItem value) => new Item((global::tryAGI.OpenAI.ReasoningItem?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ReasoningItem?(Item @this) => @this.Reasoning;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.ReasoningItem? value)
        {
            Reasoning = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromReasoning(global::tryAGI.OpenAI.ReasoningItem? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.ReasoningDeadlineItemParam value) => new Item((global::tryAGI.OpenAI.ReasoningDeadlineItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ReasoningDeadlineItemParam?(Item @this) => @this.ReasoningDeadline;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.ReasoningDeadlineItemParam? value)
        {
            ReasoningDeadline = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromReasoningDeadline(global::tryAGI.OpenAI.ReasoningDeadlineItemParam? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.CurrentTimeReminderItemParam value) => new Item((global::tryAGI.OpenAI.CurrentTimeReminderItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.CurrentTimeReminderItemParam?(Item @this) => @this.CurrentTimeReminder;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.CurrentTimeReminderItemParam? value)
        {
            CurrentTimeReminder = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromCurrentTimeReminder(global::tryAGI.OpenAI.CurrentTimeReminderItemParam? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.ClockCallItemParam value) => new Item((global::tryAGI.OpenAI.ClockCallItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ClockCallItemParam?(Item @this) => @this.ClockCall;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.ClockCallItemParam? value)
        {
            ClockCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromClockCall(global::tryAGI.OpenAI.ClockCallItemParam? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.ClockCallOutputItemParam value) => new Item((global::tryAGI.OpenAI.ClockCallOutputItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ClockCallOutputItemParam?(Item @this) => @this.ClockCallOutput;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.ClockCallOutputItemParam? value)
        {
            ClockCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromClockCallOutput(global::tryAGI.OpenAI.ClockCallOutputItemParam? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.CompactionSummaryItemParam value) => new Item((global::tryAGI.OpenAI.CompactionSummaryItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.CompactionSummaryItemParam?(Item @this) => @this.Compaction;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.CompactionSummaryItemParam? value)
        {
            Compaction = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromCompaction(global::tryAGI.OpenAI.CompactionSummaryItemParam? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.ImageGenToolCall value) => new Item((global::tryAGI.OpenAI.ImageGenToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ImageGenToolCall?(Item @this) => @this.ImageGenerationCall;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.ImageGenToolCall? value)
        {
            ImageGenerationCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromImageGenerationCall(global::tryAGI.OpenAI.ImageGenToolCall? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.CodeInterpreterToolCall value) => new Item((global::tryAGI.OpenAI.CodeInterpreterToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.CodeInterpreterToolCall?(Item @this) => @this.CodeInterpreterCall;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.CodeInterpreterToolCall? value)
        {
            CodeInterpreterCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromCodeInterpreterCall(global::tryAGI.OpenAI.CodeInterpreterToolCall? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.FunctionShellCallItemParam value) => new Item((global::tryAGI.OpenAI.FunctionShellCallItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.FunctionShellCallItemParam?(Item @this) => @this.ShellCall;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.FunctionShellCallItemParam? value)
        {
            ShellCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromShellCall(global::tryAGI.OpenAI.FunctionShellCallItemParam? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.FunctionShellCallOutputItemParam value) => new Item((global::tryAGI.OpenAI.FunctionShellCallOutputItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.FunctionShellCallOutputItemParam?(Item @this) => @this.ShellCallOutput;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.FunctionShellCallOutputItemParam? value)
        {
            ShellCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromShellCallOutput(global::tryAGI.OpenAI.FunctionShellCallOutputItemParam? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.ApplyPatchToolCallItemParam value) => new Item((global::tryAGI.OpenAI.ApplyPatchToolCallItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ApplyPatchToolCallItemParam?(Item @this) => @this.ApplyPatchCall;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.ApplyPatchToolCallItemParam? value)
        {
            ApplyPatchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromApplyPatchCall(global::tryAGI.OpenAI.ApplyPatchToolCallItemParam? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.ApplyPatchToolCallOutputItemParam value) => new Item((global::tryAGI.OpenAI.ApplyPatchToolCallOutputItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ApplyPatchToolCallOutputItemParam?(Item @this) => @this.ApplyPatchCallOutput;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.ApplyPatchToolCallOutputItemParam? value)
        {
            ApplyPatchCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromApplyPatchCallOutput(global::tryAGI.OpenAI.ApplyPatchToolCallOutputItemParam? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.MCPListTools value) => new Item((global::tryAGI.OpenAI.MCPListTools?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.MCPListTools?(Item @this) => @this.McpListTools;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.MCPListTools? value)
        {
            McpListTools = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromMcpListTools(global::tryAGI.OpenAI.MCPListTools? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.MCPApprovalRequest value) => new Item((global::tryAGI.OpenAI.MCPApprovalRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.MCPApprovalRequest?(Item @this) => @this.McpApprovalRequest;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.MCPApprovalRequest? value)
        {
            McpApprovalRequest = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromMcpApprovalRequest(global::tryAGI.OpenAI.MCPApprovalRequest? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.MCPApprovalResponse value) => new Item((global::tryAGI.OpenAI.MCPApprovalResponse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.MCPApprovalResponse?(Item @this) => @this.McpApprovalResponse;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.MCPApprovalResponse? value)
        {
            McpApprovalResponse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromMcpApprovalResponse(global::tryAGI.OpenAI.MCPApprovalResponse? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.MCPToolCall value) => new Item((global::tryAGI.OpenAI.MCPToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.MCPToolCall?(Item @this) => @this.McpCall;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.MCPToolCall? value)
        {
            McpCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromMcpCall(global::tryAGI.OpenAI.MCPToolCall? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.CustomToolCallOutput value) => new Item((global::tryAGI.OpenAI.CustomToolCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.CustomToolCallOutput?(Item @this) => @this.CustomToolCallOutput;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.CustomToolCallOutput? value)
        {
            CustomToolCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromCustomToolCallOutput(global::tryAGI.OpenAI.CustomToolCallOutput? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Item(global::tryAGI.OpenAI.CustomToolCall value) => new Item((global::tryAGI.OpenAI.CustomToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.CustomToolCall?(Item @this) => @this.CustomToolCall;

        /// <summary>
        ///
        /// </summary>
        public Item(global::tryAGI.OpenAI.CustomToolCall? value)
        {
            CustomToolCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Item FromCustomToolCall(global::tryAGI.OpenAI.CustomToolCall? value) => new Item(value);

        /// <summary>
        ///
        /// </summary>
        public Item(
            global::tryAGI.OpenAI.ItemDiscriminatorType? type,
            global::tryAGI.OpenAI.InputMessage? message1,
            global::tryAGI.OpenAI.OutputMessage? message2,
            global::tryAGI.OpenAI.FileSearchToolCall? fileSearchCall,
            global::tryAGI.OpenAI.ComputerToolCall? computerCall,
            global::tryAGI.OpenAI.ComputerCallOutputItemParam? computerCallOutput,
            global::tryAGI.OpenAI.WebSearchToolCall? webSearchCall,
            global::tryAGI.OpenAI.FunctionToolCall? functionCall,
            global::tryAGI.OpenAI.FunctionCallOutputItemParam? functionCallOutput,
            global::tryAGI.OpenAI.ToolSearchCallItemParam? toolSearchCall,
            global::tryAGI.OpenAI.ToolSearchOutputItemParam? toolSearchOutput,
            global::tryAGI.OpenAI.AdditionalToolsItemParam? additionalTools,
            global::tryAGI.OpenAI.ResponseConfigurationUpdateItemParam? configurationUpdate,
            global::tryAGI.OpenAI.ReasoningItem? reasoning,
            global::tryAGI.OpenAI.ReasoningDeadlineItemParam? reasoningDeadline,
            global::tryAGI.OpenAI.CurrentTimeReminderItemParam? currentTimeReminder,
            global::tryAGI.OpenAI.ClockCallItemParam? clockCall,
            global::tryAGI.OpenAI.ClockCallOutputItemParam? clockCallOutput,
            global::tryAGI.OpenAI.CompactionSummaryItemParam? compaction,
            global::tryAGI.OpenAI.ImageGenToolCall? imageGenerationCall,
            global::tryAGI.OpenAI.CodeInterpreterToolCall? codeInterpreterCall,
            global::tryAGI.OpenAI.FunctionShellCallItemParam? shellCall,
            global::tryAGI.OpenAI.FunctionShellCallOutputItemParam? shellCallOutput,
            global::tryAGI.OpenAI.ApplyPatchToolCallItemParam? applyPatchCall,
            global::tryAGI.OpenAI.ApplyPatchToolCallOutputItemParam? applyPatchCallOutput,
            global::tryAGI.OpenAI.MCPListTools? mcpListTools,
            global::tryAGI.OpenAI.MCPApprovalRequest? mcpApprovalRequest,
            global::tryAGI.OpenAI.MCPApprovalResponse? mcpApprovalResponse,
            global::tryAGI.OpenAI.MCPToolCall? mcpCall,
            global::tryAGI.OpenAI.CustomToolCallOutput? customToolCallOutput,
            global::tryAGI.OpenAI.CustomToolCall? customToolCall
            )
        {
            Type = type;

            Message1 = message1;
            Message2 = message2;
            FileSearchCall = fileSearchCall;
            ComputerCall = computerCall;
            ComputerCallOutput = computerCallOutput;
            WebSearchCall = webSearchCall;
            FunctionCall = functionCall;
            FunctionCallOutput = functionCallOutput;
            ToolSearchCall = toolSearchCall;
            ToolSearchOutput = toolSearchOutput;
            AdditionalTools = additionalTools;
            ConfigurationUpdate = configurationUpdate;
            Reasoning = reasoning;
            ReasoningDeadline = reasoningDeadline;
            CurrentTimeReminder = currentTimeReminder;
            ClockCall = clockCall;
            ClockCallOutput = clockCallOutput;
            Compaction = compaction;
            ImageGenerationCall = imageGenerationCall;
            CodeInterpreterCall = codeInterpreterCall;
            ShellCall = shellCall;
            ShellCallOutput = shellCallOutput;
            ApplyPatchCall = applyPatchCall;
            ApplyPatchCallOutput = applyPatchCallOutput;
            McpListTools = mcpListTools;
            McpApprovalRequest = mcpApprovalRequest;
            McpApprovalResponse = mcpApprovalResponse;
            McpCall = mcpCall;
            CustomToolCallOutput = customToolCallOutput;
            CustomToolCall = customToolCall;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            CustomToolCall as object ??
            CustomToolCallOutput as object ??
            McpCall as object ??
            McpApprovalResponse as object ??
            McpApprovalRequest as object ??
            McpListTools as object ??
            ApplyPatchCallOutput as object ??
            ApplyPatchCall as object ??
            ShellCallOutput as object ??
            ShellCall as object ??
            CodeInterpreterCall as object ??
            ImageGenerationCall as object ??
            Compaction as object ??
            ClockCallOutput as object ??
            ClockCall as object ??
            CurrentTimeReminder as object ??
            ReasoningDeadline as object ??
            Reasoning as object ??
            ConfigurationUpdate as object ??
            AdditionalTools as object ??
            ToolSearchOutput as object ??
            ToolSearchCall as object ??
            FunctionCallOutput as object ??
            FunctionCall as object ??
            WebSearchCall as object ??
            ComputerCallOutput as object ??
            ComputerCall as object ??
            FileSearchCall as object ??
            Message2 as object ??
            Message1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Message1?.ToString() ??
            Message2?.ToString() ??
            FileSearchCall?.ToString() ??
            ComputerCall?.ToString() ??
            ComputerCallOutput?.ToString() ??
            WebSearchCall?.ToString() ??
            FunctionCall?.ToString() ??
            FunctionCallOutput?.ToString() ??
            ToolSearchCall?.ToString() ??
            ToolSearchOutput?.ToString() ??
            AdditionalTools?.ToString() ??
            ConfigurationUpdate?.ToString() ??
            Reasoning?.ToString() ??
            ReasoningDeadline?.ToString() ??
            CurrentTimeReminder?.ToString() ??
            ClockCall?.ToString() ??
            ClockCallOutput?.ToString() ??
            Compaction?.ToString() ??
            ImageGenerationCall?.ToString() ??
            CodeInterpreterCall?.ToString() ??
            ShellCall?.ToString() ??
            ShellCallOutput?.ToString() ??
            ApplyPatchCall?.ToString() ??
            ApplyPatchCallOutput?.ToString() ??
            McpListTools?.ToString() ??
            McpApprovalRequest?.ToString() ??
            McpApprovalResponse?.ToString() ??
            McpCall?.ToString() ??
            CustomToolCallOutput?.ToString() ??
            CustomToolCall?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && IsMcpCall && !IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && IsCustomToolCallOutput && !IsCustomToolCall || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerCallOutput && !IsWebSearchCall && !IsFunctionCall && !IsFunctionCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsCustomToolCallOutput && IsCustomToolCall;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.InputMessage, TResult>? message1 = null,
            global::System.Func<global::tryAGI.OpenAI.OutputMessage, TResult>? message2 = null,
            global::System.Func<global::tryAGI.OpenAI.FileSearchToolCall, TResult>? fileSearchCall = null,
            global::System.Func<global::tryAGI.OpenAI.ComputerToolCall, TResult>? computerCall = null,
            global::System.Func<global::tryAGI.OpenAI.ComputerCallOutputItemParam, TResult>? computerCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.WebSearchToolCall, TResult>? webSearchCall = null,
            global::System.Func<global::tryAGI.OpenAI.FunctionToolCall, TResult>? functionCall = null,
            global::System.Func<global::tryAGI.OpenAI.FunctionCallOutputItemParam, TResult>? functionCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.ToolSearchCallItemParam, TResult>? toolSearchCall = null,
            global::System.Func<global::tryAGI.OpenAI.ToolSearchOutputItemParam, TResult>? toolSearchOutput = null,
            global::System.Func<global::tryAGI.OpenAI.AdditionalToolsItemParam, TResult>? additionalTools = null,
            global::System.Func<global::tryAGI.OpenAI.ResponseConfigurationUpdateItemParam, TResult>? configurationUpdate = null,
            global::System.Func<global::tryAGI.OpenAI.ReasoningItem, TResult>? reasoning = null,
            global::System.Func<global::tryAGI.OpenAI.ReasoningDeadlineItemParam, TResult>? reasoningDeadline = null,
            global::System.Func<global::tryAGI.OpenAI.CurrentTimeReminderItemParam, TResult>? currentTimeReminder = null,
            global::System.Func<global::tryAGI.OpenAI.ClockCallItemParam, TResult>? clockCall = null,
            global::System.Func<global::tryAGI.OpenAI.ClockCallOutputItemParam, TResult>? clockCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.CompactionSummaryItemParam, TResult>? compaction = null,
            global::System.Func<global::tryAGI.OpenAI.ImageGenToolCall, TResult>? imageGenerationCall = null,
            global::System.Func<global::tryAGI.OpenAI.CodeInterpreterToolCall, TResult>? codeInterpreterCall = null,
            global::System.Func<global::tryAGI.OpenAI.FunctionShellCallItemParam, TResult>? shellCall = null,
            global::System.Func<global::tryAGI.OpenAI.FunctionShellCallOutputItemParam, TResult>? shellCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.ApplyPatchToolCallItemParam, TResult>? applyPatchCall = null,
            global::System.Func<global::tryAGI.OpenAI.ApplyPatchToolCallOutputItemParam, TResult>? applyPatchCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.MCPListTools, TResult>? mcpListTools = null,
            global::System.Func<global::tryAGI.OpenAI.MCPApprovalRequest, TResult>? mcpApprovalRequest = null,
            global::System.Func<global::tryAGI.OpenAI.MCPApprovalResponse, TResult>? mcpApprovalResponse = null,
            global::System.Func<global::tryAGI.OpenAI.MCPToolCall, TResult>? mcpCall = null,
            global::System.Func<global::tryAGI.OpenAI.CustomToolCallOutput, TResult>? customToolCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.CustomToolCall, TResult>? customToolCall = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Message1 is { } __value0 && message1 != null)
            {
                return message1(__value0);
            }
            else if (Message2 is { } __value1 && message2 != null)
            {
                return message2(__value1);
            }
            else if (FileSearchCall is { } __value2 && fileSearchCall != null)
            {
                return fileSearchCall(__value2);
            }
            else if (ComputerCall is { } __value3 && computerCall != null)
            {
                return computerCall(__value3);
            }
            else if (ComputerCallOutput is { } __value4 && computerCallOutput != null)
            {
                return computerCallOutput(__value4);
            }
            else if (WebSearchCall is { } __value5 && webSearchCall != null)
            {
                return webSearchCall(__value5);
            }
            else if (FunctionCall is { } __value6 && functionCall != null)
            {
                return functionCall(__value6);
            }
            else if (FunctionCallOutput is { } __value7 && functionCallOutput != null)
            {
                return functionCallOutput(__value7);
            }
            else if (ToolSearchCall is { } __value8 && toolSearchCall != null)
            {
                return toolSearchCall(__value8);
            }
            else if (ToolSearchOutput is { } __value9 && toolSearchOutput != null)
            {
                return toolSearchOutput(__value9);
            }
            else if (AdditionalTools is { } __value10 && additionalTools != null)
            {
                return additionalTools(__value10);
            }
            else if (ConfigurationUpdate is { } __value11 && configurationUpdate != null)
            {
                return configurationUpdate(__value11);
            }
            else if (Reasoning is { } __value12 && reasoning != null)
            {
                return reasoning(__value12);
            }
            else if (ReasoningDeadline is { } __value13 && reasoningDeadline != null)
            {
                return reasoningDeadline(__value13);
            }
            else if (CurrentTimeReminder is { } __value14 && currentTimeReminder != null)
            {
                return currentTimeReminder(__value14);
            }
            else if (ClockCall is { } __value15 && clockCall != null)
            {
                return clockCall(__value15);
            }
            else if (ClockCallOutput is { } __value16 && clockCallOutput != null)
            {
                return clockCallOutput(__value16);
            }
            else if (Compaction is { } __value17 && compaction != null)
            {
                return compaction(__value17);
            }
            else if (ImageGenerationCall is { } __value18 && imageGenerationCall != null)
            {
                return imageGenerationCall(__value18);
            }
            else if (CodeInterpreterCall is { } __value19 && codeInterpreterCall != null)
            {
                return codeInterpreterCall(__value19);
            }
            else if (ShellCall is { } __value20 && shellCall != null)
            {
                return shellCall(__value20);
            }
            else if (ShellCallOutput is { } __value21 && shellCallOutput != null)
            {
                return shellCallOutput(__value21);
            }
            else if (ApplyPatchCall is { } __value22 && applyPatchCall != null)
            {
                return applyPatchCall(__value22);
            }
            else if (ApplyPatchCallOutput is { } __value23 && applyPatchCallOutput != null)
            {
                return applyPatchCallOutput(__value23);
            }
            else if (McpListTools is { } __value24 && mcpListTools != null)
            {
                return mcpListTools(__value24);
            }
            else if (McpApprovalRequest is { } __value25 && mcpApprovalRequest != null)
            {
                return mcpApprovalRequest(__value25);
            }
            else if (McpApprovalResponse is { } __value26 && mcpApprovalResponse != null)
            {
                return mcpApprovalResponse(__value26);
            }
            else if (McpCall is { } __value27 && mcpCall != null)
            {
                return mcpCall(__value27);
            }
            else if (CustomToolCallOutput is { } __value28 && customToolCallOutput != null)
            {
                return customToolCallOutput(__value28);
            }
            else if (CustomToolCall is { } __value29 && customToolCall != null)
            {
                return customToolCall(__value29);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.InputMessage>? message1 = null,

            global::System.Action<global::tryAGI.OpenAI.OutputMessage>? message2 = null,

            global::System.Action<global::tryAGI.OpenAI.FileSearchToolCall>? fileSearchCall = null,

            global::System.Action<global::tryAGI.OpenAI.ComputerToolCall>? computerCall = null,

            global::System.Action<global::tryAGI.OpenAI.ComputerCallOutputItemParam>? computerCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.WebSearchToolCall>? webSearchCall = null,

            global::System.Action<global::tryAGI.OpenAI.FunctionToolCall>? functionCall = null,

            global::System.Action<global::tryAGI.OpenAI.FunctionCallOutputItemParam>? functionCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.ToolSearchCallItemParam>? toolSearchCall = null,

            global::System.Action<global::tryAGI.OpenAI.ToolSearchOutputItemParam>? toolSearchOutput = null,

            global::System.Action<global::tryAGI.OpenAI.AdditionalToolsItemParam>? additionalTools = null,

            global::System.Action<global::tryAGI.OpenAI.ResponseConfigurationUpdateItemParam>? configurationUpdate = null,

            global::System.Action<global::tryAGI.OpenAI.ReasoningItem>? reasoning = null,

            global::System.Action<global::tryAGI.OpenAI.ReasoningDeadlineItemParam>? reasoningDeadline = null,

            global::System.Action<global::tryAGI.OpenAI.CurrentTimeReminderItemParam>? currentTimeReminder = null,

            global::System.Action<global::tryAGI.OpenAI.ClockCallItemParam>? clockCall = null,

            global::System.Action<global::tryAGI.OpenAI.ClockCallOutputItemParam>? clockCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.CompactionSummaryItemParam>? compaction = null,

            global::System.Action<global::tryAGI.OpenAI.ImageGenToolCall>? imageGenerationCall = null,

            global::System.Action<global::tryAGI.OpenAI.CodeInterpreterToolCall>? codeInterpreterCall = null,

            global::System.Action<global::tryAGI.OpenAI.FunctionShellCallItemParam>? shellCall = null,

            global::System.Action<global::tryAGI.OpenAI.FunctionShellCallOutputItemParam>? shellCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.ApplyPatchToolCallItemParam>? applyPatchCall = null,

            global::System.Action<global::tryAGI.OpenAI.ApplyPatchToolCallOutputItemParam>? applyPatchCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.MCPListTools>? mcpListTools = null,

            global::System.Action<global::tryAGI.OpenAI.MCPApprovalRequest>? mcpApprovalRequest = null,

            global::System.Action<global::tryAGI.OpenAI.MCPApprovalResponse>? mcpApprovalResponse = null,

            global::System.Action<global::tryAGI.OpenAI.MCPToolCall>? mcpCall = null,

            global::System.Action<global::tryAGI.OpenAI.CustomToolCallOutput>? customToolCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.CustomToolCall>? customToolCall = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Message1 is { } __value0)
            {
                message1?.Invoke(__value0);
            }
            else if (Message2 is { } __value1)
            {
                message2?.Invoke(__value1);
            }
            else if (FileSearchCall is { } __value2)
            {
                fileSearchCall?.Invoke(__value2);
            }
            else if (ComputerCall is { } __value3)
            {
                computerCall?.Invoke(__value3);
            }
            else if (ComputerCallOutput is { } __value4)
            {
                computerCallOutput?.Invoke(__value4);
            }
            else if (WebSearchCall is { } __value5)
            {
                webSearchCall?.Invoke(__value5);
            }
            else if (FunctionCall is { } __value6)
            {
                functionCall?.Invoke(__value6);
            }
            else if (FunctionCallOutput is { } __value7)
            {
                functionCallOutput?.Invoke(__value7);
            }
            else if (ToolSearchCall is { } __value8)
            {
                toolSearchCall?.Invoke(__value8);
            }
            else if (ToolSearchOutput is { } __value9)
            {
                toolSearchOutput?.Invoke(__value9);
            }
            else if (AdditionalTools is { } __value10)
            {
                additionalTools?.Invoke(__value10);
            }
            else if (ConfigurationUpdate is { } __value11)
            {
                configurationUpdate?.Invoke(__value11);
            }
            else if (Reasoning is { } __value12)
            {
                reasoning?.Invoke(__value12);
            }
            else if (ReasoningDeadline is { } __value13)
            {
                reasoningDeadline?.Invoke(__value13);
            }
            else if (CurrentTimeReminder is { } __value14)
            {
                currentTimeReminder?.Invoke(__value14);
            }
            else if (ClockCall is { } __value15)
            {
                clockCall?.Invoke(__value15);
            }
            else if (ClockCallOutput is { } __value16)
            {
                clockCallOutput?.Invoke(__value16);
            }
            else if (Compaction is { } __value17)
            {
                compaction?.Invoke(__value17);
            }
            else if (ImageGenerationCall is { } __value18)
            {
                imageGenerationCall?.Invoke(__value18);
            }
            else if (CodeInterpreterCall is { } __value19)
            {
                codeInterpreterCall?.Invoke(__value19);
            }
            else if (ShellCall is { } __value20)
            {
                shellCall?.Invoke(__value20);
            }
            else if (ShellCallOutput is { } __value21)
            {
                shellCallOutput?.Invoke(__value21);
            }
            else if (ApplyPatchCall is { } __value22)
            {
                applyPatchCall?.Invoke(__value22);
            }
            else if (ApplyPatchCallOutput is { } __value23)
            {
                applyPatchCallOutput?.Invoke(__value23);
            }
            else if (McpListTools is { } __value24)
            {
                mcpListTools?.Invoke(__value24);
            }
            else if (McpApprovalRequest is { } __value25)
            {
                mcpApprovalRequest?.Invoke(__value25);
            }
            else if (McpApprovalResponse is { } __value26)
            {
                mcpApprovalResponse?.Invoke(__value26);
            }
            else if (McpCall is { } __value27)
            {
                mcpCall?.Invoke(__value27);
            }
            else if (CustomToolCallOutput is { } __value28)
            {
                customToolCallOutput?.Invoke(__value28);
            }
            else if (CustomToolCall is { } __value29)
            {
                customToolCall?.Invoke(__value29);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.InputMessage>? message1 = null,
            global::System.Action<global::tryAGI.OpenAI.OutputMessage>? message2 = null,
            global::System.Action<global::tryAGI.OpenAI.FileSearchToolCall>? fileSearchCall = null,
            global::System.Action<global::tryAGI.OpenAI.ComputerToolCall>? computerCall = null,
            global::System.Action<global::tryAGI.OpenAI.ComputerCallOutputItemParam>? computerCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.WebSearchToolCall>? webSearchCall = null,
            global::System.Action<global::tryAGI.OpenAI.FunctionToolCall>? functionCall = null,
            global::System.Action<global::tryAGI.OpenAI.FunctionCallOutputItemParam>? functionCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.ToolSearchCallItemParam>? toolSearchCall = null,
            global::System.Action<global::tryAGI.OpenAI.ToolSearchOutputItemParam>? toolSearchOutput = null,
            global::System.Action<global::tryAGI.OpenAI.AdditionalToolsItemParam>? additionalTools = null,
            global::System.Action<global::tryAGI.OpenAI.ResponseConfigurationUpdateItemParam>? configurationUpdate = null,
            global::System.Action<global::tryAGI.OpenAI.ReasoningItem>? reasoning = null,
            global::System.Action<global::tryAGI.OpenAI.ReasoningDeadlineItemParam>? reasoningDeadline = null,
            global::System.Action<global::tryAGI.OpenAI.CurrentTimeReminderItemParam>? currentTimeReminder = null,
            global::System.Action<global::tryAGI.OpenAI.ClockCallItemParam>? clockCall = null,
            global::System.Action<global::tryAGI.OpenAI.ClockCallOutputItemParam>? clockCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.CompactionSummaryItemParam>? compaction = null,
            global::System.Action<global::tryAGI.OpenAI.ImageGenToolCall>? imageGenerationCall = null,
            global::System.Action<global::tryAGI.OpenAI.CodeInterpreterToolCall>? codeInterpreterCall = null,
            global::System.Action<global::tryAGI.OpenAI.FunctionShellCallItemParam>? shellCall = null,
            global::System.Action<global::tryAGI.OpenAI.FunctionShellCallOutputItemParam>? shellCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.ApplyPatchToolCallItemParam>? applyPatchCall = null,
            global::System.Action<global::tryAGI.OpenAI.ApplyPatchToolCallOutputItemParam>? applyPatchCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.MCPListTools>? mcpListTools = null,
            global::System.Action<global::tryAGI.OpenAI.MCPApprovalRequest>? mcpApprovalRequest = null,
            global::System.Action<global::tryAGI.OpenAI.MCPApprovalResponse>? mcpApprovalResponse = null,
            global::System.Action<global::tryAGI.OpenAI.MCPToolCall>? mcpCall = null,
            global::System.Action<global::tryAGI.OpenAI.CustomToolCallOutput>? customToolCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.CustomToolCall>? customToolCall = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Message1 is { } __value0)
            {
                message1?.Invoke(__value0);
            }
            else if (Message2 is { } __value1)
            {
                message2?.Invoke(__value1);
            }
            else if (FileSearchCall is { } __value2)
            {
                fileSearchCall?.Invoke(__value2);
            }
            else if (ComputerCall is { } __value3)
            {
                computerCall?.Invoke(__value3);
            }
            else if (ComputerCallOutput is { } __value4)
            {
                computerCallOutput?.Invoke(__value4);
            }
            else if (WebSearchCall is { } __value5)
            {
                webSearchCall?.Invoke(__value5);
            }
            else if (FunctionCall is { } __value6)
            {
                functionCall?.Invoke(__value6);
            }
            else if (FunctionCallOutput is { } __value7)
            {
                functionCallOutput?.Invoke(__value7);
            }
            else if (ToolSearchCall is { } __value8)
            {
                toolSearchCall?.Invoke(__value8);
            }
            else if (ToolSearchOutput is { } __value9)
            {
                toolSearchOutput?.Invoke(__value9);
            }
            else if (AdditionalTools is { } __value10)
            {
                additionalTools?.Invoke(__value10);
            }
            else if (ConfigurationUpdate is { } __value11)
            {
                configurationUpdate?.Invoke(__value11);
            }
            else if (Reasoning is { } __value12)
            {
                reasoning?.Invoke(__value12);
            }
            else if (ReasoningDeadline is { } __value13)
            {
                reasoningDeadline?.Invoke(__value13);
            }
            else if (CurrentTimeReminder is { } __value14)
            {
                currentTimeReminder?.Invoke(__value14);
            }
            else if (ClockCall is { } __value15)
            {
                clockCall?.Invoke(__value15);
            }
            else if (ClockCallOutput is { } __value16)
            {
                clockCallOutput?.Invoke(__value16);
            }
            else if (Compaction is { } __value17)
            {
                compaction?.Invoke(__value17);
            }
            else if (ImageGenerationCall is { } __value18)
            {
                imageGenerationCall?.Invoke(__value18);
            }
            else if (CodeInterpreterCall is { } __value19)
            {
                codeInterpreterCall?.Invoke(__value19);
            }
            else if (ShellCall is { } __value20)
            {
                shellCall?.Invoke(__value20);
            }
            else if (ShellCallOutput is { } __value21)
            {
                shellCallOutput?.Invoke(__value21);
            }
            else if (ApplyPatchCall is { } __value22)
            {
                applyPatchCall?.Invoke(__value22);
            }
            else if (ApplyPatchCallOutput is { } __value23)
            {
                applyPatchCallOutput?.Invoke(__value23);
            }
            else if (McpListTools is { } __value24)
            {
                mcpListTools?.Invoke(__value24);
            }
            else if (McpApprovalRequest is { } __value25)
            {
                mcpApprovalRequest?.Invoke(__value25);
            }
            else if (McpApprovalResponse is { } __value26)
            {
                mcpApprovalResponse?.Invoke(__value26);
            }
            else if (McpCall is { } __value27)
            {
                mcpCall?.Invoke(__value27);
            }
            else if (CustomToolCallOutput is { } __value28)
            {
                customToolCallOutput?.Invoke(__value28);
            }
            else if (CustomToolCall is { } __value29)
            {
                customToolCall?.Invoke(__value29);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Message1,
                typeof(global::tryAGI.OpenAI.InputMessage),
                Message2,
                typeof(global::tryAGI.OpenAI.OutputMessage),
                FileSearchCall,
                typeof(global::tryAGI.OpenAI.FileSearchToolCall),
                ComputerCall,
                typeof(global::tryAGI.OpenAI.ComputerToolCall),
                ComputerCallOutput,
                typeof(global::tryAGI.OpenAI.ComputerCallOutputItemParam),
                WebSearchCall,
                typeof(global::tryAGI.OpenAI.WebSearchToolCall),
                FunctionCall,
                typeof(global::tryAGI.OpenAI.FunctionToolCall),
                FunctionCallOutput,
                typeof(global::tryAGI.OpenAI.FunctionCallOutputItemParam),
                ToolSearchCall,
                typeof(global::tryAGI.OpenAI.ToolSearchCallItemParam),
                ToolSearchOutput,
                typeof(global::tryAGI.OpenAI.ToolSearchOutputItemParam),
                AdditionalTools,
                typeof(global::tryAGI.OpenAI.AdditionalToolsItemParam),
                ConfigurationUpdate,
                typeof(global::tryAGI.OpenAI.ResponseConfigurationUpdateItemParam),
                Reasoning,
                typeof(global::tryAGI.OpenAI.ReasoningItem),
                ReasoningDeadline,
                typeof(global::tryAGI.OpenAI.ReasoningDeadlineItemParam),
                CurrentTimeReminder,
                typeof(global::tryAGI.OpenAI.CurrentTimeReminderItemParam),
                ClockCall,
                typeof(global::tryAGI.OpenAI.ClockCallItemParam),
                ClockCallOutput,
                typeof(global::tryAGI.OpenAI.ClockCallOutputItemParam),
                Compaction,
                typeof(global::tryAGI.OpenAI.CompactionSummaryItemParam),
                ImageGenerationCall,
                typeof(global::tryAGI.OpenAI.ImageGenToolCall),
                CodeInterpreterCall,
                typeof(global::tryAGI.OpenAI.CodeInterpreterToolCall),
                ShellCall,
                typeof(global::tryAGI.OpenAI.FunctionShellCallItemParam),
                ShellCallOutput,
                typeof(global::tryAGI.OpenAI.FunctionShellCallOutputItemParam),
                ApplyPatchCall,
                typeof(global::tryAGI.OpenAI.ApplyPatchToolCallItemParam),
                ApplyPatchCallOutput,
                typeof(global::tryAGI.OpenAI.ApplyPatchToolCallOutputItemParam),
                McpListTools,
                typeof(global::tryAGI.OpenAI.MCPListTools),
                McpApprovalRequest,
                typeof(global::tryAGI.OpenAI.MCPApprovalRequest),
                McpApprovalResponse,
                typeof(global::tryAGI.OpenAI.MCPApprovalResponse),
                McpCall,
                typeof(global::tryAGI.OpenAI.MCPToolCall),
                CustomToolCallOutput,
                typeof(global::tryAGI.OpenAI.CustomToolCallOutput),
                CustomToolCall,
                typeof(global::tryAGI.OpenAI.CustomToolCall),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(Item other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.InputMessage?>.Default.Equals(Message1, other.Message1) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.OutputMessage?>.Default.Equals(Message2, other.Message2) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.FileSearchToolCall?>.Default.Equals(FileSearchCall, other.FileSearchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ComputerToolCall?>.Default.Equals(ComputerCall, other.ComputerCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ComputerCallOutputItemParam?>.Default.Equals(ComputerCallOutput, other.ComputerCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.WebSearchToolCall?>.Default.Equals(WebSearchCall, other.WebSearchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.FunctionToolCall?>.Default.Equals(FunctionCall, other.FunctionCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.FunctionCallOutputItemParam?>.Default.Equals(FunctionCallOutput, other.FunctionCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ToolSearchCallItemParam?>.Default.Equals(ToolSearchCall, other.ToolSearchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ToolSearchOutputItemParam?>.Default.Equals(ToolSearchOutput, other.ToolSearchOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.AdditionalToolsItemParam?>.Default.Equals(AdditionalTools, other.AdditionalTools) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ResponseConfigurationUpdateItemParam?>.Default.Equals(ConfigurationUpdate, other.ConfigurationUpdate) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ReasoningItem?>.Default.Equals(Reasoning, other.Reasoning) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ReasoningDeadlineItemParam?>.Default.Equals(ReasoningDeadline, other.ReasoningDeadline) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.CurrentTimeReminderItemParam?>.Default.Equals(CurrentTimeReminder, other.CurrentTimeReminder) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ClockCallItemParam?>.Default.Equals(ClockCall, other.ClockCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ClockCallOutputItemParam?>.Default.Equals(ClockCallOutput, other.ClockCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.CompactionSummaryItemParam?>.Default.Equals(Compaction, other.Compaction) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ImageGenToolCall?>.Default.Equals(ImageGenerationCall, other.ImageGenerationCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.CodeInterpreterToolCall?>.Default.Equals(CodeInterpreterCall, other.CodeInterpreterCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.FunctionShellCallItemParam?>.Default.Equals(ShellCall, other.ShellCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.FunctionShellCallOutputItemParam?>.Default.Equals(ShellCallOutput, other.ShellCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ApplyPatchToolCallItemParam?>.Default.Equals(ApplyPatchCall, other.ApplyPatchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ApplyPatchToolCallOutputItemParam?>.Default.Equals(ApplyPatchCallOutput, other.ApplyPatchCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.MCPListTools?>.Default.Equals(McpListTools, other.McpListTools) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.MCPApprovalRequest?>.Default.Equals(McpApprovalRequest, other.McpApprovalRequest) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.MCPApprovalResponse?>.Default.Equals(McpApprovalResponse, other.McpApprovalResponse) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.MCPToolCall?>.Default.Equals(McpCall, other.McpCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.CustomToolCallOutput?>.Default.Equals(CustomToolCallOutput, other.CustomToolCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.CustomToolCall?>.Default.Equals(CustomToolCall, other.CustomToolCall)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Item obj1, Item obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Item>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Item obj1, Item obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Item o && Equals(o);
        }
    }
}
