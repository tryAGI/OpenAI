#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace tryAGI.OpenAI.Cli.GeneratedApi.Commands;

internal static partial class CreateanAPIkeyforaserviceaccountCommandApiCommand
{
    private static Argument<string> ProjectId { get; } = new(
        name: @"project-id")
    {
        Description = @"The ID of the project.",
    };

    private static Argument<string> ServiceAccountId { get; } = new(
        name: @"service-account-id")
    {
        Description = @"The ID of the service account.",
    };

    private static Option<string?> NameOption { get; } = new(
        name: @"--name")
    {
        Description = @"API key name.",
    };

    private static Option<global::System.Collections.Generic.IList<string>?> Scopes { get; } = new(
        name: @"--scopes")
    {
        Description = @"API key scopes.",
    };

    private static Option<int?> ExpiresInSeconds { get; } = new(
        name: @"--expires-in-seconds")
    {
        Description = @"",
    };
    private static readonly CreateSpendLimitParamsOptionSet SpendLimitOptions = CreateSpendLimitParamsOptionSet.Create(@"spend-limit");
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

                    private static string FormatResponse(ParseResult parseResult, global::tryAGI.OpenAI.ServiceAccountApiKeyBody value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::tryAGI.OpenAI.ServiceAccountApiKeyBody value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"createan-apikeyforaserviceaccount", @"Create an API key for a service account
Creates an API key for a service account in the project.");
                        command.Arguments.Add(ProjectId);
                        command.Arguments.Add(ServiceAccountId);
                        command.Options.Add(NameOption);
                        command.Options.Add(Scopes);
                        command.Options.Add(ExpiresInSeconds);                        command.Options.Add(SpendLimitOptions.ThresholdAmount);
                        command.Options.Add(SpendLimitOptions.Currency);
                        command.Options.Add(SpendLimitOptions.Interval);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::tryAGI.OpenAI.CreateProjectServiceAccountApiKeyBody>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::tryAGI.OpenAI.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var projectId = parseResult.GetRequiredValue(ProjectId);
                        var serviceAccountId = parseResult.GetRequiredValue(ServiceAccountId);
                        var name = CliRuntime.WasSpecified(parseResult, NameOption) ? parseResult.GetValue(NameOption) : (__requestBase is { } __NameBaseValue ? __NameBaseValue.Name : default);
                        var scopes = CliRuntime.WasSpecified(parseResult, Scopes) ? parseResult.GetValue(Scopes) : (__requestBase is { } __ScopesBaseValue ? __ScopesBaseValue.Scopes : default);
                        var expiresInSeconds = CliRuntime.WasSpecified(parseResult, ExpiresInSeconds) ? parseResult.GetValue(ExpiresInSeconds) : (__requestBase is { } __ExpiresInSecondsBaseValue ? __ExpiresInSecondsBaseValue.ExpiresInSeconds : default);

                        var __SpendLimitBase = __requestBase is { } __SpendLimitBaseValue ? __SpendLimitBaseValue.SpendLimit : default;                        var spendLimitThresholdAmount = parseResult.GetValue(SpendLimitOptions.ThresholdAmount);
                        var spendLimitCurrency = parseResult.GetRequiredValue(SpendLimitOptions.Currency);
                        var spendLimitInterval = parseResult.GetRequiredValue(SpendLimitOptions.Interval);
                        var __SpendLimitSpecified = CliRuntime.WasSpecified(parseResult, SpendLimitOptions.ThresholdAmount) || CliRuntime.WasSpecified(parseResult, SpendLimitOptions.Currency) || CliRuntime.WasSpecified(parseResult, SpendLimitOptions.Interval);
                        var spendLimit =
                            __SpendLimitSpecified || __SpendLimitBase is not null
                                ? new global::tryAGI.OpenAI.CreateSpendLimitParams
                                {
	                                ThresholdAmount = spendLimitThresholdAmount!,
                                Currency = spendLimitCurrency,
                                Interval = spendLimitInterval,

                                }
                                : __SpendLimitBase;
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.CreateanAPIkeyforaserviceaccountAsync(
                                    projectId: projectId,
                                    serviceAccountId: serviceAccountId,
                                    name: name,
                                    scopes: scopes,
                                    expiresInSeconds: expiresInSeconds,
                                    spendLimit: spendLimit,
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