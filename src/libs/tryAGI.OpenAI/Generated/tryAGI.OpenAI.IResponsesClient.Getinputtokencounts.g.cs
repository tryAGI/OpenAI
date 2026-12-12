#nullable enable

namespace tryAGI.OpenAI
{
    public partial interface IResponsesClient
    {
        /// <summary>
        /// Get input token counts<br/>
        /// Returns input token counts of the request.<br/>
        /// Returns an object with `object` set to `response.input_tokens` and an `input_tokens` count.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.TokenCountsResource> GetinputtokencountsAsync(

            global::tryAGI.OpenAI.TokenCountsBody request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get input token counts<br/>
        /// Returns input token counts of the request.<br/>
        /// Returns an object with `object` set to `response.input_tokens` and an `input_tokens` count.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.AutoSDKHttpResponse<global::tryAGI.OpenAI.TokenCountsResource>> GetinputtokencountsAsResponseAsync(

            global::tryAGI.OpenAI.TokenCountsBody request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get input token counts<br/>
        /// Returns input token counts of the request.<br/>
        /// Returns an object with `object` set to `response.input_tokens` and an `input_tokens` count.
        /// </summary>
        /// <param name="model"></param>
        /// <param name="accessPrograms">
        /// Access-program settings to use when counting input tokens.
        /// </param>
        /// <param name="input"></param>
        /// <param name="previousResponseId"></param>
        /// <param name="tools"></param>
        /// <param name="text"></param>
        /// <param name="reasoning"></param>
        /// <param name="instructions"></param>
        /// <param name="personality">
        /// A model-owned style preset to apply to this request. Omit this parameter to use the model's default style. Supported values may expand over time. Values must be at most 64 characters.
        /// </param>
        /// <param name="conversation"></param>
        /// <param name="toolChoice"></param>
        /// <param name="parallelToolCalls"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.TokenCountsResource> GetinputtokencountsAsync(
            string? model = default,
            global::tryAGI.OpenAI.TokenCountAccessProgramsParam? accessPrograms = default,
            global::tryAGI.OpenAI.OneOf<string, global::System.Collections.Generic.IList<global::tryAGI.OpenAI.InputItem>>? input = default,
            string? previousResponseId = default,
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponseContextTool>? tools = default,
            global::tryAGI.OpenAI.ResponseTextParam? text = default,
            global::tryAGI.OpenAI.Reasoning? reasoning = default,
            string? instructions = default,
            global::tryAGI.OpenAI.PersonalityEnum? personality = default,
            global::tryAGI.OpenAI.ConversationParam? conversation = default,
            global::tryAGI.OpenAI.ToolChoiceParam? toolChoice = default,
            bool? parallelToolCalls = default,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}