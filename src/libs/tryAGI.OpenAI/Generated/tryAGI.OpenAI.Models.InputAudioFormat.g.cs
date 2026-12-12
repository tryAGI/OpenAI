#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Audio format. For WAV, MP3, M4A, WebM, and Ogg, omit `sample_rate`. For raw PCM, use `audio/pcm` with an integer `sample_rate` from 8,000 to 48,000 Hz. Raw PCM must be mono, signed 16-bit little-endian.
    /// </summary>
    public readonly partial struct InputAudioFormat : global::System.IEquatable<InputAudioFormat>
    {
        /// <summary>
        /// A WAV, MP3, M4A, WebM, or Ogg container. Omit `sample_rate`; the container carries its audio metadata.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.EncodedAudioFormatParam? EncodedParam { get; init; }
#else
        public global::tryAGI.OpenAI.EncodedAudioFormatParam? EncodedParam { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(EncodedParam))]
#endif
        public bool IsEncodedParam => EncodedParam != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEncodedParam(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.EncodedAudioFormatParam? value)
        {
            value = EncodedParam;
            return IsEncodedParam;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.EncodedAudioFormatParam PickEncodedParam() => EncodedParam is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'EncodedParam' but the value was {ToString()}.");

        /// <summary>
        /// Headerless mono, signed 16-bit little-endian PCM. Declare the actual source sample rate.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.RawAudioFormatParam? RawParam { get; init; }
#else
        public global::tryAGI.OpenAI.RawAudioFormatParam? RawParam { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RawParam))]
#endif
        public bool IsRawParam => RawParam != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRawParam(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.RawAudioFormatParam? value)
        {
            value = RawParam;
            return IsRawParam;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.RawAudioFormatParam PickRawParam() => RawParam is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RawParam' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator InputAudioFormat(global::tryAGI.OpenAI.EncodedAudioFormatParam value) => new InputAudioFormat((global::tryAGI.OpenAI.EncodedAudioFormatParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.EncodedAudioFormatParam?(InputAudioFormat @this) => @this.EncodedParam;

        /// <summary>
        ///
        /// </summary>
        public InputAudioFormat(global::tryAGI.OpenAI.EncodedAudioFormatParam? value)
        {
            EncodedParam = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static InputAudioFormat FromEncodedParam(global::tryAGI.OpenAI.EncodedAudioFormatParam? value) => new InputAudioFormat(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator InputAudioFormat(global::tryAGI.OpenAI.RawAudioFormatParam value) => new InputAudioFormat((global::tryAGI.OpenAI.RawAudioFormatParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.RawAudioFormatParam?(InputAudioFormat @this) => @this.RawParam;

        /// <summary>
        ///
        /// </summary>
        public InputAudioFormat(global::tryAGI.OpenAI.RawAudioFormatParam? value)
        {
            RawParam = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static InputAudioFormat FromRawParam(global::tryAGI.OpenAI.RawAudioFormatParam? value) => new InputAudioFormat(value);

        /// <summary>
        ///
        /// </summary>
        public InputAudioFormat(
            global::tryAGI.OpenAI.EncodedAudioFormatParam? encodedParam,
            global::tryAGI.OpenAI.RawAudioFormatParam? rawParam
            )
        {
            EncodedParam = encodedParam;
            RawParam = rawParam;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            RawParam as object ??
            EncodedParam as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            EncodedParam?.ToString() ??
            RawParam?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsEncodedParam && !IsRawParam || !IsEncodedParam && IsRawParam;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.EncodedAudioFormatParam, TResult>? encodedParam = null,
            global::System.Func<global::tryAGI.OpenAI.RawAudioFormatParam, TResult>? rawParam = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (EncodedParam is { } __value0 && encodedParam != null)
            {
                return encodedParam(__value0);
            }
            else if (RawParam is { } __value1 && rawParam != null)
            {
                return rawParam(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.EncodedAudioFormatParam>? encodedParam = null,

            global::System.Action<global::tryAGI.OpenAI.RawAudioFormatParam>? rawParam = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (EncodedParam is { } __value0)
            {
                encodedParam?.Invoke(__value0);
            }
            else if (RawParam is { } __value1)
            {
                rawParam?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.EncodedAudioFormatParam>? encodedParam = null,
            global::System.Action<global::tryAGI.OpenAI.RawAudioFormatParam>? rawParam = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (EncodedParam is { } __value0)
            {
                encodedParam?.Invoke(__value0);
            }
            else if (RawParam is { } __value1)
            {
                rawParam?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                EncodedParam,
                typeof(global::tryAGI.OpenAI.EncodedAudioFormatParam),
                RawParam,
                typeof(global::tryAGI.OpenAI.RawAudioFormatParam),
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
        public bool Equals(InputAudioFormat other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.EncodedAudioFormatParam?>.Default.Equals(EncodedParam, other.EncodedParam) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.RawAudioFormatParam?>.Default.Equals(RawParam, other.RawParam)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(InputAudioFormat obj1, InputAudioFormat obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<InputAudioFormat>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(InputAudioFormat obj1, InputAudioFormat obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is InputAudioFormat o && Equals(o);
        }
    }
}
