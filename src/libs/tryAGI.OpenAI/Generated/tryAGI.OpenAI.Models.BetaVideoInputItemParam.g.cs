#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A client or server video call or result in the input history.
    /// </summary>
    public readonly partial struct BetaVideoInputItemParam : global::System.IEquatable<BetaVideoInputItemParam>
    {
        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaVideoInputItemParamDiscriminatorType? Type { get; }

        /// <summary>
        /// A request to return the source video's metadata.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaVideoMetadataCallItemParam? VideoMetadataCall { get; init; }
#else
        public global::tryAGI.OpenAI.BetaVideoMetadataCallItemParam? VideoMetadataCall { get; }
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
            out global::tryAGI.OpenAI.BetaVideoMetadataCallItemParam? value)
        {
            value = VideoMetadataCall;
            return IsVideoMetadataCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaVideoMetadataCallItemParam PickVideoMetadataCall() => VideoMetadataCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VideoMetadataCall' but the value was {ToString()}.");

        /// <summary>
        /// A request to read an interval of video. Only completed calls can be replayed.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaVideoReadCallItemParam? VideoReadCall { get; init; }
#else
        public global::tryAGI.OpenAI.BetaVideoReadCallItemParam? VideoReadCall { get; }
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
            out global::tryAGI.OpenAI.BetaVideoReadCallItemParam? value)
        {
            value = VideoReadCall;
            return IsVideoReadCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaVideoReadCallItemParam PickVideoReadCall() => VideoReadCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VideoReadCall' but the value was {ToString()}.");

        /// <summary>
        /// Source video metadata or a diagnostic from a server metadata call.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaVideoMetadataCallOutputItemParam? VideoMetadataCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.BetaVideoMetadataCallOutputItemParam? VideoMetadataCallOutput { get; }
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
            out global::tryAGI.OpenAI.BetaVideoMetadataCallOutputItemParam? value)
        {
            value = VideoMetadataCallOutput;
            return IsVideoMetadataCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaVideoMetadataCallOutputItemParam PickVideoMetadataCallOutput() => VideoMetadataCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VideoMetadataCallOutput' but the value was {ToString()}.");

        /// <summary>
        /// Media or a diagnostic supplied in response to a video read call.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaVideoReadCallOutputItemParam? VideoReadCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.BetaVideoReadCallOutputItemParam? VideoReadCallOutput { get; }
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
            out global::tryAGI.OpenAI.BetaVideoReadCallOutputItemParam? value)
        {
            value = VideoReadCallOutput;
            return IsVideoReadCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaVideoReadCallOutputItemParam PickVideoReadCallOutput() => VideoReadCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VideoReadCallOutput' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaVideoInputItemParam(global::tryAGI.OpenAI.BetaVideoMetadataCallItemParam value) => new BetaVideoInputItemParam((global::tryAGI.OpenAI.BetaVideoMetadataCallItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaVideoMetadataCallItemParam?(BetaVideoInputItemParam @this) => @this.VideoMetadataCall;

        /// <summary>
        ///
        /// </summary>
        public BetaVideoInputItemParam(global::tryAGI.OpenAI.BetaVideoMetadataCallItemParam? value)
        {
            VideoMetadataCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaVideoInputItemParam FromVideoMetadataCall(global::tryAGI.OpenAI.BetaVideoMetadataCallItemParam? value) => new BetaVideoInputItemParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaVideoInputItemParam(global::tryAGI.OpenAI.BetaVideoReadCallItemParam value) => new BetaVideoInputItemParam((global::tryAGI.OpenAI.BetaVideoReadCallItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaVideoReadCallItemParam?(BetaVideoInputItemParam @this) => @this.VideoReadCall;

        /// <summary>
        ///
        /// </summary>
        public BetaVideoInputItemParam(global::tryAGI.OpenAI.BetaVideoReadCallItemParam? value)
        {
            VideoReadCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaVideoInputItemParam FromVideoReadCall(global::tryAGI.OpenAI.BetaVideoReadCallItemParam? value) => new BetaVideoInputItemParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaVideoInputItemParam(global::tryAGI.OpenAI.BetaVideoMetadataCallOutputItemParam value) => new BetaVideoInputItemParam((global::tryAGI.OpenAI.BetaVideoMetadataCallOutputItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaVideoMetadataCallOutputItemParam?(BetaVideoInputItemParam @this) => @this.VideoMetadataCallOutput;

        /// <summary>
        ///
        /// </summary>
        public BetaVideoInputItemParam(global::tryAGI.OpenAI.BetaVideoMetadataCallOutputItemParam? value)
        {
            VideoMetadataCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaVideoInputItemParam FromVideoMetadataCallOutput(global::tryAGI.OpenAI.BetaVideoMetadataCallOutputItemParam? value) => new BetaVideoInputItemParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaVideoInputItemParam(global::tryAGI.OpenAI.BetaVideoReadCallOutputItemParam value) => new BetaVideoInputItemParam((global::tryAGI.OpenAI.BetaVideoReadCallOutputItemParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaVideoReadCallOutputItemParam?(BetaVideoInputItemParam @this) => @this.VideoReadCallOutput;

        /// <summary>
        ///
        /// </summary>
        public BetaVideoInputItemParam(global::tryAGI.OpenAI.BetaVideoReadCallOutputItemParam? value)
        {
            VideoReadCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaVideoInputItemParam FromVideoReadCallOutput(global::tryAGI.OpenAI.BetaVideoReadCallOutputItemParam? value) => new BetaVideoInputItemParam(value);

        /// <summary>
        ///
        /// </summary>
        public BetaVideoInputItemParam(
            global::tryAGI.OpenAI.BetaVideoInputItemParamDiscriminatorType? type,
            global::tryAGI.OpenAI.BetaVideoMetadataCallItemParam? videoMetadataCall,
            global::tryAGI.OpenAI.BetaVideoReadCallItemParam? videoReadCall,
            global::tryAGI.OpenAI.BetaVideoMetadataCallOutputItemParam? videoMetadataCallOutput,
            global::tryAGI.OpenAI.BetaVideoReadCallOutputItemParam? videoReadCallOutput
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
            global::System.Func<global::tryAGI.OpenAI.BetaVideoMetadataCallItemParam, TResult>? videoMetadataCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaVideoReadCallItemParam, TResult>? videoReadCall = null,
            global::System.Func<global::tryAGI.OpenAI.BetaVideoMetadataCallOutputItemParam, TResult>? videoMetadataCallOutput = null,
            global::System.Func<global::tryAGI.OpenAI.BetaVideoReadCallOutputItemParam, TResult>? videoReadCallOutput = null,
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
            global::System.Action<global::tryAGI.OpenAI.BetaVideoMetadataCallItemParam>? videoMetadataCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaVideoReadCallItemParam>? videoReadCall = null,

            global::System.Action<global::tryAGI.OpenAI.BetaVideoMetadataCallOutputItemParam>? videoMetadataCallOutput = null,

            global::System.Action<global::tryAGI.OpenAI.BetaVideoReadCallOutputItemParam>? videoReadCallOutput = null,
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
            global::System.Action<global::tryAGI.OpenAI.BetaVideoMetadataCallItemParam>? videoMetadataCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaVideoReadCallItemParam>? videoReadCall = null,
            global::System.Action<global::tryAGI.OpenAI.BetaVideoMetadataCallOutputItemParam>? videoMetadataCallOutput = null,
            global::System.Action<global::tryAGI.OpenAI.BetaVideoReadCallOutputItemParam>? videoReadCallOutput = null,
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
                typeof(global::tryAGI.OpenAI.BetaVideoMetadataCallItemParam),
                VideoReadCall,
                typeof(global::tryAGI.OpenAI.BetaVideoReadCallItemParam),
                VideoMetadataCallOutput,
                typeof(global::tryAGI.OpenAI.BetaVideoMetadataCallOutputItemParam),
                VideoReadCallOutput,
                typeof(global::tryAGI.OpenAI.BetaVideoReadCallOutputItemParam),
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
        public bool Equals(BetaVideoInputItemParam other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaVideoMetadataCallItemParam?>.Default.Equals(VideoMetadataCall, other.VideoMetadataCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaVideoReadCallItemParam?>.Default.Equals(VideoReadCall, other.VideoReadCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaVideoMetadataCallOutputItemParam?>.Default.Equals(VideoMetadataCallOutput, other.VideoMetadataCallOutput) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaVideoReadCallOutputItemParam?>.Default.Equals(VideoReadCallOutput, other.VideoReadCallOutput)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaVideoInputItemParam obj1, BetaVideoInputItemParam obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaVideoInputItemParam>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaVideoInputItemParam obj1, BetaVideoInputItemParam obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaVideoInputItemParam o && Equals(o);
        }
    }
}
