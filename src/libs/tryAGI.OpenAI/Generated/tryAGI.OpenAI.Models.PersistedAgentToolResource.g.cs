#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A credential-free tool available to a reusable agent.
    /// </summary>
    public readonly partial struct PersistedAgentToolResource : global::System.IEquatable<PersistedAgentToolResource>
    {
        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PersistedAgentToolResourceDiscriminatorType? Type { get; }

        /// <summary>
        /// A function defined by the application.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.PersistedAgentToolResourceFunction? Function { get; init; }
#else
        public global::tryAGI.OpenAI.PersistedAgentToolResourceFunction? Function { get; }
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
            out global::tryAGI.OpenAI.PersistedAgentToolResourceFunction? value)
        {
            value = Function;
            return IsFunction;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PersistedAgentToolResourceFunction PickFunction() => Function is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Function' but the value was {ToString()}.");

        /// <summary>
        /// Discovers deferred function tools and loads them into the model context.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.PersistedAgentToolResourceToolSearch? ToolSearch { get; init; }
#else
        public global::tryAGI.OpenAI.PersistedAgentToolResourceToolSearch? ToolSearch { get; }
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
            out global::tryAGI.OpenAI.PersistedAgentToolResourceToolSearch? value)
        {
            value = ToolSearch;
            return IsToolSearch;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PersistedAgentToolResourceToolSearch PickToolSearch() => ToolSearch is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolSearch' but the value was {ToString()}.");

        /// <summary>
        /// Enables calling tools from model-generated code.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.PersistedAgentToolResourceProgrammaticToolCalling? ProgrammaticToolCalling { get; init; }
#else
        public global::tryAGI.OpenAI.PersistedAgentToolResourceProgrammaticToolCalling? ProgrammaticToolCalling { get; }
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
            out global::tryAGI.OpenAI.PersistedAgentToolResourceProgrammaticToolCalling? value)
        {
            value = ProgrammaticToolCalling;
            return IsProgrammaticToolCalling;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PersistedAgentToolResourceProgrammaticToolCalling PickProgrammaticToolCalling() => ProgrammaticToolCalling is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ProgrammaticToolCalling' but the value was {ToString()}.");

        /// <summary>
        /// Tools provided by a remote MCP server without stored credentials.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.PersistedAgentToolResourceMcp? Mcp { get; init; }
#else
        public global::tryAGI.OpenAI.PersistedAgentToolResourceMcp? Mcp { get; }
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
            out global::tryAGI.OpenAI.PersistedAgentToolResourceMcp? value)
        {
            value = Mcp;
            return IsMcp;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PersistedAgentToolResourceMcp PickMcp() => Mcp is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Mcp' but the value was {ToString()}.");

        /// <summary>
        /// Web search.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.PersistedAgentToolResourceWebSearch? WebSearch { get; init; }
#else
        public global::tryAGI.OpenAI.PersistedAgentToolResourceWebSearch? WebSearch { get; }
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
            out global::tryAGI.OpenAI.PersistedAgentToolResourceWebSearch? value)
        {
            value = WebSearch;
            return IsWebSearch;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PersistedAgentToolResourceWebSearch PickWebSearch() => WebSearch is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebSearch' but the value was {ToString()}.");

        /// <summary>
        /// Browser use in an OpenAI-hosted session.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.PersistedAgentToolResourceComputerUse? ComputerUse { get; init; }
#else
        public global::tryAGI.OpenAI.PersistedAgentToolResourceComputerUse? ComputerUse { get; }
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
            out global::tryAGI.OpenAI.PersistedAgentToolResourceComputerUse? value)
        {
            value = ComputerUse;
            return IsComputerUse;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PersistedAgentToolResourceComputerUse PickComputerUse() => ComputerUse is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ComputerUse' but the value was {ToString()}.");

        /// <summary>
        /// Lets the agent manage its own scheduled wakeups.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.PersistedAgentToolResourceAutomations? Automations { get; init; }
#else
        public global::tryAGI.OpenAI.PersistedAgentToolResourceAutomations? Automations { get; }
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
            out global::tryAGI.OpenAI.PersistedAgentToolResourceAutomations? value)
        {
            value = Automations;
            return IsAutomations;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PersistedAgentToolResourceAutomations PickAutomations() => Automations is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Automations' but the value was {ToString()}.");

        /// <summary>
        /// Enables notes in a project-owned memory store.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.PersistedAgentToolResourceMemory? Memory { get; init; }
#else
        public global::tryAGI.OpenAI.PersistedAgentToolResourceMemory? Memory { get; }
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
            out global::tryAGI.OpenAI.PersistedAgentToolResourceMemory? value)
        {
            value = Memory;
            return IsMemory;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PersistedAgentToolResourceMemory PickMemory() => Memory is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Memory' but the value was {ToString()}.");

        /// <summary>
        /// Search, list, and read indexed session history.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.PersistedAgentToolResourceHistory? History { get; init; }
#else
        public global::tryAGI.OpenAI.PersistedAgentToolResourceHistory? History { get; }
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
            out global::tryAGI.OpenAI.PersistedAgentToolResourceHistory? value)
        {
            value = History;
            return IsHistory;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PersistedAgentToolResourceHistory PickHistory() => History is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'History' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator PersistedAgentToolResource(global::tryAGI.OpenAI.PersistedAgentToolResourceFunction value) => new PersistedAgentToolResource((global::tryAGI.OpenAI.PersistedAgentToolResourceFunction?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.PersistedAgentToolResourceFunction?(PersistedAgentToolResource @this) => @this.Function;

        /// <summary>
        ///
        /// </summary>
        public PersistedAgentToolResource(global::tryAGI.OpenAI.PersistedAgentToolResourceFunction? value)
        {
            Function = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PersistedAgentToolResource FromFunction(global::tryAGI.OpenAI.PersistedAgentToolResourceFunction? value) => new PersistedAgentToolResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PersistedAgentToolResource(global::tryAGI.OpenAI.PersistedAgentToolResourceToolSearch value) => new PersistedAgentToolResource((global::tryAGI.OpenAI.PersistedAgentToolResourceToolSearch?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.PersistedAgentToolResourceToolSearch?(PersistedAgentToolResource @this) => @this.ToolSearch;

        /// <summary>
        ///
        /// </summary>
        public PersistedAgentToolResource(global::tryAGI.OpenAI.PersistedAgentToolResourceToolSearch? value)
        {
            ToolSearch = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PersistedAgentToolResource FromToolSearch(global::tryAGI.OpenAI.PersistedAgentToolResourceToolSearch? value) => new PersistedAgentToolResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PersistedAgentToolResource(global::tryAGI.OpenAI.PersistedAgentToolResourceProgrammaticToolCalling value) => new PersistedAgentToolResource((global::tryAGI.OpenAI.PersistedAgentToolResourceProgrammaticToolCalling?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.PersistedAgentToolResourceProgrammaticToolCalling?(PersistedAgentToolResource @this) => @this.ProgrammaticToolCalling;

        /// <summary>
        ///
        /// </summary>
        public PersistedAgentToolResource(global::tryAGI.OpenAI.PersistedAgentToolResourceProgrammaticToolCalling? value)
        {
            ProgrammaticToolCalling = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PersistedAgentToolResource FromProgrammaticToolCalling(global::tryAGI.OpenAI.PersistedAgentToolResourceProgrammaticToolCalling? value) => new PersistedAgentToolResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PersistedAgentToolResource(global::tryAGI.OpenAI.PersistedAgentToolResourceMcp value) => new PersistedAgentToolResource((global::tryAGI.OpenAI.PersistedAgentToolResourceMcp?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.PersistedAgentToolResourceMcp?(PersistedAgentToolResource @this) => @this.Mcp;

        /// <summary>
        ///
        /// </summary>
        public PersistedAgentToolResource(global::tryAGI.OpenAI.PersistedAgentToolResourceMcp? value)
        {
            Mcp = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PersistedAgentToolResource FromMcp(global::tryAGI.OpenAI.PersistedAgentToolResourceMcp? value) => new PersistedAgentToolResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PersistedAgentToolResource(global::tryAGI.OpenAI.PersistedAgentToolResourceWebSearch value) => new PersistedAgentToolResource((global::tryAGI.OpenAI.PersistedAgentToolResourceWebSearch?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.PersistedAgentToolResourceWebSearch?(PersistedAgentToolResource @this) => @this.WebSearch;

        /// <summary>
        ///
        /// </summary>
        public PersistedAgentToolResource(global::tryAGI.OpenAI.PersistedAgentToolResourceWebSearch? value)
        {
            WebSearch = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PersistedAgentToolResource FromWebSearch(global::tryAGI.OpenAI.PersistedAgentToolResourceWebSearch? value) => new PersistedAgentToolResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PersistedAgentToolResource(global::tryAGI.OpenAI.PersistedAgentToolResourceComputerUse value) => new PersistedAgentToolResource((global::tryAGI.OpenAI.PersistedAgentToolResourceComputerUse?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.PersistedAgentToolResourceComputerUse?(PersistedAgentToolResource @this) => @this.ComputerUse;

        /// <summary>
        ///
        /// </summary>
        public PersistedAgentToolResource(global::tryAGI.OpenAI.PersistedAgentToolResourceComputerUse? value)
        {
            ComputerUse = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PersistedAgentToolResource FromComputerUse(global::tryAGI.OpenAI.PersistedAgentToolResourceComputerUse? value) => new PersistedAgentToolResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PersistedAgentToolResource(global::tryAGI.OpenAI.PersistedAgentToolResourceAutomations value) => new PersistedAgentToolResource((global::tryAGI.OpenAI.PersistedAgentToolResourceAutomations?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.PersistedAgentToolResourceAutomations?(PersistedAgentToolResource @this) => @this.Automations;

        /// <summary>
        ///
        /// </summary>
        public PersistedAgentToolResource(global::tryAGI.OpenAI.PersistedAgentToolResourceAutomations? value)
        {
            Automations = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PersistedAgentToolResource FromAutomations(global::tryAGI.OpenAI.PersistedAgentToolResourceAutomations? value) => new PersistedAgentToolResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PersistedAgentToolResource(global::tryAGI.OpenAI.PersistedAgentToolResourceMemory value) => new PersistedAgentToolResource((global::tryAGI.OpenAI.PersistedAgentToolResourceMemory?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.PersistedAgentToolResourceMemory?(PersistedAgentToolResource @this) => @this.Memory;

        /// <summary>
        ///
        /// </summary>
        public PersistedAgentToolResource(global::tryAGI.OpenAI.PersistedAgentToolResourceMemory? value)
        {
            Memory = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PersistedAgentToolResource FromMemory(global::tryAGI.OpenAI.PersistedAgentToolResourceMemory? value) => new PersistedAgentToolResource(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PersistedAgentToolResource(global::tryAGI.OpenAI.PersistedAgentToolResourceHistory value) => new PersistedAgentToolResource((global::tryAGI.OpenAI.PersistedAgentToolResourceHistory?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.PersistedAgentToolResourceHistory?(PersistedAgentToolResource @this) => @this.History;

        /// <summary>
        ///
        /// </summary>
        public PersistedAgentToolResource(global::tryAGI.OpenAI.PersistedAgentToolResourceHistory? value)
        {
            History = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PersistedAgentToolResource FromHistory(global::tryAGI.OpenAI.PersistedAgentToolResourceHistory? value) => new PersistedAgentToolResource(value);

        /// <summary>
        ///
        /// </summary>
        public PersistedAgentToolResource(
            global::tryAGI.OpenAI.PersistedAgentToolResourceDiscriminatorType? type,
            global::tryAGI.OpenAI.PersistedAgentToolResourceFunction? function,
            global::tryAGI.OpenAI.PersistedAgentToolResourceToolSearch? toolSearch,
            global::tryAGI.OpenAI.PersistedAgentToolResourceProgrammaticToolCalling? programmaticToolCalling,
            global::tryAGI.OpenAI.PersistedAgentToolResourceMcp? mcp,
            global::tryAGI.OpenAI.PersistedAgentToolResourceWebSearch? webSearch,
            global::tryAGI.OpenAI.PersistedAgentToolResourceComputerUse? computerUse,
            global::tryAGI.OpenAI.PersistedAgentToolResourceAutomations? automations,
            global::tryAGI.OpenAI.PersistedAgentToolResourceMemory? memory,
            global::tryAGI.OpenAI.PersistedAgentToolResourceHistory? history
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
            global::System.Func<global::tryAGI.OpenAI.PersistedAgentToolResourceFunction, TResult>? function = null,
            global::System.Func<global::tryAGI.OpenAI.PersistedAgentToolResourceToolSearch, TResult>? toolSearch = null,
            global::System.Func<global::tryAGI.OpenAI.PersistedAgentToolResourceProgrammaticToolCalling, TResult>? programmaticToolCalling = null,
            global::System.Func<global::tryAGI.OpenAI.PersistedAgentToolResourceMcp, TResult>? mcp = null,
            global::System.Func<global::tryAGI.OpenAI.PersistedAgentToolResourceWebSearch, TResult>? webSearch = null,
            global::System.Func<global::tryAGI.OpenAI.PersistedAgentToolResourceComputerUse, TResult>? computerUse = null,
            global::System.Func<global::tryAGI.OpenAI.PersistedAgentToolResourceAutomations, TResult>? automations = null,
            global::System.Func<global::tryAGI.OpenAI.PersistedAgentToolResourceMemory, TResult>? memory = null,
            global::System.Func<global::tryAGI.OpenAI.PersistedAgentToolResourceHistory, TResult>? history = null,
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
            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolResourceFunction>? function = null,

            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolResourceToolSearch>? toolSearch = null,

            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolResourceProgrammaticToolCalling>? programmaticToolCalling = null,

            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolResourceMcp>? mcp = null,

            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolResourceWebSearch>? webSearch = null,

            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolResourceComputerUse>? computerUse = null,

            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolResourceAutomations>? automations = null,

            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolResourceMemory>? memory = null,

            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolResourceHistory>? history = null,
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
            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolResourceFunction>? function = null,
            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolResourceToolSearch>? toolSearch = null,
            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolResourceProgrammaticToolCalling>? programmaticToolCalling = null,
            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolResourceMcp>? mcp = null,
            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolResourceWebSearch>? webSearch = null,
            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolResourceComputerUse>? computerUse = null,
            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolResourceAutomations>? automations = null,
            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolResourceMemory>? memory = null,
            global::System.Action<global::tryAGI.OpenAI.PersistedAgentToolResourceHistory>? history = null,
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
                typeof(global::tryAGI.OpenAI.PersistedAgentToolResourceFunction),
                ToolSearch,
                typeof(global::tryAGI.OpenAI.PersistedAgentToolResourceToolSearch),
                ProgrammaticToolCalling,
                typeof(global::tryAGI.OpenAI.PersistedAgentToolResourceProgrammaticToolCalling),
                Mcp,
                typeof(global::tryAGI.OpenAI.PersistedAgentToolResourceMcp),
                WebSearch,
                typeof(global::tryAGI.OpenAI.PersistedAgentToolResourceWebSearch),
                ComputerUse,
                typeof(global::tryAGI.OpenAI.PersistedAgentToolResourceComputerUse),
                Automations,
                typeof(global::tryAGI.OpenAI.PersistedAgentToolResourceAutomations),
                Memory,
                typeof(global::tryAGI.OpenAI.PersistedAgentToolResourceMemory),
                History,
                typeof(global::tryAGI.OpenAI.PersistedAgentToolResourceHistory),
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
        public bool Equals(PersistedAgentToolResource other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.PersistedAgentToolResourceFunction?>.Default.Equals(Function, other.Function) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.PersistedAgentToolResourceToolSearch?>.Default.Equals(ToolSearch, other.ToolSearch) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.PersistedAgentToolResourceProgrammaticToolCalling?>.Default.Equals(ProgrammaticToolCalling, other.ProgrammaticToolCalling) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.PersistedAgentToolResourceMcp?>.Default.Equals(Mcp, other.Mcp) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.PersistedAgentToolResourceWebSearch?>.Default.Equals(WebSearch, other.WebSearch) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.PersistedAgentToolResourceComputerUse?>.Default.Equals(ComputerUse, other.ComputerUse) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.PersistedAgentToolResourceAutomations?>.Default.Equals(Automations, other.Automations) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.PersistedAgentToolResourceMemory?>.Default.Equals(Memory, other.Memory) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.PersistedAgentToolResourceHistory?>.Default.Equals(History, other.History)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(PersistedAgentToolResource obj1, PersistedAgentToolResource obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<PersistedAgentToolResource>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(PersistedAgentToolResource obj1, PersistedAgentToolResource obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is PersistedAgentToolResource o && Equals(o);
        }
    }
}
