#nullable enable

namespace tryAGI.OpenAI
{
    public partial interface IOpenAiClient
    {
        /// <summary>
        /// Update organization text watermarking settings<br/>
        /// Replace the organization's default text watermarking model selection. The bare model ID covers every `service_tier` except `ultrafast`, including `default`, `flex`, `fast`, and `priority`. For `auto`, the resolved tier determines the selection. To enable both regular and ultrafast requests where supported, send `{"enabled_model_ids": ["gpt-5.6-sol", "gpt-5.6-sol (ultrafast)"]}`. Use the suffix only in watermarking settings. Keep the bare model ID in generation requests. Available only to organizations enabled for text watermarking. Otherwise, returns HTTP 403 with code text_watermarking_unavailable, even with a valid Admin API key.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.OrganizationTextWatermarkingResource> UpdateorganizationtextwatermarkingsettingsAsync(

            global::tryAGI.OpenAI.UpdateOrganizationTextWatermarkingBody request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update organization text watermarking settings<br/>
        /// Replace the organization's default text watermarking model selection. The bare model ID covers every `service_tier` except `ultrafast`, including `default`, `flex`, `fast`, and `priority`. For `auto`, the resolved tier determines the selection. To enable both regular and ultrafast requests where supported, send `{"enabled_model_ids": ["gpt-5.6-sol", "gpt-5.6-sol (ultrafast)"]}`. Use the suffix only in watermarking settings. Keep the bare model ID in generation requests. Available only to organizations enabled for text watermarking. Otherwise, returns HTTP 403 with code text_watermarking_unavailable, even with a valid Admin API key.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.AutoSDKHttpResponse<global::tryAGI.OpenAI.OrganizationTextWatermarkingResource>> UpdateorganizationtextwatermarkingsettingsAsResponseAsync(

            global::tryAGI.OpenAI.UpdateOrganizationTextWatermarkingBody request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update organization text watermarking settings<br/>
        /// Replace the organization's default text watermarking model selection. The bare model ID covers every `service_tier` except `ultrafast`, including `default`, `flex`, `fast`, and `priority`. For `auto`, the resolved tier determines the selection. To enable both regular and ultrafast requests where supported, send `{"enabled_model_ids": ["gpt-5.6-sol", "gpt-5.6-sol (ultrafast)"]}`. Use the suffix only in watermarking settings. Keep the bare model ID in generation requests. Available only to organizations enabled for text watermarking. Otherwise, returns HTTP 403 with code text_watermarking_unavailable, even with a valid Admin API key.
        /// </summary>
        /// <param name="enabledModelIds">
        /// Replace the selected model IDs. An empty list disables watermarking. Accepts at most 100 distinct model IDs; duplicates are ignored.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.OrganizationTextWatermarkingResource> UpdateorganizationtextwatermarkingsettingsAsync(
            global::System.Collections.Generic.IList<string>? enabledModelIds = default,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}