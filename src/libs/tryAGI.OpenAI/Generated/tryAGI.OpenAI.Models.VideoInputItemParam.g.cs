#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A client or server video call or result in the input history.
    /// </summary>
    public readonly partial struct VideoInputItemParam : global::System.IEquatable<VideoInputItemParam>
    {
        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.VideoInputItemParamDiscriminatorType? Type { get; }

        /// <summary>
        /// A request to return the source video's metadata.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.VideoMetadataCallItemParam? VideoMetadataCall { get; init; }
#else
        public global::tryAGI.OpenAI.VideoMetadataCallItemParam? VideoMetadataCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VideoMetadataCall))]
#endif
        public bool IsVideoMetadataCall => VideoMetadataCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVideoMetadataCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.VideoMetadataCallItemParam? value)
        {
            value = VideoMetadataCall;
            return IsVideoMetadataCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.VideoMetadataCallItemParam PickVideoMetadataCall() => VideoMetadataCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VideoMetadataCall' but the value was {ToString()}.");

        /// <summary>
        /// A request to read an interval of video. Only completed calls can be replayed.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.VideoReadCallItemParam? VideoReadCall { get; init; }
#else
        public global::tryAGI.OpenAI.VideoReadCallItemParam? VideoReadCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VideoReadCall))]
#endif
        public bool IsVideoReadCall => VideoReadCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVideoReadCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.VideoReadCallItemParam? value)
        {
            value = VideoReadCall;
            return IsVideoReadCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.VideoReadCallItemParam PickVideoReadCall() => VideoReadCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VideoReadCall' but the value was {ToString()}.");

        /// <summary>
        /// Source video metadata or a diagnostic from a server metadata call.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.VideoMetadataCallOutputItemParam? VideoMetadataCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.VideoMetadataCallOutputItemParam? VideoMetadataCallOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VideoMetadataCallOutput))]
#endif
        public bool IsVideoMetadataCallOutput => VideoMetadataCallOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVideoMetadataCallOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.VideoMetadataCallOutputItemParam? value)
        {
            value = VideoMetadataCallOutput;
            return IsVideoMetadataCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.VideoMetadataCallOutputItemParam PickVideoMetadataCallOutput() => VideoMetadataCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VideoMetadataCallOutput' but the value was {ToString()}.");

        /// <summary>
        /// Media or a diagnostic supplied in response to a video read call.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.VideoReadCallOutputItemParam? VideoReadCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.VideoReadCallOutputItemParam? VideoReadCallOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VideoReadCallOutput))]
#endif
        public bool IsVideoReadCallOutput => VideoReadCallOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVideoReadCallOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.VideoReadCallOutputItemParam? value)
        {
            value = VideoReadCallOutput;
            return IsVideoReadCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.VideoReadCallOutputItemParam PickVideoReadCallOutput() => VideoReadCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VideoReadCallOutput' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator VideoInputItemParam(global::tryAGI.OpenAI.VideoMetadataCallItemParam value) => new VideoInputItemParam((global::tryAGI.OpenAI.VideoMetadataCallItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.VideoMetadataCallItemParam?(VideoInputItemParam @this) => @this.VideoMetadataCall;

        /// <summary>
        ///
        /// </summary>
        public VideoInputItemParam(global::tryAGI.OpenAI.VideoMetadataCallItemParam? value)
        {
            VideoMetadataCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static VideoInputItemParam FromVideoMetadataCall(global::tryAGI.OpenAI.VideoMetadataCallItemParam? value) => new VideoInputItemParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator VideoInputItemParam(global::tryAGI.OpenAI.VideoReadCallItemParam value) => new VideoInputItemParam((global::tryAGI.OpenAI.VideoReadCallItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.VideoReadCallItemParam?(VideoInputItemParam @this) => @this.VideoReadCall;

        /// <summary>
        ///
        /// </summary>
        public VideoInputItemParam(global::tryAGI.OpenAI.VideoReadCallItemParam? value)
        {
            VideoReadCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static VideoInputItemParam FromVideoReadCall(global::tryAGI.OpenAI.VideoReadCallItemParam? value) => new VideoInputItemParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator VideoInputItemParam(global::tryAGI.OpenAI.VideoMetadataCallOutputItemParam value) => new VideoInputItemParam((global::tryAGI.OpenAI.VideoMetadataCallOutputItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.VideoMetadataCallOutputItemParam?(VideoInputItemParam @this) => @this.VideoMetadataCallOutput;

        /// <summary>
        ///
        /// </summary>
        public VideoInputItemParam(global::tryAGI.OpenAI.VideoMetadataCallOutputItemParam? value)
        {
            VideoMetadataCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static VideoInputItemParam FromVideoMetadataCallOutput(global::tryAGI.OpenAI.VideoMetadataCallOutputItemParam? value) => new VideoInputItemParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator VideoInputItemParam(global::tryAGI.OpenAI.VideoReadCallOutputItemParam value) => new VideoInputItemParam((global::tryAGI.OpenAI.VideoReadCallOutputItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.VideoReadCallOutputItemParam?(VideoInputItemParam @this) => @this.VideoReadCallOutput;

        /// <summary>
        ///
        /// </summary>
        public VideoInputItemParam(global::tryAGI.OpenAI.VideoReadCallOutputItemParam? value)
        {
            VideoReadCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static VideoInputItemParam FromVideoReadCallOutput(global::tryAGI.OpenAI.VideoReadCallOutputItemParam? value) => new VideoInputItemParam(value);

        /// <summary>
        ///
        /// </summary>
        public VideoInputItemParam(
            global::tryAGI.OpenAI.VideoInputItemParamDiscriminatorType? type,
            global::tryAGI.OpenAI.VideoMetadataCallItemParam? videoMetadataCall,
            global::tryAGI.OpenAI.VideoReadCallItemParam? videoReadCall,
            global::tryAGI.OpenAI.VideoMetadataCallOutputItemParam? videoMetadataCallOutput,
            global::tryAGI.OpenAI.VideoReadCallOutputItemParam? videoReadCallOutput
            )
        {
            Type = type;

            VideoMetadataCall = videoMetadataCall;
            VideoReadCall = videoReadCall;
            VideoMetadataCallOutput = videoMetadataCallOutput;
            VideoReadCallOutput = videoReadCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            VideoReadCallOutput as object ??
            VideoMetadataCallOutput as object ??
            VideoReadCall as object ??
            VideoMetadataCall as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            VideoMetadataCall?.ToString() ??
            VideoReadCall?.ToString() ??
            VideoMetadataCallOutput?.ToString() ??
            VideoReadCallOutput?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsVideoMetadataCall || IsVideoReadCall || IsVideoMetadataCallOutput || IsVideoReadCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.VideoMetadataCallItemParam, TResult>? videoMetadataCall = null,
            global::System.Func<global::tryAGI.OpenAI.VideoReadCallItemParam, TResult>? videoReadCall = null,
            global::System.Func<global::tryAGI.OpenAI.VideoMetadataCallOutputItemParam, TResult>? videoMetadataCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.VideoReadCallOutputItemParam, TResult>? videoReadCallOutput = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (VideoMetadataCall is { } __value0 && videoMetadataCall != null)
            {
                return videoMetadataCall(__value0);
            }
            else if (VideoReadCall is { } __value1 && videoReadCall != null)
            {
                return videoReadCall(__value1);
            }
            else if (VideoMetadataCallOutput is { } __value2 && videoMetadataCallOutput != null)
            {
                return videoMetadataCallOutput(__value2);
            }
            else if (VideoReadCallOutput is { } __value3 && videoReadCallOutput != null)
            {
                return videoReadCallOutput(__value3);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.VideoMetadataCallItemParam>? videoMetadataCall = null,

            global::System.Action<global::tryAGI.OpenAI.VideoReadCallItemParam>? videoReadCall = null,

            global::System.Action<global::tryAGI.OpenAI.VideoMetadataCallOutputItemParam>? videoMetadataCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.VideoReadCallOutputItemParam>? videoReadCallOutput = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (VideoMetadataCall is { } __value0)
            {
                videoMetadataCall?.Invoke(__value0);
            }
            else if (VideoReadCall is { } __value1)
            {
                videoReadCall?.Invoke(__value1);
            }
            else if (VideoMetadataCallOutput is { } __value2)
            {
                videoMetadataCallOutput?.Invoke(__value2);
            }
            else if (VideoReadCallOutput is { } __value3)
            {
                videoReadCallOutput?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.VideoMetadataCallItemParam>? videoMetadataCall = null,
            global::System.Action<global::tryAGI.OpenAI.VideoReadCallItemParam>? videoReadCall = null,
            global::System.Action<global::tryAGI.OpenAI.VideoMetadataCallOutputItemParam>? videoMetadataCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.VideoReadCallOutputItemParam>? videoReadCallOutput = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (VideoMetadataCall is { } __value0)
            {
                videoMetadataCall?.Invoke(__value0);
            }
            else if (VideoReadCall is { } __value1)
            {
                videoReadCall?.Invoke(__value1);
            }
            else if (VideoMetadataCallOutput is { } __value2)
            {
                videoMetadataCallOutput?.Invoke(__value2);
            }
            else if (VideoReadCallOutput is { } __value3)
            {
                videoReadCallOutput?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                VideoMetadataCall,
                typeof(global::tryAGI.OpenAI.VideoMetadataCallItemParam),
                VideoReadCall,
                typeof(global::tryAGI.OpenAI.VideoReadCallItemParam),
                VideoMetadataCallOutput,
                typeof(global::tryAGI.OpenAI.VideoMetadataCallOutputItemParam),
                VideoReadCallOutput,
                typeof(global::tryAGI.OpenAI.VideoReadCallOutputItemParam),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(VideoInputItemParam other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.VideoMetadataCallItemParam?>.Default.Equals(VideoMetadataCall, other.VideoMetadataCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.VideoReadCallItemParam?>.Default.Equals(VideoReadCall, other.VideoReadCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.VideoMetadataCallOutputItemParam?>.Default.Equals(VideoMetadataCallOutput, other.VideoMetadataCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.VideoReadCallOutputItemParam?>.Default.Equals(VideoReadCallOutput, other.VideoReadCallOutput)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(VideoInputItemParam obj1, VideoInputItemParam obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<VideoInputItemParam>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(VideoInputItemParam obj1, VideoInputItemParam obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is VideoInputItemParam o && Equals(o);
        }
    }
}
