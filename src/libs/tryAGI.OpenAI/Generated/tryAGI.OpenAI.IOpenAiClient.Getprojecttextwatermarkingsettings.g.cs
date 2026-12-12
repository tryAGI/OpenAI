#nullable enable

namespace tryAGI.OpenAI
{
    public partial interface IOpenAiClient
    {
        /// <summary>
        /// Get project text watermarking settings<br/>
        /// Get a project's effective text watermarking model selection. If the project cannot see all selected fine-tuned models, the read fails with HTTP 409 and `error.code` set to `text_watermarking_selection_incomplete`. Restore access to read the full list. The saved selection stays intact. Available only to organizations enabled for text watermarking. Otherwise, returns HTTP 403 with code text_watermarking_unavailable, even with a valid Admin API key.
        /// </summary>
        /// <param name="projectId">
        /// Example: proj_123
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.ProjectTextWatermarkingResource> GetprojecttextwatermarkingsettingsAsync(
            string projectId,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get project text watermarking settings<br/>
        /// Get a project's effective text watermarking model selection. If the project cannot see all selected fine-tuned models, the read fails with HTTP 409 and `error.code` set to `text_watermarking_selection_incomplete`. Restore access to read the full list. The saved selection stays intact. Available only to organizations enabled for text watermarking. Otherwise, returns HTTP 403 with code text_watermarking_unavailable, even with a valid Admin API key.
        /// </summary>
        /// <param name="projectId">
        /// Example: proj_123
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.AutoSDKHttpResponse<global::tryAGI.OpenAI.ProjectTextWatermarkingResource>> GetprojecttextwatermarkingsettingsAsResponseAsync(
            string projectId,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}