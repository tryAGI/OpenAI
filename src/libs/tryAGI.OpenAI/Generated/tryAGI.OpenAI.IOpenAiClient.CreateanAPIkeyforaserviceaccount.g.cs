#nullable enable

namespace tryAGI.OpenAI
{
    public partial interface IOpenAiClient
    {
        /// <summary>
        /// Create an API key for a service account<br/>
        /// Creates an API key for a service account in the project.
        /// </summary>
        /// <param name="projectId">
        /// The ID of the project.
        /// </param>
        /// <param name="serviceAccountId">
        /// The ID of the service account.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.ServiceAccountApiKeyBody> CreateanAPIkeyforaserviceaccountAsync(
            string projectId,
            string serviceAccountId,

            global::tryAGI.OpenAI.CreateProjectServiceAccountApiKeyBody request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create an API key for a service account<br/>
        /// Creates an API key for a service account in the project.
        /// </summary>
        /// <param name="projectId">
        /// The ID of the project.
        /// </param>
        /// <param name="serviceAccountId">
        /// The ID of the service account.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.AutoSDKHttpResponse<global::tryAGI.OpenAI.ServiceAccountApiKeyBody>> CreateanAPIkeyforaserviceaccountAsResponseAsync(
            string projectId,
            string serviceAccountId,

            global::tryAGI.OpenAI.CreateProjectServiceAccountApiKeyBody request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create an API key for a service account<br/>
        /// Creates an API key for a service account in the project.
        /// </summary>
        /// <param name="projectId">
        /// The ID of the project.
        /// </param>
        /// <param name="serviceAccountId">
        /// The ID of the service account.
        /// </param>
        /// <param name="name">
        /// API key name.
        /// </param>
        /// <param name="scopes">
        /// API key scopes.
        /// </param>
        /// <param name="expiresInSeconds"></param>
        /// <param name="spendLimit"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.ServiceAccountApiKeyBody> CreateanAPIkeyforaserviceaccountAsync(
            string projectId,
            string serviceAccountId,
            string? name = default,
            global::System.Collections.Generic.IList<string>? scopes = default,
            int? expiresInSeconds = default,
            global::tryAGI.OpenAI.CreateSpendLimitParams? spendLimit = default,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}