#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaOutputItem : global::System.IEquatable<BetaOutputItem>
    {
        /// <summary>
        /// An output message from the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaOutputMessage? Message { get; init; }
#else
        public global::tryAGI.OpenAI.BetaOutputMessage? Message { get; }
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
            out global::tryAGI.OpenAI.BetaOutputMessage? value)
        {
            value = Message;
            return IsMessage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaOutputMessage PickMessage() => Message is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Message' but the value was {ToString()}.");

        /// <summary>
        /// The results of a file search tool call. See the<br/>
        /// [file search guide](https://developers.openai.com/api/docs/guides/tools-file-search) for more information.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaFileSearchToolCall? FileSearchCall { get; init; }
#else
        public global::tryAGI.OpenAI.BetaFileSearchToolCall? FileSearchCall { get; }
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
            out global::tryAGI.OpenAI.BetaFileSearchToolCall? value)
        {
            value = FileSearchCall;
            return IsFileSearchCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaFileSearchToolCall PickFileSearchCall() => FileSearchCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FileSearchCall' but the value was {ToString()}.");

        /// <summary>
        /// A tool call to run a function. See the<br/>
        /// [function calling guide](https://developers.openai.com/api/docs/guides/function-calling) for more information.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaFunctionToolCall? FunctionCall { get; init; }
#else
        public global::tryAGI.OpenAI.BetaFunctionToolCall? FunctionCall { get; }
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
            out global::tryAGI.OpenAI.BetaFunctionToolCall? value)
        {
            value = FunctionCall;
            return IsFunctionCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaFunctionToolCall PickFunctionCall() => FunctionCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FunctionCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource? FunctionToolCallResource { get; init; }
#else
        public global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource? FunctionToolCallResource { get; }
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
            out global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource? value)
        {
            value = FunctionToolCallResource;
            return IsFunctionToolCallResource;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource PickFunctionToolCallResource() => FunctionToolCallResource is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FunctionToolCallResource' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaAgentMessage? AgentMessage { get; init; }
#else
        public global::tryAGI.OpenAI.BetaAgentMessage? AgentMessage { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AgentMessage))]
#endif
        public bool IsAgentMessage => AgentMessage != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAgentMessage(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaAgentMessage? value)
        {
            value = AgentMessage;
            return IsAgentMessage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaAgentMessage PickAgentMessage() => AgentMessage is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AgentMessage' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaMultiAgentCall? MultiAgentCall { get; init; }
#else
        public global::tryAGI.OpenAI.BetaMultiAgentCall? MultiAgentCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(MultiAgentCall))]
#endif
        public bool IsMultiAgentCall => MultiAgentCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMultiAgentCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaMultiAgentCall? value)
        {
            value = MultiAgentCall;
            return IsMultiAgentCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaMultiAgentCall PickMultiAgentCall() => MultiAgentCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MultiAgentCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaMultiAgentCallOutput? MultiAgentCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.BetaMultiAgentCallOutput? MultiAgentCallOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(MultiAgentCallOutput))]
#endif
        public bool IsMultiAgentCallOutput => MultiAgentCallOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMultiAgentCallOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaMultiAgentCallOutput? value)
        {
            value = MultiAgentCallOutput;
            return IsMultiAgentCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaMultiAgentCallOutput PickMultiAgentCallOutput() => MultiAgentCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MultiAgentCallOutput' but the value was {ToString()}.");

        /// <summary>
        /// The results of a web search tool call. See the<br/>
        /// [web search guide](https://developers.openai.com/api/docs/guides/tools-web-search) for more information.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaWebSearchToolCall? WebSearchCall { get; init; }
#else
        public global::tryAGI.OpenAI.BetaWebSearchToolCall? WebSearchCall { get; }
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
            out global::tryAGI.OpenAI.BetaWebSearchToolCall? value)
        {
            value = WebSearchCall;
            return IsWebSearchCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaWebSearchToolCall PickWebSearchCall() => WebSearchCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebSearchCall' but the value was {ToString()}.");

        /// <summary>
        /// A tool call to a computer use tool. See the<br/>
        /// [computer use guide](https://developers.openai.com/api/docs/guides/tools-computer-use) for more information.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaComputerToolCall? ComputerCall { get; init; }
#else
        public global::tryAGI.OpenAI.BetaComputerToolCall? ComputerCall { get; }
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
            out global::tryAGI.OpenAI.BetaComputerToolCall? value)
        {
            value = ComputerCall;
            return IsComputerCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaComputerToolCall PickComputerCall() => ComputerCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ComputerCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaComputerToolCallOutputResource? ComputerToolCallResource { get; init; }
#else
        public global::tryAGI.OpenAI.BetaComputerToolCallOutputResource? ComputerToolCallResource { get; }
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
            out global::tryAGI.OpenAI.BetaComputerToolCallOutputResource? value)
        {
            value = ComputerToolCallResource;
            return IsComputerToolCallResource;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaComputerToolCallOutputResource PickComputerToolCallResource() => ComputerToolCallResource is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ComputerToolCallResource' but the value was {ToString()}.");

        /// <summary>
        /// A description of the chain of thought used by a reasoning model while generating<br/>
        /// a response. Be sure to include these items in your `input` to the Responses API<br/>
        /// for subsequent turns of a conversation if you are manually<br/>
        /// [managing context](https://developers.openai.com/api/docs/guides/conversation-state).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaReasoningItem? Reasoning { get; init; }
#else
        public global::tryAGI.OpenAI.BetaReasoningItem? Reasoning { get; }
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
            out global::tryAGI.OpenAI.BetaReasoningItem? value)
        {
            value = Reasoning;
            return IsReasoning;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaReasoningItem PickReasoning() => Reasoning is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Reasoning' but the value was {ToString()}.");

        /// <summary>
        /// The UTC deadline for the current turn of persistent reasoning.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaReasoningDeadline? ReasoningDeadline { get; init; }
#else
        public global::tryAGI.OpenAI.BetaReasoningDeadline? ReasoningDeadline { get; }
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
            out global::tryAGI.OpenAI.BetaReasoningDeadline? value)
        {
            value = ReasoningDeadline;
            return IsReasoningDeadline;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaReasoningDeadline PickReasoningDeadline() => ReasoningDeadline is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ReasoningDeadline' but the value was {ToString()}.");

        /// <summary>
        /// A reminder of the current UTC time that the server supplied to the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaCurrentTimeReminder? CurrentTimeReminder { get; init; }
#else
        public global::tryAGI.OpenAI.BetaCurrentTimeReminder? CurrentTimeReminder { get; }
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
            out global::tryAGI.OpenAI.BetaCurrentTimeReminder? value)
        {
            value = CurrentTimeReminder;
            return IsCurrentTimeReminder;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaCurrentTimeReminder PickCurrentTimeReminder() => CurrentTimeReminder is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CurrentTimeReminder' but the value was {ToString()}.");

        /// <summary>
        /// A call to the hosted clock. The server provides the result automatically.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaClockCall? ClockCall { get; init; }
#else
        public global::tryAGI.OpenAI.BetaClockCall? ClockCall { get; }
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
            out global::tryAGI.OpenAI.BetaClockCall? value)
        {
            value = ClockCall;
            return IsClockCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaClockCall PickClockCall() => ClockCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ClockCall' but the value was {ToString()}.");

        /// <summary>
        /// The UTC time returned by the hosted clock for the matching `call_id`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaClockCallOutput? ClockCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.BetaClockCallOutput? ClockCallOutput { get; }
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
            out global::tryAGI.OpenAI.BetaClockCallOutput? value)
        {
            value = ClockCallOutput;
            return IsClockCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaClockCallOutput PickClockCallOutput() => ClockCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ClockCallOutput' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaProgram? Program { get; init; }
#else
        public global::tryAGI.OpenAI.BetaProgram? Program { get; }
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
            out global::tryAGI.OpenAI.BetaProgram? value)
        {
            value = Program;
            return IsProgram;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaProgram PickProgram() => Program is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Program' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaProgramOutput? ProgramOutput { get; init; }
#else
        public global::tryAGI.OpenAI.BetaProgramOutput? ProgramOutput { get; }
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
            out global::tryAGI.OpenAI.BetaProgramOutput? value)
        {
            value = ProgramOutput;
            return IsProgramOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaProgramOutput PickProgramOutput() => ProgramOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ProgramOutput' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaToolSearchCall? ToolSearchCall { get; init; }
#else
        public global::tryAGI.OpenAI.BetaToolSearchCall? ToolSearchCall { get; }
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
            out global::tryAGI.OpenAI.BetaToolSearchCall? value)
        {
            value = ToolSearchCall;
            return IsToolSearchCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaToolSearchCall PickToolSearchCall() => ToolSearchCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolSearchCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaToolSearchOutput? ToolSearchOutput { get; init; }
#else
        public global::tryAGI.OpenAI.BetaToolSearchOutput? ToolSearchOutput { get; }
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
            out global::tryAGI.OpenAI.BetaToolSearchOutput? value)
        {
            value = ToolSearchOutput;
            return IsToolSearchOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaToolSearchOutput PickToolSearchOutput() => ToolSearchOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolSearchOutput' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaAdditionalTools? AdditionalTools { get; init; }
#else
        public global::tryAGI.OpenAI.BetaAdditionalTools? AdditionalTools { get; }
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
            out global::tryAGI.OpenAI.BetaAdditionalTools? value)
        {
            value = AdditionalTools;
            return IsAdditionalTools;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaAdditionalTools PickAdditionalTools() => AdditionalTools is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AdditionalTools' but the value was {ToString()}.");

        /// <summary>
        /// A compaction item generated by the [`v1/responses/compact` API](https://developers.openai.com/api/reference/resources/responses/methods/compact).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaCompactionBody? Compaction { get; init; }
#else
        public global::tryAGI.OpenAI.BetaCompactionBody? Compaction { get; }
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
            out global::tryAGI.OpenAI.BetaCompactionBody? value)
        {
            value = Compaction;
            return IsCompaction;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaCompactionBody PickCompaction() => Compaction is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Compaction' but the value was {ToString()}.");

        /// <summary>
        /// An image generation request made by the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaImageGenToolCall? ImageGenerationCall { get; init; }
#else
        public global::tryAGI.OpenAI.BetaImageGenToolCall? ImageGenerationCall { get; }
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
            out global::tryAGI.OpenAI.BetaImageGenToolCall? value)
        {
            value = ImageGenerationCall;
            return IsImageGenerationCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaImageGenToolCall PickImageGenerationCall() => ImageGenerationCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ImageGenerationCall' but the value was {ToString()}.");

        /// <summary>
        /// A tool call to run code.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaCodeInterpreterToolCall? CodeInterpreterCall { get; init; }
#else
        public global::tryAGI.OpenAI.BetaCodeInterpreterToolCall? CodeInterpreterCall { get; }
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
            out global::tryAGI.OpenAI.BetaCodeInterpreterToolCall? value)
        {
            value = CodeInterpreterCall;
            return IsCodeInterpreterCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaCodeInterpreterToolCall PickCodeInterpreterCall() => CodeInterpreterCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CodeInterpreterCall' but the value was {ToString()}.");

        /// <summary>
        /// A tool call that executes one or more shell commands in a managed environment.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaFunctionShellCall? ShellCall { get; init; }
#else
        public global::tryAGI.OpenAI.BetaFunctionShellCall? ShellCall { get; }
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
            out global::tryAGI.OpenAI.BetaFunctionShellCall? value)
        {
            value = ShellCall;
            return IsShellCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaFunctionShellCall PickShellCall() => ShellCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ShellCall' but the value was {ToString()}.");

        /// <summary>
        /// The output of a shell tool call that was emitted.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaFunctionShellCallOutput? ShellCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.BetaFunctionShellCallOutput? ShellCallOutput { get; }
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
            out global::tryAGI.OpenAI.BetaFunctionShellCallOutput? value)
        {
            value = ShellCallOutput;
            return IsShellCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaFunctionShellCallOutput PickShellCallOutput() => ShellCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ShellCallOutput' but the value was {ToString()}.");

        /// <summary>
        /// A tool call that applies file diffs by creating, deleting, or updating files.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaApplyPatchToolCall? ApplyPatchCall { get; init; }
#else
        public global::tryAGI.OpenAI.BetaApplyPatchToolCall? ApplyPatchCall { get; }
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
            out global::tryAGI.OpenAI.BetaApplyPatchToolCall? value)
        {
            value = ApplyPatchCall;
            return IsApplyPatchCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaApplyPatchToolCall PickApplyPatchCall() => ApplyPatchCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ApplyPatchCall' but the value was {ToString()}.");

        /// <summary>
        /// The output emitted by an apply patch tool call.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput? ApplyPatchCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput? ApplyPatchCallOutput { get; }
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
            out global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput? value)
        {
            value = ApplyPatchCallOutput;
            return IsApplyPatchCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput PickApplyPatchCallOutput() => ApplyPatchCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ApplyPatchCallOutput' but the value was {ToString()}.");

        /// <summary>
        /// An invocation of a tool on an MCP server.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaMCPToolCall? McpCall { get; init; }
#else
        public global::tryAGI.OpenAI.BetaMCPToolCall? McpCall { get; }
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
            out global::tryAGI.OpenAI.BetaMCPToolCall? value)
        {
            value = McpCall;
            return IsMcpCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaMCPToolCall PickMcpCall() => McpCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpCall' but the value was {ToString()}.");

        /// <summary>
        /// A list of tools available on an MCP server.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaMCPListTools? McpListTools { get; init; }
#else
        public global::tryAGI.OpenAI.BetaMCPListTools? McpListTools { get; }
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
            out global::tryAGI.OpenAI.BetaMCPListTools? value)
        {
            value = McpListTools;
            return IsMcpListTools;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaMCPListTools PickMcpListTools() => McpListTools is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpListTools' but the value was {ToString()}.");

        /// <summary>
        /// A request for human approval of a tool invocation.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaMCPApprovalRequest? McpApprovalRequest { get; init; }
#else
        public global::tryAGI.OpenAI.BetaMCPApprovalRequest? McpApprovalRequest { get; }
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
            out global::tryAGI.OpenAI.BetaMCPApprovalRequest? value)
        {
            value = McpApprovalRequest;
            return IsMcpApprovalRequest;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaMCPApprovalRequest PickMcpApprovalRequest() => McpApprovalRequest is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpApprovalRequest' but the value was {ToString()}.");

        /// <summary>
        /// A response to an MCP approval request.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaMCPApprovalResponseResource? McpApprovalResponse { get; init; }
#else
        public global::tryAGI.OpenAI.BetaMCPApprovalResponseResource? McpApprovalResponse { get; }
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
            out global::tryAGI.OpenAI.BetaMCPApprovalResponseResource? value)
        {
            value = McpApprovalResponse;
            return IsMcpApprovalResponse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaMCPApprovalResponseResource PickMcpApprovalResponse() => McpApprovalResponse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'McpApprovalResponse' but the value was {ToString()}.");

        /// <summary>
        /// A call to a custom tool created by the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaCustomToolCall? CustomToolCall { get; init; }
#else
        public global::tryAGI.OpenAI.BetaCustomToolCall? CustomToolCall { get; }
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
            out global::tryAGI.OpenAI.BetaCustomToolCall? value)
        {
            value = CustomToolCall;
            return IsCustomToolCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaCustomToolCall PickCustomToolCall() => CustomToolCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CustomToolCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaCustomToolCallOutputResource? ResponseCustomToolCallOutputItem { get; init; }
#else
        public global::tryAGI.OpenAI.BetaCustomToolCallOutputResource? ResponseCustomToolCallOutputItem { get; }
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
            out global::tryAGI.OpenAI.BetaCustomToolCallOutputResource? value)
        {
            value = ResponseCustomToolCallOutputItem;
            return IsResponseCustomToolCallOutputItem;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaCustomToolCallOutputResource PickResponseCustomToolCallOutputItem() => ResponseCustomToolCallOutputItem is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ResponseCustomToolCallOutputItem' but the value was {ToString()}.");

        /// <summary>
        /// A request to return the source video's metadata.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaVideoMetadataCall? VideoMetadataCall { get; init; }
#else
        public global::tryAGI.OpenAI.BetaVideoMetadataCall? VideoMetadataCall { get; }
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
            out global::tryAGI.OpenAI.BetaVideoMetadataCall? value)
        {
            value = VideoMetadataCall;
            return IsVideoMetadataCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaVideoMetadataCall PickVideoMetadataCall() => VideoMetadataCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VideoMetadataCall' but the value was {ToString()}.");

        /// <summary>
        /// Metadata returned in response to a video call.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaVideoMetadataCallOutput? VideoMetadataCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.BetaVideoMetadataCallOutput? VideoMetadataCallOutput { get; }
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
            out global::tryAGI.OpenAI.BetaVideoMetadataCallOutput? value)
        {
            value = VideoMetadataCallOutput;
            return IsVideoMetadataCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaVideoMetadataCallOutput PickVideoMetadataCallOutput() => VideoMetadataCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VideoMetadataCallOutput' but the value was {ToString()}.");

        /// <summary>
        /// A request to read an interval of video.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaVideoReadCall? VideoReadCall { get; init; }
#else
        public global::tryAGI.OpenAI.BetaVideoReadCall? VideoReadCall { get; }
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
            out global::tryAGI.OpenAI.BetaVideoReadCall? value)
        {
            value = VideoReadCall;
            return IsVideoReadCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaVideoReadCall PickVideoReadCall() => VideoReadCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VideoReadCall' but the value was {ToString()}.");

        /// <summary>
        /// Frames, audio, or a diagnostic returned in response to a video read call.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaVideoReadCallOutput? VideoReadCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.BetaVideoReadCallOutput? VideoReadCallOutput { get; }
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
            out global::tryAGI.OpenAI.BetaVideoReadCallOutput? value)
        {
            value = VideoReadCallOutput;
            return IsVideoReadCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaVideoReadCallOutput PickVideoReadCallOutput() => VideoReadCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VideoReadCallOutput' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaOutputMessage value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaOutputMessage?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaOutputMessage?(BetaOutputItem @this) => @this.Message;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaOutputMessage? value)
        {
            Message = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromMessage(global::tryAGI.OpenAI.BetaOutputMessage? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaFileSearchToolCall value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaFileSearchToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaFileSearchToolCall?(BetaOutputItem @this) => @this.FileSearchCall;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaFileSearchToolCall? value)
        {
            FileSearchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromFileSearchCall(global::tryAGI.OpenAI.BetaFileSearchToolCall? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaFunctionToolCall value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaFunctionToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaFunctionToolCall?(BetaOutputItem @this) => @this.FunctionCall;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaFunctionToolCall? value)
        {
            FunctionCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromFunctionCall(global::tryAGI.OpenAI.BetaFunctionToolCall? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource?(BetaOutputItem @this) => @this.FunctionToolCallResource;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource? value)
        {
            FunctionToolCallResource = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromFunctionToolCallResource(global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaAgentMessage value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaAgentMessage?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaAgentMessage?(BetaOutputItem @this) => @this.AgentMessage;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaAgentMessage? value)
        {
            AgentMessage = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromAgentMessage(global::tryAGI.OpenAI.BetaAgentMessage? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaMultiAgentCall value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaMultiAgentCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaMultiAgentCall?(BetaOutputItem @this) => @this.MultiAgentCall;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaMultiAgentCall? value)
        {
            MultiAgentCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromMultiAgentCall(global::tryAGI.OpenAI.BetaMultiAgentCall? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaMultiAgentCallOutput value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaMultiAgentCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaMultiAgentCallOutput?(BetaOutputItem @this) => @this.MultiAgentCallOutput;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaMultiAgentCallOutput? value)
        {
            MultiAgentCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromMultiAgentCallOutput(global::tryAGI.OpenAI.BetaMultiAgentCallOutput? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaWebSearchToolCall value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaWebSearchToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaWebSearchToolCall?(BetaOutputItem @this) => @this.WebSearchCall;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaWebSearchToolCall? value)
        {
            WebSearchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromWebSearchCall(global::tryAGI.OpenAI.BetaWebSearchToolCall? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaComputerToolCall value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaComputerToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaComputerToolCall?(BetaOutputItem @this) => @this.ComputerCall;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaComputerToolCall? value)
        {
            ComputerCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromComputerCall(global::tryAGI.OpenAI.BetaComputerToolCall? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaComputerToolCallOutputResource value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaComputerToolCallOutputResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaComputerToolCallOutputResource?(BetaOutputItem @this) => @this.ComputerToolCallResource;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaComputerToolCallOutputResource? value)
        {
            ComputerToolCallResource = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromComputerToolCallResource(global::tryAGI.OpenAI.BetaComputerToolCallOutputResource? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaReasoningItem value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaReasoningItem?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaReasoningItem?(BetaOutputItem @this) => @this.Reasoning;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaReasoningItem? value)
        {
            Reasoning = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromReasoning(global::tryAGI.OpenAI.BetaReasoningItem? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaReasoningDeadline value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaReasoningDeadline?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaReasoningDeadline?(BetaOutputItem @this) => @this.ReasoningDeadline;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaReasoningDeadline? value)
        {
            ReasoningDeadline = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromReasoningDeadline(global::tryAGI.OpenAI.BetaReasoningDeadline? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaCurrentTimeReminder value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaCurrentTimeReminder?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaCurrentTimeReminder?(BetaOutputItem @this) => @this.CurrentTimeReminder;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaCurrentTimeReminder? value)
        {
            CurrentTimeReminder = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromCurrentTimeReminder(global::tryAGI.OpenAI.BetaCurrentTimeReminder? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaClockCall value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaClockCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaClockCall?(BetaOutputItem @this) => @this.ClockCall;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaClockCall? value)
        {
            ClockCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromClockCall(global::tryAGI.OpenAI.BetaClockCall? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaClockCallOutput value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaClockCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaClockCallOutput?(BetaOutputItem @this) => @this.ClockCallOutput;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaClockCallOutput? value)
        {
            ClockCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromClockCallOutput(global::tryAGI.OpenAI.BetaClockCallOutput? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaProgram value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaProgram?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaProgram?(BetaOutputItem @this) => @this.Program;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaProgram? value)
        {
            Program = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromProgram(global::tryAGI.OpenAI.BetaProgram? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaProgramOutput value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaProgramOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaProgramOutput?(BetaOutputItem @this) => @this.ProgramOutput;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaProgramOutput? value)
        {
            ProgramOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromProgramOutput(global::tryAGI.OpenAI.BetaProgramOutput? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaToolSearchCall value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaToolSearchCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaToolSearchCall?(BetaOutputItem @this) => @this.ToolSearchCall;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaToolSearchCall? value)
        {
            ToolSearchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromToolSearchCall(global::tryAGI.OpenAI.BetaToolSearchCall? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaToolSearchOutput value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaToolSearchOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaToolSearchOutput?(BetaOutputItem @this) => @this.ToolSearchOutput;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaToolSearchOutput? value)
        {
            ToolSearchOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromToolSearchOutput(global::tryAGI.OpenAI.BetaToolSearchOutput? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaAdditionalTools value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaAdditionalTools?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaAdditionalTools?(BetaOutputItem @this) => @this.AdditionalTools;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaAdditionalTools? value)
        {
            AdditionalTools = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromAdditionalTools(global::tryAGI.OpenAI.BetaAdditionalTools? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaCompactionBody value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaCompactionBody?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaCompactionBody?(BetaOutputItem @this) => @this.Compaction;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaCompactionBody? value)
        {
            Compaction = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromCompaction(global::tryAGI.OpenAI.BetaCompactionBody? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaImageGenToolCall value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaImageGenToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaImageGenToolCall?(BetaOutputItem @this) => @this.ImageGenerationCall;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaImageGenToolCall? value)
        {
            ImageGenerationCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromImageGenerationCall(global::tryAGI.OpenAI.BetaImageGenToolCall? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaCodeInterpreterToolCall value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaCodeInterpreterToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaCodeInterpreterToolCall?(BetaOutputItem @this) => @this.CodeInterpreterCall;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaCodeInterpreterToolCall? value)
        {
            CodeInterpreterCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromCodeInterpreterCall(global::tryAGI.OpenAI.BetaCodeInterpreterToolCall? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaFunctionShellCall value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaFunctionShellCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaFunctionShellCall?(BetaOutputItem @this) => @this.ShellCall;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaFunctionShellCall? value)
        {
            ShellCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromShellCall(global::tryAGI.OpenAI.BetaFunctionShellCall? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaFunctionShellCallOutput value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaFunctionShellCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaFunctionShellCallOutput?(BetaOutputItem @this) => @this.ShellCallOutput;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaFunctionShellCallOutput? value)
        {
            ShellCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromShellCallOutput(global::tryAGI.OpenAI.BetaFunctionShellCallOutput? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaApplyPatchToolCall value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaApplyPatchToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaApplyPatchToolCall?(BetaOutputItem @this) => @this.ApplyPatchCall;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaApplyPatchToolCall? value)
        {
            ApplyPatchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromApplyPatchCall(global::tryAGI.OpenAI.BetaApplyPatchToolCall? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput?(BetaOutputItem @this) => @this.ApplyPatchCallOutput;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput? value)
        {
            ApplyPatchCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromApplyPatchCallOutput(global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaMCPToolCall value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaMCPToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaMCPToolCall?(BetaOutputItem @this) => @this.McpCall;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaMCPToolCall? value)
        {
            McpCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromMcpCall(global::tryAGI.OpenAI.BetaMCPToolCall? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaMCPListTools value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaMCPListTools?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaMCPListTools?(BetaOutputItem @this) => @this.McpListTools;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaMCPListTools? value)
        {
            McpListTools = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromMcpListTools(global::tryAGI.OpenAI.BetaMCPListTools? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaMCPApprovalRequest value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaMCPApprovalRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaMCPApprovalRequest?(BetaOutputItem @this) => @this.McpApprovalRequest;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaMCPApprovalRequest? value)
        {
            McpApprovalRequest = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromMcpApprovalRequest(global::tryAGI.OpenAI.BetaMCPApprovalRequest? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaMCPApprovalResponseResource value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaMCPApprovalResponseResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaMCPApprovalResponseResource?(BetaOutputItem @this) => @this.McpApprovalResponse;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaMCPApprovalResponseResource? value)
        {
            McpApprovalResponse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromMcpApprovalResponse(global::tryAGI.OpenAI.BetaMCPApprovalResponseResource? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaCustomToolCall value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaCustomToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaCustomToolCall?(BetaOutputItem @this) => @this.CustomToolCall;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaCustomToolCall? value)
        {
            CustomToolCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromCustomToolCall(global::tryAGI.OpenAI.BetaCustomToolCall? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaCustomToolCallOutputResource value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaCustomToolCallOutputResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaCustomToolCallOutputResource?(BetaOutputItem @this) => @this.ResponseCustomToolCallOutputItem;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaCustomToolCallOutputResource? value)
        {
            ResponseCustomToolCallOutputItem = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromResponseCustomToolCallOutputItem(global::tryAGI.OpenAI.BetaCustomToolCallOutputResource? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaVideoMetadataCall value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaVideoMetadataCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaVideoMetadataCall?(BetaOutputItem @this) => @this.VideoMetadataCall;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaVideoMetadataCall? value)
        {
            VideoMetadataCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromVideoMetadataCall(global::tryAGI.OpenAI.BetaVideoMetadataCall? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaVideoMetadataCallOutput value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaVideoMetadataCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaVideoMetadataCallOutput?(BetaOutputItem @this) => @this.VideoMetadataCallOutput;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaVideoMetadataCallOutput? value)
        {
            VideoMetadataCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromVideoMetadataCallOutput(global::tryAGI.OpenAI.BetaVideoMetadataCallOutput? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaVideoReadCall value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaVideoReadCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaVideoReadCall?(BetaOutputItem @this) => @this.VideoReadCall;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaVideoReadCall? value)
        {
            VideoReadCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromVideoReadCall(global::tryAGI.OpenAI.BetaVideoReadCall? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaOutputItem(global::tryAGI.OpenAI.BetaVideoReadCallOutput value) => new BetaOutputItem((global::tryAGI.OpenAI.BetaVideoReadCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaVideoReadCallOutput?(BetaOutputItem @this) => @this.VideoReadCallOutput;

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(global::tryAGI.OpenAI.BetaVideoReadCallOutput? value)
        {
            VideoReadCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaOutputItem FromVideoReadCallOutput(global::tryAGI.OpenAI.BetaVideoReadCallOutput? value) => new BetaOutputItem(value);

        /// <summary>
        ///
        /// </summary>
        public BetaOutputItem(
            global::tryAGI.OpenAI.BetaOutputMessage? message,
            global::tryAGI.OpenAI.BetaFileSearchToolCall? fileSearchCall,
            global::tryAGI.OpenAI.BetaFunctionToolCall? functionCall,
            global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource? functionToolCallResource,
            global::tryAGI.OpenAI.BetaAgentMessage? agentMessage,
            global::tryAGI.OpenAI.BetaMultiAgentCall? multiAgentCall,
            global::tryAGI.OpenAI.BetaMultiAgentCallOutput? multiAgentCallOutput,
            global::tryAGI.OpenAI.BetaWebSearchToolCall? webSearchCall,
            global::tryAGI.OpenAI.BetaComputerToolCall? computerCall,
            global::tryAGI.OpenAI.BetaComputerToolCallOutputResource? computerToolCallResource,
            global::tryAGI.OpenAI.BetaReasoningItem? reasoning,
            global::tryAGI.OpenAI.BetaReasoningDeadline? reasoningDeadline,
            global::tryAGI.OpenAI.BetaCurrentTimeReminder? currentTimeReminder,
            global::tryAGI.OpenAI.BetaClockCall? clockCall,
            global::tryAGI.OpenAI.BetaClockCallOutput? clockCallOutput,
            global::tryAGI.OpenAI.BetaProgram? program,
            global::tryAGI.OpenAI.BetaProgramOutput? programOutput,
            global::tryAGI.OpenAI.BetaToolSearchCall? toolSearchCall,
            global::tryAGI.OpenAI.BetaToolSearchOutput? toolSearchOutput,
            global::tryAGI.OpenAI.BetaAdditionalTools? additionalTools,
            global::tryAGI.OpenAI.BetaCompactionBody? compaction,
            global::tryAGI.OpenAI.BetaImageGenToolCall? imageGenerationCall,
            global::tryAGI.OpenAI.BetaCodeInterpreterToolCall? codeInterpreterCall,
            global::tryAGI.OpenAI.BetaFunctionShellCall? shellCall,
            global::tryAGI.OpenAI.BetaFunctionShellCallOutput? shellCallOutput,
            global::tryAGI.OpenAI.BetaApplyPatchToolCall? applyPatchCall,
            global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput? applyPatchCallOutput,
            global::tryAGI.OpenAI.BetaMCPToolCall? mcpCall,
            global::tryAGI.OpenAI.BetaMCPListTools? mcpListTools,
            global::tryAGI.OpenAI.BetaMCPApprovalRequest? mcpApprovalRequest,
            global::tryAGI.OpenAI.BetaMCPApprovalResponseResource? mcpApprovalResponse,
            global::tryAGI.OpenAI.BetaCustomToolCall? customToolCall,
            global::tryAGI.OpenAI.BetaCustomToolCallOutputResource? responseCustomToolCallOutputItem,
            global::tryAGI.OpenAI.BetaVideoMetadataCall? videoMetadataCall,
            global::tryAGI.OpenAI.BetaVideoMetadataCallOutput? videoMetadataCallOutput,
            global::tryAGI.OpenAI.BetaVideoReadCall? videoReadCall,
            global::tryAGI.OpenAI.BetaVideoReadCallOutput? videoReadCallOutput
            )
        {
            Message = message;
            FileSearchCall = fileSearchCall;
            FunctionCall = functionCall;
            FunctionToolCallResource = functionToolCallResource;
            AgentMessage = agentMessage;
            MultiAgentCall = multiAgentCall;
            MultiAgentCallOutput = multiAgentCallOutput;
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
            MultiAgentCallOutput as object ??
            MultiAgentCall as object ??
            AgentMessage as object ??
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
            AgentMessage?.ToString() ??
            MultiAgentCall?.ToString() ??
            MultiAgentCallOutput?.ToString() ??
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
            return IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && IsVideoMetadataCallOutput && !IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && IsVideoReadCall && !IsVideoReadCallOutput || !IsMessage && !IsFileSearchCall && !IsFunctionCall && !IsFunctionToolCallResource && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsWebSearchCall && !IsComputerCall && !IsComputerToolCallResource && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpCall && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsCustomToolCall && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoMetadataCallOutput && !IsVideoReadCall && IsVideoReadCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.BetaOutputMessage, TResult>? message = null,
            global::System.Func<global::tryAGI.OpenAI.BetaFileSearchToolCall, TResult>? fileSearchCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaFunctionToolCall, TResult>? functionCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource?, TResult>? functionToolCallResource = null,
            global::System.Func<global::tryAGI.OpenAI.BetaAgentMessage, TResult>? agentMessage = null,
            global::System.Func<global::tryAGI.OpenAI.BetaMultiAgentCall, TResult>? multiAgentCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaMultiAgentCallOutput, TResult>? multiAgentCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.BetaWebSearchToolCall, TResult>? webSearchCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaComputerToolCall, TResult>? computerCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaComputerToolCallOutputResource?, TResult>? computerToolCallResource = null,
            global::System.Func<global::tryAGI.OpenAI.BetaReasoningItem, TResult>? reasoning = null,
            global::System.Func<global::tryAGI.OpenAI.BetaReasoningDeadline, TResult>? reasoningDeadline = null,
            global::System.Func<global::tryAGI.OpenAI.BetaCurrentTimeReminder, TResult>? currentTimeReminder = null,
            global::System.Func<global::tryAGI.OpenAI.BetaClockCall, TResult>? clockCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaClockCallOutput, TResult>? clockCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.BetaProgram, TResult>? program = null,
            global::System.Func<global::tryAGI.OpenAI.BetaProgramOutput, TResult>? programOutput = null,
            global::System.Func<global::tryAGI.OpenAI.BetaToolSearchCall, TResult>? toolSearchCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaToolSearchOutput, TResult>? toolSearchOutput = null,
            global::System.Func<global::tryAGI.OpenAI.BetaAdditionalTools, TResult>? additionalTools = null,
            global::System.Func<global::tryAGI.OpenAI.BetaCompactionBody, TResult>? compaction = null,
            global::System.Func<global::tryAGI.OpenAI.BetaImageGenToolCall, TResult>? imageGenerationCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaCodeInterpreterToolCall, TResult>? codeInterpreterCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaFunctionShellCall, TResult>? shellCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaFunctionShellCallOutput, TResult>? shellCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.BetaApplyPatchToolCall, TResult>? applyPatchCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput, TResult>? applyPatchCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.BetaMCPToolCall, TResult>? mcpCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaMCPListTools, TResult>? mcpListTools = null,
            global::System.Func<global::tryAGI.OpenAI.BetaMCPApprovalRequest, TResult>? mcpApprovalRequest = null,
            global::System.Func<global::tryAGI.OpenAI.BetaMCPApprovalResponseResource, TResult>? mcpApprovalResponse = null,
            global::System.Func<global::tryAGI.OpenAI.BetaCustomToolCall, TResult>? customToolCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaCustomToolCallOutputResource?, TResult>? responseCustomToolCallOutputItem = null,
            global::System.Func<global::tryAGI.OpenAI.BetaVideoMetadataCall, TResult>? videoMetadataCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaVideoMetadataCallOutput, TResult>? videoMetadataCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.BetaVideoReadCall, TResult>? videoReadCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaVideoReadCallOutput, TResult>? videoReadCallOutput = null,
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
            else if (AgentMessage is { } __value4 && agentMessage != null)
            {
                return agentMessage(__value4);
            }
            else if (MultiAgentCall is { } __value5 && multiAgentCall != null)
            {
                return multiAgentCall(__value5);
            }
            else if (MultiAgentCallOutput is { } __value6 && multiAgentCallOutput != null)
            {
                return multiAgentCallOutput(__value6);
            }
            else if (WebSearchCall is { } __value7 && webSearchCall != null)
            {
                return webSearchCall(__value7);
            }
            else if (ComputerCall is { } __value8 && computerCall != null)
            {
                return computerCall(__value8);
            }
            else if (ComputerToolCallResource is { } __value9 && computerToolCallResource != null)
            {
                return computerToolCallResource(__value9);
            }
            else if (Reasoning is { } __value10 && reasoning != null)
            {
                return reasoning(__value10);
            }
            else if (ReasoningDeadline is { } __value11 && reasoningDeadline != null)
            {
                return reasoningDeadline(__value11);
            }
            else if (CurrentTimeReminder is { } __value12 && currentTimeReminder != null)
            {
                return currentTimeReminder(__value12);
            }
            else if (ClockCall is { } __value13 && clockCall != null)
            {
                return clockCall(__value13);
            }
            else if (ClockCallOutput is { } __value14 && clockCallOutput != null)
            {
                return clockCallOutput(__value14);
            }
            else if (Program is { } __value15 && program != null)
            {
                return program(__value15);
            }
            else if (ProgramOutput is { } __value16 && programOutput != null)
            {
                return programOutput(__value16);
            }
            else if (ToolSearchCall is { } __value17 && toolSearchCall != null)
            {
                return toolSearchCall(__value17);
            }
            else if (ToolSearchOutput is { } __value18 && toolSearchOutput != null)
            {
                return toolSearchOutput(__value18);
            }
            else if (AdditionalTools is { } __value19 && additionalTools != null)
            {
                return additionalTools(__value19);
            }
            else if (Compaction is { } __value20 && compaction != null)
            {
                return compaction(__value20);
            }
            else if (ImageGenerationCall is { } __value21 && imageGenerationCall != null)
            {
                return imageGenerationCall(__value21);
            }
            else if (CodeInterpreterCall is { } __value22 && codeInterpreterCall != null)
            {
                return codeInterpreterCall(__value22);
            }
            else if (ShellCall is { } __value23 && shellCall != null)
            {
                return shellCall(__value23);
            }
            else if (ShellCallOutput is { } __value24 && shellCallOutput != null)
            {
                return shellCallOutput(__value24);
            }
            else if (ApplyPatchCall is { } __value25 && applyPatchCall != null)
            {
                return applyPatchCall(__value25);
            }
            else if (ApplyPatchCallOutput is { } __value26 && applyPatchCallOutput != null)
            {
                return applyPatchCallOutput(__value26);
            }
            else if (McpCall is { } __value27 && mcpCall != null)
            {
                return mcpCall(__value27);
            }
            else if (McpListTools is { } __value28 && mcpListTools != null)
            {
                return mcpListTools(__value28);
            }
            else if (McpApprovalRequest is { } __value29 && mcpApprovalRequest != null)
            {
                return mcpApprovalRequest(__value29);
            }
            else if (McpApprovalResponse is { } __value30 && mcpApprovalResponse != null)
            {
                return mcpApprovalResponse(__value30);
            }
            else if (CustomToolCall is { } __value31 && customToolCall != null)
            {
                return customToolCall(__value31);
            }
            else if (ResponseCustomToolCallOutputItem is { } __value32 && responseCustomToolCallOutputItem != null)
            {
                return responseCustomToolCallOutputItem(__value32);
            }
            else if (VideoMetadataCall is { } __value33 && videoMetadataCall != null)
            {
                return videoMetadataCall(__value33);
            }
            else if (VideoMetadataCallOutput is { } __value34 && videoMetadataCallOutput != null)
            {
                return videoMetadataCallOutput(__value34);
            }
            else if (VideoReadCall is { } __value35 && videoReadCall != null)
            {
                return videoReadCall(__value35);
            }
            else if (VideoReadCallOutput is { } __value36 && videoReadCallOutput != null)
            {
                return videoReadCallOutput(__value36);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.BetaOutputMessage>? message = null,

            global::System.Action<global::tryAGI.OpenAI.BetaFileSearchToolCall>? fileSearchCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaFunctionToolCall>? functionCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource?>? functionToolCallResource = null,

            global::System.Action<global::tryAGI.OpenAI.BetaAgentMessage>? agentMessage = null,

            global::System.Action<global::tryAGI.OpenAI.BetaMultiAgentCall>? multiAgentCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaMultiAgentCallOutput>? multiAgentCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.BetaWebSearchToolCall>? webSearchCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaComputerToolCall>? computerCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaComputerToolCallOutputResource?>? computerToolCallResource = null,

            global::System.Action<global::tryAGI.OpenAI.BetaReasoningItem>? reasoning = null,

            global::System.Action<global::tryAGI.OpenAI.BetaReasoningDeadline>? reasoningDeadline = null,

            global::System.Action<global::tryAGI.OpenAI.BetaCurrentTimeReminder>? currentTimeReminder = null,

            global::System.Action<global::tryAGI.OpenAI.BetaClockCall>? clockCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaClockCallOutput>? clockCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.BetaProgram>? program = null,

            global::System.Action<global::tryAGI.OpenAI.BetaProgramOutput>? programOutput = null,

            global::System.Action<global::tryAGI.OpenAI.BetaToolSearchCall>? toolSearchCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaToolSearchOutput>? toolSearchOutput = null,

            global::System.Action<global::tryAGI.OpenAI.BetaAdditionalTools>? additionalTools = null,

            global::System.Action<global::tryAGI.OpenAI.BetaCompactionBody>? compaction = null,

            global::System.Action<global::tryAGI.OpenAI.BetaImageGenToolCall>? imageGenerationCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaCodeInterpreterToolCall>? codeInterpreterCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaFunctionShellCall>? shellCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaFunctionShellCallOutput>? shellCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.BetaApplyPatchToolCall>? applyPatchCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput>? applyPatchCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.BetaMCPToolCall>? mcpCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaMCPListTools>? mcpListTools = null,

            global::System.Action<global::tryAGI.OpenAI.BetaMCPApprovalRequest>? mcpApprovalRequest = null,

            global::System.Action<global::tryAGI.OpenAI.BetaMCPApprovalResponseResource>? mcpApprovalResponse = null,

            global::System.Action<global::tryAGI.OpenAI.BetaCustomToolCall>? customToolCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaCustomToolCallOutputResource?>? responseCustomToolCallOutputItem = null,

            global::System.Action<global::tryAGI.OpenAI.BetaVideoMetadataCall>? videoMetadataCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaVideoMetadataCallOutput>? videoMetadataCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.BetaVideoReadCall>? videoReadCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaVideoReadCallOutput>? videoReadCallOutput = null,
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
            else if (AgentMessage is { } __value4)
            {
                agentMessage?.Invoke(__value4);
            }
            else if (MultiAgentCall is { } __value5)
            {
                multiAgentCall?.Invoke(__value5);
            }
            else if (MultiAgentCallOutput is { } __value6)
            {
                multiAgentCallOutput?.Invoke(__value6);
            }
            else if (WebSearchCall is { } __value7)
            {
                webSearchCall?.Invoke(__value7);
            }
            else if (ComputerCall is { } __value8)
            {
                computerCall?.Invoke(__value8);
            }
            else if (ComputerToolCallResource is { } __value9)
            {
                computerToolCallResource?.Invoke(__value9);
            }
            else if (Reasoning is { } __value10)
            {
                reasoning?.Invoke(__value10);
            }
            else if (ReasoningDeadline is { } __value11)
            {
                reasoningDeadline?.Invoke(__value11);
            }
            else if (CurrentTimeReminder is { } __value12)
            {
                currentTimeReminder?.Invoke(__value12);
            }
            else if (ClockCall is { } __value13)
            {
                clockCall?.Invoke(__value13);
            }
            else if (ClockCallOutput is { } __value14)
            {
                clockCallOutput?.Invoke(__value14);
            }
            else if (Program is { } __value15)
            {
                program?.Invoke(__value15);
            }
            else if (ProgramOutput is { } __value16)
            {
                programOutput?.Invoke(__value16);
            }
            else if (ToolSearchCall is { } __value17)
            {
                toolSearchCall?.Invoke(__value17);
            }
            else if (ToolSearchOutput is { } __value18)
            {
                toolSearchOutput?.Invoke(__value18);
            }
            else if (AdditionalTools is { } __value19)
            {
                additionalTools?.Invoke(__value19);
            }
            else if (Compaction is { } __value20)
            {
                compaction?.Invoke(__value20);
            }
            else if (ImageGenerationCall is { } __value21)
            {
                imageGenerationCall?.Invoke(__value21);
            }
            else if (CodeInterpreterCall is { } __value22)
            {
                codeInterpreterCall?.Invoke(__value22);
            }
            else if (ShellCall is { } __value23)
            {
                shellCall?.Invoke(__value23);
            }
            else if (ShellCallOutput is { } __value24)
            {
                shellCallOutput?.Invoke(__value24);
            }
            else if (ApplyPatchCall is { } __value25)
            {
                applyPatchCall?.Invoke(__value25);
            }
            else if (ApplyPatchCallOutput is { } __value26)
            {
                applyPatchCallOutput?.Invoke(__value26);
            }
            else if (McpCall is { } __value27)
            {
                mcpCall?.Invoke(__value27);
            }
            else if (McpListTools is { } __value28)
            {
                mcpListTools?.Invoke(__value28);
            }
            else if (McpApprovalRequest is { } __value29)
            {
                mcpApprovalRequest?.Invoke(__value29);
            }
            else if (McpApprovalResponse is { } __value30)
            {
                mcpApprovalResponse?.Invoke(__value30);
            }
            else if (CustomToolCall is { } __value31)
            {
                customToolCall?.Invoke(__value31);
            }
            else if (ResponseCustomToolCallOutputItem is { } __value32)
            {
                responseCustomToolCallOutputItem?.Invoke(__value32);
            }
            else if (VideoMetadataCall is { } __value33)
            {
                videoMetadataCall?.Invoke(__value33);
            }
            else if (VideoMetadataCallOutput is { } __value34)
            {
                videoMetadataCallOutput?.Invoke(__value34);
            }
            else if (VideoReadCall is { } __value35)
            {
                videoReadCall?.Invoke(__value35);
            }
            else if (VideoReadCallOutput is { } __value36)
            {
                videoReadCallOutput?.Invoke(__value36);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.BetaOutputMessage>? message = null,
            global::System.Action<global::tryAGI.OpenAI.BetaFileSearchToolCall>? fileSearchCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaFunctionToolCall>? functionCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource?>? functionToolCallResource = null,
            global::System.Action<global::tryAGI.OpenAI.BetaAgentMessage>? agentMessage = null,
            global::System.Action<global::tryAGI.OpenAI.BetaMultiAgentCall>? multiAgentCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaMultiAgentCallOutput>? multiAgentCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.BetaWebSearchToolCall>? webSearchCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaComputerToolCall>? computerCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaComputerToolCallOutputResource?>? computerToolCallResource = null,
            global::System.Action<global::tryAGI.OpenAI.BetaReasoningItem>? reasoning = null,
            global::System.Action<global::tryAGI.OpenAI.BetaReasoningDeadline>? reasoningDeadline = null,
            global::System.Action<global::tryAGI.OpenAI.BetaCurrentTimeReminder>? currentTimeReminder = null,
            global::System.Action<global::tryAGI.OpenAI.BetaClockCall>? clockCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaClockCallOutput>? clockCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.BetaProgram>? program = null,
            global::System.Action<global::tryAGI.OpenAI.BetaProgramOutput>? programOutput = null,
            global::System.Action<global::tryAGI.OpenAI.BetaToolSearchCall>? toolSearchCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaToolSearchOutput>? toolSearchOutput = null,
            global::System.Action<global::tryAGI.OpenAI.BetaAdditionalTools>? additionalTools = null,
            global::System.Action<global::tryAGI.OpenAI.BetaCompactionBody>? compaction = null,
            global::System.Action<global::tryAGI.OpenAI.BetaImageGenToolCall>? imageGenerationCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaCodeInterpreterToolCall>? codeInterpreterCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaFunctionShellCall>? shellCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaFunctionShellCallOutput>? shellCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.BetaApplyPatchToolCall>? applyPatchCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput>? applyPatchCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.BetaMCPToolCall>? mcpCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaMCPListTools>? mcpListTools = null,
            global::System.Action<global::tryAGI.OpenAI.BetaMCPApprovalRequest>? mcpApprovalRequest = null,
            global::System.Action<global::tryAGI.OpenAI.BetaMCPApprovalResponseResource>? mcpApprovalResponse = null,
            global::System.Action<global::tryAGI.OpenAI.BetaCustomToolCall>? customToolCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaCustomToolCallOutputResource?>? responseCustomToolCallOutputItem = null,
            global::System.Action<global::tryAGI.OpenAI.BetaVideoMetadataCall>? videoMetadataCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaVideoMetadataCallOutput>? videoMetadataCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.BetaVideoReadCall>? videoReadCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaVideoReadCallOutput>? videoReadCallOutput = null,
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
            else if (AgentMessage is { } __value4)
            {
                agentMessage?.Invoke(__value4);
            }
            else if (MultiAgentCall is { } __value5)
            {
                multiAgentCall?.Invoke(__value5);
            }
            else if (MultiAgentCallOutput is { } __value6)
            {
                multiAgentCallOutput?.Invoke(__value6);
            }
            else if (WebSearchCall is { } __value7)
            {
                webSearchCall?.Invoke(__value7);
            }
            else if (ComputerCall is { } __value8)
            {
                computerCall?.Invoke(__value8);
            }
            else if (ComputerToolCallResource is { } __value9)
            {
                computerToolCallResource?.Invoke(__value9);
            }
            else if (Reasoning is { } __value10)
            {
                reasoning?.Invoke(__value10);
            }
            else if (ReasoningDeadline is { } __value11)
            {
                reasoningDeadline?.Invoke(__value11);
            }
            else if (CurrentTimeReminder is { } __value12)
            {
                currentTimeReminder?.Invoke(__value12);
            }
            else if (ClockCall is { } __value13)
            {
                clockCall?.Invoke(__value13);
            }
            else if (ClockCallOutput is { } __value14)
            {
                clockCallOutput?.Invoke(__value14);
            }
            else if (Program is { } __value15)
            {
                program?.Invoke(__value15);
            }
            else if (ProgramOutput is { } __value16)
            {
                programOutput?.Invoke(__value16);
            }
            else if (ToolSearchCall is { } __value17)
            {
                toolSearchCall?.Invoke(__value17);
            }
            else if (ToolSearchOutput is { } __value18)
            {
                toolSearchOutput?.Invoke(__value18);
            }
            else if (AdditionalTools is { } __value19)
            {
                additionalTools?.Invoke(__value19);
            }
            else if (Compaction is { } __value20)
            {
                compaction?.Invoke(__value20);
            }
            else if (ImageGenerationCall is { } __value21)
            {
                imageGenerationCall?.Invoke(__value21);
            }
            else if (CodeInterpreterCall is { } __value22)
            {
                codeInterpreterCall?.Invoke(__value22);
            }
            else if (ShellCall is { } __value23)
            {
                shellCall?.Invoke(__value23);
            }
            else if (ShellCallOutput is { } __value24)
            {
                shellCallOutput?.Invoke(__value24);
            }
            else if (ApplyPatchCall is { } __value25)
            {
                applyPatchCall?.Invoke(__value25);
            }
            else if (ApplyPatchCallOutput is { } __value26)
            {
                applyPatchCallOutput?.Invoke(__value26);
            }
            else if (McpCall is { } __value27)
            {
                mcpCall?.Invoke(__value27);
            }
            else if (McpListTools is { } __value28)
            {
                mcpListTools?.Invoke(__value28);
            }
            else if (McpApprovalRequest is { } __value29)
            {
                mcpApprovalRequest?.Invoke(__value29);
            }
            else if (McpApprovalResponse is { } __value30)
            {
                mcpApprovalResponse?.Invoke(__value30);
            }
            else if (CustomToolCall is { } __value31)
            {
                customToolCall?.Invoke(__value31);
            }
            else if (ResponseCustomToolCallOutputItem is { } __value32)
            {
                responseCustomToolCallOutputItem?.Invoke(__value32);
            }
            else if (VideoMetadataCall is { } __value33)
            {
                videoMetadataCall?.Invoke(__value33);
            }
            else if (VideoMetadataCallOutput is { } __value34)
            {
                videoMetadataCallOutput?.Invoke(__value34);
            }
            else if (VideoReadCall is { } __value35)
            {
                videoReadCall?.Invoke(__value35);
            }
            else if (VideoReadCallOutput is { } __value36)
            {
                videoReadCallOutput?.Invoke(__value36);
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
                typeof(global::tryAGI.OpenAI.BetaOutputMessage),
                FileSearchCall,
                typeof(global::tryAGI.OpenAI.BetaFileSearchToolCall),
                FunctionCall,
                typeof(global::tryAGI.OpenAI.BetaFunctionToolCall),
                FunctionToolCallResource,
                typeof(global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource),
                AgentMessage,
                typeof(global::tryAGI.OpenAI.BetaAgentMessage),
                MultiAgentCall,
                typeof(global::tryAGI.OpenAI.BetaMultiAgentCall),
                MultiAgentCallOutput,
                typeof(global::tryAGI.OpenAI.BetaMultiAgentCallOutput),
                WebSearchCall,
                typeof(global::tryAGI.OpenAI.BetaWebSearchToolCall),
                ComputerCall,
                typeof(global::tryAGI.OpenAI.BetaComputerToolCall),
                ComputerToolCallResource,
                typeof(global::tryAGI.OpenAI.BetaComputerToolCallOutputResource),
                Reasoning,
                typeof(global::tryAGI.OpenAI.BetaReasoningItem),
                ReasoningDeadline,
                typeof(global::tryAGI.OpenAI.BetaReasoningDeadline),
                CurrentTimeReminder,
                typeof(global::tryAGI.OpenAI.BetaCurrentTimeReminder),
                ClockCall,
                typeof(global::tryAGI.OpenAI.BetaClockCall),
                ClockCallOutput,
                typeof(global::tryAGI.OpenAI.BetaClockCallOutput),
                Program,
                typeof(global::tryAGI.OpenAI.BetaProgram),
                ProgramOutput,
                typeof(global::tryAGI.OpenAI.BetaProgramOutput),
                ToolSearchCall,
                typeof(global::tryAGI.OpenAI.BetaToolSearchCall),
                ToolSearchOutput,
                typeof(global::tryAGI.OpenAI.BetaToolSearchOutput),
                AdditionalTools,
                typeof(global::tryAGI.OpenAI.BetaAdditionalTools),
                Compaction,
                typeof(global::tryAGI.OpenAI.BetaCompactionBody),
                ImageGenerationCall,
                typeof(global::tryAGI.OpenAI.BetaImageGenToolCall),
                CodeInterpreterCall,
                typeof(global::tryAGI.OpenAI.BetaCodeInterpreterToolCall),
                ShellCall,
                typeof(global::tryAGI.OpenAI.BetaFunctionShellCall),
                ShellCallOutput,
                typeof(global::tryAGI.OpenAI.BetaFunctionShellCallOutput),
                ApplyPatchCall,
                typeof(global::tryAGI.OpenAI.BetaApplyPatchToolCall),
                ApplyPatchCallOutput,
                typeof(global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput),
                McpCall,
                typeof(global::tryAGI.OpenAI.BetaMCPToolCall),
                McpListTools,
                typeof(global::tryAGI.OpenAI.BetaMCPListTools),
                McpApprovalRequest,
                typeof(global::tryAGI.OpenAI.BetaMCPApprovalRequest),
                McpApprovalResponse,
                typeof(global::tryAGI.OpenAI.BetaMCPApprovalResponseResource),
                CustomToolCall,
                typeof(global::tryAGI.OpenAI.BetaCustomToolCall),
                ResponseCustomToolCallOutputItem,
                typeof(global::tryAGI.OpenAI.BetaCustomToolCallOutputResource),
                VideoMetadataCall,
                typeof(global::tryAGI.OpenAI.BetaVideoMetadataCall),
                VideoMetadataCallOutput,
                typeof(global::tryAGI.OpenAI.BetaVideoMetadataCallOutput),
                VideoReadCall,
                typeof(global::tryAGI.OpenAI.BetaVideoReadCall),
                VideoReadCallOutput,
                typeof(global::tryAGI.OpenAI.BetaVideoReadCallOutput),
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
        public bool Equals(BetaOutputItem other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaOutputMessage?>.Default.Equals(Message, other.Message) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaFileSearchToolCall?>.Default.Equals(FileSearchCall, other.FileSearchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaFunctionToolCall?>.Default.Equals(FunctionCall, other.FunctionCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource?>.Default.Equals(FunctionToolCallResource, other.FunctionToolCallResource) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaAgentMessage?>.Default.Equals(AgentMessage, other.AgentMessage) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaMultiAgentCall?>.Default.Equals(MultiAgentCall, other.MultiAgentCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaMultiAgentCallOutput?>.Default.Equals(MultiAgentCallOutput, other.MultiAgentCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaWebSearchToolCall?>.Default.Equals(WebSearchCall, other.WebSearchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaComputerToolCall?>.Default.Equals(ComputerCall, other.ComputerCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaComputerToolCallOutputResource?>.Default.Equals(ComputerToolCallResource, other.ComputerToolCallResource) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaReasoningItem?>.Default.Equals(Reasoning, other.Reasoning) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaReasoningDeadline?>.Default.Equals(ReasoningDeadline, other.ReasoningDeadline) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaCurrentTimeReminder?>.Default.Equals(CurrentTimeReminder, other.CurrentTimeReminder) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaClockCall?>.Default.Equals(ClockCall, other.ClockCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaClockCallOutput?>.Default.Equals(ClockCallOutput, other.ClockCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaProgram?>.Default.Equals(Program, other.Program) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaProgramOutput?>.Default.Equals(ProgramOutput, other.ProgramOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaToolSearchCall?>.Default.Equals(ToolSearchCall, other.ToolSearchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaToolSearchOutput?>.Default.Equals(ToolSearchOutput, other.ToolSearchOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaAdditionalTools?>.Default.Equals(AdditionalTools, other.AdditionalTools) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaCompactionBody?>.Default.Equals(Compaction, other.Compaction) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaImageGenToolCall?>.Default.Equals(ImageGenerationCall, other.ImageGenerationCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaCodeInterpreterToolCall?>.Default.Equals(CodeInterpreterCall, other.CodeInterpreterCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaFunctionShellCall?>.Default.Equals(ShellCall, other.ShellCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaFunctionShellCallOutput?>.Default.Equals(ShellCallOutput, other.ShellCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaApplyPatchToolCall?>.Default.Equals(ApplyPatchCall, other.ApplyPatchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput?>.Default.Equals(ApplyPatchCallOutput, other.ApplyPatchCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaMCPToolCall?>.Default.Equals(McpCall, other.McpCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaMCPListTools?>.Default.Equals(McpListTools, other.McpListTools) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaMCPApprovalRequest?>.Default.Equals(McpApprovalRequest, other.McpApprovalRequest) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaMCPApprovalResponseResource?>.Default.Equals(McpApprovalResponse, other.McpApprovalResponse) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaCustomToolCall?>.Default.Equals(CustomToolCall, other.CustomToolCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaCustomToolCallOutputResource?>.Default.Equals(ResponseCustomToolCallOutputItem, other.ResponseCustomToolCallOutputItem) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaVideoMetadataCall?>.Default.Equals(VideoMetadataCall, other.VideoMetadataCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaVideoMetadataCallOutput?>.Default.Equals(VideoMetadataCallOutput, other.VideoMetadataCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaVideoReadCall?>.Default.Equals(VideoReadCall, other.VideoReadCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaVideoReadCallOutput?>.Default.Equals(VideoReadCallOutput, other.VideoReadCallOutput)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaOutputItem obj1, BetaOutputItem obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaOutputItem>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaOutputItem obj1, BetaOutputItem obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaOutputItem o && Equals(o);
        }
    }
}
