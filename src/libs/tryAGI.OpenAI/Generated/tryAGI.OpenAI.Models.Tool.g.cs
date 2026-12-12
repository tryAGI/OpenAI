#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A tool that can be used to generate a response.
    /// </summary>
    public readonly partial struct Tool : global::System.IEquatable<Tool>
    {
        /// <summary>
        /// Defines a function in your own code the model can choose to call. Learn more about [function calling](https://developers.openai.com/api/docs/guides/function-calling).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.FunctionTool? Function { get; init; }
#else
        public global::tryAGI.OpenAI.FunctionTool? Function { get; }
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
            out global::tryAGI.OpenAI.FunctionTool? value)
        {
            value = Function;
            return IsFunction;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.FunctionTool PickFunction() => Function is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Function' but the value was {ToString()}.");

        /// <summary>
        /// A tool that searches for relevant content from uploaded files. Learn more about the [file search tool](https://developers.openai.com/api/docs/guides/tools-file-search).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.FileSearchTool? FileSearch { get; init; }
#else
        public global::tryAGI.OpenAI.FileSearchTool? FileSearch { get; }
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
            out global::tryAGI.OpenAI.FileSearchTool? value)
        {
            value = FileSearch;
            return IsFileSearch;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.FileSearchTool PickFileSearch() => FileSearch is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FileSearch' but the value was {ToString()}.");

        /// <summary>
        /// A tool that controls a virtual computer. Learn more about the [computer tool](https://developers.openai.com/api/docs/guides/tools-computer-use).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ComputerTool? Computer { get; init; }
#else
        public global::tryAGI.OpenAI.ComputerTool? Computer { get; }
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
            out global::tryAGI.OpenAI.ComputerTool? value)
        {
            value = Computer;
            return IsComputer;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ComputerTool PickComputer() => Computer is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Computer' but the value was {ToString()}.");

        /// <summary>
        /// A tool that controls a virtual computer. Learn more about the [computer tool](https://developers.openai.com/api/docs/guides/tools-computer-use).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ComputerUsePreviewTool? ComputerUsePreview { get; init; }
#else
        public global::tryAGI.OpenAI.ComputerUsePreviewTool? ComputerUsePreview { get; }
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
            out global::tryAGI.OpenAI.ComputerUsePreviewTool? value)
        {
            value = ComputerUsePreview;
            return IsComputerUsePreview;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ComputerUsePreviewTool PickComputerUsePreview() => ComputerUsePreview is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ComputerUsePreview' but the value was {ToString()}.");

        /// <summary>
        /// Search the Internet for sources related to the prompt. Learn more about the<br/>
        /// [web search tool](https://developers.openai.com/api/docs/guides/tools-web-search).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.WebSearchTool? WebSearch { get; init; }
#else
        public global::tryAGI.OpenAI.WebSearchTool? WebSearch { get; }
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
            out global::tryAGI.OpenAI.WebSearchTool? value)
        {
            value = WebSearch;
            return IsWebSearch;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.WebSearchTool PickWebSearch() => WebSearch is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebSearch' but the value was {ToString()}.");

        /// <summary>
        /// Give the model access to additional tools via remote Model Context Protocol<br/>
        /// (MCP) servers. [Learn more about MCP](https://developers.openai.com/api/docs/guides/tools-connectors-mcp).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.MCPTool? Mcp { get; init; }
#else
        public global::tryAGI.OpenAI.MCPTool? Mcp { get; }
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
            out global::tryAGI.OpenAI.MCPTool? value)
        {
            value = Mcp;
            return IsMcp;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.MCPTool PickMcp() => Mcp is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Mcp' but the value was {ToString()}.");

        /// <summary>
        /// A tool that runs Python code to help generate a response to a prompt.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.CodeInterpreterTool? CodeInterpreter { get; init; }
#else
        public global::tryAGI.OpenAI.CodeInterpreterTool? CodeInterpreter { get; }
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
            out global::tryAGI.OpenAI.CodeInterpreterTool? value)
        {
            value = CodeInterpreter;
            return IsCodeInterpreter;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.CodeInterpreterTool PickCodeInterpreter() => CodeInterpreter is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CodeInterpreter' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ClockToolParam? Clock { get; init; }
#else
        public global::tryAGI.OpenAI.ClockToolParam? Clock { get; }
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
            out global::tryAGI.OpenAI.ClockToolParam? value)
        {
            value = Clock;
            return IsClock;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ClockToolParam PickClock() => Clock is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Clock' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ProgrammaticToolCallingParam? ProgrammaticToolCalling { get; init; }
#else
        public global::tryAGI.OpenAI.ProgrammaticToolCallingParam? ProgrammaticToolCalling { get; }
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
            out global::tryAGI.OpenAI.ProgrammaticToolCallingParam? value)
        {
            value = ProgrammaticToolCalling;
            return IsProgrammaticToolCalling;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ProgrammaticToolCallingParam PickProgrammaticToolCalling() => ProgrammaticToolCalling is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ProgrammaticToolCalling' but the value was {ToString()}.");

        /// <summary>
        /// A tool that generates images using the GPT image models.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ImageGenTool? ImageGeneration { get; init; }
#else
        public global::tryAGI.OpenAI.ImageGenTool? ImageGeneration { get; }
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
            out global::tryAGI.OpenAI.ImageGenTool? value)
        {
            value = ImageGeneration;
            return IsImageGeneration;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ImageGenTool PickImageGeneration() => ImageGeneration is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ImageGeneration' but the value was {ToString()}.");

        /// <summary>
        /// A tool that allows the model to execute shell commands.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.FunctionShellToolParam? Shell { get; init; }
#else
        public global::tryAGI.OpenAI.FunctionShellToolParam? Shell { get; }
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
            out global::tryAGI.OpenAI.FunctionShellToolParam? value)
        {
            value = Shell;
            return IsShell;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.FunctionShellToolParam PickShell() => Shell is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Shell' but the value was {ToString()}.");

        /// <summary>
        /// A custom tool that processes input using a specified format. Learn more about   [custom tools](https://developers.openai.com/api/docs/guides/function-calling#custom-tools)
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.CustomToolParam? Custom { get; init; }
#else
        public global::tryAGI.OpenAI.CustomToolParam? Custom { get; }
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
            out global::tryAGI.OpenAI.CustomToolParam? value)
        {
            value = Custom;
            return IsCustom;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.CustomToolParam PickCustom() => Custom is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Custom' but the value was {ToString()}.");

        /// <summary>
        /// Groups function/custom tools under a shared namespace.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.NamespaceToolParam? Namespace { get; init; }
#else
        public global::tryAGI.OpenAI.NamespaceToolParam? Namespace { get; }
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
            out global::tryAGI.OpenAI.NamespaceToolParam? value)
        {
            value = Namespace;
            return IsNamespace;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.NamespaceToolParam PickNamespace() => Namespace is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Namespace' but the value was {ToString()}.");

        /// <summary>
        /// Hosted or BYOT tool search configuration for deferred tools.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ToolSearchToolParam? ToolSearch { get; init; }
#else
        public global::tryAGI.OpenAI.ToolSearchToolParam? ToolSearch { get; }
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
            out global::tryAGI.OpenAI.ToolSearchToolParam? value)
        {
            value = ToolSearch;
            return IsToolSearch;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ToolSearchToolParam PickToolSearch() => ToolSearch is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ToolSearch' but the value was {ToString()}.");

        /// <summary>
        /// This tool searches the web for relevant results to use in a response. Learn more about the [web search tool](https://developers.openai.com/api/docs/guides/tools-web-search).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.WebSearchPreviewTool? WebSearchPreview { get; init; }
#else
        public global::tryAGI.OpenAI.WebSearchPreviewTool? WebSearchPreview { get; }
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
            out global::tryAGI.OpenAI.WebSearchPreviewTool? value)
        {
            value = WebSearchPreview;
            return IsWebSearchPreview;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.WebSearchPreviewTool PickWebSearchPreview() => WebSearchPreview is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebSearchPreview' but the value was {ToString()}.");

        /// <summary>
        /// Allows the assistant to create, delete, or update files using unified diffs.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ApplyPatchToolParam? ApplyPatch { get; init; }
#else
        public global::tryAGI.OpenAI.ApplyPatchToolParam? ApplyPatch { get; }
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
            out global::tryAGI.OpenAI.ApplyPatchToolParam? value)
        {
            value = ApplyPatch;
            return IsApplyPatch;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ApplyPatchToolParam PickApplyPatch() => ApplyPatch is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ApplyPatch' but the value was {ToString()}.");

        /// <summary>
        /// Reads metadata, frames, and audio from video references in user messages. Supply this tool once. Set `execution` on the tool and each new reference to the same value. With `server`, supply a Files API `file_id` on the reference. The service performs reads and includes calls and their outputs in the response. With `client`, supply a local `video_id` and fulfill the returned calls.<br/>
        /// Hosted reads require unrestricted processing and cannot be combined with tools that require a client handoff. In the beta Responses API, hosted reads also cannot be combined with `multi_agent.enabled: true`. Both modes support response creation and compaction. Neither mode supports Conversations, signed assistant history, or input token counting. Background requests require `store: false` and inline history without `previous_response_id`.<br/>
        /// For client reads with `store: true`, send the matching tool outputs with `previous_response_id` set to the response that requested them. With stateless HTTP, replay prior input and response items in order before appending the tool outputs. For hosted replay, include the original video reference and completed calls with their matching results in order. On a WebSocket connection, use `previous_response_id` on that same connection to continue an unstored response.<br/>
        /// The combined inline image and audio data in `input`, including data URL prefixes and encoded bytes, must be less than 512 MiB per request.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ResponseVideoReadTool? VideoRead { get; init; }
#else
        public global::tryAGI.OpenAI.ResponseVideoReadTool? VideoRead { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VideoRead))]
#endif
        public bool IsVideoRead => VideoRead != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVideoRead(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ResponseVideoReadTool? value)
        {
            value = VideoRead;
            return IsVideoRead;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ResponseVideoReadTool PickVideoRead() => VideoRead is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VideoRead' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Tool(global::tryAGI.OpenAI.FunctionTool value) => new Tool((global::tryAGI.OpenAI.FunctionTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.FunctionTool?(Tool @this) => @this.Function;

        /// <summary>
        ///
        /// </summary>
        public Tool(global::tryAGI.OpenAI.FunctionTool? value)
        {
            Function = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Tool FromFunction(global::tryAGI.OpenAI.FunctionTool? value) => new Tool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Tool(global::tryAGI.OpenAI.FileSearchTool value) => new Tool((global::tryAGI.OpenAI.FileSearchTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.FileSearchTool?(Tool @this) => @this.FileSearch;

        /// <summary>
        ///
        /// </summary>
        public Tool(global::tryAGI.OpenAI.FileSearchTool? value)
        {
            FileSearch = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Tool FromFileSearch(global::tryAGI.OpenAI.FileSearchTool? value) => new Tool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Tool(global::tryAGI.OpenAI.ComputerTool value) => new Tool((global::tryAGI.OpenAI.ComputerTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ComputerTool?(Tool @this) => @this.Computer;

        /// <summary>
        ///
        /// </summary>
        public Tool(global::tryAGI.OpenAI.ComputerTool? value)
        {
            Computer = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Tool FromComputer(global::tryAGI.OpenAI.ComputerTool? value) => new Tool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Tool(global::tryAGI.OpenAI.ComputerUsePreviewTool value) => new Tool((global::tryAGI.OpenAI.ComputerUsePreviewTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ComputerUsePreviewTool?(Tool @this) => @this.ComputerUsePreview;

        /// <summary>
        ///
        /// </summary>
        public Tool(global::tryAGI.OpenAI.ComputerUsePreviewTool? value)
        {
            ComputerUsePreview = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Tool FromComputerUsePreview(global::tryAGI.OpenAI.ComputerUsePreviewTool? value) => new Tool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Tool(global::tryAGI.OpenAI.WebSearchTool value) => new Tool((global::tryAGI.OpenAI.WebSearchTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.WebSearchTool?(Tool @this) => @this.WebSearch;

        /// <summary>
        ///
        /// </summary>
        public Tool(global::tryAGI.OpenAI.WebSearchTool? value)
        {
            WebSearch = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Tool FromWebSearch(global::tryAGI.OpenAI.WebSearchTool? value) => new Tool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Tool(global::tryAGI.OpenAI.MCPTool value) => new Tool((global::tryAGI.OpenAI.MCPTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.MCPTool?(Tool @this) => @this.Mcp;

        /// <summary>
        ///
        /// </summary>
        public Tool(global::tryAGI.OpenAI.MCPTool? value)
        {
            Mcp = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Tool FromMcp(global::tryAGI.OpenAI.MCPTool? value) => new Tool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Tool(global::tryAGI.OpenAI.CodeInterpreterTool value) => new Tool((global::tryAGI.OpenAI.CodeInterpreterTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.CodeInterpreterTool?(Tool @this) => @this.CodeInterpreter;

        /// <summary>
        ///
        /// </summary>
        public Tool(global::tryAGI.OpenAI.CodeInterpreterTool? value)
        {
            CodeInterpreter = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Tool FromCodeInterpreter(global::tryAGI.OpenAI.CodeInterpreterTool? value) => new Tool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Tool(global::tryAGI.OpenAI.ClockToolParam value) => new Tool((global::tryAGI.OpenAI.ClockToolParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ClockToolParam?(Tool @this) => @this.Clock;

        /// <summary>
        ///
        /// </summary>
        public Tool(global::tryAGI.OpenAI.ClockToolParam? value)
        {
            Clock = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Tool FromClock(global::tryAGI.OpenAI.ClockToolParam? value) => new Tool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Tool(global::tryAGI.OpenAI.ProgrammaticToolCallingParam value) => new Tool((global::tryAGI.OpenAI.ProgrammaticToolCallingParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ProgrammaticToolCallingParam?(Tool @this) => @this.ProgrammaticToolCalling;

        /// <summary>
        ///
        /// </summary>
        public Tool(global::tryAGI.OpenAI.ProgrammaticToolCallingParam? value)
        {
            ProgrammaticToolCalling = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Tool FromProgrammaticToolCalling(global::tryAGI.OpenAI.ProgrammaticToolCallingParam? value) => new Tool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Tool(global::tryAGI.OpenAI.ImageGenTool value) => new Tool((global::tryAGI.OpenAI.ImageGenTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ImageGenTool?(Tool @this) => @this.ImageGeneration;

        /// <summary>
        ///
        /// </summary>
        public Tool(global::tryAGI.OpenAI.ImageGenTool? value)
        {
            ImageGeneration = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Tool FromImageGeneration(global::tryAGI.OpenAI.ImageGenTool? value) => new Tool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Tool(global::tryAGI.OpenAI.FunctionShellToolParam value) => new Tool((global::tryAGI.OpenAI.FunctionShellToolParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.FunctionShellToolParam?(Tool @this) => @this.Shell;

        /// <summary>
        ///
        /// </summary>
        public Tool(global::tryAGI.OpenAI.FunctionShellToolParam? value)
        {
            Shell = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Tool FromShell(global::tryAGI.OpenAI.FunctionShellToolParam? value) => new Tool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Tool(global::tryAGI.OpenAI.CustomToolParam value) => new Tool((global::tryAGI.OpenAI.CustomToolParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.CustomToolParam?(Tool @this) => @this.Custom;

        /// <summary>
        ///
        /// </summary>
        public Tool(global::tryAGI.OpenAI.CustomToolParam? value)
        {
            Custom = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Tool FromCustom(global::tryAGI.OpenAI.CustomToolParam? value) => new Tool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Tool(global::tryAGI.OpenAI.NamespaceToolParam value) => new Tool((global::tryAGI.OpenAI.NamespaceToolParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.NamespaceToolParam?(Tool @this) => @this.Namespace;

        /// <summary>
        ///
        /// </summary>
        public Tool(global::tryAGI.OpenAI.NamespaceToolParam? value)
        {
            Namespace = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Tool FromNamespace(global::tryAGI.OpenAI.NamespaceToolParam? value) => new Tool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Tool(global::tryAGI.OpenAI.ToolSearchToolParam value) => new Tool((global::tryAGI.OpenAI.ToolSearchToolParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ToolSearchToolParam?(Tool @this) => @this.ToolSearch;

        /// <summary>
        ///
        /// </summary>
        public Tool(global::tryAGI.OpenAI.ToolSearchToolParam? value)
        {
            ToolSearch = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Tool FromToolSearch(global::tryAGI.OpenAI.ToolSearchToolParam? value) => new Tool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Tool(global::tryAGI.OpenAI.WebSearchPreviewTool value) => new Tool((global::tryAGI.OpenAI.WebSearchPreviewTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.WebSearchPreviewTool?(Tool @this) => @this.WebSearchPreview;

        /// <summary>
        ///
        /// </summary>
        public Tool(global::tryAGI.OpenAI.WebSearchPreviewTool? value)
        {
            WebSearchPreview = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Tool FromWebSearchPreview(global::tryAGI.OpenAI.WebSearchPreviewTool? value) => new Tool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Tool(global::tryAGI.OpenAI.ApplyPatchToolParam value) => new Tool((global::tryAGI.OpenAI.ApplyPatchToolParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ApplyPatchToolParam?(Tool @this) => @this.ApplyPatch;

        /// <summary>
        ///
        /// </summary>
        public Tool(global::tryAGI.OpenAI.ApplyPatchToolParam? value)
        {
            ApplyPatch = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Tool FromApplyPatch(global::tryAGI.OpenAI.ApplyPatchToolParam? value) => new Tool(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Tool(global::tryAGI.OpenAI.ResponseVideoReadTool value) => new Tool((global::tryAGI.OpenAI.ResponseVideoReadTool?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ResponseVideoReadTool?(Tool @this) => @this.VideoRead;

        /// <summary>
        ///
        /// </summary>
        public Tool(global::tryAGI.OpenAI.ResponseVideoReadTool? value)
        {
            VideoRead = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Tool FromVideoRead(global::tryAGI.OpenAI.ResponseVideoReadTool? value) => new Tool(value);

        /// <summary>
        ///
        /// </summary>
        public Tool(
            global::tryAGI.OpenAI.FunctionTool? function,
            global::tryAGI.OpenAI.FileSearchTool? fileSearch,
            global::tryAGI.OpenAI.ComputerTool? computer,
            global::tryAGI.OpenAI.ComputerUsePreviewTool? computerUsePreview,
            global::tryAGI.OpenAI.WebSearchTool? webSearch,
            global::tryAGI.OpenAI.MCPTool? mcp,
            global::tryAGI.OpenAI.CodeInterpreterTool? codeInterpreter,
            global::tryAGI.OpenAI.ClockToolParam? clock,
            global::tryAGI.OpenAI.ProgrammaticToolCallingParam? programmaticToolCalling,
            global::tryAGI.OpenAI.ImageGenTool? imageGeneration,
            global::tryAGI.OpenAI.FunctionShellToolParam? shell,
            global::tryAGI.OpenAI.CustomToolParam? custom,
            global::tryAGI.OpenAI.NamespaceToolParam? @namespace,
            global::tryAGI.OpenAI.ToolSearchToolParam? toolSearch,
            global::tryAGI.OpenAI.WebSearchPreviewTool? webSearchPreview,
            global::tryAGI.OpenAI.ApplyPatchToolParam? applyPatch,
            global::tryAGI.OpenAI.ResponseVideoReadTool? videoRead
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
            VideoRead = videoRead;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            VideoRead as object ??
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
            ApplyPatch?.ToString() ??
            VideoRead?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch && !IsVideoRead || !IsFunction && IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch && !IsVideoRead || !IsFunction && !IsFileSearch && IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch && !IsVideoRead || !IsFunction && !IsFileSearch && !IsComputer && IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch && !IsVideoRead || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch && !IsVideoRead || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch && !IsVideoRead || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch && !IsVideoRead || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch && !IsVideoRead || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch && !IsVideoRead || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch && !IsVideoRead || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch && !IsVideoRead || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch && !IsVideoRead || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch && !IsVideoRead || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && IsToolSearch && !IsWebSearchPreview && !IsApplyPatch && !IsVideoRead || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && IsWebSearchPreview && !IsApplyPatch && !IsVideoRead || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && IsApplyPatch && !IsVideoRead || !IsFunction && !IsFileSearch && !IsComputer && !IsComputerUsePreview && !IsWebSearch && !IsMcp && !IsCodeInterpreter && !IsClock && !IsProgrammaticToolCalling && !IsImageGeneration && !IsShell && !IsCustom && !IsNamespace && !IsToolSearch && !IsWebSearchPreview && !IsApplyPatch && IsVideoRead;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.FunctionTool, TResult>? function = null,
            global::System.Func<global::tryAGI.OpenAI.FileSearchTool, TResult>? fileSearch = null,
            global::System.Func<global::tryAGI.OpenAI.ComputerTool, TResult>? computer = null,
            global::System.Func<global::tryAGI.OpenAI.ComputerUsePreviewTool, TResult>? computerUsePreview = null,
            global::System.Func<global::tryAGI.OpenAI.WebSearchTool, TResult>? webSearch = null,
            global::System.Func<global::tryAGI.OpenAI.MCPTool, TResult>? mcp = null,
            global::System.Func<global::tryAGI.OpenAI.CodeInterpreterTool, TResult>? codeInterpreter = null,
            global::System.Func<global::tryAGI.OpenAI.ClockToolParam, TResult>? clock = null,
            global::System.Func<global::tryAGI.OpenAI.ProgrammaticToolCallingParam, TResult>? programmaticToolCalling = null,
            global::System.Func<global::tryAGI.OpenAI.ImageGenTool, TResult>? imageGeneration = null,
            global::System.Func<global::tryAGI.OpenAI.FunctionShellToolParam, TResult>? shell = null,
            global::System.Func<global::tryAGI.OpenAI.CustomToolParam, TResult>? custom = null,
            global::System.Func<global::tryAGI.OpenAI.NamespaceToolParam, TResult>? @namespace = null,
            global::System.Func<global::tryAGI.OpenAI.ToolSearchToolParam, TResult>? toolSearch = null,
            global::System.Func<global::tryAGI.OpenAI.WebSearchPreviewTool, TResult>? webSearchPreview = null,
            global::System.Func<global::tryAGI.OpenAI.ApplyPatchToolParam, TResult>? applyPatch = null,
            global::System.Func<global::tryAGI.OpenAI.ResponseVideoReadTool, TResult>? videoRead = null,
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
            else if (VideoRead is { } __value16 && videoRead != null)
            {
                return videoRead(__value16);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.FunctionTool>? function = null,

            global::System.Action<global::tryAGI.OpenAI.FileSearchTool>? fileSearch = null,

            global::System.Action<global::tryAGI.OpenAI.ComputerTool>? computer = null,

            global::System.Action<global::tryAGI.OpenAI.ComputerUsePreviewTool>? computerUsePreview = null,

            global::System.Action<global::tryAGI.OpenAI.WebSearchTool>? webSearch = null,

            global::System.Action<global::tryAGI.OpenAI.MCPTool>? mcp = null,

            global::System.Action<global::tryAGI.OpenAI.CodeInterpreterTool>? codeInterpreter = null,

            global::System.Action<global::tryAGI.OpenAI.ClockToolParam>? clock = null,

            global::System.Action<global::tryAGI.OpenAI.ProgrammaticToolCallingParam>? programmaticToolCalling = null,

            global::System.Action<global::tryAGI.OpenAI.ImageGenTool>? imageGeneration = null,

            global::System.Action<global::tryAGI.OpenAI.FunctionShellToolParam>? shell = null,

            global::System.Action<global::tryAGI.OpenAI.CustomToolParam>? custom = null,

            global::System.Action<global::tryAGI.OpenAI.NamespaceToolParam>? @namespace = null,

            global::System.Action<global::tryAGI.OpenAI.ToolSearchToolParam>? toolSearch = null,

            global::System.Action<global::tryAGI.OpenAI.WebSearchPreviewTool>? webSearchPreview = null,

            global::System.Action<global::tryAGI.OpenAI.ApplyPatchToolParam>? applyPatch = null,

            global::System.Action<global::tryAGI.OpenAI.ResponseVideoReadTool>? videoRead = null,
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
            else if (VideoRead is { } __value16)
            {
                videoRead?.Invoke(__value16);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.FunctionTool>? function = null,
            global::System.Action<global::tryAGI.OpenAI.FileSearchTool>? fileSearch = null,
            global::System.Action<global::tryAGI.OpenAI.ComputerTool>? computer = null,
            global::System.Action<global::tryAGI.OpenAI.ComputerUsePreviewTool>? computerUsePreview = null,
            global::System.Action<global::tryAGI.OpenAI.WebSearchTool>? webSearch = null,
            global::System.Action<global::tryAGI.OpenAI.MCPTool>? mcp = null,
            global::System.Action<global::tryAGI.OpenAI.CodeInterpreterTool>? codeInterpreter = null,
            global::System.Action<global::tryAGI.OpenAI.ClockToolParam>? clock = null,
            global::System.Action<global::tryAGI.OpenAI.ProgrammaticToolCallingParam>? programmaticToolCalling = null,
            global::System.Action<global::tryAGI.OpenAI.ImageGenTool>? imageGeneration = null,
            global::System.Action<global::tryAGI.OpenAI.FunctionShellToolParam>? shell = null,
            global::System.Action<global::tryAGI.OpenAI.CustomToolParam>? custom = null,
            global::System.Action<global::tryAGI.OpenAI.NamespaceToolParam>? @namespace = null,
            global::System.Action<global::tryAGI.OpenAI.ToolSearchToolParam>? toolSearch = null,
            global::System.Action<global::tryAGI.OpenAI.WebSearchPreviewTool>? webSearchPreview = null,
            global::System.Action<global::tryAGI.OpenAI.ApplyPatchToolParam>? applyPatch = null,
            global::System.Action<global::tryAGI.OpenAI.ResponseVideoReadTool>? videoRead = null,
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
            else if (VideoRead is { } __value16)
            {
                videoRead?.Invoke(__value16);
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
                typeof(global::tryAGI.OpenAI.FunctionTool),
                FileSearch,
                typeof(global::tryAGI.OpenAI.FileSearchTool),
                Computer,
                typeof(global::tryAGI.OpenAI.ComputerTool),
                ComputerUsePreview,
                typeof(global::tryAGI.OpenAI.ComputerUsePreviewTool),
                WebSearch,
                typeof(global::tryAGI.OpenAI.WebSearchTool),
                Mcp,
                typeof(global::tryAGI.OpenAI.MCPTool),
                CodeInterpreter,
                typeof(global::tryAGI.OpenAI.CodeInterpreterTool),
                Clock,
                typeof(global::tryAGI.OpenAI.ClockToolParam),
                ProgrammaticToolCalling,
                typeof(global::tryAGI.OpenAI.ProgrammaticToolCallingParam),
                ImageGeneration,
                typeof(global::tryAGI.OpenAI.ImageGenTool),
                Shell,
                typeof(global::tryAGI.OpenAI.FunctionShellToolParam),
                Custom,
                typeof(global::tryAGI.OpenAI.CustomToolParam),
                Namespace,
                typeof(global::tryAGI.OpenAI.NamespaceToolParam),
                ToolSearch,
                typeof(global::tryAGI.OpenAI.ToolSearchToolParam),
                WebSearchPreview,
                typeof(global::tryAGI.OpenAI.WebSearchPreviewTool),
                ApplyPatch,
                typeof(global::tryAGI.OpenAI.ApplyPatchToolParam),
                VideoRead,
                typeof(global::tryAGI.OpenAI.ResponseVideoReadTool),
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
        public bool Equals(Tool other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.FunctionTool?>.Default.Equals(Function, other.Function) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.FileSearchTool?>.Default.Equals(FileSearch, other.FileSearch) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ComputerTool?>.Default.Equals(Computer, other.Computer) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ComputerUsePreviewTool?>.Default.Equals(ComputerUsePreview, other.ComputerUsePreview) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.WebSearchTool?>.Default.Equals(WebSearch, other.WebSearch) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.MCPTool?>.Default.Equals(Mcp, other.Mcp) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.CodeInterpreterTool?>.Default.Equals(CodeInterpreter, other.CodeInterpreter) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ClockToolParam?>.Default.Equals(Clock, other.Clock) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ProgrammaticToolCallingParam?>.Default.Equals(ProgrammaticToolCalling, other.ProgrammaticToolCalling) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ImageGenTool?>.Default.Equals(ImageGeneration, other.ImageGeneration) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.FunctionShellToolParam?>.Default.Equals(Shell, other.Shell) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.CustomToolParam?>.Default.Equals(Custom, other.Custom) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.NamespaceToolParam?>.Default.Equals(Namespace, other.Namespace) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ToolSearchToolParam?>.Default.Equals(ToolSearch, other.ToolSearch) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.WebSearchPreviewTool?>.Default.Equals(WebSearchPreview, other.WebSearchPreview) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ApplyPatchToolParam?>.Default.Equals(ApplyPatch, other.ApplyPatch) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ResponseVideoReadTool?>.Default.Equals(VideoRead, other.VideoRead)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Tool obj1, Tool obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Tool>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Tool obj1, Tool obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Tool o && Equals(o);
        }
    }
}
