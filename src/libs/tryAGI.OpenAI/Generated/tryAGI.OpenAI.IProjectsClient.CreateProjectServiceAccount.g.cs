#nullable enable

namespace tryAGI.OpenAI
{
    public partial interface IProjectsClient
    {
        /// <summary>
        /// Create project service account<br/>
        /// Creates a new service account in the project. By default, this also returns an unredacted API key for the service account.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.ProjectServiceAccountCreateResponse> CreateProjectServiceAccountAsync(
            string projectId,

            global::tryAGI.OpenAI.ProjectServiceAccountCreateRequest request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create project service account<br/>
        /// Creates a new service account in the project. By default, this also returns an unredacted API key for the service account.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.AutoSDKHttpResponse<global::tryAGI.OpenAI.ProjectServiceAccountCreateResponse>> CreateProjectServiceAccountAsResponseAsync(
            string projectId,

            global::tryAGI.OpenAI.ProjectServiceAccountCreateRequest request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create project service account<br/>
        /// Creates a new service account in the project. By default, this also returns an unredacted API key for the service account.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="spendLimit"></param>
        /// <param name="name">
        /// The name of the service account being created.
        /// </param>
        /// <param name="createServiceAccountOnly"></param>
        /// <param name="expiresInSeconds">
        /// Number of seconds until the initial API key expires. If omitted or null, the key does not expire unless the effective organization or project policy requires an expiration. When a policy sets a maximum lifetime, this value must be provided and must not exceed that limit. A non-null value cannot be used when `create_service_account_only` is true.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.ProjectServiceAccountCreateResponse> CreateProjectServiceAccountAsync(
            string projectId,
            string name,
            global::tryAGI.OpenAI.CreateSpendLimitParams? spendLimit = default,
            bool? createServiceAccountOnly = default,
            int? expiresInSeconds = default,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}