#nullable enable

namespace tryAGI.OpenAI
{
    public partial interface IProjectsClient
    {
        /// <summary>
        /// Update project API key<br/>
        /// Updates the scopes, expiration, or monthly hard spend limit of an existing<br/>
        /// project API key, including keys owned by service accounts. Requires<br/>
        /// permission to write project API keys.<br/>
        /// Provide at least one of `scopes`, `expires_in_seconds`, or `spend_limit`.<br/>
        /// Omitted fields stay unchanged. Set `spend_limit` to `null` to remove the limit.<br/>
        /// `scopes` replaces the key's scope restrictions using the same scope identifiers<br/>
        /// as the dashboard. An empty array means All permissions, subject to the owner's<br/>
        /// effective access; it does not mean no access. Use `["api.all.read"]` for read-only<br/>
        /// access or specific scopes such as `["api.files.read"]` for restricted access.<br/>
        /// This does not change user or service-account roles or grant admin permissions.<br/>
        /// Scope changes follow the same authentication-cache propagation as dashboard edits.<br/>
        /// Provide `expires_in_seconds` to set the expiration relative to this request.<br/>
        /// The value must satisfy the organization's and project's expiry policies.<br/>
        /// Expired keys cannot be updated. Retrying resets the expiration relative to<br/>
        /// the new request. The response contains only the redacted key, not its secret.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="apiKeyId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.ProjectApiKey> UpdateProjectApiKeyAsync(
            string projectId,
            string apiKeyId,

            global::tryAGI.OpenAI.UpdateProjectApiKeyBody request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update project API key<br/>
        /// Updates the scopes, expiration, or monthly hard spend limit of an existing<br/>
        /// project API key, including keys owned by service accounts. Requires<br/>
        /// permission to write project API keys.<br/>
        /// Provide at least one of `scopes`, `expires_in_seconds`, or `spend_limit`.<br/>
        /// Omitted fields stay unchanged. Set `spend_limit` to `null` to remove the limit.<br/>
        /// `scopes` replaces the key's scope restrictions using the same scope identifiers<br/>
        /// as the dashboard. An empty array means All permissions, subject to the owner's<br/>
        /// effective access; it does not mean no access. Use `["api.all.read"]` for read-only<br/>
        /// access or specific scopes such as `["api.files.read"]` for restricted access.<br/>
        /// This does not change user or service-account roles or grant admin permissions.<br/>
        /// Scope changes follow the same authentication-cache propagation as dashboard edits.<br/>
        /// Provide `expires_in_seconds` to set the expiration relative to this request.<br/>
        /// The value must satisfy the organization's and project's expiry policies.<br/>
        /// Expired keys cannot be updated. Retrying resets the expiration relative to<br/>
        /// the new request. The response contains only the redacted key, not its secret.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="apiKeyId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.AutoSDKHttpResponse<global::tryAGI.OpenAI.ProjectApiKey>> UpdateProjectApiKeyAsResponseAsync(
            string projectId,
            string apiKeyId,

            global::tryAGI.OpenAI.UpdateProjectApiKeyBody request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update project API key<br/>
        /// Updates the scopes, expiration, or monthly hard spend limit of an existing<br/>
        /// project API key, including keys owned by service accounts. Requires<br/>
        /// permission to write project API keys.<br/>
        /// Provide at least one of `scopes`, `expires_in_seconds`, or `spend_limit`.<br/>
        /// Omitted fields stay unchanged. Set `spend_limit` to `null` to remove the limit.<br/>
        /// `scopes` replaces the key's scope restrictions using the same scope identifiers<br/>
        /// as the dashboard. An empty array means All permissions, subject to the owner's<br/>
        /// effective access; it does not mean no access. Use `["api.all.read"]` for read-only<br/>
        /// access or specific scopes such as `["api.files.read"]` for restricted access.<br/>
        /// This does not change user or service-account roles or grant admin permissions.<br/>
        /// Scope changes follow the same authentication-cache propagation as dashboard edits.<br/>
        /// Provide `expires_in_seconds` to set the expiration relative to this request.<br/>
        /// The value must satisfy the organization's and project's expiry policies.<br/>
        /// Expired keys cannot be updated. Retrying resets the expiration relative to<br/>
        /// the new request. The response contains only the redacted key, not its secret.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="apiKeyId"></param>
        /// <param name="spendLimit"></param>
        /// <param name="expiresInSeconds">
        /// Number of seconds from this request until the API key expires. Must comply with the organization and project expiry policies. Expired keys cannot be updated. Retrying resets the expiry relative to the new request. Omit to keep the current expiration.
        /// </param>
        /// <param name="scopes">
        /// Replace the API key scope restrictions. Omit to leave scopes unchanged. An empty array removes key restrictions (All permissions), subject to the owner's effective permissions. Use ["api.all.read"] for read-only access. Scopes do not change the owner's roles or grant administrative permissions.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.ProjectApiKey> UpdateProjectApiKeyAsync(
            string projectId,
            string apiKeyId,
            global::tryAGI.OpenAI.UpdateProjectKeySpendLimitParams? spendLimit = default,
            int? expiresInSeconds = default,
            global::System.Collections.Generic.IList<string>? scopes = default,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}