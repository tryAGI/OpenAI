#nullable enable

namespace tryAGI.OpenAI
{
    public partial interface IOpenAiClient
    {
        /// <summary>
        /// Delete a project health alert rule<br/>
        /// Delete a project-owned health alert rule using its current version.
        /// </summary>
        /// <param name="alertRuleId"></param>
        /// <param name="projectId"></param>
        /// <param name="expectedVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.DeletedHealthAlertRuleResource> DeleteaprojecthealthalertruleAsync(
            string alertRuleId,
            string projectId,
            int expectedVersion,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a project health alert rule<br/>
        /// Delete a project-owned health alert rule using its current version.
        /// </summary>
        /// <param name="alertRuleId"></param>
        /// <param name="projectId"></param>
        /// <param name="expectedVersion"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.AutoSDKHttpResponse<global::tryAGI.OpenAI.DeletedHealthAlertRuleResource>> DeleteaprojecthealthalertruleAsResponseAsync(
            string alertRuleId,
            string projectId,
            int expectedVersion,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}