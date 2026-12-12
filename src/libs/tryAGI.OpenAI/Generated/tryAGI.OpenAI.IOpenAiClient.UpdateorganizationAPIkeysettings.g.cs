#nullable enable

namespace tryAGI.OpenAI
{
    public partial interface IOpenAiClient
    {
        /// <summary>
        /// Update organization API key settings<br/>
        /// Update which project-attached keys can be created. Requires organization.read and organization.write. Omitted key types retain their current policy.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.OrganizationApiKeySettingsResource> UpdateorganizationAPIkeysettingsAsync(

            global::tryAGI.OpenAI.UpdateOrganizationApiKeySettingsBody request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update organization API key settings<br/>
        /// Update which project-attached keys can be created. Requires organization.read and organization.write. Omitted key types retain their current policy.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.AutoSDKHttpResponse<global::tryAGI.OpenAI.OrganizationApiKeySettingsResource>> UpdateorganizationAPIkeysettingsAsResponseAsync(

            global::tryAGI.OpenAI.UpdateOrganizationApiKeySettingsBody request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update organization API key settings<br/>
        /// Update which project-attached keys can be created. Requires organization.read and organization.write. Omitted key types retain their current policy.
        /// </summary>
        /// <param name="creation"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.OrganizationApiKeySettingsResource> UpdateorganizationAPIkeysettingsAsync(
            global::tryAGI.OpenAI.ApiKeyCreationSettingsInputParam creation,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}