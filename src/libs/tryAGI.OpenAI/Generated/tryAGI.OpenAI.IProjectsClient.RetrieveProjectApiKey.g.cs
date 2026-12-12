#nullable enable

namespace tryAGI.OpenAI
{
    public partial interface IProjectsClient
    {
        /// <summary>
        /// Retrieve project API key<br/>
        /// Retrieves an API key's current retained metadata in the project.<br/>
        /// Set `include_disabled=true` to retrieve disabled or revoked keys, or active<br/>
        /// keys whose owners have lost project access. Revoked keys return<br/>
        /// `status: "inactive"`. Without this option, existing not-found responses are<br/>
        /// preserved. Keys whose owner or redacted value is no longer retained return<br/>
        /// `404` even when `include_disabled=true`.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="apiKeyId"></param>
        /// <param name="includeDisabled">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.ProjectApiKey> RetrieveProjectApiKeyAsync(
            string projectId,
            string apiKeyId,
            bool? includeDisabled = default,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retrieve project API key<br/>
        /// Retrieves an API key's current retained metadata in the project.<br/>
        /// Set `include_disabled=true` to retrieve disabled or revoked keys, or active<br/>
        /// keys whose owners have lost project access. Revoked keys return<br/>
        /// `status: "inactive"`. Without this option, existing not-found responses are<br/>
        /// preserved. Keys whose owner or redacted value is no longer retained return<br/>
        /// `404` even when `include_disabled=true`.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="apiKeyId"></param>
        /// <param name="includeDisabled">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.AutoSDKHttpResponse<global::tryAGI.OpenAI.ProjectApiKey>> RetrieveProjectApiKeyAsResponseAsync(
            string projectId,
            string apiKeyId,
            bool? includeDisabled = default,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}