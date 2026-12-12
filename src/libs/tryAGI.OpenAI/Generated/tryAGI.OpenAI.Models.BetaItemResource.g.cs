#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Content item used to generate a response.
    /// </summary>
    public readonly partial struct BetaItemResource : global::System.IEquatable<BetaItemResource>
    {
        /// <summary>
        /// A message input to the model with a role indicating instruction following<br/>
        /// hierarchy. Instructions given with the `developer` or `system` role take<br/>
        /// precedence over instructions given with the `user` role.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaInputMessageResource? Message1 { get; init; }
#else
        public global::tryAGI.OpenAI.BetaInputMessageResource? Message1 { get; }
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
            out global::tryAGI.OpenAI.BetaInputMessageResource? value)
        {
            value = Message1;
            return IsMessage1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaInputMessageResource PickMessage1() => Message1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Message1' but the value was {ToString()}.");

        /// <summary>
        /// An output message from the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaOutputMessage? Message2 { get; init; }
#else
        public global::tryAGI.OpenAI.BetaOutputMessage? Message2 { get; }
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
            out global::tryAGI.OpenAI.BetaOutputMessage? value)
        {
            value = Message2;
            return IsMessage2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaOutputMessage PickMessage2() => Message2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Message2' but the value was {ToString()}.");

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
        public global::tryAGI.OpenAI.BetaComputerToolCallOutputResource? ComputerToolCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.BetaComputerToolCallOutputResource? ComputerToolCallOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ComputerToolCallOutput))]
#endif
        public bool IsComputerToolCallOutput => ComputerToolCallOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickComputerToolCallOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaComputerToolCallOutputResource? value)
        {
            value = ComputerToolCallOutput;
            return IsComputerToolCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaComputerToolCallOutputResource PickComputerToolCallOutput() => ComputerToolCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ComputerToolCallOutput' but the value was {ToString()}.");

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
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaFunctionToolCallResource? FunctionToolCall { get; init; }
#else
        public global::tryAGI.OpenAI.BetaFunctionToolCallResource? FunctionToolCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FunctionToolCall))]
#endif
        public bool IsFunctionToolCall => FunctionToolCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFunctionToolCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaFunctionToolCallResource? value)
        {
            value = FunctionToolCall;
            return IsFunctionToolCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaFunctionToolCallResource PickFunctionToolCall() => FunctionToolCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FunctionToolCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource? FunctionToolCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource? FunctionToolCallOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FunctionToolCallOutput))]
#endif
        public bool IsFunctionToolCallOutput => FunctionToolCallOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFunctionToolCallOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource? value)
        {
            value = FunctionToolCallOutput;
            return IsFunctionToolCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource PickFunctionToolCallOutput() => FunctionToolCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FunctionToolCallOutput' but the value was {ToString()}.");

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
        /// A configuration update for subsequent responses. Each setting stays in effect<br/>
        /// until a later update replaces that setting.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaResponseConfigurationUpdate? ConfigurationUpdate { get; init; }
#else
        public global::tryAGI.OpenAI.BetaResponseConfigurationUpdate? ConfigurationUpdate { get; }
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
            out global::tryAGI.OpenAI.BetaResponseConfigurationUpdate? value)
        {
            value = ConfigurationUpdate;
            return IsConfigurationUpdate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaResponseConfigurationUpdate PickConfigurationUpdate() => ConfigurationUpdate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ConfigurationUpdate' but the value was {ToString()}.");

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
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaCustomToolCallResource? ResponseCustomToolCallItem { get; init; }
#else
        public global::tryAGI.OpenAI.BetaCustomToolCallResource? ResponseCustomToolCallItem { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ResponseCustomToolCallItem))]
#endif
        public bool IsResponseCustomToolCallItem => ResponseCustomToolCallItem != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickResponseCustomToolCallItem(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaCustomToolCallResource? value)
        {
            value = ResponseCustomToolCallItem;
            return IsResponseCustomToolCallItem;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaCustomToolCallResource PickResponseCustomToolCallItem() => ResponseCustomToolCallItem is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ResponseCustomToolCallItem' but the value was {ToString()}.");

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
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaInputMessageResource value) => new BetaItemResource((global::tryAGI.OpenAI.BetaInputMessageResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaInputMessageResource?(BetaItemResource @this) => @this.Message1;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaInputMessageResource? value)
        {
            Message1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromMessage1(global::tryAGI.OpenAI.BetaInputMessageResource? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaOutputMessage value) => new BetaItemResource((global::tryAGI.OpenAI.BetaOutputMessage?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaOutputMessage?(BetaItemResource @this) => @this.Message2;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaOutputMessage? value)
        {
            Message2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromMessage2(global::tryAGI.OpenAI.BetaOutputMessage? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaFileSearchToolCall value) => new BetaItemResource((global::tryAGI.OpenAI.BetaFileSearchToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaFileSearchToolCall?(BetaItemResource @this) => @this.FileSearchCall;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaFileSearchToolCall? value)
        {
            FileSearchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromFileSearchCall(global::tryAGI.OpenAI.BetaFileSearchToolCall? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaComputerToolCall value) => new BetaItemResource((global::tryAGI.OpenAI.BetaComputerToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaComputerToolCall?(BetaItemResource @this) => @this.ComputerCall;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaComputerToolCall? value)
        {
            ComputerCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromComputerCall(global::tryAGI.OpenAI.BetaComputerToolCall? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaComputerToolCallOutputResource value) => new BetaItemResource((global::tryAGI.OpenAI.BetaComputerToolCallOutputResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaComputerToolCallOutputResource?(BetaItemResource @this) => @this.ComputerToolCallOutput;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaComputerToolCallOutputResource? value)
        {
            ComputerToolCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromComputerToolCallOutput(global::tryAGI.OpenAI.BetaComputerToolCallOutputResource? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaWebSearchToolCall value) => new BetaItemResource((global::tryAGI.OpenAI.BetaWebSearchToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaWebSearchToolCall?(BetaItemResource @this) => @this.WebSearchCall;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaWebSearchToolCall? value)
        {
            WebSearchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromWebSearchCall(global::tryAGI.OpenAI.BetaWebSearchToolCall? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaFunctionToolCallResource value) => new BetaItemResource((global::tryAGI.OpenAI.BetaFunctionToolCallResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaFunctionToolCallResource?(BetaItemResource @this) => @this.FunctionToolCall;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaFunctionToolCallResource? value)
        {
            FunctionToolCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromFunctionToolCall(global::tryAGI.OpenAI.BetaFunctionToolCallResource? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource value) => new BetaItemResource((global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource?(BetaItemResource @this) => @this.FunctionToolCallOutput;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource? value)
        {
            FunctionToolCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromFunctionToolCallOutput(global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaAgentMessage value) => new BetaItemResource((global::tryAGI.OpenAI.BetaAgentMessage?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaAgentMessage?(BetaItemResource @this) => @this.AgentMessage;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaAgentMessage? value)
        {
            AgentMessage = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromAgentMessage(global::tryAGI.OpenAI.BetaAgentMessage? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaMultiAgentCall value) => new BetaItemResource((global::tryAGI.OpenAI.BetaMultiAgentCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaMultiAgentCall?(BetaItemResource @this) => @this.MultiAgentCall;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaMultiAgentCall? value)
        {
            MultiAgentCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromMultiAgentCall(global::tryAGI.OpenAI.BetaMultiAgentCall? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaMultiAgentCallOutput value) => new BetaItemResource((global::tryAGI.OpenAI.BetaMultiAgentCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaMultiAgentCallOutput?(BetaItemResource @this) => @this.MultiAgentCallOutput;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaMultiAgentCallOutput? value)
        {
            MultiAgentCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromMultiAgentCallOutput(global::tryAGI.OpenAI.BetaMultiAgentCallOutput? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaToolSearchCall value) => new BetaItemResource((global::tryAGI.OpenAI.BetaToolSearchCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaToolSearchCall?(BetaItemResource @this) => @this.ToolSearchCall;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaToolSearchCall? value)
        {
            ToolSearchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromToolSearchCall(global::tryAGI.OpenAI.BetaToolSearchCall? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaToolSearchOutput value) => new BetaItemResource((global::tryAGI.OpenAI.BetaToolSearchOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaToolSearchOutput?(BetaItemResource @this) => @this.ToolSearchOutput;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaToolSearchOutput? value)
        {
            ToolSearchOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromToolSearchOutput(global::tryAGI.OpenAI.BetaToolSearchOutput? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaAdditionalTools value) => new BetaItemResource((global::tryAGI.OpenAI.BetaAdditionalTools?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaAdditionalTools?(BetaItemResource @this) => @this.AdditionalTools;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaAdditionalTools? value)
        {
            AdditionalTools = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromAdditionalTools(global::tryAGI.OpenAI.BetaAdditionalTools? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaResponseConfigurationUpdate value) => new BetaItemResource((global::tryAGI.OpenAI.BetaResponseConfigurationUpdate?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaResponseConfigurationUpdate?(BetaItemResource @this) => @this.ConfigurationUpdate;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaResponseConfigurationUpdate? value)
        {
            ConfigurationUpdate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromConfigurationUpdate(global::tryAGI.OpenAI.BetaResponseConfigurationUpdate? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaReasoningItem value) => new BetaItemResource((global::tryAGI.OpenAI.BetaReasoningItem?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaReasoningItem?(BetaItemResource @this) => @this.Reasoning;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaReasoningItem? value)
        {
            Reasoning = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromReasoning(global::tryAGI.OpenAI.BetaReasoningItem? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaReasoningDeadline value) => new BetaItemResource((global::tryAGI.OpenAI.BetaReasoningDeadline?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaReasoningDeadline?(BetaItemResource @this) => @this.ReasoningDeadline;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaReasoningDeadline? value)
        {
            ReasoningDeadline = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromReasoningDeadline(global::tryAGI.OpenAI.BetaReasoningDeadline? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaCurrentTimeReminder value) => new BetaItemResource((global::tryAGI.OpenAI.BetaCurrentTimeReminder?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaCurrentTimeReminder?(BetaItemResource @this) => @this.CurrentTimeReminder;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaCurrentTimeReminder? value)
        {
            CurrentTimeReminder = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromCurrentTimeReminder(global::tryAGI.OpenAI.BetaCurrentTimeReminder? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaClockCall value) => new BetaItemResource((global::tryAGI.OpenAI.BetaClockCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaClockCall?(BetaItemResource @this) => @this.ClockCall;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaClockCall? value)
        {
            ClockCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromClockCall(global::tryAGI.OpenAI.BetaClockCall? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaClockCallOutput value) => new BetaItemResource((global::tryAGI.OpenAI.BetaClockCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaClockCallOutput?(BetaItemResource @this) => @this.ClockCallOutput;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaClockCallOutput? value)
        {
            ClockCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromClockCallOutput(global::tryAGI.OpenAI.BetaClockCallOutput? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaProgram value) => new BetaItemResource((global::tryAGI.OpenAI.BetaProgram?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaProgram?(BetaItemResource @this) => @this.Program;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaProgram? value)
        {
            Program = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromProgram(global::tryAGI.OpenAI.BetaProgram? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaProgramOutput value) => new BetaItemResource((global::tryAGI.OpenAI.BetaProgramOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaProgramOutput?(BetaItemResource @this) => @this.ProgramOutput;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaProgramOutput? value)
        {
            ProgramOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromProgramOutput(global::tryAGI.OpenAI.BetaProgramOutput? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaCompactionBody value) => new BetaItemResource((global::tryAGI.OpenAI.BetaCompactionBody?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaCompactionBody?(BetaItemResource @this) => @this.Compaction;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaCompactionBody? value)
        {
            Compaction = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromCompaction(global::tryAGI.OpenAI.BetaCompactionBody? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaImageGenToolCall value) => new BetaItemResource((global::tryAGI.OpenAI.BetaImageGenToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaImageGenToolCall?(BetaItemResource @this) => @this.ImageGenerationCall;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaImageGenToolCall? value)
        {
            ImageGenerationCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromImageGenerationCall(global::tryAGI.OpenAI.BetaImageGenToolCall? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaCodeInterpreterToolCall value) => new BetaItemResource((global::tryAGI.OpenAI.BetaCodeInterpreterToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaCodeInterpreterToolCall?(BetaItemResource @this) => @this.CodeInterpreterCall;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaCodeInterpreterToolCall? value)
        {
            CodeInterpreterCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromCodeInterpreterCall(global::tryAGI.OpenAI.BetaCodeInterpreterToolCall? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaFunctionShellCall value) => new BetaItemResource((global::tryAGI.OpenAI.BetaFunctionShellCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaFunctionShellCall?(BetaItemResource @this) => @this.ShellCall;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaFunctionShellCall? value)
        {
            ShellCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromShellCall(global::tryAGI.OpenAI.BetaFunctionShellCall? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaFunctionShellCallOutput value) => new BetaItemResource((global::tryAGI.OpenAI.BetaFunctionShellCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaFunctionShellCallOutput?(BetaItemResource @this) => @this.ShellCallOutput;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaFunctionShellCallOutput? value)
        {
            ShellCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromShellCallOutput(global::tryAGI.OpenAI.BetaFunctionShellCallOutput? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaApplyPatchToolCall value) => new BetaItemResource((global::tryAGI.OpenAI.BetaApplyPatchToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaApplyPatchToolCall?(BetaItemResource @this) => @this.ApplyPatchCall;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaApplyPatchToolCall? value)
        {
            ApplyPatchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromApplyPatchCall(global::tryAGI.OpenAI.BetaApplyPatchToolCall? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput value) => new BetaItemResource((global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput?(BetaItemResource @this) => @this.ApplyPatchCallOutput;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput? value)
        {
            ApplyPatchCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromApplyPatchCallOutput(global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaMCPListTools value) => new BetaItemResource((global::tryAGI.OpenAI.BetaMCPListTools?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaMCPListTools?(BetaItemResource @this) => @this.McpListTools;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaMCPListTools? value)
        {
            McpListTools = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromMcpListTools(global::tryAGI.OpenAI.BetaMCPListTools? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaMCPApprovalRequest value) => new BetaItemResource((global::tryAGI.OpenAI.BetaMCPApprovalRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaMCPApprovalRequest?(BetaItemResource @this) => @this.McpApprovalRequest;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaMCPApprovalRequest? value)
        {
            McpApprovalRequest = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromMcpApprovalRequest(global::tryAGI.OpenAI.BetaMCPApprovalRequest? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaMCPApprovalResponseResource value) => new BetaItemResource((global::tryAGI.OpenAI.BetaMCPApprovalResponseResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaMCPApprovalResponseResource?(BetaItemResource @this) => @this.McpApprovalResponse;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaMCPApprovalResponseResource? value)
        {
            McpApprovalResponse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromMcpApprovalResponse(global::tryAGI.OpenAI.BetaMCPApprovalResponseResource? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaMCPToolCall value) => new BetaItemResource((global::tryAGI.OpenAI.BetaMCPToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaMCPToolCall?(BetaItemResource @this) => @this.McpCall;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaMCPToolCall? value)
        {
            McpCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromMcpCall(global::tryAGI.OpenAI.BetaMCPToolCall? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaCustomToolCallResource value) => new BetaItemResource((global::tryAGI.OpenAI.BetaCustomToolCallResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaCustomToolCallResource?(BetaItemResource @this) => @this.ResponseCustomToolCallItem;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaCustomToolCallResource? value)
        {
            ResponseCustomToolCallItem = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromResponseCustomToolCallItem(global::tryAGI.OpenAI.BetaCustomToolCallResource? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaCustomToolCallOutputResource value) => new BetaItemResource((global::tryAGI.OpenAI.BetaCustomToolCallOutputResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaCustomToolCallOutputResource?(BetaItemResource @this) => @this.ResponseCustomToolCallOutputItem;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaCustomToolCallOutputResource? value)
        {
            ResponseCustomToolCallOutputItem = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromResponseCustomToolCallOutputItem(global::tryAGI.OpenAI.BetaCustomToolCallOutputResource? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaVideoMetadataCall value) => new BetaItemResource((global::tryAGI.OpenAI.BetaVideoMetadataCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaVideoMetadataCall?(BetaItemResource @this) => @this.VideoMetadataCall;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaVideoMetadataCall? value)
        {
            VideoMetadataCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromVideoMetadataCall(global::tryAGI.OpenAI.BetaVideoMetadataCall? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaVideoReadCall value) => new BetaItemResource((global::tryAGI.OpenAI.BetaVideoReadCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaVideoReadCall?(BetaItemResource @this) => @this.VideoReadCall;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaVideoReadCall? value)
        {
            VideoReadCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromVideoReadCall(global::tryAGI.OpenAI.BetaVideoReadCall? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaVideoMetadataCallOutput value) => new BetaItemResource((global::tryAGI.OpenAI.BetaVideoMetadataCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaVideoMetadataCallOutput?(BetaItemResource @this) => @this.VideoMetadataCallOutput;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaVideoMetadataCallOutput? value)
        {
            VideoMetadataCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromVideoMetadataCallOutput(global::tryAGI.OpenAI.BetaVideoMetadataCallOutput? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaItemResource(global::tryAGI.OpenAI.BetaVideoReadCallOutput value) => new BetaItemResource((global::tryAGI.OpenAI.BetaVideoReadCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaVideoReadCallOutput?(BetaItemResource @this) => @this.VideoReadCallOutput;

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(global::tryAGI.OpenAI.BetaVideoReadCallOutput? value)
        {
            VideoReadCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaItemResource FromVideoReadCallOutput(global::tryAGI.OpenAI.BetaVideoReadCallOutput? value) => new BetaItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public BetaItemResource(
            global::tryAGI.OpenAI.BetaInputMessageResource? message1,
            global::tryAGI.OpenAI.BetaOutputMessage? message2,
            global::tryAGI.OpenAI.BetaFileSearchToolCall? fileSearchCall,
            global::tryAGI.OpenAI.BetaComputerToolCall? computerCall,
            global::tryAGI.OpenAI.BetaComputerToolCallOutputResource? computerToolCallOutput,
            global::tryAGI.OpenAI.BetaWebSearchToolCall? webSearchCall,
            global::tryAGI.OpenAI.BetaFunctionToolCallResource? functionToolCall,
            global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource? functionToolCallOutput,
            global::tryAGI.OpenAI.BetaAgentMessage? agentMessage,
            global::tryAGI.OpenAI.BetaMultiAgentCall? multiAgentCall,
            global::tryAGI.OpenAI.BetaMultiAgentCallOutput? multiAgentCallOutput,
            global::tryAGI.OpenAI.BetaToolSearchCall? toolSearchCall,
            global::tryAGI.OpenAI.BetaToolSearchOutput? toolSearchOutput,
            global::tryAGI.OpenAI.BetaAdditionalTools? additionalTools,
            global::tryAGI.OpenAI.BetaResponseConfigurationUpdate? configurationUpdate,
            global::tryAGI.OpenAI.BetaReasoningItem? reasoning,
            global::tryAGI.OpenAI.BetaReasoningDeadline? reasoningDeadline,
            global::tryAGI.OpenAI.BetaCurrentTimeReminder? currentTimeReminder,
            global::tryAGI.OpenAI.BetaClockCall? clockCall,
            global::tryAGI.OpenAI.BetaClockCallOutput? clockCallOutput,
            global::tryAGI.OpenAI.BetaProgram? program,
            global::tryAGI.OpenAI.BetaProgramOutput? programOutput,
            global::tryAGI.OpenAI.BetaCompactionBody? compaction,
            global::tryAGI.OpenAI.BetaImageGenToolCall? imageGenerationCall,
            global::tryAGI.OpenAI.BetaCodeInterpreterToolCall? codeInterpreterCall,
            global::tryAGI.OpenAI.BetaFunctionShellCall? shellCall,
            global::tryAGI.OpenAI.BetaFunctionShellCallOutput? shellCallOutput,
            global::tryAGI.OpenAI.BetaApplyPatchToolCall? applyPatchCall,
            global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput? applyPatchCallOutput,
            global::tryAGI.OpenAI.BetaMCPListTools? mcpListTools,
            global::tryAGI.OpenAI.BetaMCPApprovalRequest? mcpApprovalRequest,
            global::tryAGI.OpenAI.BetaMCPApprovalResponseResource? mcpApprovalResponse,
            global::tryAGI.OpenAI.BetaMCPToolCall? mcpCall,
            global::tryAGI.OpenAI.BetaCustomToolCallResource? responseCustomToolCallItem,
            global::tryAGI.OpenAI.BetaCustomToolCallOutputResource? responseCustomToolCallOutputItem,
            global::tryAGI.OpenAI.BetaVideoMetadataCall? videoMetadataCall,
            global::tryAGI.OpenAI.BetaVideoReadCall? videoReadCall,
            global::tryAGI.OpenAI.BetaVideoMetadataCallOutput? videoMetadataCallOutput,
            global::tryAGI.OpenAI.BetaVideoReadCallOutput? videoReadCallOutput
            )
        {
            Message1 = message1;
            Message2 = message2;
            FileSearchCall = fileSearchCall;
            ComputerCall = computerCall;
            ComputerToolCallOutput = computerToolCallOutput;
            WebSearchCall = webSearchCall;
            FunctionToolCall = functionToolCall;
            FunctionToolCallOutput = functionToolCallOutput;
            AgentMessage = agentMessage;
            MultiAgentCall = multiAgentCall;
            MultiAgentCallOutput = multiAgentCallOutput;
            ToolSearchCall = toolSearchCall;
            ToolSearchOutput = toolSearchOutput;
            AdditionalTools = additionalTools;
            ConfigurationUpdate = configurationUpdate;
            Reasoning = reasoning;
            ReasoningDeadline = reasoningDeadline;
            CurrentTimeReminder = currentTimeReminder;
            ClockCall = clockCall;
            ClockCallOutput = clockCallOutput;
            Program = program;
            ProgramOutput = programOutput;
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
            ResponseCustomToolCallItem = responseCustomToolCallItem;
            ResponseCustomToolCallOutputItem = responseCustomToolCallOutputItem;
            VideoMetadataCall = videoMetadataCall;
            VideoReadCall = videoReadCall;
            VideoMetadataCallOutput = videoMetadataCallOutput;
            VideoReadCallOutput = videoReadCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            VideoReadCallOutput as object ??
            VideoMetadataCallOutput as object ??
            VideoReadCall as object ??
            VideoMetadataCall as object ??
            ResponseCustomToolCallOutputItem as object ??
            ResponseCustomToolCallItem as object ??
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
            ProgramOutput as object ??
            Program as object ??
            ClockCallOutput as object ??
            ClockCall as object ??
            CurrentTimeReminder as object ??
            ReasoningDeadline as object ??
            Reasoning as object ??
            ConfigurationUpdate as object ??
            AdditionalTools as object ??
            ToolSearchOutput as object ??
            ToolSearchCall as object ??
            MultiAgentCallOutput as object ??
            MultiAgentCall as object ??
            AgentMessage as object ??
            FunctionToolCallOutput as object ??
            FunctionToolCall as object ??
            WebSearchCall as object ??
            ComputerToolCallOutput as object ??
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
            ComputerToolCallOutput?.ToString() ??
            WebSearchCall?.ToString() ??
            FunctionToolCall?.ToString() ??
            FunctionToolCallOutput?.ToString() ??
            AgentMessage?.ToString() ??
            MultiAgentCall?.ToString() ??
            MultiAgentCallOutput?.ToString() ??
            ToolSearchCall?.ToString() ??
            ToolSearchOutput?.ToString() ??
            AdditionalTools?.ToString() ??
            ConfigurationUpdate?.ToString() ??
            Reasoning?.ToString() ??
            ReasoningDeadline?.ToString() ??
            CurrentTimeReminder?.ToString() ??
            ClockCall?.ToString() ??
            ClockCallOutput?.ToString() ??
            Program?.ToString() ??
            ProgramOutput?.ToString() ??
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
            ResponseCustomToolCallItem?.ToString() ??
            ResponseCustomToolCallOutputItem?.ToString() ??
            VideoMetadataCall?.ToString() ??
            VideoReadCall?.ToString() ??
            VideoMetadataCallOutput?.ToString() ??
            VideoReadCallOutput?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsAgentMessage && !IsMultiAgentCall && !IsMultiAgentCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && IsVideoReadCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.BetaInputMessageResource, TResult>? message1 = null,
            global::System.Func<global::tryAGI.OpenAI.BetaOutputMessage, TResult>? message2 = null,
            global::System.Func<global::tryAGI.OpenAI.BetaFileSearchToolCall, TResult>? fileSearchCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaComputerToolCall, TResult>? computerCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaComputerToolCallOutputResource?, TResult>? computerToolCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.BetaWebSearchToolCall, TResult>? webSearchCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaFunctionToolCallResource?, TResult>? functionToolCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource?, TResult>? functionToolCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.BetaAgentMessage, TResult>? agentMessage = null,
            global::System.Func<global::tryAGI.OpenAI.BetaMultiAgentCall, TResult>? multiAgentCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaMultiAgentCallOutput, TResult>? multiAgentCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.BetaToolSearchCall, TResult>? toolSearchCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaToolSearchOutput, TResult>? toolSearchOutput = null,
            global::System.Func<global::tryAGI.OpenAI.BetaAdditionalTools, TResult>? additionalTools = null,
            global::System.Func<global::tryAGI.OpenAI.BetaResponseConfigurationUpdate, TResult>? configurationUpdate = null,
            global::System.Func<global::tryAGI.OpenAI.BetaReasoningItem, TResult>? reasoning = null,
            global::System.Func<global::tryAGI.OpenAI.BetaReasoningDeadline, TResult>? reasoningDeadline = null,
            global::System.Func<global::tryAGI.OpenAI.BetaCurrentTimeReminder, TResult>? currentTimeReminder = null,
            global::System.Func<global::tryAGI.OpenAI.BetaClockCall, TResult>? clockCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaClockCallOutput, TResult>? clockCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.BetaProgram, TResult>? program = null,
            global::System.Func<global::tryAGI.OpenAI.BetaProgramOutput, TResult>? programOutput = null,
            global::System.Func<global::tryAGI.OpenAI.BetaCompactionBody, TResult>? compaction = null,
            global::System.Func<global::tryAGI.OpenAI.BetaImageGenToolCall, TResult>? imageGenerationCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaCodeInterpreterToolCall, TResult>? codeInterpreterCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaFunctionShellCall, TResult>? shellCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaFunctionShellCallOutput, TResult>? shellCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.BetaApplyPatchToolCall, TResult>? applyPatchCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput, TResult>? applyPatchCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.BetaMCPListTools, TResult>? mcpListTools = null,
            global::System.Func<global::tryAGI.OpenAI.BetaMCPApprovalRequest, TResult>? mcpApprovalRequest = null,
            global::System.Func<global::tryAGI.OpenAI.BetaMCPApprovalResponseResource, TResult>? mcpApprovalResponse = null,
            global::System.Func<global::tryAGI.OpenAI.BetaMCPToolCall, TResult>? mcpCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaCustomToolCallResource?, TResult>? responseCustomToolCallItem = null,
            global::System.Func<global::tryAGI.OpenAI.BetaCustomToolCallOutputResource?, TResult>? responseCustomToolCallOutputItem = null,
            global::System.Func<global::tryAGI.OpenAI.BetaVideoMetadataCall, TResult>? videoMetadataCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaVideoReadCall, TResult>? videoReadCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaVideoMetadataCallOutput, TResult>? videoMetadataCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.BetaVideoReadCallOutput, TResult>? videoReadCallOutput = null,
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
            else if (ComputerToolCallOutput is { } __value4 && computerToolCallOutput != null)
            {
                return computerToolCallOutput(__value4);
            }
            else if (WebSearchCall is { } __value5 && webSearchCall != null)
            {
                return webSearchCall(__value5);
            }
            else if (FunctionToolCall is { } __value6 && functionToolCall != null)
            {
                return functionToolCall(__value6);
            }
            else if (FunctionToolCallOutput is { } __value7 && functionToolCallOutput != null)
            {
                return functionToolCallOutput(__value7);
            }
            else if (AgentMessage is { } __value8 && agentMessage != null)
            {
                return agentMessage(__value8);
            }
            else if (MultiAgentCall is { } __value9 && multiAgentCall != null)
            {
                return multiAgentCall(__value9);
            }
            else if (MultiAgentCallOutput is { } __value10 && multiAgentCallOutput != null)
            {
                return multiAgentCallOutput(__value10);
            }
            else if (ToolSearchCall is { } __value11 && toolSearchCall != null)
            {
                return toolSearchCall(__value11);
            }
            else if (ToolSearchOutput is { } __value12 && toolSearchOutput != null)
            {
                return toolSearchOutput(__value12);
            }
            else if (AdditionalTools is { } __value13 && additionalTools != null)
            {
                return additionalTools(__value13);
            }
            else if (ConfigurationUpdate is { } __value14 && configurationUpdate != null)
            {
                return configurationUpdate(__value14);
            }
            else if (Reasoning is { } __value15 && reasoning != null)
            {
                return reasoning(__value15);
            }
            else if (ReasoningDeadline is { } __value16 && reasoningDeadline != null)
            {
                return reasoningDeadline(__value16);
            }
            else if (CurrentTimeReminder is { } __value17 && currentTimeReminder != null)
            {
                return currentTimeReminder(__value17);
            }
            else if (ClockCall is { } __value18 && clockCall != null)
            {
                return clockCall(__value18);
            }
            else if (ClockCallOutput is { } __value19 && clockCallOutput != null)
            {
                return clockCallOutput(__value19);
            }
            else if (Program is { } __value20 && program != null)
            {
                return program(__value20);
            }
            else if (ProgramOutput is { } __value21 && programOutput != null)
            {
                return programOutput(__value21);
            }
            else if (Compaction is { } __value22 && compaction != null)
            {
                return compaction(__value22);
            }
            else if (ImageGenerationCall is { } __value23 && imageGenerationCall != null)
            {
                return imageGenerationCall(__value23);
            }
            else if (CodeInterpreterCall is { } __value24 && codeInterpreterCall != null)
            {
                return codeInterpreterCall(__value24);
            }
            else if (ShellCall is { } __value25 && shellCall != null)
            {
                return shellCall(__value25);
            }
            else if (ShellCallOutput is { } __value26 && shellCallOutput != null)
            {
                return shellCallOutput(__value26);
            }
            else if (ApplyPatchCall is { } __value27 && applyPatchCall != null)
            {
                return applyPatchCall(__value27);
            }
            else if (ApplyPatchCallOutput is { } __value28 && applyPatchCallOutput != null)
            {
                return applyPatchCallOutput(__value28);
            }
            else if (McpListTools is { } __value29 && mcpListTools != null)
            {
                return mcpListTools(__value29);
            }
            else if (McpApprovalRequest is { } __value30 && mcpApprovalRequest != null)
            {
                return mcpApprovalRequest(__value30);
            }
            else if (McpApprovalResponse is { } __value31 && mcpApprovalResponse != null)
            {
                return mcpApprovalResponse(__value31);
            }
            else if (McpCall is { } __value32 && mcpCall != null)
            {
                return mcpCall(__value32);
            }
            else if (ResponseCustomToolCallItem is { } __value33 && responseCustomToolCallItem != null)
            {
                return responseCustomToolCallItem(__value33);
            }
            else if (ResponseCustomToolCallOutputItem is { } __value34 && responseCustomToolCallOutputItem != null)
            {
                return responseCustomToolCallOutputItem(__value34);
            }
            else if (VideoMetadataCall is { } __value35 && videoMetadataCall != null)
            {
                return videoMetadataCall(__value35);
            }
            else if (VideoReadCall is { } __value36 && videoReadCall != null)
            {
                return videoReadCall(__value36);
            }
            else if (VideoMetadataCallOutput is { } __value37 && videoMetadataCallOutput != null)
            {
                return videoMetadataCallOutput(__value37);
            }
            else if (VideoReadCallOutput is { } __value38 && videoReadCallOutput != null)
            {
                return videoReadCallOutput(__value38);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.BetaInputMessageResource>? message1 = null,

            global::System.Action<global::tryAGI.OpenAI.BetaOutputMessage>? message2 = null,

            global::System.Action<global::tryAGI.OpenAI.BetaFileSearchToolCall>? fileSearchCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaComputerToolCall>? computerCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaComputerToolCallOutputResource?>? computerToolCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.BetaWebSearchToolCall>? webSearchCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaFunctionToolCallResource?>? functionToolCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource?>? functionToolCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.BetaAgentMessage>? agentMessage = null,

            global::System.Action<global::tryAGI.OpenAI.BetaMultiAgentCall>? multiAgentCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaMultiAgentCallOutput>? multiAgentCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.BetaToolSearchCall>? toolSearchCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaToolSearchOutput>? toolSearchOutput = null,

            global::System.Action<global::tryAGI.OpenAI.BetaAdditionalTools>? additionalTools = null,

            global::System.Action<global::tryAGI.OpenAI.BetaResponseConfigurationUpdate>? configurationUpdate = null,

            global::System.Action<global::tryAGI.OpenAI.BetaReasoningItem>? reasoning = null,

            global::System.Action<global::tryAGI.OpenAI.BetaReasoningDeadline>? reasoningDeadline = null,

            global::System.Action<global::tryAGI.OpenAI.BetaCurrentTimeReminder>? currentTimeReminder = null,

            global::System.Action<global::tryAGI.OpenAI.BetaClockCall>? clockCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaClockCallOutput>? clockCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.BetaProgram>? program = null,

            global::System.Action<global::tryAGI.OpenAI.BetaProgramOutput>? programOutput = null,

            global::System.Action<global::tryAGI.OpenAI.BetaCompactionBody>? compaction = null,

            global::System.Action<global::tryAGI.OpenAI.BetaImageGenToolCall>? imageGenerationCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaCodeInterpreterToolCall>? codeInterpreterCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaFunctionShellCall>? shellCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaFunctionShellCallOutput>? shellCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.BetaApplyPatchToolCall>? applyPatchCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput>? applyPatchCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.BetaMCPListTools>? mcpListTools = null,

            global::System.Action<global::tryAGI.OpenAI.BetaMCPApprovalRequest>? mcpApprovalRequest = null,

            global::System.Action<global::tryAGI.OpenAI.BetaMCPApprovalResponseResource>? mcpApprovalResponse = null,

            global::System.Action<global::tryAGI.OpenAI.BetaMCPToolCall>? mcpCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaCustomToolCallResource?>? responseCustomToolCallItem = null,

            global::System.Action<global::tryAGI.OpenAI.BetaCustomToolCallOutputResource?>? responseCustomToolCallOutputItem = null,

            global::System.Action<global::tryAGI.OpenAI.BetaVideoMetadataCall>? videoMetadataCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaVideoReadCall>? videoReadCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaVideoMetadataCallOutput>? videoMetadataCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.BetaVideoReadCallOutput>? videoReadCallOutput = null,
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
            else if (ComputerToolCallOutput is { } __value4)
            {
                computerToolCallOutput?.Invoke(__value4);
            }
            else if (WebSearchCall is { } __value5)
            {
                webSearchCall?.Invoke(__value5);
            }
            else if (FunctionToolCall is { } __value6)
            {
                functionToolCall?.Invoke(__value6);
            }
            else if (FunctionToolCallOutput is { } __value7)
            {
                functionToolCallOutput?.Invoke(__value7);
            }
            else if (AgentMessage is { } __value8)
            {
                agentMessage?.Invoke(__value8);
            }
            else if (MultiAgentCall is { } __value9)
            {
                multiAgentCall?.Invoke(__value9);
            }
            else if (MultiAgentCallOutput is { } __value10)
            {
                multiAgentCallOutput?.Invoke(__value10);
            }
            else if (ToolSearchCall is { } __value11)
            {
                toolSearchCall?.Invoke(__value11);
            }
            else if (ToolSearchOutput is { } __value12)
            {
                toolSearchOutput?.Invoke(__value12);
            }
            else if (AdditionalTools is { } __value13)
            {
                additionalTools?.Invoke(__value13);
            }
            else if (ConfigurationUpdate is { } __value14)
            {
                configurationUpdate?.Invoke(__value14);
            }
            else if (Reasoning is { } __value15)
            {
                reasoning?.Invoke(__value15);
            }
            else if (ReasoningDeadline is { } __value16)
            {
                reasoningDeadline?.Invoke(__value16);
            }
            else if (CurrentTimeReminder is { } __value17)
            {
                currentTimeReminder?.Invoke(__value17);
            }
            else if (ClockCall is { } __value18)
            {
                clockCall?.Invoke(__value18);
            }
            else if (ClockCallOutput is { } __value19)
            {
                clockCallOutput?.Invoke(__value19);
            }
            else if (Program is { } __value20)
            {
                program?.Invoke(__value20);
            }
            else if (ProgramOutput is { } __value21)
            {
                programOutput?.Invoke(__value21);
            }
            else if (Compaction is { } __value22)
            {
                compaction?.Invoke(__value22);
            }
            else if (ImageGenerationCall is { } __value23)
            {
                imageGenerationCall?.Invoke(__value23);
            }
            else if (CodeInterpreterCall is { } __value24)
            {
                codeInterpreterCall?.Invoke(__value24);
            }
            else if (ShellCall is { } __value25)
            {
                shellCall?.Invoke(__value25);
            }
            else if (ShellCallOutput is { } __value26)
            {
                shellCallOutput?.Invoke(__value26);
            }
            else if (ApplyPatchCall is { } __value27)
            {
                applyPatchCall?.Invoke(__value27);
            }
            else if (ApplyPatchCallOutput is { } __value28)
            {
                applyPatchCallOutput?.Invoke(__value28);
            }
            else if (McpListTools is { } __value29)
            {
                mcpListTools?.Invoke(__value29);
            }
            else if (McpApprovalRequest is { } __value30)
            {
                mcpApprovalRequest?.Invoke(__value30);
            }
            else if (McpApprovalResponse is { } __value31)
            {
                mcpApprovalResponse?.Invoke(__value31);
            }
            else if (McpCall is { } __value32)
            {
                mcpCall?.Invoke(__value32);
            }
            else if (ResponseCustomToolCallItem is { } __value33)
            {
                responseCustomToolCallItem?.Invoke(__value33);
            }
            else if (ResponseCustomToolCallOutputItem is { } __value34)
            {
                responseCustomToolCallOutputItem?.Invoke(__value34);
            }
            else if (VideoMetadataCall is { } __value35)
            {
                videoMetadataCall?.Invoke(__value35);
            }
            else if (VideoReadCall is { } __value36)
            {
                videoReadCall?.Invoke(__value36);
            }
            else if (VideoMetadataCallOutput is { } __value37)
            {
                videoMetadataCallOutput?.Invoke(__value37);
            }
            else if (VideoReadCallOutput is { } __value38)
            {
                videoReadCallOutput?.Invoke(__value38);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.BetaInputMessageResource>? message1 = null,
            global::System.Action<global::tryAGI.OpenAI.BetaOutputMessage>? message2 = null,
            global::System.Action<global::tryAGI.OpenAI.BetaFileSearchToolCall>? fileSearchCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaComputerToolCall>? computerCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaComputerToolCallOutputResource?>? computerToolCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.BetaWebSearchToolCall>? webSearchCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaFunctionToolCallResource?>? functionToolCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource?>? functionToolCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.BetaAgentMessage>? agentMessage = null,
            global::System.Action<global::tryAGI.OpenAI.BetaMultiAgentCall>? multiAgentCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaMultiAgentCallOutput>? multiAgentCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.BetaToolSearchCall>? toolSearchCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaToolSearchOutput>? toolSearchOutput = null,
            global::System.Action<global::tryAGI.OpenAI.BetaAdditionalTools>? additionalTools = null,
            global::System.Action<global::tryAGI.OpenAI.BetaResponseConfigurationUpdate>? configurationUpdate = null,
            global::System.Action<global::tryAGI.OpenAI.BetaReasoningItem>? reasoning = null,
            global::System.Action<global::tryAGI.OpenAI.BetaReasoningDeadline>? reasoningDeadline = null,
            global::System.Action<global::tryAGI.OpenAI.BetaCurrentTimeReminder>? currentTimeReminder = null,
            global::System.Action<global::tryAGI.OpenAI.BetaClockCall>? clockCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaClockCallOutput>? clockCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.BetaProgram>? program = null,
            global::System.Action<global::tryAGI.OpenAI.BetaProgramOutput>? programOutput = null,
            global::System.Action<global::tryAGI.OpenAI.BetaCompactionBody>? compaction = null,
            global::System.Action<global::tryAGI.OpenAI.BetaImageGenToolCall>? imageGenerationCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaCodeInterpreterToolCall>? codeInterpreterCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaFunctionShellCall>? shellCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaFunctionShellCallOutput>? shellCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.BetaApplyPatchToolCall>? applyPatchCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput>? applyPatchCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.BetaMCPListTools>? mcpListTools = null,
            global::System.Action<global::tryAGI.OpenAI.BetaMCPApprovalRequest>? mcpApprovalRequest = null,
            global::System.Action<global::tryAGI.OpenAI.BetaMCPApprovalResponseResource>? mcpApprovalResponse = null,
            global::System.Action<global::tryAGI.OpenAI.BetaMCPToolCall>? mcpCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaCustomToolCallResource?>? responseCustomToolCallItem = null,
            global::System.Action<global::tryAGI.OpenAI.BetaCustomToolCallOutputResource?>? responseCustomToolCallOutputItem = null,
            global::System.Action<global::tryAGI.OpenAI.BetaVideoMetadataCall>? videoMetadataCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaVideoReadCall>? videoReadCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaVideoMetadataCallOutput>? videoMetadataCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.BetaVideoReadCallOutput>? videoReadCallOutput = null,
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
            else if (ComputerToolCallOutput is { } __value4)
            {
                computerToolCallOutput?.Invoke(__value4);
            }
            else if (WebSearchCall is { } __value5)
            {
                webSearchCall?.Invoke(__value5);
            }
            else if (FunctionToolCall is { } __value6)
            {
                functionToolCall?.Invoke(__value6);
            }
            else if (FunctionToolCallOutput is { } __value7)
            {
                functionToolCallOutput?.Invoke(__value7);
            }
            else if (AgentMessage is { } __value8)
            {
                agentMessage?.Invoke(__value8);
            }
            else if (MultiAgentCall is { } __value9)
            {
                multiAgentCall?.Invoke(__value9);
            }
            else if (MultiAgentCallOutput is { } __value10)
            {
                multiAgentCallOutput?.Invoke(__value10);
            }
            else if (ToolSearchCall is { } __value11)
            {
                toolSearchCall?.Invoke(__value11);
            }
            else if (ToolSearchOutput is { } __value12)
            {
                toolSearchOutput?.Invoke(__value12);
            }
            else if (AdditionalTools is { } __value13)
            {
                additionalTools?.Invoke(__value13);
            }
            else if (ConfigurationUpdate is { } __value14)
            {
                configurationUpdate?.Invoke(__value14);
            }
            else if (Reasoning is { } __value15)
            {
                reasoning?.Invoke(__value15);
            }
            else if (ReasoningDeadline is { } __value16)
            {
                reasoningDeadline?.Invoke(__value16);
            }
            else if (CurrentTimeReminder is { } __value17)
            {
                currentTimeReminder?.Invoke(__value17);
            }
            else if (ClockCall is { } __value18)
            {
                clockCall?.Invoke(__value18);
            }
            else if (ClockCallOutput is { } __value19)
            {
                clockCallOutput?.Invoke(__value19);
            }
            else if (Program is { } __value20)
            {
                program?.Invoke(__value20);
            }
            else if (ProgramOutput is { } __value21)
            {
                programOutput?.Invoke(__value21);
            }
            else if (Compaction is { } __value22)
            {
                compaction?.Invoke(__value22);
            }
            else if (ImageGenerationCall is { } __value23)
            {
                imageGenerationCall?.Invoke(__value23);
            }
            else if (CodeInterpreterCall is { } __value24)
            {
                codeInterpreterCall?.Invoke(__value24);
            }
            else if (ShellCall is { } __value25)
            {
                shellCall?.Invoke(__value25);
            }
            else if (ShellCallOutput is { } __value26)
            {
                shellCallOutput?.Invoke(__value26);
            }
            else if (ApplyPatchCall is { } __value27)
            {
                applyPatchCall?.Invoke(__value27);
            }
            else if (ApplyPatchCallOutput is { } __value28)
            {
                applyPatchCallOutput?.Invoke(__value28);
            }
            else if (McpListTools is { } __value29)
            {
                mcpListTools?.Invoke(__value29);
            }
            else if (McpApprovalRequest is { } __value30)
            {
                mcpApprovalRequest?.Invoke(__value30);
            }
            else if (McpApprovalResponse is { } __value31)
            {
                mcpApprovalResponse?.Invoke(__value31);
            }
            else if (McpCall is { } __value32)
            {
                mcpCall?.Invoke(__value32);
            }
            else if (ResponseCustomToolCallItem is { } __value33)
            {
                responseCustomToolCallItem?.Invoke(__value33);
            }
            else if (ResponseCustomToolCallOutputItem is { } __value34)
            {
                responseCustomToolCallOutputItem?.Invoke(__value34);
            }
            else if (VideoMetadataCall is { } __value35)
            {
                videoMetadataCall?.Invoke(__value35);
            }
            else if (VideoReadCall is { } __value36)
            {
                videoReadCall?.Invoke(__value36);
            }
            else if (VideoMetadataCallOutput is { } __value37)
            {
                videoMetadataCallOutput?.Invoke(__value37);
            }
            else if (VideoReadCallOutput is { } __value38)
            {
                videoReadCallOutput?.Invoke(__value38);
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
                typeof(global::tryAGI.OpenAI.BetaInputMessageResource),
                Message2,
                typeof(global::tryAGI.OpenAI.BetaOutputMessage),
                FileSearchCall,
                typeof(global::tryAGI.OpenAI.BetaFileSearchToolCall),
                ComputerCall,
                typeof(global::tryAGI.OpenAI.BetaComputerToolCall),
                ComputerToolCallOutput,
                typeof(global::tryAGI.OpenAI.BetaComputerToolCallOutputResource),
                WebSearchCall,
                typeof(global::tryAGI.OpenAI.BetaWebSearchToolCall),
                FunctionToolCall,
                typeof(global::tryAGI.OpenAI.BetaFunctionToolCallResource),
                FunctionToolCallOutput,
                typeof(global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource),
                AgentMessage,
                typeof(global::tryAGI.OpenAI.BetaAgentMessage),
                MultiAgentCall,
                typeof(global::tryAGI.OpenAI.BetaMultiAgentCall),
                MultiAgentCallOutput,
                typeof(global::tryAGI.OpenAI.BetaMultiAgentCallOutput),
                ToolSearchCall,
                typeof(global::tryAGI.OpenAI.BetaToolSearchCall),
                ToolSearchOutput,
                typeof(global::tryAGI.OpenAI.BetaToolSearchOutput),
                AdditionalTools,
                typeof(global::tryAGI.OpenAI.BetaAdditionalTools),
                ConfigurationUpdate,
                typeof(global::tryAGI.OpenAI.BetaResponseConfigurationUpdate),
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
                McpListTools,
                typeof(global::tryAGI.OpenAI.BetaMCPListTools),
                McpApprovalRequest,
                typeof(global::tryAGI.OpenAI.BetaMCPApprovalRequest),
                McpApprovalResponse,
                typeof(global::tryAGI.OpenAI.BetaMCPApprovalResponseResource),
                McpCall,
                typeof(global::tryAGI.OpenAI.BetaMCPToolCall),
                ResponseCustomToolCallItem,
                typeof(global::tryAGI.OpenAI.BetaCustomToolCallResource),
                ResponseCustomToolCallOutputItem,
                typeof(global::tryAGI.OpenAI.BetaCustomToolCallOutputResource),
                VideoMetadataCall,
                typeof(global::tryAGI.OpenAI.BetaVideoMetadataCall),
                VideoReadCall,
                typeof(global::tryAGI.OpenAI.BetaVideoReadCall),
                VideoMetadataCallOutput,
                typeof(global::tryAGI.OpenAI.BetaVideoMetadataCallOutput),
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
        public bool Equals(BetaItemResource other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaInputMessageResource?>.Default.Equals(Message1, other.Message1) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaOutputMessage?>.Default.Equals(Message2, other.Message2) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaFileSearchToolCall?>.Default.Equals(FileSearchCall, other.FileSearchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaComputerToolCall?>.Default.Equals(ComputerCall, other.ComputerCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaComputerToolCallOutputResource?>.Default.Equals(ComputerToolCallOutput, other.ComputerToolCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaWebSearchToolCall?>.Default.Equals(WebSearchCall, other.WebSearchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaFunctionToolCallResource?>.Default.Equals(FunctionToolCall, other.FunctionToolCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaFunctionToolCallOutputResource?>.Default.Equals(FunctionToolCallOutput, other.FunctionToolCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaAgentMessage?>.Default.Equals(AgentMessage, other.AgentMessage) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaMultiAgentCall?>.Default.Equals(MultiAgentCall, other.MultiAgentCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaMultiAgentCallOutput?>.Default.Equals(MultiAgentCallOutput, other.MultiAgentCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaToolSearchCall?>.Default.Equals(ToolSearchCall, other.ToolSearchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaToolSearchOutput?>.Default.Equals(ToolSearchOutput, other.ToolSearchOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaAdditionalTools?>.Default.Equals(AdditionalTools, other.AdditionalTools) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaResponseConfigurationUpdate?>.Default.Equals(ConfigurationUpdate, other.ConfigurationUpdate) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaReasoningItem?>.Default.Equals(Reasoning, other.Reasoning) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaReasoningDeadline?>.Default.Equals(ReasoningDeadline, other.ReasoningDeadline) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaCurrentTimeReminder?>.Default.Equals(CurrentTimeReminder, other.CurrentTimeReminder) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaClockCall?>.Default.Equals(ClockCall, other.ClockCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaClockCallOutput?>.Default.Equals(ClockCallOutput, other.ClockCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaProgram?>.Default.Equals(Program, other.Program) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaProgramOutput?>.Default.Equals(ProgramOutput, other.ProgramOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaCompactionBody?>.Default.Equals(Compaction, other.Compaction) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaImageGenToolCall?>.Default.Equals(ImageGenerationCall, other.ImageGenerationCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaCodeInterpreterToolCall?>.Default.Equals(CodeInterpreterCall, other.CodeInterpreterCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaFunctionShellCall?>.Default.Equals(ShellCall, other.ShellCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaFunctionShellCallOutput?>.Default.Equals(ShellCallOutput, other.ShellCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaApplyPatchToolCall?>.Default.Equals(ApplyPatchCall, other.ApplyPatchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaApplyPatchToolCallOutput?>.Default.Equals(ApplyPatchCallOutput, other.ApplyPatchCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaMCPListTools?>.Default.Equals(McpListTools, other.McpListTools) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaMCPApprovalRequest?>.Default.Equals(McpApprovalRequest, other.McpApprovalRequest) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaMCPApprovalResponseResource?>.Default.Equals(McpApprovalResponse, other.McpApprovalResponse) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaMCPToolCall?>.Default.Equals(McpCall, other.McpCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaCustomToolCallResource?>.Default.Equals(ResponseCustomToolCallItem, other.ResponseCustomToolCallItem) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaCustomToolCallOutputResource?>.Default.Equals(ResponseCustomToolCallOutputItem, other.ResponseCustomToolCallOutputItem) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaVideoMetadataCall?>.Default.Equals(VideoMetadataCall, other.VideoMetadataCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaVideoReadCall?>.Default.Equals(VideoReadCall, other.VideoReadCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaVideoMetadataCallOutput?>.Default.Equals(VideoMetadataCallOutput, other.VideoMetadataCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaVideoReadCallOutput?>.Default.Equals(VideoReadCallOutput, other.VideoReadCallOutput)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaItemResource obj1, BetaItemResource obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaItemResource>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaItemResource obj1, BetaItemResource obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaItemResource o && Equals(o);
        }
    }
}
