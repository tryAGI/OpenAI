#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace tryAGI.OpenAI.Cli.GeneratedApi.Commands;

internal static partial class ProjectsListProjectApiKeysCommandApiCommand
{
    private static Argument<string> ProjectId { get; } = new(
        name: @"project-id")
    {
        Description = @"The ID of the project.",
    };

    private static Option<int?> Limit { get; } = new(
        name: @"--limit")
    {
        Description = @"A limit on the number of objects to be returned. Limit can range between 1 and 100, and the default is 20.
",
    };

    private static Option<string?> After { get; } = new(
        name: @"--after")
    {
        Description = @"A cursor for use in pagination. `after` is an object ID that defines your place in the list. For instance, if you make a list request and receive 100 objects, ending with obj_foo, your subsequent call can include after=obj_foo in order to fetch the next page of the list.
",
    };

    private static Option<global::tryAGI.OpenAI.ListProjectApiKeysOwnerProjectAccess?> OwnerProjectAccess { get; } = new(
        name: @"--owner-project-access")
    {
        Description = @"Filter API keys by whether the owner currently has effective access to the project. Use `active` for owners with access, `inactive` for owners without access, or `any` to include retained keys whose owners have lost access. This filter is independent of the key's `status`. If omitted, the endpoint applies its existing membership-based visibility rules.
",
    };

    private static Option<global::tryAGI.OpenAI.ProjectApiKeyStatusFilter?> Status { get; } = new(
        name: @"--status")
    {
        Description = @"Filter by the credential's status, independently of its owner's project access. Use `active` for enabled, unexpired keys, `inactive` for expired, disabled, or revoked keys, or `all` for both. If omitted, existing results and ordering are preserved, which can include expired keys.
",
    };

                    private static string FormatResponse(ParseResult parseResult, global::tryAGI.OpenAI.ProjectApiKeyListResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::tryAGI.OpenAI.ProjectApiKeyListResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"list-project-api-keys", @"List project API keys
Returns a list of API keys in the project. Use `status` to list active,
inactive, or all retained keys. Inactive keys include expired, disabled,
and revoked keys. Omitting `status` preserves the existing results and
ordering, which can include expired keys.

Status-filtered lists may take time to reflect changes, including revocations.
Keep filters unchanged between pages; each page is a separate read. To check
a known key's current retained metadata, use the retrieve endpoint with
`include_disabled=true`. Keys whose owner or redacted value is no longer
retained are omitted.
");
                        command.Arguments.Add(ProjectId);
                        command.Options.Add(Limit);
                        command.Options.Add(After);
                        command.Options.Add(OwnerProjectAccess);
                        command.Options.Add(Status);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var projectId = parseResult.GetRequiredValue(ProjectId);
                        var limit = parseResult.GetValue(Limit);
                        var after = parseResult.GetValue(After);
                        var ownerProjectAccess = parseResult.GetValue(OwnerProjectAccess);
                        var status = parseResult.GetValue(Status);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Projects.ListProjectApiKeysAsync(
                                    projectId: projectId,
                                    limit: limit,
                                    after: after,
                                    ownerProjectAccess: ownerProjectAccess,
                                    status: status,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                if (!await CliRuntime.TryWriteOutputDirectoryAsync(
                                        parseResult,
                                        response,
                                        global::tryAGI.OpenAI.SourceGenerationContext.Default,
                                        @"Data",
                                        cancellationToken).ConfigureAwait(false))
                                {
                                await CliRuntime.WriteResponseAsync(
                                    parseResult,
                                    response,
                                    global::tryAGI.OpenAI.SourceGenerationContext.Default,
                                    FormatResponse,
                                    cancellationToken).ConfigureAwait(false);
                                }
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}