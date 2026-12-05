#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A tool that can be stored on a reusable agent without session credentials.
    /// </summary>
    public readonly partial struct PersistedAgentToolConfigParam : global::System.IEquatable<PersistedAgentToolConfigParam>
    {
        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamDiscriminatorType? Type { get; }

        /// <summary>
        /// A function defined by the application.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamFunction? Function { get; init; }
#else
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamFunction? Function { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Function))]
#endif
        public bool IsFunction => Function != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFunction(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.PersistedAgentToolConfigParamFunction? value)
        {
            value = Function;
            return IsFunction;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamFunction PickFunction() => Function is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Function' but the value was {ToString()}.");

        /// <summary>
        /// Discovers deferred function tools and loads them into the model context.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamToolSearch? ToolSearch { get; init; }
#else
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamToolSearch? ToolSearch { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ToolSearch))]
#endif
        public bool IsToolSearch => ToolSearch != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickToolSearch(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.PersistedAgentToolConfigParamToolSearch? value)
        {
            value = ToolSearch;
            return IsToolSearch;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamToolSearch PickToolSearch() => ToolSearch is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolSearch' but the value was {ToString()}.");

        /// <summary>
        /// Enables calling tools from model-generated code.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamProgrammaticToolCalling? ProgrammaticToolCalling { get; init; }
#else
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamProgrammaticToolCalling? ProgrammaticToolCalling { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ProgrammaticToolCalling))]
#endif
        public bool IsProgrammaticToolCalling => ProgrammaticToolCalling != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickProgrammaticToolCalling(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.PersistedAgentToolConfigParamProgrammaticToolCalling? value)
        {
            value = ProgrammaticToolCalling;
            return IsProgrammaticToolCalling;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamProgrammaticToolCalling PickProgrammaticToolCalling() => ProgrammaticToolCalling is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ProgrammaticToolCalling' but the value was {ToString()}.");

        /// <summary>
        /// Tools provided by a remote MCP server without stored credentials.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamMcp? Mcp { get; init; }
#else
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamMcp? Mcp { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Mcp))]
#endif
        public bool IsMcp => Mcp != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMcp(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.PersistedAgentToolConfigParamMcp? value)
        {
            value = Mcp;
            return IsMcp;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamMcp PickMcp() => Mcp is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Mcp' but the value was {ToString()}.");

        /// <summary>
        /// Web search.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamWebSearch? WebSearch { get; init; }
#else
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamWebSearch? WebSearch { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WebSearch))]
#endif
        public bool IsWebSearch => WebSearch != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebSearch(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.PersistedAgentToolConfigParamWebSearch? value)
        {
            value = WebSearch;
            return IsWebSearch;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamWebSearch PickWebSearch() => WebSearch is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebSearch' but the value was {ToString()}.");

        /// <summary>
        /// Browser use in an OpenAI-hosted session.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamComputerUse? ComputerUse { get; init; }
#else
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamComputerUse? ComputerUse { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ComputerUse))]
#endif
        public bool IsComputerUse => ComputerUse != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickComputerUse(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.PersistedAgentToolConfigParamComputerUse? value)
        {
            value = ComputerUse;
            return IsComputerUse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamComputerUse PickComputerUse() => ComputerUse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ComputerUse' but the value was {ToString()}.");

        /// <summary>
        /// Lets the agent manage its own scheduled wakeups.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamAutomations? Automations { get; init; }
#else
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamAutomations? Automations { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Automations))]
#endif
        public bool IsAutomations => Automations != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAutomations(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.PersistedAgentToolConfigParamAutomations? value)
        {
            value = Automations;
            return IsAutomations;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamAutomations PickAutomations() => Automations is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Automations' but the value was {ToString()}.");

        /// <summary>
        /// Enables notes in a project-owned memory store.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamMemory? Memory { get; init; }
#else
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamMemory? Memory { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Memory))]
#endif
        public bool IsMemory => Memory != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMemory(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.PersistedAgentToolConfigParamMemory? value)
        {
            value = Memory;
            return IsMemory;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamMemory PickMemory() => Memory is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Memory' but the value was {ToString()}.");

        /// <summary>
        /// Search, list, and read indexed session history.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamHistory? History { get; init; }
#else
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamHistory? History { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(History))]
#endif
        public bool IsHistory => History != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickHistory(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.PersistedAgentToolConfigParamHistory? value)
        {
            value = History;
            return IsHistory;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamHistory PickHistory() => History is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'History' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator PersistedAgentToolConfigParam(global::tryAGI.OpenAI.PersistedAgentToolConfigParamFunction value) => new PersistedAgentToolConfigParam((global::tryAGI.OpenAI.PersistedAgentToolConfigParamFunction?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.PersistedAgentToolConfigParamFunction?(PersistedAgentToolConfigParam @this) => @this.Function;

        /// <summary>
        ///
        /// </summary>
        public PersistedAgentToolConfigParam(global::tryAGI.OpenAI.PersistedAgentToolConfigParamFunction? value)
        {
            Function = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PersistedAgentToolConfigParam FromFunction(global::tryAGI.OpenAI.PersistedAgentToolConfigParamFunction? value) => new PersistedAgentToolConfigParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PersistedAgentToolConfigParam(global::tryAGI.OpenAI.PersistedAgentToolConfigParamToolSearch value) => new PersistedAgentToolConfigParam((global::tryAGI.OpenAI.PersistedAgentToolConfigParamToolSearch?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.PersistedAgentToolConfigParamToolSearch?(PersistedAgentToolConfigParam @this) => @this.ToolSearch;

        /// <summary>
        ///
        /// </summary>
        public PersistedAgentToolConfigParam(global::tryAGI.OpenAI.PersistedAgentToolConfigParamToolSearch? value)
        {
            ToolSearch = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PersistedAgentToolConfigParam FromToolSearch(global::tryAGI.OpenAI.PersistedAgentToolConfigParamToolSearch? value) => new PersistedAgentToolConfigParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PersistedAgentToolConfigParam(global::tryAGI.OpenAI.PersistedAgentToolConfigParamProgrammaticToolCalling value) => new PersistedAgentToolConfigParam((global::tryAGI.OpenAI.PersistedAgentToolConfigParamProgrammaticToolCalling?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.PersistedAgentToolConfigParamProgrammaticToolCalling?(PersistedAgentToolConfigParam @this) => @this.ProgrammaticToolCalling;

        /// <summary>
        ///
        /// </summary>
        public PersistedAgentToolConfigParam(global::tryAGI.OpenAI.PersistedAgentToolConfigParamProgrammaticToolCalling? value)
        {
            ProgrammaticToolCalling = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PersistedAgentToolConfigParam FromProgrammaticToolCalling(global::tryAGI.OpenAI.PersistedAgentToolConfigParamProgrammaticToolCalling? value) => new PersistedAgentToolConfigParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PersistedAgentToolConfigParam(global::tryAGI.OpenAI.PersistedAgentToolConfigParamMcp value) => new PersistedAgentToolConfigParam((global::tryAGI.OpenAI.PersistedAgentToolConfigParamMcp?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.PersistedAgentToolConfigParamMcp?(PersistedAgentToolConfigParam @this) => @this.Mcp;

        /// <summary>
        ///
        /// </summary>
        public PersistedAgentToolConfigParam(global::tryAGI.OpenAI.PersistedAgentToolConfigParamMcp? value)
        {
            Mcp = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PersistedAgentToolConfigParam FromMcp(global::tryAGI.OpenAI.PersistedAgentToolConfigParamMcp? value) => new PersistedAgentToolConfigParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PersistedAgentToolConfigParam(global::tryAGI.OpenAI.PersistedAgentToolConfigParamWebSearch value) => new PersistedAgentToolConfigParam((global::tryAGI.OpenAI.PersistedAgentToolConfigParamWebSearch?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.PersistedAgentToolConfigParamWebSearch?(PersistedAgentToolConfigParam @this) => @this.WebSearch;

        /// <summary>
        ///
        /// </summary>
        public PersistedAgentToolConfigParam(global::tryAGI.OpenAI.PersistedAgentToolConfigParamWebSearch? value)
        {
            WebSearch = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PersistedAgentToolConfigParam FromWebSearch(global::tryAGI.OpenAI.PersistedAgentToolConfigParamWebSearch? value) => new PersistedAgentToolConfigParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PersistedAgentToolConfigParam(global::tryAGI.OpenAI.PersistedAgentToolConfigParamComputerUse value) => new PersistedAgentToolConfigParam((global::tryAGI.OpenAI.PersistedAgentToolConfigParamComputerUse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.PersistedAgentToolConfigParamComputerUse?(PersistedAgentToolConfigParam @this) => @this.ComputerUse;

        /// <summary>
        ///
        /// </summary>
        public PersistedAgentToolConfigParam(global::tryAGI.OpenAI.PersistedAgentToolConfigParamComputerUse? value)
        {
            ComputerUse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PersistedAgentToolConfigParam FromComputerUse(global::tryAGI.OpenAI.PersistedAgentToolConfigParamComputerUse? value) => new PersistedAgentToolConfigParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PersistedAgentToolConfigParam(global::tryAGI.OpenAI.PersistedAgentToolConfigParamAutomations value) => new PersistedAgentToolConfigParam((global::tryAGI.OpenAI.PersistedAgentToolConfigParamAutomations?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.PersistedAgentToolConfigParamAutomations?(PersistedAgentToolConfigParam @this) => @this.Automations;

        /// <summary>
        ///
        /// </summary>
        public PersistedAgentToolConfigParam(global::tryAGI.OpenAI.PersistedAgentToolConfigParamAutomations? value)
        {
            Automations = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PersistedAgentToolConfigParam FromAutomations(global::tryAGI.OpenAI.PersistedAgentToolConfigParamAutomations? value) => new PersistedAgentToolConfigParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PersistedAgentToolConfigParam(global::tryAGI.OpenAI.PersistedAgentToolConfigParamMemory value) => new PersistedAgentToolConfigParam((global::tryAGI.OpenAI.PersistedAgentToolConfigParamMemory?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.PersistedAgentToolConfigParamMemory?(PersistedAgentToolConfigParam @this) => @this.Memory;

        /// <summary>
        ///
        /// </summary>
        public PersistedAgentToolConfigParam(global::tryAGI.OpenAI.PersistedAgentToolConfigParamMemory? value)
        {
            Memory = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PersistedAgentToolConfigParam FromMemory(global::tryAGI.OpenAI.PersistedAgentToolConfigParamMemory? value) => new PersistedAgentToolConfigParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PersistedAgentToolConfigParam(global::tryAGI.OpenAI.PersistedAgentToolConfigParamHistory value) => new PersistedAgentToolConfigParam((global::tryAGI.OpenAI.PersistedAgentToolConfigParamHistory?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.PersistedAgentToolConfigParamHistory?(PersistedAgentToolConfigParam @this) => @this.History;

        /// <summary>
        ///
        /// </summary>
        public PersistedAgentToolConfigParam(global::tryAGI.OpenAI.PersistedAgentToolConfigParamHistory? value)
        {
            History = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PersistedAgentToolConfigParam FromHistory(global::tryAGI.OpenAI.PersistedAgentToolConfigParamHistory? value) => new PersistedAgentToolConfigParam(value);

        /// <summary>
        ///
        /// </summary>
        public PersistedAgentToolConfigParam(
            global::tryAGI.OpenAI.PersistedAgentToolConfigParamDiscriminatorType? type,
            global::tryAGI.OpenAI.PersistedAgentToolConfigParamFunction? function,
            global::tryAGI.OpenAI.PersistedAgentToolConfigParamToolSearch? toolSearch,
            global::tryAGI.OpenAI.PersistedAgentToolConfigParamProgrammaticToolCalling? programmaticToolCalling,
            global::tryAGI.OpenAI.PersistedAgentToolConfigParamMcp? mcp,
            global::tryAGI.OpenAI.PersistedAgentToolConfigParamWebSearch? webSearch,
            global::tryAGI.OpenAI.PersistedAgentToolConfigParamComputerUse? computerUse,
            global::tryAGI.OpenAI.PersistedAgentToolConfigParamAutomations? automations,
            global::tryAGI.OpenAI.PersistedAgentToolConfigParamMemory? memory,
            global::tryAGI.OpenAI.PersistedAgentToolConfigParamHistory? history
            )
        {
            Type = type;

            Function = function;
            ToolSearch = toolSearch;
            ProgrammaticToolCalling = programmaticToolCalling;
            Mcp = mcp;
            WebSearch = webSearch;
            ComputerUse = computerUse;
            Automations = automations;
            Memory = memory;
            History = history;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            History as object ??
            Memory as object ??
            Automations as object ??
            ComputerUse as object ??
            WebSearch as object ??
            Mcp as object ??
            ProgrammaticToolCalling as object ??
            ToolSearch as object ??
            Function as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Function?.ToString() ??
            ToolSearch?.ToString() ??
            ProgrammaticToolCalling?.ToString() ??
            Mcp?.ToString() ??
            WebSearch?.ToString() ??
            ComputerUse?.ToString() ??
            Automations?.ToString() ??
            Memory?.ToString() ??
            History?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsFunction && !IsToolSearch && !IsProgrammaticToolCalling && !IsMcp && !IsWebSearch && !IsComputerUse && !IsAutomations && !IsMemory && !IsHistory || !IsFunction && IsToolSearch && !IsProgrammaticToolCalling && !IsMcp && !IsWebSearch && !IsComputerUse && !IsAutomations && !IsMemory && !IsHistory || !IsFunction && !IsToolSearch && IsProgrammaticToolCalling && !IsMcp && !IsWebSearch && !IsComputerUse && !IsAutomations && !IsMemory && !IsHistory || !IsFunction && !IsToolSearch && !IsProgrammaticToolCalling && IsMcp && !IsWebSearch && !IsComputerUse && !IsAutomations && !IsMemory && !IsHistory || !IsFunction && !IsToolSearch && !IsProgrammaticToolCalling && !IsMcp && IsWebSearch && !IsComputerUse && !IsAutomations && !IsMemory && !IsHistory || !IsFunction && !IsToolSearch && !IsProgrammaticToolCalling && !IsMcp && !IsWebSearch && IsComputerUse && !IsAutomations && !IsMemory && !IsHistory || !IsFunction && !IsToolSearch && !IsProgrammaticToolCalling && !IsMcp && !IsWebSearch && !IsComputerUse && IsAutomations && !IsMemory && !IsHistory || !IsFunction && !IsToolSearch && !IsProgrammaticToolCalling && !IsMcp && !IsWebSearch && !IsComputerUse && !IsAutomations && IsMemory && !IsHistory || !IsFunction && !IsToolSearch && !IsProgrammaticToolCalling && !IsMcp && !IsWebSearch && !IsComputerUse && !IsAutomations && !IsMemory && IsHistory;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.PersistedAgentToolConfigParamFunction, TResult>? function = null,
            global::System.Func<global::tryAGI.OpenAI.PersistedAgentToolConfigParamToolSearch, TResult>? toolSearch = null,
            global::System.Func<global::tryAGI.OpenAI.PersistedAgentToolConfigParamProgrammaticToolCalling, TResult>? programmaticToolCalling = null,
            global::System.Func<global::tryAGI.OpenAI.PersistedAgentToolConfigParamMcp, TResult>? mcp = null,
            global::System.Func<global::tryAGI.OpenAI.PersistedAgentToolConfigParamWebSearch, TResult>? webSearch = null,
            global::System.Func<global::tryAGI.OpenAI.PersistedAgentToolConfigParamComputerUse, TResult>? computerUse = null,
            global::System.Func<global::tryAGI.OpenAI.PersistedAgentToolConfigParamAutomations, TResult>? automations = null,
            global::System.Func<global::tryAGI.OpenAI.PersistedAgentToolConfigParamMemory, TResult>? memory = null,
            global::System.Func<global::tryAGI.OpenAI.PersistedAgentToolConfigParamHistory, TResult>? history = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Function is { } __value0 && function != null)
            {
                return function(__value0);
            }
            else if (ToolSearch is { } __value1 && toolSearch != null)
            {
                return toolSearch(__value1);
            }
            else if (ProgrammaticToolCalling is { } __value2 && programmaticToolCalling != null)
            {
                return programmaticToolCalling(__value2);
            }
            else if (Mcp is { } __value3 && mcp != null)
            {
                return mcp(__value3);
            }
            else if (WebSearch is { } __value4 && webSearch != null)
            {
                return webSearch(__value4);
            }
            else if (ComputerUse is { } __value5 && computerUse != null)
            {
                return computerUse(__value5);
            }
            else if (Automations is { } __value6 && automations != null)
            {
                return automations(__value6);
            }
            else if (Memory is { } __value7 && memory != null)
            {
                return memory(__value7);
            }
            else if (History is { } __value8 && history != null)
            {
                return history(__value8);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolConfigParamFunction>? function = null,

            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolConfigParamToolSearch>? toolSearch = null,

            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolConfigParamProgrammaticToolCalling>? programmaticToolCalling = null,

            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolConfigParamMcp>? mcp = null,

            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolConfigParamWebSearch>? webSearch = null,

            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolConfigParamComputerUse>? computerUse = null,

            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolConfigParamAutomations>? automations = null,

            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolConfigParamMemory>? memory = null,

            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolConfigParamHistory>? history = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Function is { } __value0)
            {
                function?.Invoke(__value0);
            }
            else if (ToolSearch is { } __value1)
            {
                toolSearch?.Invoke(__value1);
            }
            else if (ProgrammaticToolCalling is { } __value2)
            {
                programmaticToolCalling?.Invoke(__value2);
            }
            else if (Mcp is { } __value3)
            {
                mcp?.Invoke(__value3);
            }
            else if (WebSearch is { } __value4)
            {
                webSearch?.Invoke(__value4);
            }
            else if (ComputerUse is { } __value5)
            {
                computerUse?.Invoke(__value5);
            }
            else if (Automations is { } __value6)
            {
                automations?.Invoke(__value6);
            }
            else if (Memory is { } __value7)
            {
                memory?.Invoke(__value7);
            }
            else if (History is { } __value8)
            {
                history?.Invoke(__value8);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolConfigParamFunction>? function = null,
            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolConfigParamToolSearch>? toolSearch = null,
            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolConfigParamProgrammaticToolCalling>? programmaticToolCalling = null,
            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolConfigParamMcp>? mcp = null,
            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolConfigParamWebSearch>? webSearch = null,
            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolConfigParamComputerUse>? computerUse = null,
            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolConfigParamAutomations>? automations = null,
            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolConfigParamMemory>? memory = null,
            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolConfigParamHistory>? history = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Function is { } __value0)
            {
                function?.Invoke(__value0);
            }
            else if (ToolSearch is { } __value1)
            {
                toolSearch?.Invoke(__value1);
            }
            else if (ProgrammaticToolCalling is { } __value2)
            {
                programmaticToolCalling?.Invoke(__value2);
            }
            else if (Mcp is { } __value3)
            {
                mcp?.Invoke(__value3);
            }
            else if (WebSearch is { } __value4)
            {
                webSearch?.Invoke(__value4);
            }
            else if (ComputerUse is { } __value5)
            {
                computerUse?.Invoke(__value5);
            }
            else if (Automations is { } __value6)
            {
                automations?.Invoke(__value6);
            }
            else if (Memory is { } __value7)
            {
                memory?.Invoke(__value7);
            }
            else if (History is { } __value8)
            {
                history?.Invoke(__value8);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Function,
                typeof(global::tryAGI.OpenAI.PersistedAgentToolConfigParamFunction),
                ToolSearch,
                typeof(global::tryAGI.OpenAI.PersistedAgentToolConfigParamToolSearch),
                ProgrammaticToolCalling,
                typeof(global::tryAGI.OpenAI.PersistedAgentToolConfigParamProgrammaticToolCalling),
                Mcp,
                typeof(global::tryAGI.OpenAI.PersistedAgentToolConfigParamMcp),
                WebSearch,
                typeof(global::tryAGI.OpenAI.PersistedAgentToolConfigParamWebSearch),
                ComputerUse,
                typeof(global::tryAGI.OpenAI.PersistedAgentToolConfigParamComputerUse),
                Automations,
                typeof(global::tryAGI.OpenAI.PersistedAgentToolConfigParamAutomations),
                Memory,
                typeof(global::tryAGI.OpenAI.PersistedAgentToolConfigParamMemory),
                History,
                typeof(global::tryAGI.OpenAI.PersistedAgentToolConfigParamHistory),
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
        public bool Equals(PersistedAgentToolConfigParam other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.PersistedAgentToolConfigParamFunction?>.Default.Equals(Function, other.Function) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.PersistedAgentToolConfigParamToolSearch?>.Default.Equals(ToolSearch, other.ToolSearch) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.PersistedAgentToolConfigParamProgrammaticToolCalling?>.Default.Equals(ProgrammaticToolCalling, other.ProgrammaticToolCalling) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.PersistedAgentToolConfigParamMcp?>.Default.Equals(Mcp, other.Mcp) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.PersistedAgentToolConfigParamWebSearch?>.Default.Equals(WebSearch, other.WebSearch) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.PersistedAgentToolConfigParamComputerUse?>.Default.Equals(ComputerUse, other.ComputerUse) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.PersistedAgentToolConfigParamAutomations?>.Default.Equals(Automations, other.Automations) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.PersistedAgentToolConfigParamMemory?>.Default.Equals(Memory, other.Memory) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.PersistedAgentToolConfigParamHistory?>.Default.Equals(History, other.History)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(PersistedAgentToolConfigParam obj1, PersistedAgentToolConfigParam obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<PersistedAgentToolConfigParam>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(PersistedAgentToolConfigParam obj1, PersistedAgentToolConfigParam obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is PersistedAgentToolConfigParam o && Equals(o);
        }
    }
}
