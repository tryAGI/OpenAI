#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A tool that can be used to generate a response.
    /// </summary>
    public readonly partial struct BetaResponseContextTool : global::System.IEquatable<BetaResponseContextTool>
    {
        /// <summary>
        /// Defines a function in your own code the model can choose to call. Learn more about [function calling](https://developers.openai.com/api/docs/guides/function-calling).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaFunctionTool? Function { get; init; }
#else
        public global::tryAGI.OpenAI.BetaFunctionTool? Function { get; }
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
            out global::tryAGI.OpenAI.BetaFunctionTool? value)
        {
            value = Function;
            return IsFunction;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaFunctionTool PickFunction() => Function is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Function' but the value was {ToString()}.");

        /// <summary>
        /// A tool that searches for relevant content from uploaded files. Learn more about the [file search tool](https://developers.openai.com/api/docs/guides/tools-file-search).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaFileSearchTool? FileSearch { get; init; }
#else
        public global::tryAGI.OpenAI.BetaFileSearchTool? FileSearch { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FileSearch))]
#endif
        public bool IsFileSearch => FileSearch != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFileSearch(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaFileSearchTool? value)
        {
            value = FileSearch;
            return IsFileSearch;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaFileSearchTool PickFileSearch() => FileSearch is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FileSearch' but the value was {ToString()}.");

        /// <summary>
        /// A tool that controls a virtual computer. Learn more about the [computer tool](https://developers.openai.com/api/docs/guides/tools-computer-use).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaComputerTool? Computer { get; init; }
#else
        public global::tryAGI.OpenAI.BetaComputerTool? Computer { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Computer))]
#endif
        public bool IsComputer => Computer != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickComputer(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaComputerTool? value)
        {
            value = Computer;
            return IsComputer;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaComputerTool PickComputer() => Computer is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Computer' but the value was {ToString()}.");

        /// <summary>
        /// A tool that controls a virtual computer. Learn more about the [computer tool](https://developers.openai.com/api/docs/guides/tools-computer-use).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaComputerUsePreviewTool? ComputerUsePreview { get; init; }
#else
        public global::tryAGI.OpenAI.BetaComputerUsePreviewTool? ComputerUsePreview { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ComputerUsePreview))]
#endif
        public bool IsComputerUsePreview => ComputerUsePreview != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickComputerUsePreview(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaComputerUsePreviewTool? value)
        {
            value = ComputerUsePreview;
            return IsComputerUsePreview;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaComputerUsePreviewTool PickComputerUsePreview() => ComputerUsePreview is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ComputerUsePreview' but the value was {ToString()}.");

        /// <summary>
        /// Search the Internet for sources related to the prompt. Learn more about the<br/>
        /// [web search tool](https://developers.openai.com/api/docs/guides/tools-web-search).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaWebSearchTool? WebSearch { get; init; }
#else
        public global::tryAGI.OpenAI.BetaWebSearchTool? WebSearch { get; }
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
            out global::tryAGI.OpenAI.BetaWebSearchTool? value)
        {
            value = WebSearch;
            return IsWebSearch;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaWebSearchTool PickWebSearch() => WebSearch is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebSearch' but the value was {ToString()}.");

        /// <summary>
        /// Give the model access to additional tools via remote Model Context Protocol<br/>
        /// (MCP) servers. [Learn more about MCP](https://developers.openai.com/api/docs/guides/tools-connectors-mcp).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaMCPTool? Mcp { get; init; }
#else
        public global::tryAGI.OpenAI.BetaMCPTool? Mcp { get; }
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
            out global::tryAGI.OpenAI.BetaMCPTool? value)
        {
            value = Mcp;
            return IsMcp;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaMCPTool PickMcp() => Mcp is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Mcp' but the value was {ToString()}.");

        /// <summary>
        /// A tool that runs Python code to help generate a response to a prompt.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaCodeInterpreterTool? CodeInterpreter { get; init; }
#else
        public global::tryAGI.OpenAI.BetaCodeInterpreterTool? CodeInterpreter { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CodeInterpreter))]
#endif
        public bool IsCodeInterpreter => CodeInterpreter != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCodeInterpreter(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaCodeInterpreterTool? value)
        {
            value = CodeInterpreter;
            return IsCodeInterpreter;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaCodeInterpreterTool PickCodeInterpreter() => CodeInterpreter is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CodeInterpreter' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaClockToolParam? Clock { get; init; }
#else
        public global::tryAGI.OpenAI.BetaClockToolParam? Clock { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Clock))]
#endif
        public bool IsClock => Clock != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickClock(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaClockToolParam? value)
        {
            value = Clock;
            return IsClock;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaClockToolParam PickClock() => Clock is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Clock' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaProgrammaticToolCallingParam? ProgrammaticToolCalling { get; init; }
#else
        public global::tryAGI.OpenAI.BetaProgrammaticToolCallingParam? ProgrammaticToolCalling { get; }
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
            out global::tryAGI.OpenAI.BetaProgrammaticToolCallingParam? value)
        {
            value = ProgrammaticToolCalling;
            return IsProgrammaticToolCalling;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaProgrammaticToolCallingParam PickProgrammaticToolCalling() => ProgrammaticToolCalling is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ProgrammaticToolCalling' but the value was {ToString()}.");

        /// <summary>
        /// A tool that generates images using the GPT image models.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaImageGenTool? ImageGeneration { get; init; }
#else
        public global::tryAGI.OpenAI.BetaImageGenTool? ImageGeneration { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ImageGeneration))]
#endif
        public bool IsImageGeneration => ImageGeneration != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickImageGeneration(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaImageGenTool? value)
        {
            value = ImageGeneration;
            return IsImageGeneration;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaImageGenTool PickImageGeneration() => ImageGeneration is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ImageGeneration' but the value was {ToString()}.");

        /// <summary>
        /// A tool that allows the model to execute shell commands.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaFunctionShellToolParam? Shell { get; init; }
#else
        public global::tryAGI.OpenAI.BetaFunctionShellToolParam? Shell { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Shell))]
#endif
        public bool IsShell => Shell != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickShell(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaFunctionShellToolParam? value)
        {
            value = Shell;
            return IsShell;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaFunctionShellToolParam PickShell() => Shell is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Shell' but the value was {ToString()}.");

        /// <summary>
        /// A custom tool that processes input using a specified format. Learn more about   [custom tools](https://developers.openai.com/api/docs/guides/function-calling#custom-tools)
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaCustomToolParam? Custom { get; init; }
#else
        public global::tryAGI.OpenAI.BetaCustomToolParam? Custom { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Custom))]
#endif
        public bool IsCustom => Custom != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCustom(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaCustomToolParam? value)
        {
            value = Custom;
            return IsCustom;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaCustomToolParam PickCustom() => Custom is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Custom' but the value was {ToString()}.");

        /// <summary>
        /// Groups function/custom tools under a shared namespace.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaNamespaceToolParam? Namespace { get; init; }
#else
        public global::tryAGI.OpenAI.BetaNamespaceToolParam? Namespace { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Namespace))]
#endif
        public bool IsNamespace => Namespace != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickNamespace(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaNamespaceToolParam? value)
        {
            value = Namespace;
            return IsNamespace;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaNamespaceToolParam PickNamespace() => Namespace is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Namespace' but the value was {ToString()}.");

        /// <summary>
        /// Hosted or BYOT tool search configuration for deferred tools.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaToolSearchToolParam? ToolSearch { get; init; }
#else
        public global::tryAGI.OpenAI.BetaToolSearchToolParam? ToolSearch { get; }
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
            out global::tryAGI.OpenAI.BetaToolSearchToolParam? value)
        {
            value = ToolSearch;
            return IsToolSearch;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaToolSearchToolParam PickToolSearch() => ToolSearch is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolSearch' but the value was {ToString()}.");

        /// <summary>
        /// This tool searches the web for relevant results to use in a response. Learn more about the [web search tool](https://developers.openai.com/api/docs/guides/tools-web-search).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaWebSearchPreviewTool? WebSearchPreview { get; init; }
#else
        public global::tryAGI.OpenAI.BetaWebSearchPreviewTool? WebSearchPreview { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WebSearchPreview))]
#endif
        public bool IsWebSearchPreview => WebSearchPreview != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebSearchPreview(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaWebSearchPreviewTool? value)
        {
            value = WebSearchPreview;
            return IsWebSearchPreview;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaWebSearchPreviewTool PickWebSearchPreview() => WebSearchPreview is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebSearchPreview' but the value was {ToString()}.");

        /// <summary>
        /// Allows the assistant to create, delete, or update files using unified diffs.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaApplyPatchToolParam? ApplyPatch { get; init; }
#else
        public global::tryAGI.OpenAI.BetaApplyPatchToolParam? ApplyPatch { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ApplyPatch))]
#endif
        public bool IsApplyPatch => ApplyPatch != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickApplyPatch(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaApplyPatchToolParam? value)
        {
            value = ApplyPatch;
            return IsApplyPatch;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaApplyPatchToolParam PickApplyPatch() => ApplyPatch is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ApplyPatch' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponseContextTool(global::tryAGI.OpenAI.BetaFunctionTool value) => new BetaResponseContextTool((global::tryAGI.OpenAI.BetaFunctionTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaFunctionTool?(BetaResponseContextTool @this) => @this.Function;

        /// <summary>
        ///
        /// </summary>
        public BetaResponseContextTool(global::tryAGI.OpenAI.BetaFunctionTool? value)
        {
            Function = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponseContextTool FromFunction(global::tryAGI.OpenAI.BetaFunctionTool? value) => new BetaResponseContextTool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponseContextTool(global::tryAGI.OpenAI.BetaFileSearchTool value) => new BetaResponseContextTool((global::tryAGI.OpenAI.BetaFileSearchTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaFileSearchTool?(BetaResponseContextTool @this) => @this.FileSearch;

        /// <summary>
        ///
        /// </summary>
        public BetaResponseContextTool(global::tryAGI.OpenAI.BetaFileSearchTool? value)
        {
            FileSearch = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponseContextTool FromFileSearch(global::tryAGI.OpenAI.BetaFileSearchTool? value) => new BetaResponseContextTool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponseContextTool(global::tryAGI.OpenAI.BetaComputerTool value) => new BetaResponseContextTool((global::tryAGI.OpenAI.BetaComputerTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaComputerTool?(BetaResponseContextTool @this) => @this.Computer;

        /// <summary>
        ///
        /// </summary>
        public BetaResponseContextTool(global::tryAGI.OpenAI.BetaComputerTool? value)
        {
            Computer = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponseContextTool FromComputer(global::tryAGI.OpenAI.BetaComputerTool? value) => new BetaResponseContextTool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponseContextTool(global::tryAGI.OpenAI.BetaComputerUsePreviewTool value) => new BetaResponseContextTool((global::tryAGI.OpenAI.BetaComputerUsePreviewTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaComputerUsePreviewTool?(BetaResponseContextTool @this) => @this.ComputerUsePreview;

        /// <summary>
        ///
        /// </summary>
        public BetaResponseContextTool(global::tryAGI.OpenAI.BetaComputerUsePreviewTool? value)
        {
            ComputerUsePreview = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponseContextTool FromComputerUsePreview(global::tryAGI.OpenAI.BetaComputerUsePreviewTool? value) => new BetaResponseContextTool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponseContextTool(global::tryAGI.OpenAI.BetaWebSearchTool value) => new BetaResponseContextTool((global::tryAGI.OpenAI.BetaWebSearchTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaWebSearchTool?(BetaResponseContextTool @this) => @this.WebSearch;

        /// <summary>
        ///
        /// </summary>
        public BetaResponseContextTool(global::tryAGI.OpenAI.BetaWebSearchTool? value)
        {
            WebSearch = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponseContextTool FromWebSearch(global::tryAGI.OpenAI.BetaWebSearchTool? value) => new BetaResponseContextTool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponseContextTool(global::tryAGI.OpenAI.BetaMCPTool value) => new BetaResponseContextTool((global::tryAGI.OpenAI.BetaMCPTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaMCPTool?(BetaResponseContextTool @this) => @this.Mcp;

        /// <summary>
        ///
        /// </summary>
        public BetaResponseContextTool(global::tryAGI.OpenAI.BetaMCPTool? value)
        {
            Mcp = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponseContextTool FromMcp(global::tryAGI.OpenAI.BetaMCPTool? value) => new BetaResponseContextTool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponseContextTool(global::tryAGI.OpenAI.BetaCodeInterpreterTool value) => new BetaResponseContextTool((global::tryAGI.OpenAI.BetaCodeInterpreterTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaCodeInterpreterTool?(BetaResponseContextTool @this) => @this.CodeInterpreter;

        /// <summary>
        ///
        /// </summary>
        public BetaResponseContextTool(global::tryAGI.OpenAI.BetaCodeInterpreterTool? value)
        {
            CodeInterpreter = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponseContextTool FromCodeInterpreter(global::tryAGI.OpenAI.BetaCodeInterpreterTool? value) => new BetaResponseContextTool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponseContextTool(global::tryAGI.OpenAI.BetaClockToolParam value) => new BetaResponseContextTool((global::tryAGI.OpenAI.BetaClockToolParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaClockToolParam?(BetaResponseContextTool @this) => @this.Clock;

        /// <summary>
        ///
        /// </summary>
        public BetaResponseContextTool(global::tryAGI.OpenAI.BetaClockToolParam? value)
        {
            Clock = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponseContextTool FromClock(global::tryAGI.OpenAI.BetaClockToolParam? value) => new BetaResponseContextTool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponseContextTool(global::tryAGI.OpenAI.BetaProgrammaticToolCallingParam value) => new BetaResponseContextTool((global::tryAGI.OpenAI.BetaProgrammaticToolCallingParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaProgrammaticToolCallingParam?(BetaResponseContextTool @this) => @this.ProgrammaticToolCalling;

        /// <summary>
        ///
        /// </summary>
        public BetaResponseContextTool(global::tryAGI.OpenAI.BetaProgrammaticToolCallingParam? value)
        {
            ProgrammaticToolCalling = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponseContextTool FromProgrammaticToolCalling(global::tryAGI.OpenAI.BetaProgrammaticToolCallingParam? value) => new BetaResponseContextTool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponseContextTool(global::tryAGI.OpenAI.BetaImageGenTool value) => new BetaResponseContextTool((global::tryAGI.OpenAI.BetaImageGenTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaImageGenTool?(BetaResponseContextTool @this) => @this.ImageGeneration;

        /// <summary>
        ///
        /// </summary>
        public BetaResponseContextTool(global::tryAGI.OpenAI.BetaImageGenTool? value)
        {
            ImageGeneration = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponseContextTool FromImageGeneration(global::tryAGI.OpenAI.BetaImageGenTool? value) => new BetaResponseContextTool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponseContextTool(global::tryAGI.OpenAI.BetaFunctionShellToolParam value) => new BetaResponseContextTool((global::tryAGI.OpenAI.BetaFunctionShellToolParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaFunctionShellToolParam?(BetaResponseContextTool @this) => @this.Shell;

        /// <summary>
        ///
        /// </summary>
        public BetaResponseContextTool(global::tryAGI.OpenAI.BetaFunctionShellToolParam? value)
        {
            Shell = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponseContextTool FromShell(global::tryAGI.OpenAI.BetaFunctionShellToolParam? value) => new BetaResponseContextTool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponseContextTool(global::tryAGI.OpenAI.BetaCustomToolParam value) => new BetaResponseContextTool((global::tryAGI.OpenAI.BetaCustomToolParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaCustomToolParam?(BetaResponseContextTool @this) => @this.Custom;

        /// <summary>
        ///
        /// </summary>
        public BetaResponseContextTool(global::tryAGI.OpenAI.BetaCustomToolParam? value)
        {
            Custom = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponseContextTool FromCustom(global::tryAGI.OpenAI.BetaCustomToolParam? value) => new BetaResponseContextTool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponseContextTool(global::tryAGI.OpenAI.BetaNamespaceToolParam value) => new BetaResponseContextTool((global::tryAGI.OpenAI.BetaNamespaceToolParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaNamespaceToolParam?(BetaResponseContextTool @this) => @this.Namespace;

        /// <summary>
        ///
        /// </summary>
        public BetaResponseContextTool(global::tryAGI.OpenAI.BetaNamespaceToolParam? value)
        {
            Namespace = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponseContextTool FromNamespace(global::tryAGI.OpenAI.BetaNamespaceToolParam? value) => new BetaResponseContextTool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponseContextTool(global::tryAGI.OpenAI.BetaToolSearchToolParam value) => new BetaResponseContextTool((global::tryAGI.OpenAI.BetaToolSearchToolParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaToolSearchToolParam?(BetaResponseContextTool @this) => @this.ToolSearch;

        /// <summary>
        ///
        /// </summary>
        public BetaResponseContextTool(global::tryAGI.OpenAI.BetaToolSearchToolParam? value)
        {
            ToolSearch = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponseContextTool FromToolSearch(global::tryAGI.OpenAI.BetaToolSearchToolParam? value) => new BetaResponseContextTool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponseContextTool(global::tryAGI.OpenAI.BetaWebSearchPreviewTool value) => new BetaResponseContextTool((global::tryAGI.OpenAI.BetaWebSearchPreviewTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaWebSearchPreviewTool?(BetaResponseContextTool @this) => @this.WebSearchPreview;

        /// <summary>
        ///
        /// </summary>
        public BetaResponseContextTool(global::tryAGI.OpenAI.BetaWebSearchPreviewTool? value)
        {
            WebSearchPreview = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponseContextTool FromWebSearchPreview(global::tryAGI.OpenAI.BetaWebSearchPreviewTool? value) => new BetaResponseContextTool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponseContextTool(global::tryAGI.OpenAI.BetaApplyPatchToolParam value) => new BetaResponseContextTool((global::tryAGI.OpenAI.BetaApplyPatchToolParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaApplyPatchToolParam?(BetaResponseContextTool @this) => @this.ApplyPatch;

        /// <summary>
        ///
        /// </summary>
        public BetaResponseContextTool(global::tryAGI.OpenAI.BetaApplyPatchToolParam? value)
        {
            ApplyPatch = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponseContextTool FromApplyPatch(global::tryAGI.OpenAI.BetaApplyPatchToolParam? value) => new BetaResponseContextTool(value);

        /// <summary>
        ///
        /// </summary>
        public BetaResponseContextTool(
            global::tryAGI.OpenAI.BetaFunctionTool? function,
            global::tryAGI.OpenAI.BetaFileSearchTool? fileSearch,
            global::tryAGI.OpenAI.BetaComputerTool? computer,
            global::tryAGI.OpenAI.BetaComputerUsePreviewTool? computerUsePreview,
            global::tryAGI.OpenAI.BetaWebSearchTool? webSearch,
            global::tryAGI.OpenAI.BetaMCPTool? mcp,
            global::tryAGI.OpenAI.BetaCodeInterpreterTool? codeInterpreter,
            global::tryAGI.OpenAI.BetaClockToolParam? clock,
            global::tryAGI.OpenAI.BetaProgrammaticToolCallingParam? programmaticToolCalling,
            global::tryAGI.OpenAI.BetaImageGenTool? imageGeneration,
            global::tryAGI.OpenAI.BetaFunctionShellToolParam? shell,
            global::tryAGI.OpenAI.BetaCustomToolParam? custom,
            global::tryAGI.OpenAI.BetaNamespaceToolParam? @namespace,
            global::tryAGI.OpenAI.BetaToolSearchToolParam? toolSearch,
            global::tryAGI.OpenAI.BetaWebSearchPreviewTool? webSearchPreview,
            global::tryAGI.OpenAI.BetaApplyPatchToolParam? applyPatch
            )
        {
            Function = function;
            FileSearch = fileSearch;
            Computer = computer;
            ComputerUsePreview = computerUsePreview;
            WebSearch = webSearch;
            Mcp = mcp;
            CodeInterpreter = codeInterpreter;
            Clock = clock;
            ProgrammaticToolCalling = programmaticToolCalling;
            ImageGeneration = imageGeneration;
            Shell = shell;
            Custom = custom;
            Namespace = @namespace;
            ToolSearch = toolSearch;
            WebSearchPreview = webSearchPreview;
            ApplyPatch = applyPatch;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ApplyPatch as object ??
            WebSearchPreview as object ??
            ToolSearch as object ??
            Namespace as object ??
            Custom as object ??
            Shell as object ??
            ImageGeneration as object ??
            ProgrammaticToolCalling as object ??
            Clock as object ??
            CodeInterpreter as object ??
            Mcp as object ??
            WebSearch as object ??
            ComputerUsePreview as object ??
            Computer as object ??
            FileSearch as object ??
            Function as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Function?.ToString() ??
            FileSearch?.ToString() ??
            Computer?.ToString() ??
            ComputerUsePreview?.ToString() ??
            WebSearch?.ToString() ??
            Mcp?.ToString() ??
            CodeInterpreter?.ToString() ??
            Clock?.ToString() ??
            ProgrammaticToolCalling?.ToString() ??
            ImageGeneration?.ToString() ??
            Shell?.ToString() ??
            Custom?.ToString() ??
            Namespace?.ToString() ??
            ToolSearch?.ToString() ??
            WebSearchPreview?.ToString() ??
            ApplyPatch?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch || !IsFunction && IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch || !IsFunction && !IsFileSearch && IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch || !IsFunction && !IsFileSearch && !IsComputer && IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && IsToolSearch && !IsWebSearchPreview && !IsApplyPatch || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && IsWebSearchPreview && !IsApplyPatch || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && IsApplyPatch;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.BetaFunctionTool, TResult>? function = null,
            global::System.Func<global::tryAGI.OpenAI.BetaFileSearchTool, TResult>? fileSearch = null,
            global::System.Func<global::tryAGI.OpenAI.BetaComputerTool, TResult>? computer = null,
            global::System.Func<global::tryAGI.OpenAI.BetaComputerUsePreviewTool, TResult>? computerUsePreview = null,
            global::System.Func<global::tryAGI.OpenAI.BetaWebSearchTool, TResult>? webSearch = null,
            global::System.Func<global::tryAGI.OpenAI.BetaMCPTool, TResult>? mcp = null,
            global::System.Func<global::tryAGI.OpenAI.BetaCodeInterpreterTool, TResult>? codeInterpreter = null,
            global::System.Func<global::tryAGI.OpenAI.BetaClockToolParam, TResult>? clock = null,
            global::System.Func<global::tryAGI.OpenAI.BetaProgrammaticToolCallingParam, TResult>? programmaticToolCalling = null,
            global::System.Func<global::tryAGI.OpenAI.BetaImageGenTool, TResult>? imageGeneration = null,
            global::System.Func<global::tryAGI.OpenAI.BetaFunctionShellToolParam, TResult>? shell = null,
            global::System.Func<global::tryAGI.OpenAI.BetaCustomToolParam, TResult>? custom = null,
            global::System.Func<global::tryAGI.OpenAI.BetaNamespaceToolParam, TResult>? @namespace = null,
            global::System.Func<global::tryAGI.OpenAI.BetaToolSearchToolParam, TResult>? toolSearch = null,
            global::System.Func<global::tryAGI.OpenAI.BetaWebSearchPreviewTool, TResult>? webSearchPreview = null,
            global::System.Func<global::tryAGI.OpenAI.BetaApplyPatchToolParam, TResult>? applyPatch = null,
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
            else if (FileSearch is { } __value1 && fileSearch != null)
            {
                return fileSearch(__value1);
            }
            else if (Computer is { } __value2 && computer != null)
            {
                return computer(__value2);
            }
            else if (ComputerUsePreview is { } __value3 && computerUsePreview != null)
            {
                return computerUsePreview(__value3);
            }
            else if (WebSearch is { } __value4 && webSearch != null)
            {
                return webSearch(__value4);
            }
            else if (Mcp is { } __value5 && mcp != null)
            {
                return mcp(__value5);
            }
            else if (CodeInterpreter is { } __value6 && codeInterpreter != null)
            {
                return codeInterpreter(__value6);
            }
            else if (Clock is { } __value7 && clock != null)
            {
                return clock(__value7);
            }
            else if (ProgrammaticToolCalling is { } __value8 && programmaticToolCalling != null)
            {
                return programmaticToolCalling(__value8);
            }
            else if (ImageGeneration is { } __value9 && imageGeneration != null)
            {
                return imageGeneration(__value9);
            }
            else if (Shell is { } __value10 && shell != null)
            {
                return shell(__value10);
            }
            else if (Custom is { } __value11 && custom != null)
            {
                return custom(__value11);
            }
            else if (Namespace is { } __value12 && @namespace != null)
            {
                return @namespace(__value12);
            }
            else if (ToolSearch is { } __value13 && toolSearch != null)
            {
                return toolSearch(__value13);
            }
            else if (WebSearchPreview is { } __value14 && webSearchPreview != null)
            {
                return webSearchPreview(__value14);
            }
            else if (ApplyPatch is { } __value15 && applyPatch != null)
            {
                return applyPatch(__value15);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.BetaFunctionTool>? function = null,

            global::System.Action<global::tryAGI.OpenAI.BetaFileSearchTool>? fileSearch = null,

            global::System.Action<global::tryAGI.OpenAI.BetaComputerTool>? computer = null,

            global::System.Action<global::tryAGI.OpenAI.BetaComputerUsePreviewTool>? computerUsePreview = null,

            global::System.Action<global::tryAGI.OpenAI.BetaWebSearchTool>? webSearch = null,

            global::System.Action<global::tryAGI.OpenAI.BetaMCPTool>? mcp = null,

            global::System.Action<global::tryAGI.OpenAI.BetaCodeInterpreterTool>? codeInterpreter = null,

            global::System.Action<global::tryAGI.OpenAI.BetaClockToolParam>? clock = null,

            global::System.Action<global::tryAGI.OpenAI.BetaProgrammaticToolCallingParam>? programmaticToolCalling = null,

            global::System.Action<global::tryAGI.OpenAI.BetaImageGenTool>? imageGeneration = null,

            global::System.Action<global::tryAGI.OpenAI.BetaFunctionShellToolParam>? shell = null,

            global::System.Action<global::tryAGI.OpenAI.BetaCustomToolParam>? custom = null,

            global::System.Action<global::tryAGI.OpenAI.BetaNamespaceToolParam>? @namespace = null,

            global::System.Action<global::tryAGI.OpenAI.BetaToolSearchToolParam>? toolSearch = null,

            global::System.Action<global::tryAGI.OpenAI.BetaWebSearchPreviewTool>? webSearchPreview = null,

            global::System.Action<global::tryAGI.OpenAI.BetaApplyPatchToolParam>? applyPatch = null,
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
            else if (FileSearch is { } __value1)
            {
                fileSearch?.Invoke(__value1);
            }
            else if (Computer is { } __value2)
            {
                computer?.Invoke(__value2);
            }
            else if (ComputerUsePreview is { } __value3)
            {
                computerUsePreview?.Invoke(__value3);
            }
            else if (WebSearch is { } __value4)
            {
                webSearch?.Invoke(__value4);
            }
            else if (Mcp is { } __value5)
            {
                mcp?.Invoke(__value5);
            }
            else if (CodeInterpreter is { } __value6)
            {
                codeInterpreter?.Invoke(__value6);
            }
            else if (Clock is { } __value7)
            {
                clock?.Invoke(__value7);
            }
            else if (ProgrammaticToolCalling is { } __value8)
            {
                programmaticToolCalling?.Invoke(__value8);
            }
            else if (ImageGeneration is { } __value9)
            {
                imageGeneration?.Invoke(__value9);
            }
            else if (Shell is { } __value10)
            {
                shell?.Invoke(__value10);
            }
            else if (Custom is { } __value11)
            {
                custom?.Invoke(__value11);
            }
            else if (Namespace is { } __value12)
            {
                @namespace?.Invoke(__value12);
            }
            else if (ToolSearch is { } __value13)
            {
                toolSearch?.Invoke(__value13);
            }
            else if (WebSearchPreview is { } __value14)
            {
                webSearchPreview?.Invoke(__value14);
            }
            else if (ApplyPatch is { } __value15)
            {
                applyPatch?.Invoke(__value15);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.BetaFunctionTool>? function = null,
            global::System.Action<global::tryAGI.OpenAI.BetaFileSearchTool>? fileSearch = null,
            global::System.Action<global::tryAGI.OpenAI.BetaComputerTool>? computer = null,
            global::System.Action<global::tryAGI.OpenAI.BetaComputerUsePreviewTool>? computerUsePreview = null,
            global::System.Action<global::tryAGI.OpenAI.BetaWebSearchTool>? webSearch = null,
            global::System.Action<global::tryAGI.OpenAI.BetaMCPTool>? mcp = null,
            global::System.Action<global::tryAGI.OpenAI.BetaCodeInterpreterTool>? codeInterpreter = null,
            global::System.Action<global::tryAGI.OpenAI.BetaClockToolParam>? clock = null,
            global::System.Action<global::tryAGI.OpenAI.BetaProgrammaticToolCallingParam>? programmaticToolCalling = null,
            global::System.Action<global::tryAGI.OpenAI.BetaImageGenTool>? imageGeneration = null,
            global::System.Action<global::tryAGI.OpenAI.BetaFunctionShellToolParam>? shell = null,
            global::System.Action<global::tryAGI.OpenAI.BetaCustomToolParam>? custom = null,
            global::System.Action<global::tryAGI.OpenAI.BetaNamespaceToolParam>? @namespace = null,
            global::System.Action<global::tryAGI.OpenAI.BetaToolSearchToolParam>? toolSearch = null,
            global::System.Action<global::tryAGI.OpenAI.BetaWebSearchPreviewTool>? webSearchPreview = null,
            global::System.Action<global::tryAGI.OpenAI.BetaApplyPatchToolParam>? applyPatch = null,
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
            else if (FileSearch is { } __value1)
            {
                fileSearch?.Invoke(__value1);
            }
            else if (Computer is { } __value2)
            {
                computer?.Invoke(__value2);
            }
            else if (ComputerUsePreview is { } __value3)
            {
                computerUsePreview?.Invoke(__value3);
            }
            else if (WebSearch is { } __value4)
            {
                webSearch?.Invoke(__value4);
            }
            else if (Mcp is { } __value5)
            {
                mcp?.Invoke(__value5);
            }
            else if (CodeInterpreter is { } __value6)
            {
                codeInterpreter?.Invoke(__value6);
            }
            else if (Clock is { } __value7)
            {
                clock?.Invoke(__value7);
            }
            else if (ProgrammaticToolCalling is { } __value8)
            {
                programmaticToolCalling?.Invoke(__value8);
            }
            else if (ImageGeneration is { } __value9)
            {
                imageGeneration?.Invoke(__value9);
            }
            else if (Shell is { } __value10)
            {
                shell?.Invoke(__value10);
            }
            else if (Custom is { } __value11)
            {
                custom?.Invoke(__value11);
            }
            else if (Namespace is { } __value12)
            {
                @namespace?.Invoke(__value12);
            }
            else if (ToolSearch is { } __value13)
            {
                toolSearch?.Invoke(__value13);
            }
            else if (WebSearchPreview is { } __value14)
            {
                webSearchPreview?.Invoke(__value14);
            }
            else if (ApplyPatch is { } __value15)
            {
                applyPatch?.Invoke(__value15);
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
                typeof(global::tryAGI.OpenAI.BetaFunctionTool),
                FileSearch,
                typeof(global::tryAGI.OpenAI.BetaFileSearchTool),
                Computer,
                typeof(global::tryAGI.OpenAI.BetaComputerTool),
                ComputerUsePreview,
                typeof(global::tryAGI.OpenAI.BetaComputerUsePreviewTool),
                WebSearch,
                typeof(global::tryAGI.OpenAI.BetaWebSearchTool),
                Mcp,
                typeof(global::tryAGI.OpenAI.BetaMCPTool),
                CodeInterpreter,
                typeof(global::tryAGI.OpenAI.BetaCodeInterpreterTool),
                Clock,
                typeof(global::tryAGI.OpenAI.BetaClockToolParam),
                ProgrammaticToolCalling,
                typeof(global::tryAGI.OpenAI.BetaProgrammaticToolCallingParam),
                ImageGeneration,
                typeof(global::tryAGI.OpenAI.BetaImageGenTool),
                Shell,
                typeof(global::tryAGI.OpenAI.BetaFunctionShellToolParam),
                Custom,
                typeof(global::tryAGI.OpenAI.BetaCustomToolParam),
                Namespace,
                typeof(global::tryAGI.OpenAI.BetaNamespaceToolParam),
                ToolSearch,
                typeof(global::tryAGI.OpenAI.BetaToolSearchToolParam),
                WebSearchPreview,
                typeof(global::tryAGI.OpenAI.BetaWebSearchPreviewTool),
                ApplyPatch,
                typeof(global::tryAGI.OpenAI.BetaApplyPatchToolParam),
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
        public bool Equals(BetaResponseContextTool other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaFunctionTool?>.Default.Equals(Function, other.Function) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaFileSearchTool?>.Default.Equals(FileSearch, other.FileSearch) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaComputerTool?>.Default.Equals(Computer, other.Computer) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaComputerUsePreviewTool?>.Default.Equals(ComputerUsePreview, other.ComputerUsePreview) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaWebSearchTool?>.Default.Equals(WebSearch, other.WebSearch) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaMCPTool?>.Default.Equals(Mcp, other.Mcp) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaCodeInterpreterTool?>.Default.Equals(CodeInterpreter, other.CodeInterpreter) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaClockToolParam?>.Default.Equals(Clock, other.Clock) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaProgrammaticToolCallingParam?>.Default.Equals(ProgrammaticToolCalling, other.ProgrammaticToolCalling) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaImageGenTool?>.Default.Equals(ImageGeneration, other.ImageGeneration) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaFunctionShellToolParam?>.Default.Equals(Shell, other.Shell) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaCustomToolParam?>.Default.Equals(Custom, other.Custom) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaNamespaceToolParam?>.Default.Equals(Namespace, other.Namespace) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaToolSearchToolParam?>.Default.Equals(ToolSearch, other.ToolSearch) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaWebSearchPreviewTool?>.Default.Equals(WebSearchPreview, other.WebSearchPreview) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaApplyPatchToolParam?>.Default.Equals(ApplyPatch, other.ApplyPatch)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaResponseContextTool obj1, BetaResponseContextTool obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaResponseContextTool>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaResponseContextTool obj1, BetaResponseContextTool obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaResponseContextTool o && Equals(o);
        }
    }
}
