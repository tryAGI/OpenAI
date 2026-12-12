#nullable enable

namespace tryAGI.OpenAI
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// Update a memory note<br/>
        /// Update a memory note.
        /// </summary>
        /// <param name="storeId"></param>
        /// <param name="noteId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.MemoryNoteResource> UpdateMemoryNoteAsync(
            string storeId,
            string noteId,

            global::tryAGI.OpenAI.UpdateNoteParams request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a memory note<br/>
        /// Update a memory note.
        /// </summary>
        /// <param name="storeId"></param>
        /// <param name="noteId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.AutoSDKHttpResponse<global::tryAGI.OpenAI.MemoryNoteResource>> UpdateMemoryNoteAsResponseAsync(
            string storeId,
            string noteId,

            global::tryAGI.OpenAI.UpdateNoteParams request,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a memory note<br/>
        /// Update a memory note.
        /// </summary>
        /// <param name="storeId"></param>
        /// <param name="noteId"></param>
        /// <param name="content"></param>
        /// <param name="expectedRevision"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.MemoryNoteResource> UpdateMemoryNoteAsync(
            string storeId,
            string noteId,
            string content,
            long expectedRevision,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}