#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A piece of user-message content, including audio and video references.
    /// </summary>
    public readonly partial struct ResponsesUserInputContent : global::System.IEquatable<ResponsesUserInputContent>
    {
        /// <summary>
        /// A text input to the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.InputTextContentParam? InputText { get; init; }
#else
        public global::tryAGI.OpenAI.InputTextContentParam? InputText { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(InputText))]
#endif
        public bool IsInputText => InputText != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInputText(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.InputTextContentParam? value)
        {
            value = InputText;
            return IsInputText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.InputTextContentParam PickInputText() => InputText is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputText' but the value was {ToString()}.");

        /// <summary>
        /// An image input to the model. Learn about [image inputs](https://developers.openai.com/api/docs/guides/images-vision)
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.InputImageContentParamAutoParam? InputImage { get; init; }
#else
        public global::tryAGI.OpenAI.InputImageContentParamAutoParam? InputImage { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(InputImage))]
#endif
        public bool IsInputImage => InputImage != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInputImage(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.InputImageContentParamAutoParam? value)
        {
            value = InputImage;
            return IsInputImage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.InputImageContentParamAutoParam PickInputImage() => InputImage is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputImage' but the value was {ToString()}.");

        /// <summary>
        /// A file input to the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.InputFileContentParam? InputFile { get; init; }
#else
        public global::tryAGI.OpenAI.InputFileContentParam? InputFile { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(InputFile))]
#endif
        public bool IsInputFile => InputFile != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInputFile(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.InputFileContentParam? value)
        {
            value = InputFile;
            return IsInputFile;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.InputFileContentParam PickInputFile() => InputFile is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputFile' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.InputAudioParam? AudioParam { get; init; }
#else
        public global::tryAGI.OpenAI.InputAudioParam? AudioParam { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AudioParam))]
#endif
        public bool IsAudioParam => AudioParam != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAudioParam(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.InputAudioParam? value)
        {
            value = AudioParam;
            return IsAudioParam;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.InputAudioParam PickAudioParam() => AudioParam is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AudioParam' but the value was {ToString()}.");

        /// <summary>
        /// A video source. Match its execution to the video_read tool when introducing it.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.VideoReferenceParam? VideoReferenceParam { get; init; }
#else
        public global::tryAGI.OpenAI.VideoReferenceParam? VideoReferenceParam { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(VideoReferenceParam))]
#endif
        public bool IsVideoReferenceParam => VideoReferenceParam != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickVideoReferenceParam(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.VideoReferenceParam? value)
        {
            value = VideoReferenceParam;
            return IsVideoReferenceParam;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.VideoReferenceParam PickVideoReferenceParam() => VideoReferenceParam is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VideoReferenceParam' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesUserInputContent(global::tryAGI.OpenAI.InputTextContentParam value) => new ResponsesUserInputContent((global::tryAGI.OpenAI.InputTextContentParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.InputTextContentParam?(ResponsesUserInputContent @this) => @this.InputText;

        /// <summary>
        ///
        /// </summary>
        public ResponsesUserInputContent(global::tryAGI.OpenAI.InputTextContentParam? value)
        {
            InputText = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesUserInputContent FromInputText(global::tryAGI.OpenAI.InputTextContentParam? value) => new ResponsesUserInputContent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesUserInputContent(global::tryAGI.OpenAI.InputImageContentParamAutoParam value) => new ResponsesUserInputContent((global::tryAGI.OpenAI.InputImageContentParamAutoParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.InputImageContentParamAutoParam?(ResponsesUserInputContent @this) => @this.InputImage;

        /// <summary>
        ///
        /// </summary>
        public ResponsesUserInputContent(global::tryAGI.OpenAI.InputImageContentParamAutoParam? value)
        {
            InputImage = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesUserInputContent FromInputImage(global::tryAGI.OpenAI.InputImageContentParamAutoParam? value) => new ResponsesUserInputContent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesUserInputContent(global::tryAGI.OpenAI.InputFileContentParam value) => new ResponsesUserInputContent((global::tryAGI.OpenAI.InputFileContentParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.InputFileContentParam?(ResponsesUserInputContent @this) => @this.InputFile;

        /// <summary>
        ///
        /// </summary>
        public ResponsesUserInputContent(global::tryAGI.OpenAI.InputFileContentParam? value)
        {
            InputFile = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesUserInputContent FromInputFile(global::tryAGI.OpenAI.InputFileContentParam? value) => new ResponsesUserInputContent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesUserInputContent(global::tryAGI.OpenAI.InputAudioParam value) => new ResponsesUserInputContent((global::tryAGI.OpenAI.InputAudioParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.InputAudioParam?(ResponsesUserInputContent @this) => @this.AudioParam;

        /// <summary>
        ///
        /// </summary>
        public ResponsesUserInputContent(global::tryAGI.OpenAI.InputAudioParam? value)
        {
            AudioParam = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesUserInputContent FromAudioParam(global::tryAGI.OpenAI.InputAudioParam? value) => new ResponsesUserInputContent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesUserInputContent(global::tryAGI.OpenAI.VideoReferenceParam value) => new ResponsesUserInputContent((global::tryAGI.OpenAI.VideoReferenceParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.VideoReferenceParam?(ResponsesUserInputContent @this) => @this.VideoReferenceParam;

        /// <summary>
        ///
        /// </summary>
        public ResponsesUserInputContent(global::tryAGI.OpenAI.VideoReferenceParam? value)
        {
            VideoReferenceParam = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesUserInputContent FromVideoReferenceParam(global::tryAGI.OpenAI.VideoReferenceParam? value) => new ResponsesUserInputContent(value);

        /// <summary>
        ///
        /// </summary>
        public ResponsesUserInputContent(
            global::tryAGI.OpenAI.InputTextContentParam? inputText,
            global::tryAGI.OpenAI.InputImageContentParamAutoParam? inputImage,
            global::tryAGI.OpenAI.InputFileContentParam? inputFile,
            global::tryAGI.OpenAI.InputAudioParam? audioParam,
            global::tryAGI.OpenAI.VideoReferenceParam? videoReferenceParam
            )
        {
            InputText = inputText;
            InputImage = inputImage;
            InputFile = inputFile;
            AudioParam = audioParam;
            VideoReferenceParam = videoReferenceParam;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            VideoReferenceParam as object ??
            AudioParam as object ??
            InputFile as object ??
            InputImage as object ??
            InputText as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            InputText?.ToString() ??
            InputImage?.ToString() ??
            InputFile?.ToString() ??
            AudioParam?.ToString() ??
            VideoReferenceParam?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsInputText || IsInputImage || IsInputFile || IsAudioParam || IsVideoReferenceParam;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.InputTextContentParam, TResult>? inputText = null,
            global::System.Func<global::tryAGI.OpenAI.InputImageContentParamAutoParam, TResult>? inputImage = null,
            global::System.Func<global::tryAGI.OpenAI.InputFileContentParam, TResult>? inputFile = null,
            global::System.Func<global::tryAGI.OpenAI.InputAudioParam?, TResult>? audioParam = null,
            global::System.Func<global::tryAGI.OpenAI.VideoReferenceParam?, TResult>? videoReferenceParam = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (InputText is { } __value0 && inputText != null)
            {
                return inputText(__value0);
            }
            else if (InputImage is { } __value1 && inputImage != null)
            {
                return inputImage(__value1);
            }
            else if (InputFile is { } __value2 && inputFile != null)
            {
                return inputFile(__value2);
            }
            else if (AudioParam is { } __value3 && audioParam != null)
            {
                return audioParam(__value3);
            }
            else if (VideoReferenceParam is { } __value4 && videoReferenceParam != null)
            {
                return videoReferenceParam(__value4);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.InputTextContentParam>? inputText = null,

            global::System.Action<global::tryAGI.OpenAI.InputImageContentParamAutoParam>? inputImage = null,

            global::System.Action<global::tryAGI.OpenAI.InputFileContentParam>? inputFile = null,

            global::System.Action<global::tryAGI.OpenAI.InputAudioParam?>? audioParam = null,

            global::System.Action<global::tryAGI.OpenAI.VideoReferenceParam?>? videoReferenceParam = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (InputText is { } __value0)
            {
                inputText?.Invoke(__value0);
            }
            else if (InputImage is { } __value1)
            {
                inputImage?.Invoke(__value1);
            }
            else if (InputFile is { } __value2)
            {
                inputFile?.Invoke(__value2);
            }
            else if (AudioParam is { } __value3)
            {
                audioParam?.Invoke(__value3);
            }
            else if (VideoReferenceParam is { } __value4)
            {
                videoReferenceParam?.Invoke(__value4);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.InputTextContentParam>? inputText = null,
            global::System.Action<global::tryAGI.OpenAI.InputImageContentParamAutoParam>? inputImage = null,
            global::System.Action<global::tryAGI.OpenAI.InputFileContentParam>? inputFile = null,
            global::System.Action<global::tryAGI.OpenAI.InputAudioParam?>? audioParam = null,
            global::System.Action<global::tryAGI.OpenAI.VideoReferenceParam?>? videoReferenceParam = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (InputText is { } __value0)
            {
                inputText?.Invoke(__value0);
            }
            else if (InputImage is { } __value1)
            {
                inputImage?.Invoke(__value1);
            }
            else if (InputFile is { } __value2)
            {
                inputFile?.Invoke(__value2);
            }
            else if (AudioParam is { } __value3)
            {
                audioParam?.Invoke(__value3);
            }
            else if (VideoReferenceParam is { } __value4)
            {
                videoReferenceParam?.Invoke(__value4);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                InputText,
                typeof(global::tryAGI.OpenAI.InputTextContentParam),
                InputImage,
                typeof(global::tryAGI.OpenAI.InputImageContentParamAutoParam),
                InputFile,
                typeof(global::tryAGI.OpenAI.InputFileContentParam),
                AudioParam,
                typeof(global::tryAGI.OpenAI.InputAudioParam),
                VideoReferenceParam,
                typeof(global::tryAGI.OpenAI.VideoReferenceParam),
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
        public bool Equals(ResponsesUserInputContent other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.InputTextContentParam?>.Default.Equals(InputText, other.InputText) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.InputImageContentParamAutoParam?>.Default.Equals(InputImage, other.InputImage) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.InputFileContentParam?>.Default.Equals(InputFile, other.InputFile) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.InputAudioParam?>.Default.Equals(AudioParam, other.AudioParam) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.VideoReferenceParam?>.Default.Equals(VideoReferenceParam, other.VideoReferenceParam)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ResponsesUserInputContent obj1, ResponsesUserInputContent obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ResponsesUserInputContent>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ResponsesUserInputContent obj1, ResponsesUserInputContent obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ResponsesUserInputContent o && Equals(o);
        }
    }
}
