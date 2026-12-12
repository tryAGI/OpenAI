#nullable enable

using System.CommandLine;

namespace tryAGI.OpenAI.Cli.GeneratedApi.Commands;

internal sealed record SessionExpirationParamOptionSet(
    Option<string> Anchor,
                     Option<long> Minutes)
{
    public static SessionExpirationParamOptionSet Create(string? prefix = null)
    {
        var normalizedPrefix = string.IsNullOrWhiteSpace(prefix)
            ? string.Empty
            : prefix.Trim().Trim('-') + "-";
        return new SessionExpirationParamOptionSet(
                        Anchor: new Option<string>($"--{normalizedPrefix}anchor")
                {
                    Description = @"Session timestamp from which to measure inactivity.",
                    DefaultValueFactory = _ => "last_active_at",
                },
                Minutes: new Option<long>($"--{normalizedPrefix}minutes")
                {
                    Description = @"Minutes of inactivity before the session expires.",
                    Required = true,
                }
        );
    }
}