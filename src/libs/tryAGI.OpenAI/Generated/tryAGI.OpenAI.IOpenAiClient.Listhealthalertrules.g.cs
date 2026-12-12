#nullable enable

namespace tryAGI.OpenAI
{
    public partial interface IOpenAiClient
    {
        /// <summary>
        /// List health alert rules<br/>
        /// List organization-owned health alert rules. Follow next even when a page has no data.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="enabled"></param>
        /// <param name="limit"></param>
        /// <param name="page"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.HealthAlertRulePageResource> ListhealthalertrulesAsync(
            global::tryAGI.OpenAI.RuleType? type = default,
            bool? enabled = default,
            int? limit = default,
            string? page = default,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List health alert rules<br/>
        /// List organization-owned health alert rules. Follow next even when a page has no data.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="enabled"></param>
        /// <param name="limit"></param>
        /// <param name="page"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.AutoSDKHttpResponse<global::tryAGI.OpenAI.HealthAlertRulePageResource>> ListhealthalertrulesAsResponseAsync(
            global::tryAGI.OpenAI.RuleType? type = default,
            bool? enabled = default,
            int? limit = default,
            string? page = default,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}