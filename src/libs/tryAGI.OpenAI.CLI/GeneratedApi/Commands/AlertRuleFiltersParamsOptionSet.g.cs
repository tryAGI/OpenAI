#nullable enable

using System.CommandLine;

namespace tryAGI.OpenAI.Cli.GeneratedApi.Commands;

internal sealed record AlertRuleFiltersParamsOptionSet(
    Option<global::System.Collections.Generic.IList<string>?> ObservabilityTags)
{
    public static AlertRuleFiltersParamsOptionSet Create(string? prefix = null)
    {
        var normalizedPrefix = string.IsNullOrWhiteSpace(prefix)
            ? string.Empty
            : prefix.Trim().Trim('-') + "-";
        return new AlertRuleFiltersParamsOptionSet(
                        ObservabilityTags: new Option<global::System.Collections.Generic.IList<string>?>($"--{normalizedPrefix}observability-tags")
                {
                    Description = @"",
                }
        );
    }
}