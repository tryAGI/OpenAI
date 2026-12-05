#nullable enable

namespace tryAGI.OpenAI
{
    public partial interface IOpenAiClient
    {
        /// <summary>
        /// Update a project health alert rule<br/>
        /// Update a project-owned health alert rule using its current version. Omitted fields are preserved.
        /// </summary>
        /// <param name="alertRuleId"></param>
        /// <param name="projectId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.HealthAlertRuleResource> UpdateaprojecthealthalertruleAsync(
            string alertRuleId,
            string projectId,

            global::tryAGI.OpenAI.UpdateHealthAlertRuleBody request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a project health alert rule<br/>
        /// Update a project-owned health alert rule using its current version. Omitted fields are preserved.
        /// </summary>
        /// <param name="alertRuleId"></param>
        /// <param name="projectId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.AutoSDKHttpResponse<global::tryAGI.OpenAI.HealthAlertRuleResource>> UpdateaprojecthealthalertruleAsResponseAsync(
            string alertRuleId,
            string projectId,

            global::tryAGI.OpenAI.UpdateHealthAlertRuleBody request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a project health alert rule<br/>
        /// Update a project-owned health alert rule using its current version. Omitted fields are preserved.
        /// </summary>
        /// <param name="alertRuleId"></param>
        /// <param name="projectId"></param>
        /// <param name="expectedVersion"></param>
        /// <param name="name"></param>
        /// <param name="enabled"></param>
        /// <param name="condition">
        /// Update settings for the current condition type. To change the type, create a new alert rule.
        /// </param>
        /// <param name="filters"></param>
        /// <param name="notifications">
        /// Partially update notification settings. Omitted channels and fields retain their current values. An empty object resets both channels to disabled.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.HealthAlertRuleResource> UpdateaprojecthealthalertruleAsync(
            string alertRuleId,
            string projectId,
            int expectedVersion,
            string? name = default,
            bool? enabled = default,
            global::tryAGI.OpenAI.Condition3? condition = default,
            global::tryAGI.OpenAI.AlertRuleFiltersParams? filters = default,
            global::tryAGI.OpenAI.UpdateAlertRuleNotificationsParams? notifications = default,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}