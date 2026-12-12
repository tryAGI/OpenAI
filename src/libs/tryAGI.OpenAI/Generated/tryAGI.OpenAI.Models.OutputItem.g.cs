#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct OutputItem : global::System.IEquatable<OutputItem>
    {
        /// <summary>
        /// An output message from the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.OutputMessage? Message { get; init; }
#else
        public global::tryAGI.OpenAI.OutputMessage? Message { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Message))]
#endif
        public bool IsMessage => Message != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMessage(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.OutputMessage? value)
        {
            value = Message;
            return IsMessage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.OutputMessage PickMessage() => Message is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Message' but the value was {ToString()}.");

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
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.FunctionToolCallOutputResource? FunctionToolCallResource { get; init; }
#else
        public global::tryAGI.OpenAI.FunctionToolCallOutputResource? FunctionToolCallResource { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FunctionToolCallResource))]
#endif
        public bool IsFunctionToolCallResource => FunctionToolCallResource != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFunctionToolCallResource(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.FunctionToolCallOutputResource? value)
        {
            value = FunctionToolCallResource;
            return IsFunctionToolCallResource;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.FunctionToolCallOutputResource PickFunctionToolCallResource() => FunctionToolCallResource is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FunctionToolCallResource' but the value was {ToString()}.");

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
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ComputerToolCallOutputResource? ComputerToolCallResource { get; init; }
#else
        public global::tryAGI.OpenAI.ComputerToolCallOutputResource? ComputerToolCallResource { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ComputerToolCallResource))]
#endif
        public bool IsComputerToolCallResource => ComputerToolCallResource != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickComputerToolCallResource(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ComputerToolCallOutputResource? value)
        {
            value = ComputerToolCallResource;
            return IsComputerToolCallResource;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ComputerToolCallOutputResource PickComputerToolCallResource() => ComputerToolCallResource is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ComputerToolCallResource' but the value was {ToString()}.");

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
        /// The UTC deadline for the current turn of persistent reasoning.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ReasoningDeadline? ReasoningDeadline { get; init; }
#else
        public global::tryAGI.OpenAI.ReasoningDeadline? ReasoningDeadline { get; }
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
            out global::tryAGI.OpenAI.ReasoningDeadline? value)
        {
            value = ReasoningDeadline;
            return IsReasoningDeadline;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ReasoningDeadline PickReasoningDeadline() => ReasoningDeadline is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ReasoningDeadline' but the value was {ToString()}.");

        /// <summary>
        /// A reminder of the current UTC time that the server supplied to the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.CurrentTimeReminder? CurrentTimeReminder { get; init; }
#else
        public global::tryAGI.OpenAI.CurrentTimeReminder? CurrentTimeReminder { get; }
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
            out global::tryAGI.OpenAI.CurrentTimeReminder? value)
        {
            value = CurrentTimeReminder;
            return IsCurrentTimeReminder;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.CurrentTimeReminder PickCurrentTimeReminder() => CurrentTimeReminder is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CurrentTimeReminder' but the value was {ToString()}.");

        /// <summary>
        /// A call to the hosted clock. The server provides the result automatically.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ClockCall? ClockCall { get; init; }
#else
        public global::tryAGI.OpenAI.ClockCall? ClockCall { get; }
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
            out global::tryAGI.OpenAI.ClockCall? value)
        {
            value = ClockCall;
            return IsClockCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ClockCall PickClockCall() => ClockCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ClockCall' but the value was {ToString()}.");

        /// <summary>
        /// The UTC time returned by the hosted clock for the matching `call_id`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ClockCallOutput? ClockCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.ClockCallOutput? ClockCallOutput { get; }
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
            out global::tryAGI.OpenAI.ClockCallOutput? value)
        {
            value = ClockCallOutput;
            return IsClockCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ClockCallOutput PickClockCallOutput() => ClockCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ClockCallOutput' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.Program? Program { get; init; }
#else
        public global::tryAGI.OpenAI.Program? Program { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Program))]
#endif
        public bool IsProgram => Program != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickProgram(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.Program? value)
        {
            value = Program;
            return IsProgram;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.Program PickProgram() => Program is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Program' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ProgramOutput? ProgramOutput { get; init; }
#else
        public global::tryAGI.OpenAI.ProgramOutput? ProgramOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ProgramOutput))]
#endif
        public bool IsProgramOutput => ProgramOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickProgramOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ProgramOutput? value)
        {
            value = ProgramOutput;
            return IsProgramOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ProgramOutput PickProgramOutput() => ProgramOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ProgramOutput' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ToolSearchCall? ToolSearchCall { get; init; }
#else
        public global::tryAGI.OpenAI.ToolSearchCall? ToolSearchCall { get; }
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
            out global::tryAGI.OpenAI.ToolSearchCall? value)
        {
            value = ToolSearchCall;
            return IsToolSearchCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ToolSearchCall PickToolSearchCall() => ToolSearchCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolSearchCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ToolSearchOutput? ToolSearchOutput { get; init; }
#else
        public global::tryAGI.OpenAI.ToolSearchOutput? ToolSearchOutput { get; }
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
            out global::tryAGI.OpenAI.ToolSearchOutput? value)
        {
            value = ToolSearchOutput;
            return IsToolSearchOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ToolSearchOutput PickToolSearchOutput() => ToolSearchOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolSearchOutput' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.AdditionalTools? AdditionalTools { get; init; }
#else
        public global::tryAGI.OpenAI.AdditionalTools? AdditionalTools { get; }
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
            out global::tryAGI.OpenAI.AdditionalTools? value)
        {
            value = AdditionalTools;
            return IsAdditionalTools;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.AdditionalTools PickAdditionalTools() => AdditionalTools is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AdditionalTools' but the value was {ToString()}.");

        /// <summary>
        /// A compaction item generated by the [`v1/responses/compact` API](https://developers.openai.com/api/reference/resources/responses/methods/compact).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.CompactionBody? Compaction { get; init; }
#else
        public global::tryAGI.OpenAI.CompactionBody? Compaction { get; }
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
            out global::tryAGI.OpenAI.CompactionBody? value)
        {
            value = Compaction;
            return IsCompaction;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.CompactionBody PickCompaction() => Compaction is { } value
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
        /// A tool call that executes one or more shell commands in a managed environment.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.FunctionShellCall? ShellCall { get; init; }
#else
        public global::tryAGI.OpenAI.FunctionShellCall? ShellCall { get; }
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
            out global::tryAGI.OpenAI.FunctionShellCall? value)
        {
            value = ShellCall;
            return IsShellCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.FunctionShellCall PickShellCall() => ShellCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ShellCall' but the value was {ToString()}.");

        /// <summary>
        /// The output of a shell tool call that was emitted.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.FunctionShellCallOutput? ShellCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.FunctionShellCallOutput? ShellCallOutput { get; }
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
            out global::tryAGI.OpenAI.FunctionShellCallOutput? value)
        {
            value = ShellCallOutput;
            return IsShellCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.FunctionShellCallOutput PickShellCallOutput() => ShellCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ShellCallOutput' but the value was {ToString()}.");

        /// <summary>
        /// A tool call that applies file diffs by creating, deleting, or updating files.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ApplyPatchToolCall? ApplyPatchCall { get; init; }
#else
        public global::tryAGI.OpenAI.ApplyPatchToolCall? ApplyPatchCall { get; }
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
            out global::tryAGI.OpenAI.ApplyPatchToolCall? value)
        {
            value = ApplyPatchCall;
            return IsApplyPatchCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ApplyPatchToolCall PickApplyPatchCall() => ApplyPatchCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ApplyPatchCall' but the value was {ToString()}.");

        /// <summary>
        /// The output emitted by an apply patch tool call.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ApplyPatchToolCallOutput? ApplyPatchCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.ApplyPatchToolCallOutput? ApplyPatchCallOutput { get; }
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
            out global::tryAGI.OpenAI.ApplyPatchToolCallOutput? value)
        {
            value = ApplyPatchCallOutput;
            return IsApplyPatchCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ApplyPatchToolCallOutput PickApplyPatchCallOutput() => ApplyPatchCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ApplyPatchCallOutput' but the value was {ToString()}.");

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
        public global::tryAGI.OpenAI.MCPApprovalResponseResource? McpApprovalResponse { get; init; }
#else
        public global::tryAGI.OpenAI.MCPApprovalResponseResource? McpApprovalResponse { get; }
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
            out global::tryAGI.OpenAI.MCPApprovalResponseResource? value)
        {
            value = McpApprovalResponse;
            return IsMcpApprovalResponse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.MCPApprovalResponseResource PickMcpApprovalResponse() => McpApprovalResponse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpApprovalResponse' but the value was {ToString()}.");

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
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.CustomToolCallOutputResource? ResponseCustomToolCallOutputItem { get; init; }
#else
        public global::tryAGI.OpenAI.CustomToolCallOutputResource? ResponseCustomToolCallOutputItem { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ResponseCustomToolCallOutputItem))]
#endif
        public bool IsResponseCustomToolCallOutputItem => ResponseCustomToolCallOutputItem != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickResponseCustomToolCallOutputItem(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.CustomToolCallOutputResource? value)
        {
            value = ResponseCustomToolCallOutputItem;
            return IsResponseCustomToolCallOutputItem;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.CustomToolCallOutputResource PickResponseCustomToolCallOutputItem() => ResponseCustomToolCallOutputItem is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ResponseCustomToolCallOutputItem' but the value was {ToString()}.");

        /// <summary>
        /// A request to return the source video's metadata.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.VideoMetadataCall? VideoMetadataCall { get; init; }
#else
        public global::tryAGI.OpenAI.VideoMetadataCall? VideoMetadataCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VideoMetadataCall))]
#endif
        public bool IsVideoMetadataCall => VideoMetadataCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVideoMetadataCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.VideoMetadataCall? value)
        {
            value = VideoMetadataCall;
            return IsVideoMetadataCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.VideoMetadataCall PickVideoMetadataCall() => VideoMetadataCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VideoMetadataCall' but the value was {ToString()}.");

        /// <summary>
        /// Metadata returned in response to a video call.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.VideoMetadataCallOutput? VideoMetadataCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.VideoMetadataCallOutput? VideoMetadataCallOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VideoMetadataCallOutput))]
#endif
        public bool IsVideoMetadataCallOutput => VideoMetadataCallOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVideoMetadataCallOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.VideoMetadataCallOutput? value)
        {
            value = VideoMetadataCallOutput;
            return IsVideoMetadataCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.VideoMetadataCallOutput PickVideoMetadataCallOutput() => VideoMetadataCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VideoMetadataCallOutput' but the value was {ToString()}.");

        /// <summary>
        /// A request to read an interval of video.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.VideoReadCall? VideoReadCall { get; init; }
#else
        public global::tryAGI.OpenAI.VideoReadCall? VideoReadCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VideoReadCall))]
#endif
        public bool IsVideoReadCall => VideoReadCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVideoReadCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.VideoReadCall? value)
        {
            value = VideoReadCall;
            return IsVideoReadCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.VideoReadCall PickVideoReadCall() => VideoReadCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VideoReadCall' but the value was {ToString()}.");

        /// <summary>
        /// Frames, audio, or a diagnostic returned in response to a video read call.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.VideoReadCallOutput? VideoReadCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.VideoReadCallOutput? VideoReadCallOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VideoReadCallOutput))]
#endif
        public bool IsVideoReadCallOutput => VideoReadCallOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVideoReadCallOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.VideoReadCallOutput? value)
        {
            value = VideoReadCallOutput;
            return IsVideoReadCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.VideoReadCallOutput PickVideoReadCallOutput() => VideoReadCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VideoReadCallOutput' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.OutputMessage value) => new OutputItem((global::tryAGI.OpenAI.OutputMessage?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.OutputMessage?(OutputItem @this) => @this.Message;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.OutputMessage? value)
        {
            Message = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromMessage(global::tryAGI.OpenAI.OutputMessage? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.FileSearchToolCall value) => new OutputItem((global::tryAGI.OpenAI.FileSearchToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.FileSearchToolCall?(OutputItem @this) => @this.FileSearchCall;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.FileSearchToolCall? value)
        {
            FileSearchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromFileSearchCall(global::tryAGI.OpenAI.FileSearchToolCall? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.FunctionToolCall value) => new OutputItem((global::tryAGI.OpenAI.FunctionToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.FunctionToolCall?(OutputItem @this) => @this.FunctionCall;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.FunctionToolCall? value)
        {
            FunctionCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromFunctionCall(global::tryAGI.OpenAI.FunctionToolCall? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.FunctionToolCallOutputResource value) => new OutputItem((global::tryAGI.OpenAI.FunctionToolCallOutputResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.FunctionToolCallOutputResource?(OutputItem @this) => @this.FunctionToolCallResource;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.FunctionToolCallOutputResource? value)
        {
            FunctionToolCallResource = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromFunctionToolCallResource(global::tryAGI.OpenAI.FunctionToolCallOutputResource? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.WebSearchToolCall value) => new OutputItem((global::tryAGI.OpenAI.WebSearchToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.WebSearchToolCall?(OutputItem @this) => @this.WebSearchCall;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.WebSearchToolCall? value)
        {
            WebSearchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromWebSearchCall(global::tryAGI.OpenAI.WebSearchToolCall? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.ComputerToolCall value) => new OutputItem((global::tryAGI.OpenAI.ComputerToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ComputerToolCall?(OutputItem @this) => @this.ComputerCall;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.ComputerToolCall? value)
        {
            ComputerCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromComputerCall(global::tryAGI.OpenAI.ComputerToolCall? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.ComputerToolCallOutputResource value) => new OutputItem((global::tryAGI.OpenAI.ComputerToolCallOutputResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ComputerToolCallOutputResource?(OutputItem @this) => @this.ComputerToolCallResource;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.ComputerToolCallOutputResource? value)
        {
            ComputerToolCallResource = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromComputerToolCallResource(global::tryAGI.OpenAI.ComputerToolCallOutputResource? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.ReasoningItem value) => new OutputItem((global::tryAGI.OpenAI.ReasoningItem?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ReasoningItem?(OutputItem @this) => @this.Reasoning;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.ReasoningItem? value)
        {
            Reasoning = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromReasoning(global::tryAGI.OpenAI.ReasoningItem? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.ReasoningDeadline value) => new OutputItem((global::tryAGI.OpenAI.ReasoningDeadline?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ReasoningDeadline?(OutputItem @this) => @this.ReasoningDeadline;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.ReasoningDeadline? value)
        {
            ReasoningDeadline = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromReasoningDeadline(global::tryAGI.OpenAI.ReasoningDeadline? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.CurrentTimeReminder value) => new OutputItem((global::tryAGI.OpenAI.CurrentTimeReminder?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.CurrentTimeReminder?(OutputItem @this) => @this.CurrentTimeReminder;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.CurrentTimeReminder? value)
        {
            CurrentTimeReminder = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromCurrentTimeReminder(global::tryAGI.OpenAI.CurrentTimeReminder? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.ClockCall value) => new OutputItem((global::tryAGI.OpenAI.ClockCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ClockCall?(OutputItem @this) => @this.ClockCall;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.ClockCall? value)
        {
            ClockCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromClockCall(global::tryAGI.OpenAI.ClockCall? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.ClockCallOutput value) => new OutputItem((global::tryAGI.OpenAI.ClockCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ClockCallOutput?(OutputItem @this) => @this.ClockCallOutput;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.ClockCallOutput? value)
        {
            ClockCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromClockCallOutput(global::tryAGI.OpenAI.ClockCallOutput? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.Program value) => new OutputItem((global::tryAGI.OpenAI.Program?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.Program?(OutputItem @this) => @this.Program;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.Program? value)
        {
            Program = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromProgram(global::tryAGI.OpenAI.Program? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.ProgramOutput value) => new OutputItem((global::tryAGI.OpenAI.ProgramOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ProgramOutput?(OutputItem @this) => @this.ProgramOutput;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.ProgramOutput? value)
        {
            ProgramOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromProgramOutput(global::tryAGI.OpenAI.ProgramOutput? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.ToolSearchCall value) => new OutputItem((global::tryAGI.OpenAI.ToolSearchCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ToolSearchCall?(OutputItem @this) => @this.ToolSearchCall;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.ToolSearchCall? value)
        {
            ToolSearchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromToolSearchCall(global::tryAGI.OpenAI.ToolSearchCall? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.ToolSearchOutput value) => new OutputItem((global::tryAGI.OpenAI.ToolSearchOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ToolSearchOutput?(OutputItem @this) => @this.ToolSearchOutput;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.ToolSearchOutput? value)
        {
            ToolSearchOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromToolSearchOutput(global::tryAGI.OpenAI.ToolSearchOutput? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.AdditionalTools value) => new OutputItem((global::tryAGI.OpenAI.AdditionalTools?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.AdditionalTools?(OutputItem @this) => @this.AdditionalTools;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.AdditionalTools? value)
        {
            AdditionalTools = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromAdditionalTools(global::tryAGI.OpenAI.AdditionalTools? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.CompactionBody value) => new OutputItem((global::tryAGI.OpenAI.CompactionBody?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.CompactionBody?(OutputItem @this) => @this.Compaction;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.CompactionBody? value)
        {
            Compaction = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromCompaction(global::tryAGI.OpenAI.CompactionBody? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.ImageGenToolCall value) => new OutputItem((global::tryAGI.OpenAI.ImageGenToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ImageGenToolCall?(OutputItem @this) => @this.ImageGenerationCall;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.ImageGenToolCall? value)
        {
            ImageGenerationCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromImageGenerationCall(global::tryAGI.OpenAI.ImageGenToolCall? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.CodeInterpreterToolCall value) => new OutputItem((global::tryAGI.OpenAI.CodeInterpreterToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.CodeInterpreterToolCall?(OutputItem @this) => @this.CodeInterpreterCall;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.CodeInterpreterToolCall? value)
        {
            CodeInterpreterCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromCodeInterpreterCall(global::tryAGI.OpenAI.CodeInterpreterToolCall? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.FunctionShellCall value) => new OutputItem((global::tryAGI.OpenAI.FunctionShellCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.FunctionShellCall?(OutputItem @this) => @this.ShellCall;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.FunctionShellCall? value)
        {
            ShellCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromShellCall(global::tryAGI.OpenAI.FunctionShellCall? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.FunctionShellCallOutput value) => new OutputItem((global::tryAGI.OpenAI.FunctionShellCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.FunctionShellCallOutput?(OutputItem @this) => @this.ShellCallOutput;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.FunctionShellCallOutput? value)
        {
            ShellCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromShellCallOutput(global::tryAGI.OpenAI.FunctionShellCallOutput? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.ApplyPatchToolCall value) => new OutputItem((global::tryAGI.OpenAI.ApplyPatchToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ApplyPatchToolCall?(OutputItem @this) => @this.ApplyPatchCall;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.ApplyPatchToolCall? value)
        {
            ApplyPatchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromApplyPatchCall(global::tryAGI.OpenAI.ApplyPatchToolCall? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.ApplyPatchToolCallOutput value) => new OutputItem((global::tryAGI.OpenAI.ApplyPatchToolCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ApplyPatchToolCallOutput?(OutputItem @this) => @this.ApplyPatchCallOutput;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.ApplyPatchToolCallOutput? value)
        {
            ApplyPatchCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromApplyPatchCallOutput(global::tryAGI.OpenAI.ApplyPatchToolCallOutput? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.MCPToolCall value) => new OutputItem((global::tryAGI.OpenAI.MCPToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.MCPToolCall?(OutputItem @this) => @this.McpCall;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.MCPToolCall? value)
        {
            McpCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromMcpCall(global::tryAGI.OpenAI.MCPToolCall? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.MCPListTools value) => new OutputItem((global::tryAGI.OpenAI.MCPListTools?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.MCPListTools?(OutputItem @this) => @this.McpListTools;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.MCPListTools? value)
        {
            McpListTools = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromMcpListTools(global::tryAGI.OpenAI.MCPListTools? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.MCPApprovalRequest value) => new OutputItem((global::tryAGI.OpenAI.MCPApprovalRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.MCPApprovalRequest?(OutputItem @this) => @this.McpApprovalRequest;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.MCPApprovalRequest? value)
        {
            McpApprovalRequest = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromMcpApprovalRequest(global::tryAGI.OpenAI.MCPApprovalRequest? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.MCPApprovalResponseResource value) => new OutputItem((global::tryAGI.OpenAI.MCPApprovalResponseResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.MCPApprovalResponseResource?(OutputItem @this) => @this.McpApprovalResponse;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.MCPApprovalResponseResource? value)
        {
            McpApprovalResponse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromMcpApprovalResponse(global::tryAGI.OpenAI.MCPApprovalResponseResource? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.CustomToolCall value) => new OutputItem((global::tryAGI.OpenAI.CustomToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.CustomToolCall?(OutputItem @this) => @this.CustomToolCall;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.CustomToolCall? value)
        {
            CustomToolCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromCustomToolCall(global::tryAGI.OpenAI.CustomToolCall? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.CustomToolCallOutputResource value) => new OutputItem((global::tryAGI.OpenAI.CustomToolCallOutputResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.CustomToolCallOutputResource?(OutputItem @this) => @this.ResponseCustomToolCallOutputItem;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.CustomToolCallOutputResource? value)
        {
            ResponseCustomToolCallOutputItem = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromResponseCustomToolCallOutputItem(global::tryAGI.OpenAI.CustomToolCallOutputResource? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.VideoMetadataCall value) => new OutputItem((global::tryAGI.OpenAI.VideoMetadataCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.VideoMetadataCall?(OutputItem @this) => @this.VideoMetadataCall;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.VideoMetadataCall? value)
        {
            VideoMetadataCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromVideoMetadataCall(global::tryAGI.OpenAI.VideoMetadataCall? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.VideoMetadataCallOutput value) => new OutputItem((global::tryAGI.OpenAI.VideoMetadataCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.VideoMetadataCallOutput?(OutputItem @this) => @this.VideoMetadataCallOutput;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.VideoMetadataCallOutput? value)
        {
            VideoMetadataCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromVideoMetadataCallOutput(global::tryAGI.OpenAI.VideoMetadataCallOutput? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.VideoReadCall value) => new OutputItem((global::tryAGI.OpenAI.VideoReadCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.VideoReadCall?(OutputItem @this) => @this.VideoReadCall;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.VideoReadCall? value)
        {
            VideoReadCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromVideoReadCall(global::tryAGI.OpenAI.VideoReadCall? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator OutputItem(global::tryAGI.OpenAI.VideoReadCallOutput value) => new OutputItem((global::tryAGI.OpenAI.VideoReadCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.VideoReadCallOutput?(OutputItem @this) => @this.VideoReadCallOutput;

        /// <summary>
        ///
        /// </summary>
        public OutputItem(global::tryAGI.OpenAI.VideoReadCallOutput? value)
        {
            VideoReadCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static OutputItem FromVideoReadCallOutput(global::tryAGI.OpenAI.VideoReadCallOutput? value) => new OutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public OutputItem(
            global::tryAGI.OpenAI.OutputMessage? message,
            global::tryAGI.OpenAI.FileSearchToolCall? fileSearchCall,
            global::tryAGI.OpenAI.FunctionToolCall? functionCall,
            global::tryAGI.OpenAI.FunctionToolCallOutputResource? functionToolCallResource,
            global::tryAGI.OpenAI.WebSearchToolCall? webSearchCall,
            global::tryAGI.OpenAI.ComputerToolCall? computerCall,
            global::tryAGI.OpenAI.ComputerToolCallOutputResource? computerToolCallResource,
            global::tryAGI.OpenAI.ReasoningItem? reasoning,
            global::tryAGI.OpenAI.ReasoningDeadline? reasoningDeadline,
            global::tryAGI.OpenAI.CurrentTimeReminder? currentTimeReminder,
            global::tryAGI.OpenAI.ClockCall? clockCall,
            global::tryAGI.OpenAI.ClockCallOutput? clockCallOutput,
            global::tryAGI.OpenAI.Program? program,
            global::tryAGI.OpenAI.ProgramOutput? programOutput,
            global::tryAGI.OpenAI.ToolSearchCall? toolSearchCall,
            global::tryAGI.OpenAI.ToolSearchOutput? toolSearchOutput,
            global::tryAGI.OpenAI.AdditionalTools? additionalTools,
            global::tryAGI.OpenAI.CompactionBody? compaction,
            global::tryAGI.OpenAI.ImageGenToolCall? imageGenerationCall,
            global::tryAGI.OpenAI.CodeInterpreterToolCall? codeInterpreterCall,
            global::tryAGI.OpenAI.FunctionShellCall? shellCall,
            global::tryAGI.OpenAI.FunctionShellCallOutput? shellCallOutput,
            global::tryAGI.OpenAI.ApplyPatchToolCall? applyPatchCall,
            global::tryAGI.OpenAI.ApplyPatchToolCallOutput? applyPatchCallOutput,
            global::tryAGI.OpenAI.MCPToolCall? mcpCall,
            global::tryAGI.OpenAI.MCPListTools? mcpListTools,
            global::tryAGI.OpenAI.MCPApprovalRequest? mcpApprovalRequest,
            global::tryAGI.OpenAI.MCPApprovalResponseResource? mcpApprovalResponse,
            global::tryAGI.OpenAI.CustomToolCall? customToolCall,
            global::tryAGI.OpenAI.CustomToolCallOutputResource? responseCustomToolCallOutputItem,
            global::tryAGI.OpenAI.VideoMetadataCall? videoMetadataCall,
            global::tryAGI.OpenAI.VideoMetadataCallOutput? videoMetadataCallOutput,
            global::tryAGI.OpenAI.VideoReadCall? videoReadCall,
            global::tryAGI.OpenAI.VideoReadCallOutput? videoReadCallOutput
            )
        {
            Message = message;
            FileSearchCall = fileSearchCall;
            FunctionCall = functionCall;
            FunctionToolCallResource = functionToolCallResource;
            WebSearchCall = webSearchCall;
            ComputerCall = computerCall;
            ComputerToolCallResource = computerToolCallResource;
            Reasoning = reasoning;
            ReasoningDeadline = reasoningDeadline;
            CurrentTimeReminder = currentTimeReminder;
            ClockCall = clockCall;
            ClockCallOutput = clockCallOutput;
            Program = program;
            ProgramOutput = programOutput;
            ToolSearchCall = toolSearchCall;
            ToolSearchOutput = toolSearchOutput;
            AdditionalTools = additionalTools;
            Compaction = compaction;
            ImageGenerationCall = imageGenerationCall;
            CodeInterpreterCall = codeInterpreterCall;
            ShellCall = shellCall;
            ShellCallOutput = shellCallOutput;
            ApplyPatchCall = applyPatchCall;
            ApplyPatchCallOutput = applyPatchCallOutput;
            McpCall = mcpCall;
            McpListTools = mcpListTools;
            McpApprovalRequest = mcpApprovalRequest;
            McpApprovalResponse = mcpApprovalResponse;
            CustomToolCall = customToolCall;
            ResponseCustomToolCallOutputItem = responseCustomToolCallOutputItem;
            VideoMetadataCall = videoMetadataCall;
            VideoMetadataCallOutput = videoMetadataCallOutput;
            VideoReadCall = videoReadCall;
            VideoReadCallOutput = videoReadCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            VideoReadCallOutput as object ??
            VideoReadCall as object ??
            VideoMetadataCallOutput as object ??
            VideoMetadataCall as object ??
            ResponseCustomToolCallOutputItem as object ??
            CustomToolCall as object ??
            McpApprovalResponse as object ??
            McpApprovalRequest as object ??
            McpListTools as object ??
            McpCall as object ??
            ApplyPatchCallOutput as object ??
            ApplyPatchCall as object ??
            ShellCallOutput as object ??
            ShellCall as object ??
            CodeInterpreterCall as object ??
            ImageGenerationCall as object ??
            Compaction as object ??
            AdditionalTools as object ??
            ToolSearchOutput as object ??
            ToolSearchCall as object ??
            ProgramOutput as object ??
            Program as object ??
            ClockCallOutput as object ??
            ClockCall as object ??
            CurrentTimeReminder as object ??
            ReasoningDeadline as object ??
            Reasoning as object ??
            ComputerToolCallResource as object ??
            ComputerCall as object ??
            WebSearchCall as object ??
            FunctionToolCallResource as object ??
            FunctionCall as object ??
            FileSearchCall as object ??
            Message as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Message?.ToString() ??
            FileSearchCall?.ToString() ??
            FunctionCall?.ToString() ??
            FunctionToolCallResource?.ToString() ??
            WebSearchCall?.ToString() ??
            ComputerCall?.ToString() ??
            ComputerToolCallResource?.ToString() ??
            Reasoning?.ToString() ??
            ReasoningDeadline?.ToString() ??
            CurrentTimeReminder?.ToString() ??
            ClockCall?.ToString() ??
            ClockCallOutput?.ToString() ??
            Program?.ToString() ??
            ProgramOutput?.ToString() ??
            ToolSearchCall?.ToString() ??
            ToolSearchOutput?.ToString() ??
            AdditionalTools?.ToString() ??
            Compaction?.ToString() ??
            ImageGenerationCall?.ToString() ??
            CodeInterpreterCall?.ToString() ??
            ShellCall?.ToString() ??
            ShellCallOutput?.ToString() ??
            ApplyPatchCall?.ToString() ??
            ApplyPatchCallOutput?.ToString() ??
            McpCall?.ToString() ??
            McpListTools?.ToString() ??
            McpApprovalRequest?.ToString() ??
            McpApprovalResponse?.ToString() ??
            CustomToolCall?.ToString() ??
            ResponseCustomToolCallOutputItem?.ToString() ??
            VideoMetadataCall?.ToString() ??
            VideoMetadataCallOutput?.ToString() ??
            VideoReadCall?.ToString() ??
            VideoReadCallOutput?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && IsVideoReadCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.OutputMessage, TResult>? message = null,
            global::System.Func<global::tryAGI.OpenAI.FileSearchToolCall, TResult>? fileSearchCall = null,
            global::System.Func<global::tryAGI.OpenAI.FunctionToolCall, TResult>? functionCall = null,
            global::System.Func<global::tryAGI.OpenAI.FunctionToolCallOutputResource?, TResult>? functionToolCallResource = null,
            global::System.Func<global::tryAGI.OpenAI.WebSearchToolCall, TResult>? webSearchCall = null,
            global::System.Func<global::tryAGI.OpenAI.ComputerToolCall, TResult>? computerCall = null,
            global::System.Func<global::tryAGI.OpenAI.ComputerToolCallOutputResource?, TResult>? computerToolCallResource = null,
            global::System.Func<global::tryAGI.OpenAI.ReasoningItem, TResult>? reasoning = null,
            global::System.Func<global::tryAGI.OpenAI.ReasoningDeadline, TResult>? reasoningDeadline = null,
            global::System.Func<global::tryAGI.OpenAI.CurrentTimeReminder, TResult>? currentTimeReminder = null,
            global::System.Func<global::tryAGI.OpenAI.ClockCall, TResult>? clockCall = null,
            global::System.Func<global::tryAGI.OpenAI.ClockCallOutput, TResult>? clockCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.Program, TResult>? program = null,
            global::System.Func<global::tryAGI.OpenAI.ProgramOutput, TResult>? programOutput = null,
            global::System.Func<global::tryAGI.OpenAI.ToolSearchCall, TResult>? toolSearchCall = null,
            global::System.Func<global::tryAGI.OpenAI.ToolSearchOutput, TResult>? toolSearchOutput = null,
            global::System.Func<global::tryAGI.OpenAI.AdditionalTools, TResult>? additionalTools = null,
            global::System.Func<global::tryAGI.OpenAI.CompactionBody, TResult>? compaction = null,
            global::System.Func<global::tryAGI.OpenAI.ImageGenToolCall, TResult>? imageGenerationCall = null,
            global::System.Func<global::tryAGI.OpenAI.CodeInterpreterToolCall, TResult>? codeInterpreterCall = null,
            global::System.Func<global::tryAGI.OpenAI.FunctionShellCall, TResult>? shellCall = null,
            global::System.Func<global::tryAGI.OpenAI.FunctionShellCallOutput, TResult>? shellCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.ApplyPatchToolCall, TResult>? applyPatchCall = null,
            global::System.Func<global::tryAGI.OpenAI.ApplyPatchToolCallOutput, TResult>? applyPatchCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.MCPToolCall, TResult>? mcpCall = null,
            global::System.Func<global::tryAGI.OpenAI.MCPListTools, TResult>? mcpListTools = null,
            global::System.Func<global::tryAGI.OpenAI.MCPApprovalRequest, TResult>? mcpApprovalRequest = null,
            global::System.Func<global::tryAGI.OpenAI.MCPApprovalResponseResource, TResult>? mcpApprovalResponse = null,
            global::System.Func<global::tryAGI.OpenAI.CustomToolCall, TResult>? customToolCall = null,
            global::System.Func<global::tryAGI.OpenAI.CustomToolCallOutputResource?, TResult>? responseCustomToolCallOutputItem = null,
            global::System.Func<global::tryAGI.OpenAI.VideoMetadataCall, TResult>? videoMetadataCall = null,
            global::System.Func<global::tryAGI.OpenAI.VideoMetadataCallOutput, TResult>? videoMetadataCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.VideoReadCall, TResult>? videoReadCall = null,
            global::System.Func<global::tryAGI.OpenAI.VideoReadCallOutput, TResult>? videoReadCallOutput = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Message is { } __value0 && message != null)
            {
                return message(__value0);
            }
            else if (FileSearchCall is { } __value1 && fileSearchCall != null)
            {
                return fileSearchCall(__value1);
            }
            else if (FunctionCall is { } __value2 && functionCall != null)
            {
                return functionCall(__value2);
            }
            else if (FunctionToolCallResource is { } __value3 && functionToolCallResource != null)
            {
                return functionToolCallResource(__value3);
            }
            else if (WebSearchCall is { } __value4 && webSearchCall != null)
            {
                return webSearchCall(__value4);
            }
            else if (ComputerCall is { } __value5 && computerCall != null)
            {
                return computerCall(__value5);
            }
            else if (ComputerToolCallResource is { } __value6 && computerToolCallResource != null)
            {
                return computerToolCallResource(__value6);
            }
            else if (Reasoning is { } __value7 && reasoning != null)
            {
                return reasoning(__value7);
            }
            else if (ReasoningDeadline is { } __value8 && reasoningDeadline != null)
            {
                return reasoningDeadline(__value8);
            }
            else if (CurrentTimeReminder is { } __value9 && currentTimeReminder != null)
            {
                return currentTimeReminder(__value9);
            }
            else if (ClockCall is { } __value10 && clockCall != null)
            {
                return clockCall(__value10);
            }
            else if (ClockCallOutput is { } __value11 && clockCallOutput != null)
            {
                return clockCallOutput(__value11);
            }
            else if (Program is { } __value12 && program != null)
            {
                return program(__value12);
            }
            else if (ProgramOutput is { } __value13 && programOutput != null)
            {
                return programOutput(__value13);
            }
            else if (ToolSearchCall is { } __value14 && toolSearchCall != null)
            {
                return toolSearchCall(__value14);
            }
            else if (ToolSearchOutput is { } __value15 && toolSearchOutput != null)
            {
                return toolSearchOutput(__value15);
            }
            else if (AdditionalTools is { } __value16 && additionalTools != null)
            {
                return additionalTools(__value16);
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
            else if (McpCall is { } __value24 && mcpCall != null)
            {
                return mcpCall(__value24);
            }
            else if (McpListTools is { } __value25 && mcpListTools != null)
            {
                return mcpListTools(__value25);
            }
            else if (McpApprovalRequest is { } __value26 && mcpApprovalRequest != null)
            {
                return mcpApprovalRequest(__value26);
            }
            else if (McpApprovalResponse is { } __value27 && mcpApprovalResponse != null)
            {
                return mcpApprovalResponse(__value27);
            }
            else if (CustomToolCall is { } __value28 && customToolCall != null)
            {
                return customToolCall(__value28);
            }
            else if (ResponseCustomToolCallOutputItem is { } __value29 && responseCustomToolCallOutputItem != null)
            {
                return responseCustomToolCallOutputItem(__value29);
            }
            else if (VideoMetadataCall is { } __value30 && videoMetadataCall != null)
            {
                return videoMetadataCall(__value30);
            }
            else if (VideoMetadataCallOutput is { } __value31 && videoMetadataCallOutput != null)
            {
                return videoMetadataCallOutput(__value31);
            }
            else if (VideoReadCall is { } __value32 && videoReadCall != null)
            {
                return videoReadCall(__value32);
            }
            else if (VideoReadCallOutput is { } __value33 && videoReadCallOutput != null)
            {
                return videoReadCallOutput(__value33);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.OutputMessage>? message = null,

            global::System.Action<global::tryAGI.OpenAI.FileSearchToolCall>? fileSearchCall = null,

            global::System.Action<global::tryAGI.OpenAI.FunctionToolCall>? functionCall = null,

            global::System.Action<global::tryAGI.OpenAI.FunctionToolCallOutputResource?>? functionToolCallResource = null,

            global::System.Action<global::tryAGI.OpenAI.WebSearchToolCall>? webSearchCall = null,

            global::System.Action<global::tryAGI.OpenAI.ComputerToolCall>? computerCall = null,

            global::System.Action<global::tryAGI.OpenAI.ComputerToolCallOutputResource?>? computerToolCallResource = null,

            global::System.Action<global::tryAGI.OpenAI.ReasoningItem>? reasoning = null,

            global::System.Action<global::tryAGI.OpenAI.ReasoningDeadline>? reasoningDeadline = null,

            global::System.Action<global::tryAGI.OpenAI.CurrentTimeReminder>? currentTimeReminder = null,

            global::System.Action<global::tryAGI.OpenAI.ClockCall>? clockCall = null,

            global::System.Action<global::tryAGI.OpenAI.ClockCallOutput>? clockCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.Program>? program = null,

            global::System.Action<global::tryAGI.OpenAI.ProgramOutput>? programOutput = null,

            global::System.Action<global::tryAGI.OpenAI.ToolSearchCall>? toolSearchCall = null,

            global::System.Action<global::tryAGI.OpenAI.ToolSearchOutput>? toolSearchOutput = null,

            global::System.Action<global::tryAGI.OpenAI.AdditionalTools>? additionalTools = null,

            global::System.Action<global::tryAGI.OpenAI.CompactionBody>? compaction = null,

            global::System.Action<global::tryAGI.OpenAI.ImageGenToolCall>? imageGenerationCall = null,

            global::System.Action<global::tryAGI.OpenAI.CodeInterpreterToolCall>? codeInterpreterCall = null,

            global::System.Action<global::tryAGI.OpenAI.FunctionShellCall>? shellCall = null,

            global::System.Action<global::tryAGI.OpenAI.FunctionShellCallOutput>? shellCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.ApplyPatchToolCall>? applyPatchCall = null,

            global::System.Action<global::tryAGI.OpenAI.ApplyPatchToolCallOutput>? applyPatchCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.MCPToolCall>? mcpCall = null,

            global::System.Action<global::tryAGI.OpenAI.MCPListTools>? mcpListTools = null,

            global::System.Action<global::tryAGI.OpenAI.MCPApprovalRequest>? mcpApprovalRequest = null,

            global::System.Action<global::tryAGI.OpenAI.MCPApprovalResponseResource>? mcpApprovalResponse = null,

            global::System.Action<global::tryAGI.OpenAI.CustomToolCall>? customToolCall = null,

            global::System.Action<global::tryAGI.OpenAI.CustomToolCallOutputResource?>? responseCustomToolCallOutputItem = null,

            global::System.Action<global::tryAGI.OpenAI.VideoMetadataCall>? videoMetadataCall = null,

            global::System.Action<global::tryAGI.OpenAI.VideoMetadataCallOutput>? videoMetadataCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.VideoReadCall>? videoReadCall = null,

            global::System.Action<global::tryAGI.OpenAI.VideoReadCallOutput>? videoReadCallOutput = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Message is { } __value0)
            {
                message?.Invoke(__value0);
            }
            else if (FileSearchCall is { } __value1)
            {
                fileSearchCall?.Invoke(__value1);
            }
            else if (FunctionCall is { } __value2)
            {
                functionCall?.Invoke(__value2);
            }
            else if (FunctionToolCallResource is { } __value3)
            {
                functionToolCallResource?.Invoke(__value3);
            }
            else if (WebSearchCall is { } __value4)
            {
                webSearchCall?.Invoke(__value4);
            }
            else if (ComputerCall is { } __value5)
            {
                computerCall?.Invoke(__value5);
            }
            else if (ComputerToolCallResource is { } __value6)
            {
                computerToolCallResource?.Invoke(__value6);
            }
            else if (Reasoning is { } __value7)
            {
                reasoning?.Invoke(__value7);
            }
            else if (ReasoningDeadline is { } __value8)
            {
                reasoningDeadline?.Invoke(__value8);
            }
            else if (CurrentTimeReminder is { } __value9)
            {
                currentTimeReminder?.Invoke(__value9);
            }
            else if (ClockCall is { } __value10)
            {
                clockCall?.Invoke(__value10);
            }
            else if (ClockCallOutput is { } __value11)
            {
                clockCallOutput?.Invoke(__value11);
            }
            else if (Program is { } __value12)
            {
                program?.Invoke(__value12);
            }
            else if (ProgramOutput is { } __value13)
            {
                programOutput?.Invoke(__value13);
            }
            else if (ToolSearchCall is { } __value14)
            {
                toolSearchCall?.Invoke(__value14);
            }
            else if (ToolSearchOutput is { } __value15)
            {
                toolSearchOutput?.Invoke(__value15);
            }
            else if (AdditionalTools is { } __value16)
            {
                additionalTools?.Invoke(__value16);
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
            else if (McpCall is { } __value24)
            {
                mcpCall?.Invoke(__value24);
            }
            else if (McpListTools is { } __value25)
            {
                mcpListTools?.Invoke(__value25);
            }
            else if (McpApprovalRequest is { } __value26)
            {
                mcpApprovalRequest?.Invoke(__value26);
            }
            else if (McpApprovalResponse is { } __value27)
            {
                mcpApprovalResponse?.Invoke(__value27);
            }
            else if (CustomToolCall is { } __value28)
            {
                customToolCall?.Invoke(__value28);
            }
            else if (ResponseCustomToolCallOutputItem is { } __value29)
            {
                responseCustomToolCallOutputItem?.Invoke(__value29);
            }
            else if (VideoMetadataCall is { } __value30)
            {
                videoMetadataCall?.Invoke(__value30);
            }
            else if (VideoMetadataCallOutput is { } __value31)
            {
                videoMetadataCallOutput?.Invoke(__value31);
            }
            else if (VideoReadCall is { } __value32)
            {
                videoReadCall?.Invoke(__value32);
            }
            else if (VideoReadCallOutput is { } __value33)
            {
                videoReadCallOutput?.Invoke(__value33);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.OutputMessage>? message = null,
            global::System.Action<global::tryAGI.OpenAI.FileSearchToolCall>? fileSearchCall = null,
            global::System.Action<global::tryAGI.OpenAI.FunctionToolCall>? functionCall = null,
            global::System.Action<global::tryAGI.OpenAI.FunctionToolCallOutputResource?>? functionToolCallResource = null,
            global::System.Action<global::tryAGI.OpenAI.WebSearchToolCall>? webSearchCall = null,
            global::System.Action<global::tryAGI.OpenAI.ComputerToolCall>? computerCall = null,
            global::System.Action<global::tryAGI.OpenAI.ComputerToolCallOutputResource?>? computerToolCallResource = null,
            global::System.Action<global::tryAGI.OpenAI.ReasoningItem>? reasoning = null,
            global::System.Action<global::tryAGI.OpenAI.ReasoningDeadline>? reasoningDeadline = null,
            global::System.Action<global::tryAGI.OpenAI.CurrentTimeReminder>? currentTimeReminder = null,
            global::System.Action<global::tryAGI.OpenAI.ClockCall>? clockCall = null,
            global::System.Action<global::tryAGI.OpenAI.ClockCallOutput>? clockCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.Program>? program = null,
            global::System.Action<global::tryAGI.OpenAI.ProgramOutput>? programOutput = null,
            global::System.Action<global::tryAGI.OpenAI.ToolSearchCall>? toolSearchCall = null,
            global::System.Action<global::tryAGI.OpenAI.ToolSearchOutput>? toolSearchOutput = null,
            global::System.Action<global::tryAGI.OpenAI.AdditionalTools>? additionalTools = null,
            global::System.Action<global::tryAGI.OpenAI.CompactionBody>? compaction = null,
            global::System.Action<global::tryAGI.OpenAI.ImageGenToolCall>? imageGenerationCall = null,
            global::System.Action<global::tryAGI.OpenAI.CodeInterpreterToolCall>? codeInterpreterCall = null,
            global::System.Action<global::tryAGI.OpenAI.FunctionShellCall>? shellCall = null,
            global::System.Action<global::tryAGI.OpenAI.FunctionShellCallOutput>? shellCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.ApplyPatchToolCall>? applyPatchCall = null,
            global::System.Action<global::tryAGI.OpenAI.ApplyPatchToolCallOutput>? applyPatchCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.MCPToolCall>? mcpCall = null,
            global::System.Action<global::tryAGI.OpenAI.MCPListTools>? mcpListTools = null,
            global::System.Action<global::tryAGI.OpenAI.MCPApprovalRequest>? mcpApprovalRequest = null,
            global::System.Action<global::tryAGI.OpenAI.MCPApprovalResponseResource>? mcpApprovalResponse = null,
            global::System.Action<global::tryAGI.OpenAI.CustomToolCall>? customToolCall = null,
            global::System.Action<global::tryAGI.OpenAI.CustomToolCallOutputResource?>? responseCustomToolCallOutputItem = null,
            global::System.Action<global::tryAGI.OpenAI.VideoMetadataCall>? videoMetadataCall = null,
            global::System.Action<global::tryAGI.OpenAI.VideoMetadataCallOutput>? videoMetadataCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.VideoReadCall>? videoReadCall = null,
            global::System.Action<global::tryAGI.OpenAI.VideoReadCallOutput>? videoReadCallOutput = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Message is { } __value0)
            {
                message?.Invoke(__value0);
            }
            else if (FileSearchCall is { } __value1)
            {
                fileSearchCall?.Invoke(__value1);
            }
            else if (FunctionCall is { } __value2)
            {
                functionCall?.Invoke(__value2);
            }
            else if (FunctionToolCallResource is { } __value3)
            {
                functionToolCallResource?.Invoke(__value3);
            }
            else if (WebSearchCall is { } __value4)
            {
                webSearchCall?.Invoke(__value4);
            }
            else if (ComputerCall is { } __value5)
            {
                computerCall?.Invoke(__value5);
            }
            else if (ComputerToolCallResource is { } __value6)
            {
                computerToolCallResource?.Invoke(__value6);
            }
            else if (Reasoning is { } __value7)
            {
                reasoning?.Invoke(__value7);
            }
            else if (ReasoningDeadline is { } __value8)
            {
                reasoningDeadline?.Invoke(__value8);
            }
            else if (CurrentTimeReminder is { } __value9)
            {
                currentTimeReminder?.Invoke(__value9);
            }
            else if (ClockCall is { } __value10)
            {
                clockCall?.Invoke(__value10);
            }
            else if (ClockCallOutput is { } __value11)
            {
                clockCallOutput?.Invoke(__value11);
            }
            else if (Program is { } __value12)
            {
                program?.Invoke(__value12);
            }
            else if (ProgramOutput is { } __value13)
            {
                programOutput?.Invoke(__value13);
            }
            else if (ToolSearchCall is { } __value14)
            {
                toolSearchCall?.Invoke(__value14);
            }
            else if (ToolSearchOutput is { } __value15)
            {
                toolSearchOutput?.Invoke(__value15);
            }
            else if (AdditionalTools is { } __value16)
            {
                additionalTools?.Invoke(__value16);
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
            else if (McpCall is { } __value24)
            {
                mcpCall?.Invoke(__value24);
            }
            else if (McpListTools is { } __value25)
            {
                mcpListTools?.Invoke(__value25);
            }
            else if (McpApprovalRequest is { } __value26)
            {
                mcpApprovalRequest?.Invoke(__value26);
            }
            else if (McpApprovalResponse is { } __value27)
            {
                mcpApprovalResponse?.Invoke(__value27);
            }
            else if (CustomToolCall is { } __value28)
            {
                customToolCall?.Invoke(__value28);
            }
            else if (ResponseCustomToolCallOutputItem is { } __value29)
            {
                responseCustomToolCallOutputItem?.Invoke(__value29);
            }
            else if (VideoMetadataCall is { } __value30)
            {
                videoMetadataCall?.Invoke(__value30);
            }
            else if (VideoMetadataCallOutput is { } __value31)
            {
                videoMetadataCallOutput?.Invoke(__value31);
            }
            else if (VideoReadCall is { } __value32)
            {
                videoReadCall?.Invoke(__value32);
            }
            else if (VideoReadCallOutput is { } __value33)
            {
                videoReadCallOutput?.Invoke(__value33);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Message,
                typeof(global::tryAGI.OpenAI.OutputMessage),
                FileSearchCall,
                typeof(global::tryAGI.OpenAI.FileSearchToolCall),
                FunctionCall,
                typeof(global::tryAGI.OpenAI.FunctionToolCall),
                FunctionToolCallResource,
                typeof(global::tryAGI.OpenAI.FunctionToolCallOutputResource),
                WebSearchCall,
                typeof(global::tryAGI.OpenAI.WebSearchToolCall),
                ComputerCall,
                typeof(global::tryAGI.OpenAI.ComputerToolCall),
                ComputerToolCallResource,
                typeof(global::tryAGI.OpenAI.ComputerToolCallOutputResource),
                Reasoning,
                typeof(global::tryAGI.OpenAI.ReasoningItem),
                ReasoningDeadline,
                typeof(global::tryAGI.OpenAI.ReasoningDeadline),
                CurrentTimeReminder,
                typeof(global::tryAGI.OpenAI.CurrentTimeReminder),
                ClockCall,
                typeof(global::tryAGI.OpenAI.ClockCall),
                ClockCallOutput,
                typeof(global::tryAGI.OpenAI.ClockCallOutput),
                Program,
                typeof(global::tryAGI.OpenAI.Program),
                ProgramOutput,
                typeof(global::tryAGI.OpenAI.ProgramOutput),
                ToolSearchCall,
                typeof(global::tryAGI.OpenAI.ToolSearchCall),
                ToolSearchOutput,
                typeof(global::tryAGI.OpenAI.ToolSearchOutput),
                AdditionalTools,
                typeof(global::tryAGI.OpenAI.AdditionalTools),
                Compaction,
                typeof(global::tryAGI.OpenAI.CompactionBody),
                ImageGenerationCall,
                typeof(global::tryAGI.OpenAI.ImageGenToolCall),
                CodeInterpreterCall,
                typeof(global::tryAGI.OpenAI.CodeInterpreterToolCall),
                ShellCall,
                typeof(global::tryAGI.OpenAI.FunctionShellCall),
                ShellCallOutput,
                typeof(global::tryAGI.OpenAI.FunctionShellCallOutput),
                ApplyPatchCall,
                typeof(global::tryAGI.OpenAI.ApplyPatchToolCall),
                ApplyPatchCallOutput,
                typeof(global::tryAGI.OpenAI.ApplyPatchToolCallOutput),
                McpCall,
                typeof(global::tryAGI.OpenAI.MCPToolCall),
                McpListTools,
                typeof(global::tryAGI.OpenAI.MCPListTools),
                McpApprovalRequest,
                typeof(global::tryAGI.OpenAI.MCPApprovalRequest),
                McpApprovalResponse,
                typeof(global::tryAGI.OpenAI.MCPApprovalResponseResource),
                CustomToolCall,
                typeof(global::tryAGI.OpenAI.CustomToolCall),
                ResponseCustomToolCallOutputItem,
                typeof(global::tryAGI.OpenAI.CustomToolCallOutputResource),
                VideoMetadataCall,
                typeof(global::tryAGI.OpenAI.VideoMetadataCall),
                VideoMetadataCallOutput,
                typeof(global::tryAGI.OpenAI.VideoMetadataCallOutput),
                VideoReadCall,
                typeof(global::tryAGI.OpenAI.VideoReadCall),
                VideoReadCallOutput,
                typeof(global::tryAGI.OpenAI.VideoReadCallOutput),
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
        public bool Equals(OutputItem other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.OutputMessage?>.Default.Equals(Message, other.Message) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.FileSearchToolCall?>.Default.Equals(FileSearchCall, other.FileSearchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.FunctionToolCall?>.Default.Equals(FunctionCall, other.FunctionCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.FunctionToolCallOutputResource?>.Default.Equals(FunctionToolCallResource, other.FunctionToolCallResource) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.WebSearchToolCall?>.Default.Equals(WebSearchCall, other.WebSearchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ComputerToolCall?>.Default.Equals(ComputerCall, other.ComputerCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ComputerToolCallOutputResource?>.Default.Equals(ComputerToolCallResource, other.ComputerToolCallResource) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ReasoningItem?>.Default.Equals(Reasoning, other.Reasoning) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ReasoningDeadline?>.Default.Equals(ReasoningDeadline, other.ReasoningDeadline) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.CurrentTimeReminder?>.Default.Equals(CurrentTimeReminder, other.CurrentTimeReminder) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ClockCall?>.Default.Equals(ClockCall, other.ClockCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ClockCallOutput?>.Default.Equals(ClockCallOutput, other.ClockCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.Program?>.Default.Equals(Program, other.Program) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ProgramOutput?>.Default.Equals(ProgramOutput, other.ProgramOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ToolSearchCall?>.Default.Equals(ToolSearchCall, other.ToolSearchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ToolSearchOutput?>.Default.Equals(ToolSearchOutput, other.ToolSearchOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.AdditionalTools?>.Default.Equals(AdditionalTools, other.AdditionalTools) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.CompactionBody?>.Default.Equals(Compaction, other.Compaction) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ImageGenToolCall?>.Default.Equals(ImageGenerationCall, other.ImageGenerationCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.CodeInterpreterToolCall?>.Default.Equals(CodeInterpreterCall, other.CodeInterpreterCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.FunctionShellCall?>.Default.Equals(ShellCall, other.ShellCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.FunctionShellCallOutput?>.Default.Equals(ShellCallOutput, other.ShellCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ApplyPatchToolCall?>.Default.Equals(ApplyPatchCall, other.ApplyPatchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ApplyPatchToolCallOutput?>.Default.Equals(ApplyPatchCallOutput, other.ApplyPatchCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.MCPToolCall?>.Default.Equals(McpCall, other.McpCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.MCPListTools?>.Default.Equals(McpListTools, other.McpListTools) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.MCPApprovalRequest?>.Default.Equals(McpApprovalRequest, other.McpApprovalRequest) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.MCPApprovalResponseResource?>.Default.Equals(McpApprovalResponse, other.McpApprovalResponse) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.CustomToolCall?>.Default.Equals(CustomToolCall, other.CustomToolCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.CustomToolCallOutputResource?>.Default.Equals(ResponseCustomToolCallOutputItem, other.ResponseCustomToolCallOutputItem) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.VideoMetadataCall?>.Default.Equals(VideoMetadataCall, other.VideoMetadataCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.VideoMetadataCallOutput?>.Default.Equals(VideoMetadataCallOutput, other.VideoMetadataCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.VideoReadCall?>.Default.Equals(VideoReadCall, other.VideoReadCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.VideoReadCallOutput?>.Default.Equals(VideoReadCallOutput, other.VideoReadCallOutput)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(OutputItem obj1, OutputItem obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<OutputItem>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(OutputItem obj1, OutputItem obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is OutputItem o && Equals(o);
        }
    }
}
