#nullable enable

namespace tryAGI.OpenAI
{
    public partial interface IProjectsClient
    {
        /// <summary>
        /// List project API keys<br/>
        /// Returns a list of API keys in the project. Use `status` to list active,<br/>
        /// inactive, or all retained keys. Inactive keys include expired, disabled,<br/>
        /// and revoked keys. Omitting `status` preserves the existing results and<br/>
        /// ordering, which can include expired keys.<br/>
        /// Status-filtered lists may take time to reflect changes, including revocations.<br/>
        /// Keep filters unchanged between pages; each page is a separate read. To check<br/>
        /// a known key's current retained metadata, use the retrieve endpoint with<br/>
        /// `include_disabled=true`. Keys whose owner or redacted value is no longer<br/>
        /// retained are omitted.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="after"></param>
        /// <param name="ownerProjectAccess"></param>
        /// <param name="status"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.ProjectApiKeyListResponse> ListProjectApiKeysAsync(
            string projectId,
            int? limit = default,
            string? after = default,
            global::tryAGI.OpenAI.ListProjectApiKeysOwnerProjectAccess? ownerProjectAccess = default,
            global::tryAGI.OpenAI.ProjectApiKeyStatusFilter? status = default,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List project API keys<br/>
        /// Returns a list of API keys in the project. Use `status` to list active,<br/>
        /// inactive, or all retained keys. Inactive keys include expired, disabled,<br/>
        /// and revoked keys. Omitting `status` preserves the existing results and<br/>
        /// ordering, which can include expired keys.<br/>
        /// Status-filtered lists may take time to reflect changes, including revocations.<br/>
        /// Keep filters unchanged between pages; each page is a separate read. To check<br/>
        /// a known key's current retained metadata, use the retrieve endpoint with<br/>
        /// `include_disabled=true`. Keys whose owner or redacted value is no longer<br/>
        /// retained are omitted.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="after"></param>
        /// <param name="ownerProjectAccess"></param>
        /// <param name="status"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.AutoSDKHttpResponse<global::tryAGI.OpenAI.ProjectApiKeyListResponse>> ListProjectApiKeysAsResponseAsync(
            string projectId,
            int? limit = default,
            string? after = default,
            global::tryAGI.OpenAI.ListProjectApiKeysOwnerProjectAccess? ownerProjectAccess = default,
            global::tryAGI.OpenAI.ProjectApiKeyStatusFilter? status = default,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Wraps ListProjectApiKeysAsync as an IAsyncEnumerable&lt;global::tryAGI.OpenAI.ProjectApiKey&gt; that auto-pages over the response.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="ownerProjectAccess"></param>
        /// <param name="status"></param>
        /// <param name="after">Initial cursor to start enumerating from. Defaults to null (first page).</param>
        /// <param name="cancellationToken"></param>
        global::System.Collections.Generic.IAsyncEnumerable<global::tryAGI.OpenAI.ProjectApiKey> ListProjectApiKeysAutoPagingAsync(
            string projectId,             int? limit = default,
            global::tryAGI.OpenAI.ListProjectApiKeysOwnerProjectAccess? ownerProjectAccess = default,
            global::tryAGI.OpenAI.ProjectApiKeyStatusFilter? status = default,
            string? after = null,
            global::System.Threading.CancellationToken cancellationToken = default);

    }
}