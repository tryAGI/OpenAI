#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace tryAGI.OpenAI.Cli.GeneratedApi.Commands;

internal static partial class CreateahealthalertruleCommandApiCommand
{
    private static Argument<string> NameOption { get; } = new(
        name: @"name")
    {
        Description = @"",
    };

    private static Option<global::tryAGI.OpenAI.Condition2> Condition { get; } = new(
        name: @"--condition")
    {
        Description = @"",
        Required = true,
    };

    private static Option<global::tryAGI.OpenAI.AlertRuleNotificationsParams?> Notifications { get; } = new(
        name: @"--notifications")
    {
        Description = @"",
    };
    private static readonly CreateHealthAlertRuleBodyOptionSet CreateHealthAlertRuleBodyOptionSetOptions = CreateHealthAlertRuleBodyOptionSet.Create();

    private static readonly AlertRuleFiltersParamsOptionSet FiltersOptions = AlertRuleFiltersParamsOptionSet.Create(@"filters");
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

                    private static string FormatResponse(ParseResult parseResult, global::tryAGI.OpenAI.HealthAlertRuleResource value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::tryAGI.OpenAI.HealthAlertRuleResource value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"createahealthalertrule", @"Create a health alert rule
Create an organization-owned health alert rule.");
                        command.Arguments.Add(NameOption);
                        command.Options.Add(Condition);
                        command.Options.Add(Notifications);                        command.Options.Add(CreateHealthAlertRuleBodyOptionSetOptions.Enabled);                        command.Options.Add(FiltersOptions.ObservabilityTags);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::tryAGI.OpenAI.CreateHealthAlertRuleBody>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::tryAGI.OpenAI.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var name = parseResult.GetRequiredValue(NameOption);
                        var condition = parseResult.GetRequiredValue(Condition);
                        var notifications = CliRuntime.WasSpecified(parseResult, Notifications) ? parseResult.GetValue(Notifications) : (__requestBase is { } __NotificationsBaseValue ? __NotificationsBaseValue.Notifications : default);                        var enabled = CliRuntime.WasSpecified(parseResult, CreateHealthAlertRuleBodyOptionSetOptions.Enabled) ? parseResult.GetValue(CreateHealthAlertRuleBodyOptionSetOptions.Enabled) : (__requestBase is { } __EnabledBaseValue ? __EnabledBaseValue.Enabled : default);

                        var __FiltersBase = __requestBase is { } __FiltersBaseValue ? __FiltersBaseValue.Filters : default;                        var filtersObservabilityTags = CliRuntime.WasSpecified(parseResult, FiltersOptions.ObservabilityTags) ? parseResult.GetValue(FiltersOptions.ObservabilityTags) : (__FiltersBase is { } __FiltersobservabilityTagsBaseValue ? __FiltersobservabilityTagsBaseValue.ObservabilityTags : default);
                        var __FiltersSpecified = CliRuntime.WasSpecified(parseResult, FiltersOptions.ObservabilityTags);
                        var filters =
                            __FiltersSpecified || __FiltersBase is not null
                                ? new global::tryAGI.OpenAI.AlertRuleFiltersParams
                                {
	                                ObservabilityTags = filtersObservabilityTags,

                                }
                                : __FiltersBase;
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.CreateahealthalertruleAsync(
                                    name: name,
                                    condition: condition,
                                    notifications: notifications,
                                    enabled: enabled,
                                    filters: filters,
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