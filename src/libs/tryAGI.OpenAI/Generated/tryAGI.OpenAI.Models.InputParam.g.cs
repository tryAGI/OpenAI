#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Text, image, file, audio, or video inputs used to generate a response. Audio parts are<br/>
    /// accepted only in a user message's content array. For each `input_audio` part,<br/>
    /// supply exactly one of `audio_url` (a base64 data URL) or `file_id` (an uploaded<br/>
    /// audio file). Remote audio URLs are not supported. For video, set the same<br/>
    /// `execution` on `video_read` and each new `input_video_reference`. Use `file_id`<br/>
    /// for server execution or `video_id` for client execution.
    /// </summary>
    public readonly partial struct InputParam : global::System.IEquatable<InputParam>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public string? TextInput { get; init; }
#else
        public string? TextInput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TextInput))]
#endif
        public bool IsTextInput => TextInput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTextInput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out string? value)
        {
            value = TextInput;
            return IsTextInput;
        }

        /// <summary>
        ///
        /// </summary>
        public string PickTextInput() => TextInput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TextInput' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.InputItem>? InputItemList { get; init; }
#else
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.InputItem>? InputItemList { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(InputItemList))]
#endif
        public bool IsInputItemList => InputItemList != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInputItemList(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::System.Collections.Generic.IList<global::tryAGI.OpenAI.InputItem>? value)
        {
            value = InputItemList;
            return IsInputItemList;
        }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.InputItem> PickInputItemList() => InputItemList is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputItemList' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponsesAudioInputItem>? MediaInputItemList { get; init; }
#else
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponsesAudioInputItem>? MediaInputItemList { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(MediaInputItemList))]
#endif
        public bool IsMediaInputItemList => MediaInputItemList != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMediaInputItemList(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponsesAudioInputItem>? value)
        {
            value = MediaInputItemList;
            return IsMediaInputItemList;
        }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponsesAudioInputItem> PickMediaInputItemList() => MediaInputItemList is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'MediaInputItemList' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator InputParam(string value) => new InputParam((string?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator string?(InputParam @this) => @this.TextInput;

        /// <summary>
        ///
        /// </summary>
        public InputParam(string? value)
        {
            TextInput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static InputParam FromTextInput(string? value) => new InputParam(value);

        /// <summary>
        ///
        /// </summary>
        public InputParam(
            string? textInput,
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.InputItem>? inputItemList,
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponsesAudioInputItem>? mediaInputItemList
            )
        {
            TextInput = textInput;
            InputItemList = inputItemList;
            MediaInputItemList = mediaInputItemList;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            MediaInputItemList as object ??
            InputItemList as object ??
            TextInput as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            TextInput?.ToString() ??
            InputItemList?.ToString() ??
            MediaInputItemList?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsTextInput || IsInputItemList || IsMediaInputItemList;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<string, TResult>? textInput = null,
            global::System.Func<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.InputItem>, TResult>? inputItemList = null,
            global::System.Func<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponsesAudioInputItem>, TResult>? mediaInputItemList = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TextInput is { } __value0 && textInput != null)
            {
                return textInput(__value0);
            }
            else if (InputItemList is { } __value1 && inputItemList != null)
            {
                return inputItemList(__value1);
            }
            else if (MediaInputItemList is { } __value2 && mediaInputItemList != null)
            {
                return mediaInputItemList(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<string>? textInput = null,

            global::System.Action<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.InputItem>>? inputItemList = null,

            global::System.Action<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponsesAudioInputItem>>? mediaInputItemList = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TextInput is { } __value0)
            {
                textInput?.Invoke(__value0);
            }
            else if (InputItemList is { } __value1)
            {
                inputItemList?.Invoke(__value1);
            }
            else if (MediaInputItemList is { } __value2)
            {
                mediaInputItemList?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<string>? textInput = null,
            global::System.Action<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.InputItem>>? inputItemList = null,
            global::System.Action<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponsesAudioInputItem>>? mediaInputItemList = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TextInput is { } __value0)
            {
                textInput?.Invoke(__value0);
            }
            else if (InputItemList is { } __value1)
            {
                inputItemList?.Invoke(__value1);
            }
            else if (MediaInputItemList is { } __value2)
            {
                mediaInputItemList?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                TextInput,
                typeof(string),
                InputItemList,
                typeof(global::System.Collections.Generic.IList<global::tryAGI.OpenAI.InputItem>),
                MediaInputItemList,
                typeof(global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponsesAudioInputItem>),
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
        public bool Equals(InputParam other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<string?>.Default.Equals(TextInput, other.TextInput) &&
                global::System.Collections.Generic.EqualityComparer<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.InputItem>?>.Default.Equals(InputItemList, other.InputItemList) &&
                global::System.Collections.Generic.EqualityComparer<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponsesAudioInputItem>?>.Default.Equals(MediaInputItemList, other.MediaInputItemList)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(InputParam obj1, InputParam obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<InputParam>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(InputParam obj1, InputParam obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is InputParam o && Equals(o);
        }
    }
}
