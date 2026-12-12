#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace tryAGI.OpenAI.Cli.GeneratedApi.Commands;

internal static partial class UpdateorganizationservicetiersettingsCommandApiCommand
{
    private static Option<global::tryAGI.OpenAI.OneOf<global::tryAGI.OpenAI.UpdateOrganizationServiceTierSettingsBodyEnabledTiers?, global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ProjectOptionalServiceTier>>> EnabledTiers { get; } = new(
        name: @"--enabled-tiers")
    {
        Description = @"Additional service tiers that requests in this organization can use. Use `""all""` to allow current and future tiers, or `[]` to allow only Standard. Project settings and tier eligibility still apply.",
        Required = true,
    };

                    private static string FormatResponse(ParseResult parseResult, global::tryAGI.OpenAI.OrganizationServiceTierSettingsResource value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
                    {
                        string? text = null;
                        CustomizeResponseText(parseResult, value, ref text);
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            return text;
                        }

                        var hints = new Dictionary<string, CliFormatHint>(StringComparer.OrdinalIgnoreCase)
                        {
                        };
                        CustomizeResponseFormatHints(hints);
                        return CliRuntime.FormatHumanReadable(value, context, truncateLongStrings, hints);
                    }

                    static partial void CustomizeResponseText(ParseResult parseResult, global::tryAGI.OpenAI.OrganizationServiceTierSettingsResource value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"updateorganizationservicetiersettings", @"Update organization service tier settings
Choose which service tiers requests in this organization can use. Requires organization.read and organization.write. See [`service_tier` in the Responses API](https://developers.openai.com/api/reference/resources/responses/methods/create).");
                        command.Options.Add(EnabledTiers);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var enabledTiers = parseResult.GetRequiredValue(EnabledTiers);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.UpdateorganizationservicetiersettingsAsync(
                                    enabledTiers: enabledTiers,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                await CliRuntime.WriteResponseAsync(
                                    parseResult,
                                    response,
                                    global::tryAGI.OpenAI.SourceGenerationContext.Default,
                                    FormatResponse,
                                    cancellationToken).ConfigureAwait(false);
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}