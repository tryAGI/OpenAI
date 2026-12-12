#nullable enable

namespace tryAGI.OpenAI
{
    public partial interface IResponsesClient
    {
        /// <summary>
        /// Compact conversation<br/>
        /// Compact a conversation. Returns a compacted response object.<br/>
        /// Learn when and how to compact long-running conversations in the [conversation state guide](https://developers.openai.com/api/docs/guides/conversation-state#managing-the-context-window). For ZDR-compatible compaction details, see [Compaction (advanced)](https://developers.openai.com/api/docs/guides/conversation-state#compaction-advanced).
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.CompactResource> CompactconversationAsync(

            global::tryAGI.OpenAI.CompactResponseMethodPublicBody request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Compact conversation<br/>
        /// Compact a conversation. Returns a compacted response object.<br/>
        /// Learn when and how to compact long-running conversations in the [conversation state guide](https://developers.openai.com/api/docs/guides/conversation-state#managing-the-context-window). For ZDR-compatible compaction details, see [Compaction (advanced)](https://developers.openai.com/api/docs/guides/conversation-state#compaction-advanced).
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.AutoSDKHttpResponse<global::tryAGI.OpenAI.CompactResource>> CompactconversationAsResponseAsync(

            global::tryAGI.OpenAI.CompactResponseMethodPublicBody request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Compact conversation<br/>
        /// Compact a conversation. Returns a compacted response object.<br/>
        /// Learn when and how to compact long-running conversations in the [conversation state guide](https://developers.openai.com/api/docs/guides/conversation-state#managing-the-context-window). For ZDR-compatible compaction details, see [Compaction (advanced)](https://developers.openai.com/api/docs/guides/conversation-state#compaction-advanced).
        /// </summary>
        /// <param name="model">
        /// Model ID used to generate the response, like `gpt-6.3-astra`. OpenAI offers a wide range of models with different capabilities, performance characteristics, and price points. Refer to the [model guide](https://developers.openai.com/api/docs/models) to browse and compare available models.
        /// </param>
        /// <param name="input"></param>
        /// <param name="previousResponseId"></param>
        /// <param name="instructions"></param>
        /// <param name="safetyIdentifier"></param>
        /// <param name="tools"></param>
        /// <param name="reasoning"></param>
        /// <param name="image">
        /// Request level image options.
        /// </param>
        /// <param name="promptCacheKey"></param>
        /// <param name="promptCacheRetention"></param>
        /// <param name="promptCacheOptions"></param>
        /// <param name="serviceTier"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.CompactResource> CompactconversationAsync(
            global::tryAGI.OpenAI.ModelIdsCompaction? model = default,
            global::tryAGI.OpenAI.InputParam? input = default,
            string? previousResponseId = default,
            string? instructions = default,
            string? safetyIdentifier = default,
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.Tool>? tools = default,
            global::tryAGI.OpenAI.Reasoning? reasoning = default,
            global::tryAGI.OpenAI.ImageOptionsParam? image = default,
            string? promptCacheKey = default,
            global::tryAGI.OpenAI.PromptCacheRetentionEnum? promptCacheRetention = default,
            global::tryAGI.OpenAI.PromptCacheOptionsParam? promptCacheOptions = default,
            global::tryAGI.OpenAI.ServiceTierEnum? serviceTier = default,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}