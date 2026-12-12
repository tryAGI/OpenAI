#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct InputAudioParam : global::System.IEquatable<InputAudioParam>
    {
        /// <summary>
        /// An audio input in a user message, supplied as a base64 data URL. The complete clip must be at most 20 minutes and its data URL at most 50 MiB, including the prefix and base64 payload. Remote URLs are not supported. Container formats may omit `format`; raw PCM requires it.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.InputAudioUrlParam? InputAudio1 { get; init; }
#else
        public global::tryAGI.OpenAI.InputAudioUrlParam? InputAudio1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(InputAudio1))]
#endif
        public bool IsInputAudio1 => InputAudio1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInputAudio1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.InputAudioUrlParam? value)
        {
            value = InputAudio1;
            return IsInputAudio1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.InputAudioUrlParam PickInputAudio1() => InputAudio1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputAudio1' but the value was {ToString()}.");

        /// <summary>
        /// An audio input in a user message, supplied through the Files API. The uploaded file must be at most 100 MiB and the complete clip at most 20 minutes. Use a .wav, .mp3, .m4a, .webm, .ogg, or .pcm filename extension. Container formats may omit `format`; raw PCM requires it.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.InputAudioFileParam? InputAudio2 { get; init; }
#else
        public global::tryAGI.OpenAI.InputAudioFileParam? InputAudio2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(InputAudio2))]
#endif
        public bool IsInputAudio2 => InputAudio2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInputAudio2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.InputAudioFileParam? value)
        {
            value = InputAudio2;
            return IsInputAudio2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.InputAudioFileParam PickInputAudio2() => InputAudio2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputAudio2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator InputAudioParam(global::tryAGI.OpenAI.InputAudioUrlParam value) => new InputAudioParam((global::tryAGI.OpenAI.InputAudioUrlParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.InputAudioUrlParam?(InputAudioParam @this) => @this.InputAudio1;

        /// <summary>
        ///
        /// </summary>
        public InputAudioParam(global::tryAGI.OpenAI.InputAudioUrlParam? value)
        {
            InputAudio1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static InputAudioParam FromInputAudio1(global::tryAGI.OpenAI.InputAudioUrlParam? value) => new InputAudioParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator InputAudioParam(global::tryAGI.OpenAI.InputAudioFileParam value) => new InputAudioParam((global::tryAGI.OpenAI.InputAudioFileParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.InputAudioFileParam?(InputAudioParam @this) => @this.InputAudio2;

        /// <summary>
        ///
        /// </summary>
        public InputAudioParam(global::tryAGI.OpenAI.InputAudioFileParam? value)
        {
            InputAudio2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static InputAudioParam FromInputAudio2(global::tryAGI.OpenAI.InputAudioFileParam? value) => new InputAudioParam(value);

        /// <summary>
        ///
        /// </summary>
        public InputAudioParam(
            global::tryAGI.OpenAI.InputAudioUrlParam? inputAudio1,
            global::tryAGI.OpenAI.InputAudioFileParam? inputAudio2
            )
        {
            InputAudio1 = inputAudio1;
            InputAudio2 = inputAudio2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            InputAudio2 as object ??
            InputAudio1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            InputAudio1?.ToString() ??
            InputAudio2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsInputAudio1 && !IsInputAudio2 || !IsInputAudio1 && IsInputAudio2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.InputAudioUrlParam, TResult>? inputAudio1 = null,
            global::System.Func<global::tryAGI.OpenAI.InputAudioFileParam, TResult>? inputAudio2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (InputAudio1 is { } __value0 && inputAudio1 != null)
            {
                return inputAudio1(__value0);
            }
            else if (InputAudio2 is { } __value1 && inputAudio2 != null)
            {
                return inputAudio2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.InputAudioUrlParam>? inputAudio1 = null,

            global::System.Action<global::tryAGI.OpenAI.InputAudioFileParam>? inputAudio2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (InputAudio1 is { } __value0)
            {
                inputAudio1?.Invoke(__value0);
            }
            else if (InputAudio2 is { } __value1)
            {
                inputAudio2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.InputAudioUrlParam>? inputAudio1 = null,
            global::System.Action<global::tryAGI.OpenAI.InputAudioFileParam>? inputAudio2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (InputAudio1 is { } __value0)
            {
                inputAudio1?.Invoke(__value0);
            }
            else if (InputAudio2 is { } __value1)
            {
                inputAudio2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                InputAudio1,
                typeof(global::tryAGI.OpenAI.InputAudioUrlParam),
                InputAudio2,
                typeof(global::tryAGI.OpenAI.InputAudioFileParam),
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
        public bool Equals(InputAudioParam other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.InputAudioUrlParam?>.Default.Equals(InputAudio1, other.InputAudio1) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.InputAudioFileParam?>.Default.Equals(InputAudio2, other.InputAudio2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(InputAudioParam obj1, InputAudioParam obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<InputAudioParam>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(InputAudioParam obj1, InputAudioParam obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is InputAudioParam o && Equals(o);
        }
    }
}
