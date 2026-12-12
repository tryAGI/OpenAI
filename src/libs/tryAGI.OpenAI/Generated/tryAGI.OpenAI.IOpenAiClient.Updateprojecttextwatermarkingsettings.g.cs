#nullable enable

namespace tryAGI.OpenAI
{
    public partial interface IOpenAiClient
    {
        /// <summary>
        /// Update project text watermarking settings<br/>
        /// Replace a project's text watermarking selection or restore the organization default. The bare model ID covers every `service_tier` except `ultrafast`, including `default`, `flex`, `fast`, and `priority`. For `auto`, the resolved tier determines the selection. To enable both regular and ultrafast requests where supported, send `{"enabled_model_ids": ["gpt-5.6-sol", "gpt-5.6-sol (ultrafast)"]}`. Use the suffix only in watermarking settings. Keep the bare model ID in generation requests. An empty object reads the current settings without changing them. If the project cannot see all selected fine-tuned models, the read fails with HTTP 409 and `error.code` set to `text_watermarking_selection_incomplete`. Restore access to read the full list. The saved selection stays intact. A concurrent write can also return HTTP 409 with a null error code. In that case, read the latest settings and retry. Available only to organizations enabled for text watermarking. Otherwise, returns HTTP 403 with code text_watermarking_unavailable, even with a valid Admin API key.
        /// </summary>
        /// <param name="projectId">
        /// Example: proj_123
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.ProjectTextWatermarkingResource> UpdateprojecttextwatermarkingsettingsAsync(
            string projectId,

            global::tryAGI.OpenAI.UpdateProjectTextWatermarkingBody request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update project text watermarking settings<br/>
        /// Replace a project's text watermarking selection or restore the organization default. The bare model ID covers every `service_tier` except `ultrafast`, including `default`, `flex`, `fast`, and `priority`. For `auto`, the resolved tier determines the selection. To enable both regular and ultrafast requests where supported, send `{"enabled_model_ids": ["gpt-5.6-sol", "gpt-5.6-sol (ultrafast)"]}`. Use the suffix only in watermarking settings. Keep the bare model ID in generation requests. An empty object reads the current settings without changing them. If the project cannot see all selected fine-tuned models, the read fails with HTTP 409 and `error.code` set to `text_watermarking_selection_incomplete`. Restore access to read the full list. The saved selection stays intact. A concurrent write can also return HTTP 409 with a null error code. In that case, read the latest settings and retry. Available only to organizations enabled for text watermarking. Otherwise, returns HTTP 403 with code text_watermarking_unavailable, even with a valid Admin API key.
        /// </summary>
        /// <param name="projectId">
        /// Example: proj_123
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.AutoSDKHttpResponse<global::tryAGI.OpenAI.ProjectTextWatermarkingResource>> UpdateprojecttextwatermarkingsettingsAsResponseAsync(
            string projectId,

            global::tryAGI.OpenAI.UpdateProjectTextWatermarkingBody request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update project text watermarking settings<br/>
        /// Replace a project's text watermarking selection or restore the organization default. The bare model ID covers every `service_tier` except `ultrafast`, including `default`, `flex`, `fast`, and `priority`. For `auto`, the resolved tier determines the selection. To enable both regular and ultrafast requests where supported, send `{"enabled_model_ids": ["gpt-5.6-sol", "gpt-5.6-sol (ultrafast)"]}`. Use the suffix only in watermarking settings. Keep the bare model ID in generation requests. An empty object reads the current settings without changing them. If the project cannot see all selected fine-tuned models, the read fails with HTTP 409 and `error.code` set to `text_watermarking_selection_incomplete`. Restore access to read the full list. The saved selection stays intact. A concurrent write can also return HTTP 409 with a null error code. In that case, read the latest settings and retry. Available only to organizations enabled for text watermarking. Otherwise, returns HTTP 403 with code text_watermarking_unavailable, even with a valid Admin API key.
        /// </summary>
        /// <param name="projectId">
        /// Example: proj_123
        /// </param>
        /// <param name="enabledModelIds">
        /// Replace the selected model IDs. An empty list disables watermarking. Accepts at most 100 distinct model IDs; duplicates are ignored.
        /// </param>
        /// <param name="source">
        /// Use organization_default to restore inheritance without enabled_model_ids. Use project_override with enabled_model_ids to create an override. A model list without source also creates an override.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.ProjectTextWatermarkingResource> UpdateprojecttextwatermarkingsettingsAsync(
            string projectId,
            global::System.Collections.Generic.IList<string>? enabledModelIds = default,
            global::tryAGI.OpenAI.ProjectTextWatermarkingSource? source = default,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}