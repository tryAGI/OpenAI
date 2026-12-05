#nullable enable

namespace tryAGI.OpenAI
{
    public partial interface IOpenAiClient
    {
        /// <summary>
        /// Create a project health alert rule<br/>
        /// Create a project-owned health alert rule. Project filters are bound to the URL project.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.HealthAlertRuleResource> CreateaprojecthealthalertruleAsync(
            string projectId,

            global::tryAGI.OpenAI.CreateHealthAlertRuleBody request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a project health alert rule<br/>
        /// Create a project-owned health alert rule. Project filters are bound to the URL project.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.AutoSDKHttpResponse<global::tryAGI.OpenAI.HealthAlertRuleResource>> CreateaprojecthealthalertruleAsResponseAsync(
            string projectId,

            global::tryAGI.OpenAI.CreateHealthAlertRuleBody request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a project health alert rule<br/>
        /// Create a project-owned health alert rule. Project filters are bound to the URL project.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="name"></param>
        /// <param name="condition"></param>
        /// <param name="enabled"></param>
        /// <param name="filters"></param>
        /// <param name="notifications"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.HealthAlertRuleResource> CreateaprojecthealthalertruleAsync(
            string projectId,
            string name,
            global::tryAGI.OpenAI.Condition2 condition,
            bool? enabled = default,
            global::tryAGI.OpenAI.AlertRuleFiltersParams? filters = default,
            global::tryAGI.OpenAI.AlertRuleNotificationsParams? notifications = default,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}