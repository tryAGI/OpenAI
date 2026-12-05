
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class HistoryStoreSessionList
    {
        /// <summary>
        /// Default Value: page
        /// </summary>
        /// <default>global::tryAGI.OpenAI.HistoryStoreSessionListObject.Page</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.HistoryStoreSessionListObjectJsonConverter))]
        public global::tryAGI.OpenAI.HistoryStoreSessionListObject Object { get; set; } = global::tryAGI.OpenAI.HistoryStoreSessionListObject.Page;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionResource> Data { get; set; }

        /// <summary>
        /// Pass this cursor as page to continue scanning. Null means the scan is complete.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next")]
        public string? Next { get; set; }

        /// <summary>
        /// More candidates remain to check. A page can contain fewer than limit results or be empty.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_more")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HasMore { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="HistoryStoreSessionList" /> class.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="hasMore">
        /// More candidates remain to check. A page can contain fewer than limit results or be empty.
        /// </param>
        /// <param name="next">
        /// Pass this cursor as page to continue scanning. Null means the scan is complete.
        /// </param>
        /// <param name="object">
        /// Default Value: page
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public HistoryStoreSessionList(
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionResource> data,
            bool hasMore,
            string? next,
            global::tryAGI.OpenAI.HistoryStoreSessionListObject @object = global::tryAGI.OpenAI.HistoryStoreSessionListObject.Page)
        {
            this.Object = @object;
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
            this.Next = next;
            this.HasMore = hasMore;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="HistoryStoreSessionList" /> class.
        /// </summary>
        public HistoryStoreSessionList()
        {
        }

    }
}