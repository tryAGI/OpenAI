#nullable enable

namespace tryAGI.OpenAI
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// Delete a memory note<br/>
        /// Delete a memory note.
        /// </summary>
        /// <param name="storeId"></param>
        /// <param name="noteId"></param>
        /// <param name="expectedRevision"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.DeletedMemoryResource> DeleteMemoryNoteAsync(
            string storeId,
            string noteId,
            long expectedRevision,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a memory note<br/>
        /// Delete a memory note.
        /// </summary>
        /// <param name="storeId"></param>
        /// <param name="noteId"></param>
        /// <param name="expectedRevision"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::tryAGI.OpenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::tryAGI.OpenAI.AutoSDKHttpResponse<global::tryAGI.OpenAI.DeletedMemoryResource>> DeleteMemoryNoteAsResponseAsync(
            string storeId,
            string noteId,
            long expectedRevision,
            global::tryAGI.OpenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}