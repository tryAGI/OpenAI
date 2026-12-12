#nullable enable

namespace tryAGI.OpenAI
{
    public partial interface IOpenAiClient
    {
        /// <summary>
        /// Get organization text watermarking settings<br/>
        /// Get the organization's default text watermarking model selection. Available only to organizations enabled for text watermarking. Otherwise, returns HTTP 403 with code text_watermarking_unavailable, even with a valid Admin API key.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.OrganizationTextWatermarkingResource> GetorganizationtextwatermarkingsettingsAsync(
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get organization text watermarking settings<br/>
        /// Get the organization's default text watermarking model selection. Available only to organizations enabled for text watermarking. Otherwise, returns HTTP 403 with code text_watermarking_unavailable, even with a valid Admin API key.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.AutoSDKHttpResponse<global::tryAGI.OpenAI.OrganizationTextWatermarkingResource>> GetorganizationtextwatermarkingsettingsAsResponseAsync(
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}