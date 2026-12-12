
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateResponseVariant2
    {
        /// <summary>
        /// Text, image, file, audio, or video inputs used to generate a response. Audio parts are<br/>
        /// accepted only in a user message's content array. For each `input_audio` part,<br/>
        /// supply exactly one of `audio_url` (a base64 data URL) or `file_id` (an uploaded<br/>
        /// audio file). Remote audio URLs are not supported. For video, set the same<br/>
        /// `execution` on `video_read` and each new `input_video_reference`. Use `file_id`<br/>
        /// for server execution or `video_id` for client execution.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.InputParamJsonConverter))]
        public global::tryAGI.OpenAI.InputParam? Input { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateResponseVariant2" /> class.
        /// </summary>
        /// <param name="input">
        /// Text, image, file, audio, or video inputs used to generate a response. Audio parts are<br/>
        /// accepted only in a user message's content array. For each `input_audio` part,<br/>
        /// supply exactly one of `audio_url` (a base64 data URL) or `file_id` (an uploaded<br/>
        /// audio file). Remote audio URLs are not supported. For video, set the same<br/>
        /// `execution` on `video_read` and each new `input_video_reference`. Use `file_id`<br/>
        /// for server execution or `video_id` for client execution.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateResponseVariant2(
            global::tryAGI.OpenAI.InputParam? input)
        {
            this.Input = input;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateResponseVariant2" /> class.
        /// </summary>
        public CreateResponseVariant2()
        {
        }

    }
}