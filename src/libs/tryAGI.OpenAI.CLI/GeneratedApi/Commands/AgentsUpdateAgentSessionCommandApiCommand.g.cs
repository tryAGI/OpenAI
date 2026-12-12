#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace tryAGI.OpenAI.Cli.GeneratedApi.Commands;

internal static partial class AgentsUpdateAgentSessionCommandApiCommand
{
    private static Argument<string> SessionId { get; } = new(
        name: @"session-id")
    {
        Description = @"The ID of the session.",
    };

    private static Option<global::tryAGI.OpenAI.AccessProgramsUpdateParam?> AccessPrograms { get; } = new(
        name: @"--access-programs")
    {
        Description = @"Cyber program for subsequent turns. Send null to restore the model default.",
    };

    private static Option<global::System.Collections.Generic.IList<string>?> VaultIds { get; } = new(
        name: @"--vault-ids")
    {
        Description = @"Replaces the session's referenced vaults. Omit to retain them; null or [] clears them.",
    };

    private static Option<global::tryAGI.OpenAI.SessionReviewParam?> Review { get; } = new(
        name: @"--review")
    {
        Description = @"Default action review for new root turns. Existing turns and their subagents keep their review mode.",
    };

    private static Option<global::tryAGI.OpenAI.UpdateSessionAgentParam?> Agent { get; } = new(
        name: @"--agent")
    {
        Description = @"Agent settings to update on this session. Omitted fields stay unchanged.",
    };

    private static Option<global::System.Collections.Generic.Dictionary<string, string>?> Metadata { get; } = new(
        name: @"--metadata")
    {
        Description = @"Replaces all metadata. Omit to leave unchanged, or pass null or {} to clear it. Up to 16 string key-value pairs, with keys up to 64 and values up to 512 characters.",
    };
    private static readonly SessionExpirationParamOptionSet ExpiresAfterOptions = SessionExpirationParamOptionSet.Create(@"expires-after");

    private static readonly PromptCacheOptionsParam2OptionSet PromptCacheOptionsOptions = PromptCacheOptionsParam2OptionSet.Create(@"prompt-cache");

    private static readonly SessionBudgetControlParamsOptionSet SpendControlOptions = SessionBudgetControlParamsOptionSet.Create(@"spend-control");
      private static Option<string?> Input { get; } = new(@"--input")
      {
          Description = "Load request JSON from a file path, '-' for stdin, or an inline JSON object/array string.",
      };

      private static Option<string?> RequestJson { get; } = new(@"--request-json")
      {
          Description = "Request body as JSON.",
          Hidden = true,
      };

      private static Option<string?> RequestFile { get; } = new(@"--request-file")
      {
          Description = "Path to a JSON request file, or '-' for stdin.",
          Hidden = true,
      };

                    private static string FormatResponse(ParseResult parseResult, global::tryAGI.OpenAI.SessionResource value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::tryAGI.OpenAI.SessionResource value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"update-agent-session", @"Update an agent session
Updates session tools, vaults, metadata, model, reasoning effort, service tier, or the default prompt cache lifetime. Model settings apply to subsequent turns. Omitted fields are unchanged. See [managing sessions](https://developers.openai.com/api/docs/guides/agents-api/sessions/manage).");
                        command.Arguments.Add(SessionId);
                        command.Options.Add(AccessPrograms);
                        command.Options.Add(VaultIds);
                        command.Options.Add(Review);
                        command.Options.Add(Agent);
                        command.Options.Add(Metadata);                        command.Options.Add(ExpiresAfterOptions.Anchor);
                        command.Options.Add(ExpiresAfterOptions.Minutes);                        command.Options.Add(PromptCacheOptionsOptions.Ttl);                        command.Options.Add(SpendControlOptions.Limit);
          command.Options.Add(Input);
          command.Options.Add(RequestJson);
          command.Options.Add(RequestFile);
          command.Validators.Add(result =>
          {
              var hasInput = result.GetResult(Input) is not null;
              var hasRequestJson = result.GetResult(RequestJson) is not null;
              var hasRequestFile = result.GetResult(RequestFile) is not null;
              var specifiedCount = (hasInput ? 1 : 0) + (hasRequestJson ? 1 : 0) + (hasRequestFile ? 1 : 0);
              if (specifiedCount > 1)
              {
                  result.AddError(@"Specify at most one of --input, --request-json, or --request-file.");
              }
          });

        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::tryAGI.OpenAI.UpdateAgentSessionParams>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::tryAGI.OpenAI.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var sessionId = parseResult.GetRequiredValue(SessionId);
                        var accessPrograms = CliRuntime.WasSpecified(parseResult, AccessPrograms) ? parseResult.GetValue(AccessPrograms) : (__requestBase is { } __AccessProgramsBaseValue ? __AccessProgramsBaseValue.AccessPrograms : default);
                        var vaultIds = CliRuntime.WasSpecified(parseResult, VaultIds) ? parseResult.GetValue(VaultIds) : (__requestBase is { } __VaultIdsBaseValue ? __VaultIdsBaseValue.VaultIds : default);
                        var review = CliRuntime.WasSpecified(parseResult, Review) ? parseResult.GetValue(Review) : (__requestBase is { } __ReviewBaseValue ? __ReviewBaseValue.Review : default);
                        var agent = CliRuntime.WasSpecified(parseResult, Agent) ? parseResult.GetValue(Agent) : (__requestBase is { } __AgentBaseValue ? __AgentBaseValue.Agent : default);
                        var metadata = CliRuntime.WasSpecified(parseResult, Metadata) ? parseResult.GetValue(Metadata) : (__requestBase is { } __MetadataBaseValue ? __MetadataBaseValue.Metadata : default);

                        var __ExpiresAfterBase = __requestBase is { } __ExpiresAfterBaseValue ? __ExpiresAfterBaseValue.ExpiresAfter : default;                        var expiresAfterAnchor = parseResult.GetRequiredValue(ExpiresAfterOptions.Anchor);
                        var expiresAfterMinutes = parseResult.GetValue(ExpiresAfterOptions.Minutes);
                        var __ExpiresAfterSpecified = CliRuntime.WasSpecified(parseResult, ExpiresAfterOptions.Anchor) || CliRuntime.WasSpecified(parseResult, ExpiresAfterOptions.Minutes);
                        var expiresAfter =
                            __ExpiresAfterSpecified || __ExpiresAfterBase is not null
                                ? new global::tryAGI.OpenAI.SessionExpirationParam
                                {
	                                Anchor = expiresAfterAnchor,
                                Minutes = expiresAfterMinutes!,

                                }
                                : __ExpiresAfterBase;

                        var __PromptCacheOptionsBase = __requestBase is { } __PromptCacheOptionsBaseValue ? __PromptCacheOptionsBaseValue.PromptCacheOptions : default;                        var promptCacheOptionsTtl = CliRuntime.WasSpecified(parseResult, PromptCacheOptionsOptions.Ttl) ? parseResult.GetValue(PromptCacheOptionsOptions.Ttl) : (__PromptCacheOptionsBase is { } __PromptCacheOptionsttlBaseValue ? __PromptCacheOptionsttlBaseValue.Ttl : default);
                        var __PromptCacheOptionsSpecified = CliRuntime.WasSpecified(parseResult, PromptCacheOptionsOptions.Ttl);
                        var promptCacheOptions =
                            __PromptCacheOptionsSpecified || __PromptCacheOptionsBase is not null
                                ? new global::tryAGI.OpenAI.PromptCacheOptionsParam2
                                {
	                                Ttl = promptCacheOptionsTtl,

                                }
                                : __PromptCacheOptionsBase;

                        var __SpendControlBase = __requestBase is { } __SpendControlBaseValue ? __SpendControlBaseValue.SpendControl : default;                        var spendControlLimit = CliRuntime.WasSpecified(parseResult, SpendControlOptions.Limit) ? parseResult.GetValue(SpendControlOptions.Limit) : (__SpendControlBase is { } __SpendControllimitBaseValue ? __SpendControllimitBaseValue.Limit : default);
                        var __SpendControlSpecified = CliRuntime.WasSpecified(parseResult, SpendControlOptions.Limit);
                        var spendControl =
                            __SpendControlSpecified || __SpendControlBase is not null
                                ? new global::tryAGI.OpenAI.SessionBudgetControlParams
                                {
	                                Limit = spendControlLimit,

                                }
                                : __SpendControlBase;
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Agents.UpdateAgentSessionAsync(
                                    sessionId: sessionId,
                                    accessPrograms: accessPrograms,
                                    vaultIds: vaultIds,
                                    review: review,
                                    agent: agent,
                                    metadata: metadata,
                                    expiresAfter: expiresAfter,
                                    promptCacheOptions: promptCacheOptions,
                                    spendControl: spendControl,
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