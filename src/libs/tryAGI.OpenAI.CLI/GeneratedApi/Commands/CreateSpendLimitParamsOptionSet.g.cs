#nullable enable

using System.CommandLine;

namespace tryAGI.OpenAI.Cli.GeneratedApi.Commands;

internal sealed record CreateSpendLimitParamsOptionSet(
    Option<int> ThresholdAmount,
                     Option<global::tryAGI.OpenAI.CreateSpendLimitParamsCurrency> Currency,
                     Option<global::tryAGI.OpenAI.CreateSpendLimitParamsInterval> Interval)
{
    public static CreateSpendLimitParamsOptionSet Create(string? prefix = null)
    {
        var normalizedPrefix = string.IsNullOrWhiteSpace(prefix)
            ? string.Empty
            : prefix.Trim().Trim('-') + "-";
        return new CreateSpendLimitParamsOptionSet(
                        ThresholdAmount: new Option<int>($"--{normalizedPrefix}threshold-amount")
                {
                    Description = @"The monthly hard spend limit amount, in USD cents.",
                    Required = true,
                },
                Currency: new Option<global::tryAGI.OpenAI.CreateSpendLimitParamsCurrency>($"--{normalizedPrefix}currency")
                {
                    Description = @"The currency for the threshold amount. Currently, only `USD` is supported.",
                    DefaultValueFactory = _ => global::tryAGI.OpenAI.CreateSpendLimitParamsCurrency.Usd,
                },
                Interval: new Option<global::tryAGI.OpenAI.CreateSpendLimitParamsInterval>($"--{normalizedPrefix}interval")
                {
                    Description = @"The time interval for evaluating spend against the threshold. Currently, only `month` is supported.",
                    DefaultValueFactory = _ => global::tryAGI.OpenAI.CreateSpendLimitParamsInterval.Month,
                }
        );
    }
}