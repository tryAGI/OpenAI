#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Content item used to generate a response.
    /// </summary>
    public readonly partial struct ItemResource : global::System.IEquatable<ItemResource>
    {
        /// <summary>
        /// A message input to the model with a role indicating instruction following<br/>
        /// hierarchy. Instructions given with the `developer` or `system` role take<br/>
        /// precedence over instructions given with the `user` role.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.InputMessageResource? Message1 { get; init; }
#else
        public global::tryAGI.OpenAI.InputMessageResource? Message1 { get; }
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
            out global::tryAGI.OpenAI.InputMessageResource? value)
        {
            value = Message1;
            return IsMessage1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.InputMessageResource PickMessage1() => Message1 is { } value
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
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ComputerToolCallOutputResource? ComputerToolCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.ComputerToolCallOutputResource? ComputerToolCallOutput { get; }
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
            out global::tryAGI.OpenAI.ComputerToolCallOutputResource? value)
        {
            value = ComputerToolCallOutput;
            return IsComputerToolCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ComputerToolCallOutputResource PickComputerToolCallOutput() => ComputerToolCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ComputerToolCallOutput' but the value was {ToString()}.");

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
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.FunctionToolCallResource? FunctionToolCall { get; init; }
#else
        public global::tryAGI.OpenAI.FunctionToolCallResource? FunctionToolCall { get; }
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
            out global::tryAGI.OpenAI.FunctionToolCallResource? value)
        {
            value = FunctionToolCall;
            return IsFunctionToolCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.FunctionToolCallResource PickFunctionToolCall() => FunctionToolCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FunctionToolCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.FunctionToolCallOutputResource? FunctionToolCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.FunctionToolCallOutputResource? FunctionToolCallOutput { get; }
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
            out global::tryAGI.OpenAI.FunctionToolCallOutputResource? value)
        {
            value = FunctionToolCallOutput;
            return IsFunctionToolCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.FunctionToolCallOutputResource PickFunctionToolCallOutput() => FunctionToolCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FunctionToolCallOutput' but the value was {ToString()}.");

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
        /// A configuration update for subsequent responses. Each setting stays in effect<br/>
        /// until a later update replaces that setting.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ResponseConfigurationUpdate? ConfigurationUpdate { get; init; }
#else
        public global::tryAGI.OpenAI.ResponseConfigurationUpdate? ConfigurationUpdate { get; }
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
            out global::tryAGI.OpenAI.ResponseConfigurationUpdate? value)
        {
            value = ConfigurationUpdate;
            return IsConfigurationUpdate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ResponseConfigurationUpdate PickConfigurationUpdate() => ConfigurationUpdate is { } value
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
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.CustomToolCallResource? ResponseCustomToolCallItem { get; init; }
#else
        public global::tryAGI.OpenAI.CustomToolCallResource? ResponseCustomToolCallItem { get; }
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
            out global::tryAGI.OpenAI.CustomToolCallResource? value)
        {
            value = ResponseCustomToolCallItem;
            return IsResponseCustomToolCallItem;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.CustomToolCallResource PickResponseCustomToolCallItem() => ResponseCustomToolCallItem is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ResponseCustomToolCallItem' but the value was {ToString()}.");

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
        public static implicit operator ItemResource(global::tryAGI.OpenAI.InputMessageResource value) => new ItemResource((global::tryAGI.OpenAI.InputMessageResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.InputMessageResource?(ItemResource @this) => @this.Message1;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.InputMessageResource? value)
        {
            Message1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromMessage1(global::tryAGI.OpenAI.InputMessageResource? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.OutputMessage value) => new ItemResource((global::tryAGI.OpenAI.OutputMessage?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.OutputMessage?(ItemResource @this) => @this.Message2;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.OutputMessage? value)
        {
            Message2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromMessage2(global::tryAGI.OpenAI.OutputMessage? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.FileSearchToolCall value) => new ItemResource((global::tryAGI.OpenAI.FileSearchToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.FileSearchToolCall?(ItemResource @this) => @this.FileSearchCall;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.FileSearchToolCall? value)
        {
            FileSearchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromFileSearchCall(global::tryAGI.OpenAI.FileSearchToolCall? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.ComputerToolCall value) => new ItemResource((global::tryAGI.OpenAI.ComputerToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ComputerToolCall?(ItemResource @this) => @this.ComputerCall;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.ComputerToolCall? value)
        {
            ComputerCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromComputerCall(global::tryAGI.OpenAI.ComputerToolCall? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.ComputerToolCallOutputResource value) => new ItemResource((global::tryAGI.OpenAI.ComputerToolCallOutputResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ComputerToolCallOutputResource?(ItemResource @this) => @this.ComputerToolCallOutput;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.ComputerToolCallOutputResource? value)
        {
            ComputerToolCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromComputerToolCallOutput(global::tryAGI.OpenAI.ComputerToolCallOutputResource? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.WebSearchToolCall value) => new ItemResource((global::tryAGI.OpenAI.WebSearchToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.WebSearchToolCall?(ItemResource @this) => @this.WebSearchCall;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.WebSearchToolCall? value)
        {
            WebSearchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromWebSearchCall(global::tryAGI.OpenAI.WebSearchToolCall? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.FunctionToolCallResource value) => new ItemResource((global::tryAGI.OpenAI.FunctionToolCallResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.FunctionToolCallResource?(ItemResource @this) => @this.FunctionToolCall;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.FunctionToolCallResource? value)
        {
            FunctionToolCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromFunctionToolCall(global::tryAGI.OpenAI.FunctionToolCallResource? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.FunctionToolCallOutputResource value) => new ItemResource((global::tryAGI.OpenAI.FunctionToolCallOutputResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.FunctionToolCallOutputResource?(ItemResource @this) => @this.FunctionToolCallOutput;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.FunctionToolCallOutputResource? value)
        {
            FunctionToolCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromFunctionToolCallOutput(global::tryAGI.OpenAI.FunctionToolCallOutputResource? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.ToolSearchCall value) => new ItemResource((global::tryAGI.OpenAI.ToolSearchCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ToolSearchCall?(ItemResource @this) => @this.ToolSearchCall;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.ToolSearchCall? value)
        {
            ToolSearchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromToolSearchCall(global::tryAGI.OpenAI.ToolSearchCall? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.ToolSearchOutput value) => new ItemResource((global::tryAGI.OpenAI.ToolSearchOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ToolSearchOutput?(ItemResource @this) => @this.ToolSearchOutput;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.ToolSearchOutput? value)
        {
            ToolSearchOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromToolSearchOutput(global::tryAGI.OpenAI.ToolSearchOutput? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.AdditionalTools value) => new ItemResource((global::tryAGI.OpenAI.AdditionalTools?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.AdditionalTools?(ItemResource @this) => @this.AdditionalTools;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.AdditionalTools? value)
        {
            AdditionalTools = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromAdditionalTools(global::tryAGI.OpenAI.AdditionalTools? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.ResponseConfigurationUpdate value) => new ItemResource((global::tryAGI.OpenAI.ResponseConfigurationUpdate?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ResponseConfigurationUpdate?(ItemResource @this) => @this.ConfigurationUpdate;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.ResponseConfigurationUpdate? value)
        {
            ConfigurationUpdate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromConfigurationUpdate(global::tryAGI.OpenAI.ResponseConfigurationUpdate? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.ReasoningItem value) => new ItemResource((global::tryAGI.OpenAI.ReasoningItem?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ReasoningItem?(ItemResource @this) => @this.Reasoning;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.ReasoningItem? value)
        {
            Reasoning = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromReasoning(global::tryAGI.OpenAI.ReasoningItem? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.ReasoningDeadline value) => new ItemResource((global::tryAGI.OpenAI.ReasoningDeadline?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ReasoningDeadline?(ItemResource @this) => @this.ReasoningDeadline;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.ReasoningDeadline? value)
        {
            ReasoningDeadline = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromReasoningDeadline(global::tryAGI.OpenAI.ReasoningDeadline? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.CurrentTimeReminder value) => new ItemResource((global::tryAGI.OpenAI.CurrentTimeReminder?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.CurrentTimeReminder?(ItemResource @this) => @this.CurrentTimeReminder;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.CurrentTimeReminder? value)
        {
            CurrentTimeReminder = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromCurrentTimeReminder(global::tryAGI.OpenAI.CurrentTimeReminder? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.ClockCall value) => new ItemResource((global::tryAGI.OpenAI.ClockCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ClockCall?(ItemResource @this) => @this.ClockCall;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.ClockCall? value)
        {
            ClockCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromClockCall(global::tryAGI.OpenAI.ClockCall? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.ClockCallOutput value) => new ItemResource((global::tryAGI.OpenAI.ClockCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ClockCallOutput?(ItemResource @this) => @this.ClockCallOutput;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.ClockCallOutput? value)
        {
            ClockCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromClockCallOutput(global::tryAGI.OpenAI.ClockCallOutput? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.Program value) => new ItemResource((global::tryAGI.OpenAI.Program?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.Program?(ItemResource @this) => @this.Program;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.Program? value)
        {
            Program = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromProgram(global::tryAGI.OpenAI.Program? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.ProgramOutput value) => new ItemResource((global::tryAGI.OpenAI.ProgramOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ProgramOutput?(ItemResource @this) => @this.ProgramOutput;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.ProgramOutput? value)
        {
            ProgramOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromProgramOutput(global::tryAGI.OpenAI.ProgramOutput? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.CompactionBody value) => new ItemResource((global::tryAGI.OpenAI.CompactionBody?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.CompactionBody?(ItemResource @this) => @this.Compaction;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.CompactionBody? value)
        {
            Compaction = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromCompaction(global::tryAGI.OpenAI.CompactionBody? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.ImageGenToolCall value) => new ItemResource((global::tryAGI.OpenAI.ImageGenToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ImageGenToolCall?(ItemResource @this) => @this.ImageGenerationCall;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.ImageGenToolCall? value)
        {
            ImageGenerationCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromImageGenerationCall(global::tryAGI.OpenAI.ImageGenToolCall? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.CodeInterpreterToolCall value) => new ItemResource((global::tryAGI.OpenAI.CodeInterpreterToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.CodeInterpreterToolCall?(ItemResource @this) => @this.CodeInterpreterCall;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.CodeInterpreterToolCall? value)
        {
            CodeInterpreterCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromCodeInterpreterCall(global::tryAGI.OpenAI.CodeInterpreterToolCall? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.FunctionShellCall value) => new ItemResource((global::tryAGI.OpenAI.FunctionShellCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.FunctionShellCall?(ItemResource @this) => @this.ShellCall;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.FunctionShellCall? value)
        {
            ShellCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromShellCall(global::tryAGI.OpenAI.FunctionShellCall? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.FunctionShellCallOutput value) => new ItemResource((global::tryAGI.OpenAI.FunctionShellCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.FunctionShellCallOutput?(ItemResource @this) => @this.ShellCallOutput;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.FunctionShellCallOutput? value)
        {
            ShellCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromShellCallOutput(global::tryAGI.OpenAI.FunctionShellCallOutput? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.ApplyPatchToolCall value) => new ItemResource((global::tryAGI.OpenAI.ApplyPatchToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ApplyPatchToolCall?(ItemResource @this) => @this.ApplyPatchCall;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.ApplyPatchToolCall? value)
        {
            ApplyPatchCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromApplyPatchCall(global::tryAGI.OpenAI.ApplyPatchToolCall? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.ApplyPatchToolCallOutput value) => new ItemResource((global::tryAGI.OpenAI.ApplyPatchToolCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ApplyPatchToolCallOutput?(ItemResource @this) => @this.ApplyPatchCallOutput;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.ApplyPatchToolCallOutput? value)
        {
            ApplyPatchCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromApplyPatchCallOutput(global::tryAGI.OpenAI.ApplyPatchToolCallOutput? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.MCPListTools value) => new ItemResource((global::tryAGI.OpenAI.MCPListTools?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.MCPListTools?(ItemResource @this) => @this.McpListTools;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.MCPListTools? value)
        {
            McpListTools = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromMcpListTools(global::tryAGI.OpenAI.MCPListTools? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.MCPApprovalRequest value) => new ItemResource((global::tryAGI.OpenAI.MCPApprovalRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.MCPApprovalRequest?(ItemResource @this) => @this.McpApprovalRequest;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.MCPApprovalRequest? value)
        {
            McpApprovalRequest = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromMcpApprovalRequest(global::tryAGI.OpenAI.MCPApprovalRequest? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.MCPApprovalResponseResource value) => new ItemResource((global::tryAGI.OpenAI.MCPApprovalResponseResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.MCPApprovalResponseResource?(ItemResource @this) => @this.McpApprovalResponse;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.MCPApprovalResponseResource? value)
        {
            McpApprovalResponse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromMcpApprovalResponse(global::tryAGI.OpenAI.MCPApprovalResponseResource? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.MCPToolCall value) => new ItemResource((global::tryAGI.OpenAI.MCPToolCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.MCPToolCall?(ItemResource @this) => @this.McpCall;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.MCPToolCall? value)
        {
            McpCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromMcpCall(global::tryAGI.OpenAI.MCPToolCall? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.CustomToolCallResource value) => new ItemResource((global::tryAGI.OpenAI.CustomToolCallResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.CustomToolCallResource?(ItemResource @this) => @this.ResponseCustomToolCallItem;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.CustomToolCallResource? value)
        {
            ResponseCustomToolCallItem = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromResponseCustomToolCallItem(global::tryAGI.OpenAI.CustomToolCallResource? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.CustomToolCallOutputResource value) => new ItemResource((global::tryAGI.OpenAI.CustomToolCallOutputResource?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.CustomToolCallOutputResource?(ItemResource @this) => @this.ResponseCustomToolCallOutputItem;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.CustomToolCallOutputResource? value)
        {
            ResponseCustomToolCallOutputItem = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromResponseCustomToolCallOutputItem(global::tryAGI.OpenAI.CustomToolCallOutputResource? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.VideoMetadataCall value) => new ItemResource((global::tryAGI.OpenAI.VideoMetadataCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.VideoMetadataCall?(ItemResource @this) => @this.VideoMetadataCall;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.VideoMetadataCall? value)
        {
            VideoMetadataCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromVideoMetadataCall(global::tryAGI.OpenAI.VideoMetadataCall? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.VideoReadCall value) => new ItemResource((global::tryAGI.OpenAI.VideoReadCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.VideoReadCall?(ItemResource @this) => @this.VideoReadCall;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.VideoReadCall? value)
        {
            VideoReadCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromVideoReadCall(global::tryAGI.OpenAI.VideoReadCall? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.VideoMetadataCallOutput value) => new ItemResource((global::tryAGI.OpenAI.VideoMetadataCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.VideoMetadataCallOutput?(ItemResource @this) => @this.VideoMetadataCallOutput;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.VideoMetadataCallOutput? value)
        {
            VideoMetadataCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromVideoMetadataCallOutput(global::tryAGI.OpenAI.VideoMetadataCallOutput? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemResource(global::tryAGI.OpenAI.VideoReadCallOutput value) => new ItemResource((global::tryAGI.OpenAI.VideoReadCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.VideoReadCallOutput?(ItemResource @this) => @this.VideoReadCallOutput;

        /// <summary>
        ///
        /// </summary>
        public ItemResource(global::tryAGI.OpenAI.VideoReadCallOutput? value)
        {
            VideoReadCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemResource FromVideoReadCallOutput(global::tryAGI.OpenAI.VideoReadCallOutput? value) => new ItemResource(value);

        /// <summary>
        ///
        /// </summary>
        public ItemResource(
            global::tryAGI.OpenAI.InputMessageResource? message1,
            global::tryAGI.OpenAI.OutputMessage? message2,
            global::tryAGI.OpenAI.FileSearchToolCall? fileSearchCall,
            global::tryAGI.OpenAI.ComputerToolCall? computerCall,
            global::tryAGI.OpenAI.ComputerToolCallOutputResource? computerToolCallOutput,
            global::tryAGI.OpenAI.WebSearchToolCall? webSearchCall,
            global::tryAGI.OpenAI.FunctionToolCallResource? functionToolCall,
            global::tryAGI.OpenAI.FunctionToolCallOutputResource? functionToolCallOutput,
            global::tryAGI.OpenAI.ToolSearchCall? toolSearchCall,
            global::tryAGI.OpenAI.ToolSearchOutput? toolSearchOutput,
            global::tryAGI.OpenAI.AdditionalTools? additionalTools,
            global::tryAGI.OpenAI.ResponseConfigurationUpdate? configurationUpdate,
            global::tryAGI.OpenAI.ReasoningItem? reasoning,
            global::tryAGI.OpenAI.ReasoningDeadline? reasoningDeadline,
            global::tryAGI.OpenAI.CurrentTimeReminder? currentTimeReminder,
            global::tryAGI.OpenAI.ClockCall? clockCall,
            global::tryAGI.OpenAI.ClockCallOutput? clockCallOutput,
            global::tryAGI.OpenAI.Program? program,
            global::tryAGI.OpenAI.ProgramOutput? programOutput,
            global::tryAGI.OpenAI.CompactionBody? compaction,
            global::tryAGI.OpenAI.ImageGenToolCall? imageGenerationCall,
            global::tryAGI.OpenAI.CodeInterpreterToolCall? codeInterpreterCall,
            global::tryAGI.OpenAI.FunctionShellCall? shellCall,
            global::tryAGI.OpenAI.FunctionShellCallOutput? shellCallOutput,
            global::tryAGI.OpenAI.ApplyPatchToolCall? applyPatchCall,
            global::tryAGI.OpenAI.ApplyPatchToolCallOutput? applyPatchCallOutput,
            global::tryAGI.OpenAI.MCPListTools? mcpListTools,
            global::tryAGI.OpenAI.MCPApprovalRequest? mcpApprovalRequest,
            global::tryAGI.OpenAI.MCPApprovalResponseResource? mcpApprovalResponse,
            global::tryAGI.OpenAI.MCPToolCall? mcpCall,
            global::tryAGI.OpenAI.CustomToolCallResource? responseCustomToolCallItem,
            global::tryAGI.OpenAI.CustomToolCallOutputResource? responseCustomToolCallOutputItem,
            global::tryAGI.OpenAI.VideoMetadataCall? videoMetadataCall,
            global::tryAGI.OpenAI.VideoReadCall? videoReadCall,
            global::tryAGI.OpenAI.VideoMetadataCallOutput? videoMetadataCallOutput,
            global::tryAGI.OpenAI.VideoReadCallOutput? videoReadCallOutput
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
            return IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && IsVideoReadCall && !IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && IsVideoMetadataCallOutput && !IsVideoReadCallOutput || !IsMessage1 && !IsMessage2 && !IsFileSearchCall && !IsComputerCall && !IsComputerToolCallOutput && !IsWebSearchCall && !IsFunctionToolCall && !IsFunctionToolCallOutput && !IsToolSearchCall && !IsToolSearchOutput && !IsAdditionalTools && !IsConfigurationUpdate && !IsReasoning && !IsReasoningDeadline && !IsCurrentTimeReminder && !IsClockCall && !IsClockCallOutput && !IsProgram && !IsProgramOutput && !IsCompaction && !IsImageGenerationCall && !IsCodeInterpreterCall && !IsShellCall && !IsShellCallOutput && !IsApplyPatchCall && !IsApplyPatchCallOutput && !IsMcpListTools && !IsMcpApprovalRequest && !IsMcpApprovalResponse && !IsMcpCall && !IsResponseCustomToolCallItem && !IsResponseCustomToolCallOutputItem && !IsVideoMetadataCall && !IsVideoReadCall && !IsVideoMetadataCallOutput && IsVideoReadCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.InputMessageResource, TResult>? message1 = null,
            global::System.Func<global::tryAGI.OpenAI.OutputMessage, TResult>? message2 = null,
            global::System.Func<global::tryAGI.OpenAI.FileSearchToolCall, TResult>? fileSearchCall = null,
            global::System.Func<global::tryAGI.OpenAI.ComputerToolCall, TResult>? computerCall = null,
            global::System.Func<global::tryAGI.OpenAI.ComputerToolCallOutputResource?, TResult>? computerToolCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.WebSearchToolCall, TResult>? webSearchCall = null,
            global::System.Func<global::tryAGI.OpenAI.FunctionToolCallResource?, TResult>? functionToolCall = null,
            global::System.Func<global::tryAGI.OpenAI.FunctionToolCallOutputResource?, TResult>? functionToolCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.ToolSearchCall, TResult>? toolSearchCall = null,
            global::System.Func<global::tryAGI.OpenAI.ToolSearchOutput, TResult>? toolSearchOutput = null,
            global::System.Func<global::tryAGI.OpenAI.AdditionalTools, TResult>? additionalTools = null,
            global::System.Func<global::tryAGI.OpenAI.ResponseConfigurationUpdate, TResult>? configurationUpdate = null,
            global::System.Func<global::tryAGI.OpenAI.ReasoningItem, TResult>? reasoning = null,
            global::System.Func<global::tryAGI.OpenAI.ReasoningDeadline, TResult>? reasoningDeadline = null,
            global::System.Func<global::tryAGI.OpenAI.CurrentTimeReminder, TResult>? currentTimeReminder = null,
            global::System.Func<global::tryAGI.OpenAI.ClockCall, TResult>? clockCall = null,
            global::System.Func<global::tryAGI.OpenAI.ClockCallOutput, TResult>? clockCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.Program, TResult>? program = null,
            global::System.Func<global::tryAGI.OpenAI.ProgramOutput, TResult>? programOutput = null,
            global::System.Func<global::tryAGI.OpenAI.CompactionBody, TResult>? compaction = null,
            global::System.Func<global::tryAGI.OpenAI.ImageGenToolCall, TResult>? imageGenerationCall = null,
            global::System.Func<global::tryAGI.OpenAI.CodeInterpreterToolCall, TResult>? codeInterpreterCall = null,
            global::System.Func<global::tryAGI.OpenAI.FunctionShellCall, TResult>? shellCall = null,
            global::System.Func<global::tryAGI.OpenAI.FunctionShellCallOutput, TResult>? shellCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.ApplyPatchToolCall, TResult>? applyPatchCall = null,
            global::System.Func<global::tryAGI.OpenAI.ApplyPatchToolCallOutput, TResult>? applyPatchCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.MCPListTools, TResult>? mcpListTools = null,
            global::System.Func<global::tryAGI.OpenAI.MCPApprovalRequest, TResult>? mcpApprovalRequest = null,
            global::System.Func<global::tryAGI.OpenAI.MCPApprovalResponseResource, TResult>? mcpApprovalResponse = null,
            global::System.Func<global::tryAGI.OpenAI.MCPToolCall, TResult>? mcpCall = null,
            global::System.Func<global::tryAGI.OpenAI.CustomToolCallResource?, TResult>? responseCustomToolCallItem = null,
            global::System.Func<global::tryAGI.OpenAI.CustomToolCallOutputResource?, TResult>? responseCustomToolCallOutputItem = null,
            global::System.Func<global::tryAGI.OpenAI.VideoMetadataCall, TResult>? videoMetadataCall = null,
            global::System.Func<global::tryAGI.OpenAI.VideoReadCall, TResult>? videoReadCall = null,
            global::System.Func<global::tryAGI.OpenAI.VideoMetadataCallOutput, TResult>? videoMetadataCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.VideoReadCallOutput, TResult>? videoReadCallOutput = null,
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
            else if (Program is { } __value17 && program != null)
            {
                return program(__value17);
            }
            else if (ProgramOutput is { } __value18 && programOutput != null)
            {
                return programOutput(__value18);
            }
            else if (Compaction is { } __value19 && compaction != null)
            {
                return compaction(__value19);
            }
            else if (ImageGenerationCall is { } __value20 && imageGenerationCall != null)
            {
                return imageGenerationCall(__value20);
            }
            else if (CodeInterpreterCall is { } __value21 && codeInterpreterCall != null)
            {
                return codeInterpreterCall(__value21);
            }
            else if (ShellCall is { } __value22 && shellCall != null)
            {
                return shellCall(__value22);
            }
            else if (ShellCallOutput is { } __value23 && shellCallOutput != null)
            {
                return shellCallOutput(__value23);
            }
            else if (ApplyPatchCall is { } __value24 && applyPatchCall != null)
            {
                return applyPatchCall(__value24);
            }
            else if (ApplyPatchCallOutput is { } __value25 && applyPatchCallOutput != null)
            {
                return applyPatchCallOutput(__value25);
            }
            else if (McpListTools is { } __value26 && mcpListTools != null)
            {
                return mcpListTools(__value26);
            }
            else if (McpApprovalRequest is { } __value27 && mcpApprovalRequest != null)
            {
                return mcpApprovalRequest(__value27);
            }
            else if (McpApprovalResponse is { } __value28 && mcpApprovalResponse != null)
            {
                return mcpApprovalResponse(__value28);
            }
            else if (McpCall is { } __value29 && mcpCall != null)
            {
                return mcpCall(__value29);
            }
            else if (ResponseCustomToolCallItem is { } __value30 && responseCustomToolCallItem != null)
            {
                return responseCustomToolCallItem(__value30);
            }
            else if (ResponseCustomToolCallOutputItem is { } __value31 && responseCustomToolCallOutputItem != null)
            {
                return responseCustomToolCallOutputItem(__value31);
            }
            else if (VideoMetadataCall is { } __value32 && videoMetadataCall != null)
            {
                return videoMetadataCall(__value32);
            }
            else if (VideoReadCall is { } __value33 && videoReadCall != null)
            {
                return videoReadCall(__value33);
            }
            else if (VideoMetadataCallOutput is { } __value34 && videoMetadataCallOutput != null)
            {
                return videoMetadataCallOutput(__value34);
            }
            else if (VideoReadCallOutput is { } __value35 && videoReadCallOutput != null)
            {
                return videoReadCallOutput(__value35);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.InputMessageResource>? message1 = null,

            global::System.Action<global::tryAGI.OpenAI.OutputMessage>? message2 = null,

            global::System.Action<global::tryAGI.OpenAI.FileSearchToolCall>? fileSearchCall = null,

            global::System.Action<global::tryAGI.OpenAI.ComputerToolCall>? computerCall = null,

            global::System.Action<global::tryAGI.OpenAI.ComputerToolCallOutputResource?>? computerToolCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.WebSearchToolCall>? webSearchCall = null,

            global::System.Action<global::tryAGI.OpenAI.FunctionToolCallResource?>? functionToolCall = null,

            global::System.Action<global::tryAGI.OpenAI.FunctionToolCallOutputResource?>? functionToolCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.ToolSearchCall>? toolSearchCall = null,

            global::System.Action<global::tryAGI.OpenAI.ToolSearchOutput>? toolSearchOutput = null,

            global::System.Action<global::tryAGI.OpenAI.AdditionalTools>? additionalTools = null,

            global::System.Action<global::tryAGI.OpenAI.ResponseConfigurationUpdate>? configurationUpdate = null,

            global::System.Action<global::tryAGI.OpenAI.ReasoningItem>? reasoning = null,

            global::System.Action<global::tryAGI.OpenAI.ReasoningDeadline>? reasoningDeadline = null,

            global::System.Action<global::tryAGI.OpenAI.CurrentTimeReminder>? currentTimeReminder = null,

            global::System.Action<global::tryAGI.OpenAI.ClockCall>? clockCall = null,

            global::System.Action<global::tryAGI.OpenAI.ClockCallOutput>? clockCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.Program>? program = null,

            global::System.Action<global::tryAGI.OpenAI.ProgramOutput>? programOutput = null,

            global::System.Action<global::tryAGI.OpenAI.CompactionBody>? compaction = null,

            global::System.Action<global::tryAGI.OpenAI.ImageGenToolCall>? imageGenerationCall = null,

            global::System.Action<global::tryAGI.OpenAI.CodeInterpreterToolCall>? codeInterpreterCall = null,

            global::System.Action<global::tryAGI.OpenAI.FunctionShellCall>? shellCall = null,

            global::System.Action<global::tryAGI.OpenAI.FunctionShellCallOutput>? shellCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.ApplyPatchToolCall>? applyPatchCall = null,

            global::System.Action<global::tryAGI.OpenAI.ApplyPatchToolCallOutput>? applyPatchCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.MCPListTools>? mcpListTools = null,

            global::System.Action<global::tryAGI.OpenAI.MCPApprovalRequest>? mcpApprovalRequest = null,

            global::System.Action<global::tryAGI.OpenAI.MCPApprovalResponseResource>? mcpApprovalResponse = null,

            global::System.Action<global::tryAGI.OpenAI.MCPToolCall>? mcpCall = null,

            global::System.Action<global::tryAGI.OpenAI.CustomToolCallResource?>? responseCustomToolCallItem = null,

            global::System.Action<global::tryAGI.OpenAI.CustomToolCallOutputResource?>? responseCustomToolCallOutputItem = null,

            global::System.Action<global::tryAGI.OpenAI.VideoMetadataCall>? videoMetadataCall = null,

            global::System.Action<global::tryAGI.OpenAI.VideoReadCall>? videoReadCall = null,

            global::System.Action<global::tryAGI.OpenAI.VideoMetadataCallOutput>? videoMetadataCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.VideoReadCallOutput>? videoReadCallOutput = null,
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
            else if (Program is { } __value17)
            {
                program?.Invoke(__value17);
            }
            else if (ProgramOutput is { } __value18)
            {
                programOutput?.Invoke(__value18);
            }
            else if (Compaction is { } __value19)
            {
                compaction?.Invoke(__value19);
            }
            else if (ImageGenerationCall is { } __value20)
            {
                imageGenerationCall?.Invoke(__value20);
            }
            else if (CodeInterpreterCall is { } __value21)
            {
                codeInterpreterCall?.Invoke(__value21);
            }
            else if (ShellCall is { } __value22)
            {
                shellCall?.Invoke(__value22);
            }
            else if (ShellCallOutput is { } __value23)
            {
                shellCallOutput?.Invoke(__value23);
            }
            else if (ApplyPatchCall is { } __value24)
            {
                applyPatchCall?.Invoke(__value24);
            }
            else if (ApplyPatchCallOutput is { } __value25)
            {
                applyPatchCallOutput?.Invoke(__value25);
            }
            else if (McpListTools is { } __value26)
            {
                mcpListTools?.Invoke(__value26);
            }
            else if (McpApprovalRequest is { } __value27)
            {
                mcpApprovalRequest?.Invoke(__value27);
            }
            else if (McpApprovalResponse is { } __value28)
            {
                mcpApprovalResponse?.Invoke(__value28);
            }
            else if (McpCall is { } __value29)
            {
                mcpCall?.Invoke(__value29);
            }
            else if (ResponseCustomToolCallItem is { } __value30)
            {
                responseCustomToolCallItem?.Invoke(__value30);
            }
            else if (ResponseCustomToolCallOutputItem is { } __value31)
            {
                responseCustomToolCallOutputItem?.Invoke(__value31);
            }
            else if (VideoMetadataCall is { } __value32)
            {
                videoMetadataCall?.Invoke(__value32);
            }
            else if (VideoReadCall is { } __value33)
            {
                videoReadCall?.Invoke(__value33);
            }
            else if (VideoMetadataCallOutput is { } __value34)
            {
                videoMetadataCallOutput?.Invoke(__value34);
            }
            else if (VideoReadCallOutput is { } __value35)
            {
                videoReadCallOutput?.Invoke(__value35);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.InputMessageResource>? message1 = null,
            global::System.Action<global::tryAGI.OpenAI.OutputMessage>? message2 = null,
            global::System.Action<global::tryAGI.OpenAI.FileSearchToolCall>? fileSearchCall = null,
            global::System.Action<global::tryAGI.OpenAI.ComputerToolCall>? computerCall = null,
            global::System.Action<global::tryAGI.OpenAI.ComputerToolCallOutputResource?>? computerToolCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.WebSearchToolCall>? webSearchCall = null,
            global::System.Action<global::tryAGI.OpenAI.FunctionToolCallResource?>? functionToolCall = null,
            global::System.Action<global::tryAGI.OpenAI.FunctionToolCallOutputResource?>? functionToolCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.ToolSearchCall>? toolSearchCall = null,
            global::System.Action<global::tryAGI.OpenAI.ToolSearchOutput>? toolSearchOutput = null,
            global::System.Action<global::tryAGI.OpenAI.AdditionalTools>? additionalTools = null,
            global::System.Action<global::tryAGI.OpenAI.ResponseConfigurationUpdate>? configurationUpdate = null,
            global::System.Action<global::tryAGI.OpenAI.ReasoningItem>? reasoning = null,
            global::System.Action<global::tryAGI.OpenAI.ReasoningDeadline>? reasoningDeadline = null,
            global::System.Action<global::tryAGI.OpenAI.CurrentTimeReminder>? currentTimeReminder = null,
            global::System.Action<global::tryAGI.OpenAI.ClockCall>? clockCall = null,
            global::System.Action<global::tryAGI.OpenAI.ClockCallOutput>? clockCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.Program>? program = null,
            global::System.Action<global::tryAGI.OpenAI.ProgramOutput>? programOutput = null,
            global::System.Action<global::tryAGI.OpenAI.CompactionBody>? compaction = null,
            global::System.Action<global::tryAGI.OpenAI.ImageGenToolCall>? imageGenerationCall = null,
            global::System.Action<global::tryAGI.OpenAI.CodeInterpreterToolCall>? codeInterpreterCall = null,
            global::System.Action<global::tryAGI.OpenAI.FunctionShellCall>? shellCall = null,
            global::System.Action<global::tryAGI.OpenAI.FunctionShellCallOutput>? shellCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.ApplyPatchToolCall>? applyPatchCall = null,
            global::System.Action<global::tryAGI.OpenAI.ApplyPatchToolCallOutput>? applyPatchCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.MCPListTools>? mcpListTools = null,
            global::System.Action<global::tryAGI.OpenAI.MCPApprovalRequest>? mcpApprovalRequest = null,
            global::System.Action<global::tryAGI.OpenAI.MCPApprovalResponseResource>? mcpApprovalResponse = null,
            global::System.Action<global::tryAGI.OpenAI.MCPToolCall>? mcpCall = null,
            global::System.Action<global::tryAGI.OpenAI.CustomToolCallResource?>? responseCustomToolCallItem = null,
            global::System.Action<global::tryAGI.OpenAI.CustomToolCallOutputResource?>? responseCustomToolCallOutputItem = null,
            global::System.Action<global::tryAGI.OpenAI.VideoMetadataCall>? videoMetadataCall = null,
            global::System.Action<global::tryAGI.OpenAI.VideoReadCall>? videoReadCall = null,
            global::System.Action<global::tryAGI.OpenAI.VideoMetadataCallOutput>? videoMetadataCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.VideoReadCallOutput>? videoReadCallOutput = null,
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
            else if (Program is { } __value17)
            {
                program?.Invoke(__value17);
            }
            else if (ProgramOutput is { } __value18)
            {
                programOutput?.Invoke(__value18);
            }
            else if (Compaction is { } __value19)
            {
                compaction?.Invoke(__value19);
            }
            else if (ImageGenerationCall is { } __value20)
            {
                imageGenerationCall?.Invoke(__value20);
            }
            else if (CodeInterpreterCall is { } __value21)
            {
                codeInterpreterCall?.Invoke(__value21);
            }
            else if (ShellCall is { } __value22)
            {
                shellCall?.Invoke(__value22);
            }
            else if (ShellCallOutput is { } __value23)
            {
                shellCallOutput?.Invoke(__value23);
            }
            else if (ApplyPatchCall is { } __value24)
            {
                applyPatchCall?.Invoke(__value24);
            }
            else if (ApplyPatchCallOutput is { } __value25)
            {
                applyPatchCallOutput?.Invoke(__value25);
            }
            else if (McpListTools is { } __value26)
            {
                mcpListTools?.Invoke(__value26);
            }
            else if (McpApprovalRequest is { } __value27)
            {
                mcpApprovalRequest?.Invoke(__value27);
            }
            else if (McpApprovalResponse is { } __value28)
            {
                mcpApprovalResponse?.Invoke(__value28);
            }
            else if (McpCall is { } __value29)
            {
                mcpCall?.Invoke(__value29);
            }
            else if (ResponseCustomToolCallItem is { } __value30)
            {
                responseCustomToolCallItem?.Invoke(__value30);
            }
            else if (ResponseCustomToolCallOutputItem is { } __value31)
            {
                responseCustomToolCallOutputItem?.Invoke(__value31);
            }
            else if (VideoMetadataCall is { } __value32)
            {
                videoMetadataCall?.Invoke(__value32);
            }
            else if (VideoReadCall is { } __value33)
            {
                videoReadCall?.Invoke(__value33);
            }
            else if (VideoMetadataCallOutput is { } __value34)
            {
                videoMetadataCallOutput?.Invoke(__value34);
            }
            else if (VideoReadCallOutput is { } __value35)
            {
                videoReadCallOutput?.Invoke(__value35);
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
                typeof(global::tryAGI.OpenAI.InputMessageResource),
                Message2,
                typeof(global::tryAGI.OpenAI.OutputMessage),
                FileSearchCall,
                typeof(global::tryAGI.OpenAI.FileSearchToolCall),
                ComputerCall,
                typeof(global::tryAGI.OpenAI.ComputerToolCall),
                ComputerToolCallOutput,
                typeof(global::tryAGI.OpenAI.ComputerToolCallOutputResource),
                WebSearchCall,
                typeof(global::tryAGI.OpenAI.WebSearchToolCall),
                FunctionToolCall,
                typeof(global::tryAGI.OpenAI.FunctionToolCallResource),
                FunctionToolCallOutput,
                typeof(global::tryAGI.OpenAI.FunctionToolCallOutputResource),
                ToolSearchCall,
                typeof(global::tryAGI.OpenAI.ToolSearchCall),
                ToolSearchOutput,
                typeof(global::tryAGI.OpenAI.ToolSearchOutput),
                AdditionalTools,
                typeof(global::tryAGI.OpenAI.AdditionalTools),
                ConfigurationUpdate,
                typeof(global::tryAGI.OpenAI.ResponseConfigurationUpdate),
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
                McpListTools,
                typeof(global::tryAGI.OpenAI.MCPListTools),
                McpApprovalRequest,
                typeof(global::tryAGI.OpenAI.MCPApprovalRequest),
                McpApprovalResponse,
                typeof(global::tryAGI.OpenAI.MCPApprovalResponseResource),
                McpCall,
                typeof(global::tryAGI.OpenAI.MCPToolCall),
                ResponseCustomToolCallItem,
                typeof(global::tryAGI.OpenAI.CustomToolCallResource),
                ResponseCustomToolCallOutputItem,
                typeof(global::tryAGI.OpenAI.CustomToolCallOutputResource),
                VideoMetadataCall,
                typeof(global::tryAGI.OpenAI.VideoMetadataCall),
                VideoReadCall,
                typeof(global::tryAGI.OpenAI.VideoReadCall),
                VideoMetadataCallOutput,
                typeof(global::tryAGI.OpenAI.VideoMetadataCallOutput),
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
        public bool Equals(ItemResource other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.InputMessageResource?>.Default.Equals(Message1, other.Message1) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.OutputMessage?>.Default.Equals(Message2, other.Message2) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.FileSearchToolCall?>.Default.Equals(FileSearchCall, other.FileSearchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ComputerToolCall?>.Default.Equals(ComputerCall, other.ComputerCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ComputerToolCallOutputResource?>.Default.Equals(ComputerToolCallOutput, other.ComputerToolCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.WebSearchToolCall?>.Default.Equals(WebSearchCall, other.WebSearchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.FunctionToolCallResource?>.Default.Equals(FunctionToolCall, other.FunctionToolCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.FunctionToolCallOutputResource?>.Default.Equals(FunctionToolCallOutput, other.FunctionToolCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ToolSearchCall?>.Default.Equals(ToolSearchCall, other.ToolSearchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ToolSearchOutput?>.Default.Equals(ToolSearchOutput, other.ToolSearchOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.AdditionalTools?>.Default.Equals(AdditionalTools, other.AdditionalTools) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ResponseConfigurationUpdate?>.Default.Equals(ConfigurationUpdate, other.ConfigurationUpdate) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ReasoningItem?>.Default.Equals(Reasoning, other.Reasoning) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ReasoningDeadline?>.Default.Equals(ReasoningDeadline, other.ReasoningDeadline) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.CurrentTimeReminder?>.Default.Equals(CurrentTimeReminder, other.CurrentTimeReminder) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ClockCall?>.Default.Equals(ClockCall, other.ClockCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ClockCallOutput?>.Default.Equals(ClockCallOutput, other.ClockCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.Program?>.Default.Equals(Program, other.Program) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ProgramOutput?>.Default.Equals(ProgramOutput, other.ProgramOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.CompactionBody?>.Default.Equals(Compaction, other.Compaction) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ImageGenToolCall?>.Default.Equals(ImageGenerationCall, other.ImageGenerationCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.CodeInterpreterToolCall?>.Default.Equals(CodeInterpreterCall, other.CodeInterpreterCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.FunctionShellCall?>.Default.Equals(ShellCall, other.ShellCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.FunctionShellCallOutput?>.Default.Equals(ShellCallOutput, other.ShellCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ApplyPatchToolCall?>.Default.Equals(ApplyPatchCall, other.ApplyPatchCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ApplyPatchToolCallOutput?>.Default.Equals(ApplyPatchCallOutput, other.ApplyPatchCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.MCPListTools?>.Default.Equals(McpListTools, other.McpListTools) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.MCPApprovalRequest?>.Default.Equals(McpApprovalRequest, other.McpApprovalRequest) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.MCPApprovalResponseResource?>.Default.Equals(McpApprovalResponse, other.McpApprovalResponse) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.MCPToolCall?>.Default.Equals(McpCall, other.McpCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.CustomToolCallResource?>.Default.Equals(ResponseCustomToolCallItem, other.ResponseCustomToolCallItem) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.CustomToolCallOutputResource?>.Default.Equals(ResponseCustomToolCallOutputItem, other.ResponseCustomToolCallOutputItem) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.VideoMetadataCall?>.Default.Equals(VideoMetadataCall, other.VideoMetadataCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.VideoReadCall?>.Default.Equals(VideoReadCall, other.VideoReadCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.VideoMetadataCallOutput?>.Default.Equals(VideoMetadataCallOutput, other.VideoMetadataCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.VideoReadCallOutput?>.Default.Equals(VideoReadCallOutput, other.VideoReadCallOutput)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ItemResource obj1, ItemResource obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ItemResource>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ItemResource obj1, ItemResource obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ItemResource o && Equals(o);
        }
    }
}
