#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A tool available to the agent.
    /// </summary>
    public readonly partial struct AgentToolConfigParam : global::System.IEquatable<AgentToolConfigParam>
    {
        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.AgentToolConfigParamDiscriminatorType? Type { get; }

        /// <summary>
        /// A function defined by the application.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.AgentToolConfigParamFunction? Function { get; init; }
#else
        public global::tryAGI.OpenAI.AgentToolConfigParamFunction? Function { get; }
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
            out global::tryAGI.OpenAI.AgentToolConfigParamFunction? value)
        {
            value = Function;
            return IsFunction;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.AgentToolConfigParamFunction PickFunction() => Function is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Function' but the value was {ToString()}.");

        /// <summary>
        /// Discovers deferred function tools and loads them into the model context.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.AgentToolConfigParamToolSearch? ToolSearch { get; init; }
#else
        public global::tryAGI.OpenAI.AgentToolConfigParamToolSearch? ToolSearch { get; }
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
            out global::tryAGI.OpenAI.AgentToolConfigParamToolSearch? value)
        {
            value = ToolSearch;
            return IsToolSearch;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.AgentToolConfigParamToolSearch PickToolSearch() => ToolSearch is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolSearch' but the value was {ToString()}.");

        /// <summary>
        /// Enables calling tools from model-generated code.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.AgentToolConfigParamProgrammaticToolCalling? ProgrammaticToolCalling { get; init; }
#else
        public global::tryAGI.OpenAI.AgentToolConfigParamProgrammaticToolCalling? ProgrammaticToolCalling { get; }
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
            out global::tryAGI.OpenAI.AgentToolConfigParamProgrammaticToolCalling? value)
        {
            value = ProgrammaticToolCalling;
            return IsProgrammaticToolCalling;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.AgentToolConfigParamProgrammaticToolCalling PickProgrammaticToolCalling() => ProgrammaticToolCalling is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ProgrammaticToolCalling' but the value was {ToString()}.");

        /// <summary>
        /// Tools provided by a remote MCP server.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.AgentToolConfigParamMcp? Mcp { get; init; }
#else
        public global::tryAGI.OpenAI.AgentToolConfigParamMcp? Mcp { get; }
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
            out global::tryAGI.OpenAI.AgentToolConfigParamMcp? value)
        {
            value = Mcp;
            return IsMcp;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.AgentToolConfigParamMcp PickMcp() => Mcp is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Mcp' but the value was {ToString()}.");

        /// <summary>
        /// Web search.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.AgentToolConfigParamWebSearch? WebSearch { get; init; }
#else
        public global::tryAGI.OpenAI.AgentToolConfigParamWebSearch? WebSearch { get; }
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
            out global::tryAGI.OpenAI.AgentToolConfigParamWebSearch? value)
        {
            value = WebSearch;
            return IsWebSearch;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.AgentToolConfigParamWebSearch PickWebSearch() => WebSearch is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebSearch' but the value was {ToString()}.");

        /// <summary>
        /// Browser use in an OpenAI-hosted session.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.AgentToolConfigParamComputerUse? ComputerUse { get; init; }
#else
        public global::tryAGI.OpenAI.AgentToolConfigParamComputerUse? ComputerUse { get; }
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
            out global::tryAGI.OpenAI.AgentToolConfigParamComputerUse? value)
        {
            value = ComputerUse;
            return IsComputerUse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.AgentToolConfigParamComputerUse PickComputerUse() => ComputerUse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ComputerUse' but the value was {ToString()}.");

        /// <summary>
        /// Lets the agent manage its own scheduled wakeups.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.AgentToolConfigParamAutomations? Automations { get; init; }
#else
        public global::tryAGI.OpenAI.AgentToolConfigParamAutomations? Automations { get; }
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
            out global::tryAGI.OpenAI.AgentToolConfigParamAutomations? value)
        {
            value = Automations;
            return IsAutomations;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.AgentToolConfigParamAutomations PickAutomations() => Automations is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Automations' but the value was {ToString()}.");

        /// <summary>
        /// Enables notes in a project-owned memory store.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.AgentToolConfigParamMemory? Memory { get; init; }
#else
        public global::tryAGI.OpenAI.AgentToolConfigParamMemory? Memory { get; }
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
            out global::tryAGI.OpenAI.AgentToolConfigParamMemory? value)
        {
            value = Memory;
            return IsMemory;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.AgentToolConfigParamMemory PickMemory() => Memory is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Memory' but the value was {ToString()}.");

        /// <summary>
        /// Search, list, and read indexed session history.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.AgentToolConfigParamHistory? History { get; init; }
#else
        public global::tryAGI.OpenAI.AgentToolConfigParamHistory? History { get; }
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
            out global::tryAGI.OpenAI.AgentToolConfigParamHistory? value)
        {
            value = History;
            return IsHistory;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.AgentToolConfigParamHistory PickHistory() => History is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'History' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentToolConfigParam(global::tryAGI.OpenAI.AgentToolConfigParamFunction value) => new AgentToolConfigParam((global::tryAGI.OpenAI.AgentToolConfigParamFunction?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.AgentToolConfigParamFunction?(AgentToolConfigParam @this) => @this.Function;

        /// <summary>
        ///
        /// </summary>
        public AgentToolConfigParam(global::tryAGI.OpenAI.AgentToolConfigParamFunction? value)
        {
            Function = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentToolConfigParam FromFunction(global::tryAGI.OpenAI.AgentToolConfigParamFunction? value) => new AgentToolConfigParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentToolConfigParam(global::tryAGI.OpenAI.AgentToolConfigParamToolSearch value) => new AgentToolConfigParam((global::tryAGI.OpenAI.AgentToolConfigParamToolSearch?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.AgentToolConfigParamToolSearch?(AgentToolConfigParam @this) => @this.ToolSearch;

        /// <summary>
        ///
        /// </summary>
        public AgentToolConfigParam(global::tryAGI.OpenAI.AgentToolConfigParamToolSearch? value)
        {
            ToolSearch = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentToolConfigParam FromToolSearch(global::tryAGI.OpenAI.AgentToolConfigParamToolSearch? value) => new AgentToolConfigParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentToolConfigParam(global::tryAGI.OpenAI.AgentToolConfigParamProgrammaticToolCalling value) => new AgentToolConfigParam((global::tryAGI.OpenAI.AgentToolConfigParamProgrammaticToolCalling?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.AgentToolConfigParamProgrammaticToolCalling?(AgentToolConfigParam @this) => @this.ProgrammaticToolCalling;

        /// <summary>
        ///
        /// </summary>
        public AgentToolConfigParam(global::tryAGI.OpenAI.AgentToolConfigParamProgrammaticToolCalling? value)
        {
            ProgrammaticToolCalling = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentToolConfigParam FromProgrammaticToolCalling(global::tryAGI.OpenAI.AgentToolConfigParamProgrammaticToolCalling? value) => new AgentToolConfigParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentToolConfigParam(global::tryAGI.OpenAI.AgentToolConfigParamMcp value) => new AgentToolConfigParam((global::tryAGI.OpenAI.AgentToolConfigParamMcp?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.AgentToolConfigParamMcp?(AgentToolConfigParam @this) => @this.Mcp;

        /// <summary>
        ///
        /// </summary>
        public AgentToolConfigParam(global::tryAGI.OpenAI.AgentToolConfigParamMcp? value)
        {
            Mcp = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentToolConfigParam FromMcp(global::tryAGI.OpenAI.AgentToolConfigParamMcp? value) => new AgentToolConfigParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentToolConfigParam(global::tryAGI.OpenAI.AgentToolConfigParamWebSearch value) => new AgentToolConfigParam((global::tryAGI.OpenAI.AgentToolConfigParamWebSearch?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.AgentToolConfigParamWebSearch?(AgentToolConfigParam @this) => @this.WebSearch;

        /// <summary>
        ///
        /// </summary>
        public AgentToolConfigParam(global::tryAGI.OpenAI.AgentToolConfigParamWebSearch? value)
        {
            WebSearch = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentToolConfigParam FromWebSearch(global::tryAGI.OpenAI.AgentToolConfigParamWebSearch? value) => new AgentToolConfigParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentToolConfigParam(global::tryAGI.OpenAI.AgentToolConfigParamComputerUse value) => new AgentToolConfigParam((global::tryAGI.OpenAI.AgentToolConfigParamComputerUse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.AgentToolConfigParamComputerUse?(AgentToolConfigParam @this) => @this.ComputerUse;

        /// <summary>
        ///
        /// </summary>
        public AgentToolConfigParam(global::tryAGI.OpenAI.AgentToolConfigParamComputerUse? value)
        {
            ComputerUse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentToolConfigParam FromComputerUse(global::tryAGI.OpenAI.AgentToolConfigParamComputerUse? value) => new AgentToolConfigParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentToolConfigParam(global::tryAGI.OpenAI.AgentToolConfigParamAutomations value) => new AgentToolConfigParam((global::tryAGI.OpenAI.AgentToolConfigParamAutomations?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.AgentToolConfigParamAutomations?(AgentToolConfigParam @this) => @this.Automations;

        /// <summary>
        ///
        /// </summary>
        public AgentToolConfigParam(global::tryAGI.OpenAI.AgentToolConfigParamAutomations? value)
        {
            Automations = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentToolConfigParam FromAutomations(global::tryAGI.OpenAI.AgentToolConfigParamAutomations? value) => new AgentToolConfigParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentToolConfigParam(global::tryAGI.OpenAI.AgentToolConfigParamMemory value) => new AgentToolConfigParam((global::tryAGI.OpenAI.AgentToolConfigParamMemory?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.AgentToolConfigParamMemory?(AgentToolConfigParam @this) => @this.Memory;

        /// <summary>
        ///
        /// </summary>
        public AgentToolConfigParam(global::tryAGI.OpenAI.AgentToolConfigParamMemory? value)
        {
            Memory = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentToolConfigParam FromMemory(global::tryAGI.OpenAI.AgentToolConfigParamMemory? value) => new AgentToolConfigParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AgentToolConfigParam(global::tryAGI.OpenAI.AgentToolConfigParamHistory value) => new AgentToolConfigParam((global::tryAGI.OpenAI.AgentToolConfigParamHistory?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.AgentToolConfigParamHistory?(AgentToolConfigParam @this) => @this.History;

        /// <summary>
        ///
        /// </summary>
        public AgentToolConfigParam(global::tryAGI.OpenAI.AgentToolConfigParamHistory? value)
        {
            History = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AgentToolConfigParam FromHistory(global::tryAGI.OpenAI.AgentToolConfigParamHistory? value) => new AgentToolConfigParam(value);

        /// <summary>
        ///
        /// </summary>
        public AgentToolConfigParam(
            global::tryAGI.OpenAI.AgentToolConfigParamDiscriminatorType? type,
            global::tryAGI.OpenAI.AgentToolConfigParamFunction? function,
            global::tryAGI.OpenAI.AgentToolConfigParamToolSearch? toolSearch,
            global::tryAGI.OpenAI.AgentToolConfigParamProgrammaticToolCalling? programmaticToolCalling,
            global::tryAGI.OpenAI.AgentToolConfigParamMcp? mcp,
            global::tryAGI.OpenAI.AgentToolConfigParamWebSearch? webSearch,
            global::tryAGI.OpenAI.AgentToolConfigParamComputerUse? computerUse,
            global::tryAGI.OpenAI.AgentToolConfigParamAutomations? automations,
            global::tryAGI.OpenAI.AgentToolConfigParamMemory? memory,
            global::tryAGI.OpenAI.AgentToolConfigParamHistory? history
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
            global::System.Func<global::tryAGI.OpenAI.AgentToolConfigParamFunction, TResult>? function = null,
            global::System.Func<global::tryAGI.OpenAI.AgentToolConfigParamToolSearch, TResult>? toolSearch = null,
            global::System.Func<global::tryAGI.OpenAI.AgentToolConfigParamProgrammaticToolCalling, TResult>? programmaticToolCalling = null,
            global::System.Func<global::tryAGI.OpenAI.AgentToolConfigParamMcp, TResult>? mcp = null,
            global::System.Func<global::tryAGI.OpenAI.AgentToolConfigParamWebSearch, TResult>? webSearch = null,
            global::System.Func<global::tryAGI.OpenAI.AgentToolConfigParamComputerUse, TResult>? computerUse = null,
            global::System.Func<global::tryAGI.OpenAI.AgentToolConfigParamAutomations, TResult>? automations = null,
            global::System.Func<global::tryAGI.OpenAI.AgentToolConfigParamMemory, TResult>? memory = null,
            global::System.Func<global::tryAGI.OpenAI.AgentToolConfigParamHistory, TResult>? history = null,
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
            global::System.Action<global::tryAGI.OpenAI.AgentToolConfigParamFunction>? function = null,

            global::System.Action<global::tryAGI.OpenAI.AgentToolConfigParamToolSearch>? toolSearch = null,

            global::System.Action<global::tryAGI.OpenAI.AgentToolConfigParamProgrammaticToolCalling>? programmaticToolCalling = null,

            global::System.Action<global::tryAGI.OpenAI.AgentToolConfigParamMcp>? mcp = null,

            global::System.Action<global::tryAGI.OpenAI.AgentToolConfigParamWebSearch>? webSearch = null,

            global::System.Action<global::tryAGI.OpenAI.AgentToolConfigParamComputerUse>? computerUse = null,

            global::System.Action<global::tryAGI.OpenAI.AgentToolConfigParamAutomations>? automations = null,

            global::System.Action<global::tryAGI.OpenAI.AgentToolConfigParamMemory>? memory = null,

            global::System.Action<global::tryAGI.OpenAI.AgentToolConfigParamHistory>? history = null,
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
            global::System.Action<global::tryAGI.OpenAI.AgentToolConfigParamFunction>? function = null,
            global::System.Action<global::tryAGI.OpenAI.AgentToolConfigParamToolSearch>? toolSearch = null,
            global::System.Action<global::tryAGI.OpenAI.AgentToolConfigParamProgrammaticToolCalling>? programmaticToolCalling = null,
            global::System.Action<global::tryAGI.OpenAI.AgentToolConfigParamMcp>? mcp = null,
            global::System.Action<global::tryAGI.OpenAI.AgentToolConfigParamWebSearch>? webSearch = null,
            global::System.Action<global::tryAGI.OpenAI.AgentToolConfigParamComputerUse>? computerUse = null,
            global::System.Action<global::tryAGI.OpenAI.AgentToolConfigParamAutomations>? automations = null,
            global::System.Action<global::tryAGI.OpenAI.AgentToolConfigParamMemory>? memory = null,
            global::System.Action<global::tryAGI.OpenAI.AgentToolConfigParamHistory>? history = null,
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
                typeof(global::tryAGI.OpenAI.AgentToolConfigParamFunction),
                ToolSearch,
                typeof(global::tryAGI.OpenAI.AgentToolConfigParamToolSearch),
                ProgrammaticToolCalling,
                typeof(global::tryAGI.OpenAI.AgentToolConfigParamProgrammaticToolCalling),
                Mcp,
                typeof(global::tryAGI.OpenAI.AgentToolConfigParamMcp),
                WebSearch,
                typeof(global::tryAGI.OpenAI.AgentToolConfigParamWebSearch),
                ComputerUse,
                typeof(global::tryAGI.OpenAI.AgentToolConfigParamComputerUse),
                Automations,
                typeof(global::tryAGI.OpenAI.AgentToolConfigParamAutomations),
                Memory,
                typeof(global::tryAGI.OpenAI.AgentToolConfigParamMemory),
                History,
                typeof(global::tryAGI.OpenAI.AgentToolConfigParamHistory),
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
        public bool Equals(AgentToolConfigParam other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.AgentToolConfigParamFunction?>.Default.Equals(Function, other.Function) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.AgentToolConfigParamToolSearch?>.Default.Equals(ToolSearch, other.ToolSearch) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.AgentToolConfigParamProgrammaticToolCalling?>.Default.Equals(ProgrammaticToolCalling, other.ProgrammaticToolCalling) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.AgentToolConfigParamMcp?>.Default.Equals(Mcp, other.Mcp) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.AgentToolConfigParamWebSearch?>.Default.Equals(WebSearch, other.WebSearch) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.AgentToolConfigParamComputerUse?>.Default.Equals(ComputerUse, other.ComputerUse) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.AgentToolConfigParamAutomations?>.Default.Equals(Automations, other.Automations) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.AgentToolConfigParamMemory?>.Default.Equals(Memory, other.Memory) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.AgentToolConfigParamHistory?>.Default.Equals(History, other.History)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AgentToolConfigParam obj1, AgentToolConfigParam obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AgentToolConfigParam>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AgentToolConfigParam obj1, AgentToolConfigParam obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AgentToolConfigParam o && Equals(o);
        }
    }
}
