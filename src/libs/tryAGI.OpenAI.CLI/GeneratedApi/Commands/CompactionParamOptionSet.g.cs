#nullable enable

using System.CommandLine;

namespace tryAGI.OpenAI.Cli.GeneratedApi.Commands;

internal sealed record CompactionParamOptionSet(
    Option<bool?> Async)
{
    public static CompactionParamOptionSet Create(string? prefix = null)
    {
        var normalizedPrefix = string.IsNullOrWhiteSpace(prefix)
            ? string.Empty
            : prefix.Trim().Trim('-') + "-";
        return new CompactionParamOptionSet(
                        Async: CliRuntime.CreateNullableBoolOption(name: $"--{normalizedPrefix}async", description: @"Accepted for compatibility and ignored. Context compaction is always blocking.")
        );
    }
}