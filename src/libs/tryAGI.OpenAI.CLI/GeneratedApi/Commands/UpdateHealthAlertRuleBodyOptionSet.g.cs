#nullable enable

using System.CommandLine;

namespace tryAGI.OpenAI.Cli.GeneratedApi.Commands;

internal sealed record UpdateHealthAlertRuleBodyOptionSet(
    Option<int> ExpectedVersion,
                     Option<string?> NameOption,
                     Option<bool?> Enabled)
{
    public static UpdateHealthAlertRuleBodyOptionSet Create(string? prefix = null)
    {
        var normalizedPrefix = string.IsNullOrWhiteSpace(prefix)
            ? string.Empty
            : prefix.Trim().Trim('-') + "-";
        return new UpdateHealthAlertRuleBodyOptionSet(
                        ExpectedVersion: new Option<int>($"--{normalizedPrefix}expected-version")
                {
                    Description = @"",
                    Required = true,
                },
                NameOption: new Option<string?>($"--{normalizedPrefix}name")
                {
                    Description = @"",
                },
                Enabled: CliRuntime.CreateNullableBoolOption(name: $"--{normalizedPrefix}enabled", description: @"")
        );
    }
}