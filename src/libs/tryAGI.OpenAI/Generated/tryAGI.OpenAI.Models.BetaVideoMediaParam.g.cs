
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Timestamped frames and audio for a requested video interval.
    /// </summary>
    public sealed partial class BetaVideoMediaParam
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("frames")]
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.BetaVideoFrameParam>? Frames { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio")]
        public global::tryAGI.OpenAI.BetaVideoAudioParam? Audio { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_cache_breakpoint")]
        public global::tryAGI.OpenAI.BetaPromptCacheBreakpointParam? PromptCacheBreakpoint { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaVideoMediaParam" /> class.
        /// </summary>
        /// <param name="frames"></param>
        /// <param name="audio"></param>
        /// <param name="promptCacheBreakpoint"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaVideoMediaParam(
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.BetaVideoFrameParam>? frames,
            global::tryAGI.OpenAI.BetaVideoAudioParam? audio,
            global::tryAGI.OpenAI.BetaPromptCacheBreakpointParam? promptCacheBreakpoint)
        {
            this.Frames = frames;
            this.Audio = audio;
            this.PromptCacheBreakpoint = promptCacheBreakpoint;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaVideoMediaParam" /> class.
        /// </summary>
        public BetaVideoMediaParam()
        {
        }

    }
}