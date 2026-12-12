#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A piece of user-message content, including audio and video references.
    /// </summary>
    public readonly partial struct BetaResponsesUserInputContent : global::System.IEquatable<BetaResponsesUserInputContent>
    {
        /// <summary>
        /// A text input to the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaInputTextContentParam? InputText { get; init; }
#else
        public global::tryAGI.OpenAI.BetaInputTextContentParam? InputText { get; }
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
            out global::tryAGI.OpenAI.BetaInputTextContentParam? value)
        {
            value = InputText;
            return IsInputText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaInputTextContentParam PickInputText() => InputText is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputText' but the value was {ToString()}.");

        /// <summary>
        /// An image input to the model. Learn about [image inputs](https://developers.openai.com/api/docs/guides/images-vision)
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaInputImageContentParamAutoParam? InputImage { get; init; }
#else
        public global::tryAGI.OpenAI.BetaInputImageContentParamAutoParam? InputImage { get; }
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
            out global::tryAGI.OpenAI.BetaInputImageContentParamAutoParam? value)
        {
            value = InputImage;
            return IsInputImage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaInputImageContentParamAutoParam PickInputImage() => InputImage is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputImage' but the value was {ToString()}.");

        /// <summary>
        /// A file input to the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaInputFileContentParam? InputFile { get; init; }
#else
        public global::tryAGI.OpenAI.BetaInputFileContentParam? InputFile { get; }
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
            out global::tryAGI.OpenAI.BetaInputFileContentParam? value)
        {
            value = InputFile;
            return IsInputFile;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaInputFileContentParam PickInputFile() => InputFile is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputFile' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaInputAudioParam? AudioParam { get; init; }
#else
        public global::tryAGI.OpenAI.BetaInputAudioParam? AudioParam { get; }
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
            out global::tryAGI.OpenAI.BetaInputAudioParam? value)
        {
            value = AudioParam;
            return IsAudioParam;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaInputAudioParam PickAudioParam() => AudioParam is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AudioParam' but the value was {ToString()}.");

        /// <summary>
        /// A video source. Match its execution to the video_read tool when introducing it.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaVideoReferenceParam? VideoReferenceParam { get; init; }
#else
        public global::tryAGI.OpenAI.BetaVideoReferenceParam? VideoReferenceParam { get; }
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
            out global::tryAGI.OpenAI.BetaVideoReferenceParam? value)
        {
            value = VideoReferenceParam;
            return IsVideoReferenceParam;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaVideoReferenceParam PickVideoReferenceParam() => VideoReferenceParam is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'VideoReferenceParam' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponsesUserInputContent(global::tryAGI.OpenAI.BetaInputTextContentParam value) => new BetaResponsesUserInputContent((global::tryAGI.OpenAI.BetaInputTextContentParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaInputTextContentParam?(BetaResponsesUserInputContent @this) => @this.InputText;

        /// <summary>
        ///
        /// </summary>
        public BetaResponsesUserInputContent(global::tryAGI.OpenAI.BetaInputTextContentParam? value)
        {
            InputText = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponsesUserInputContent FromInputText(global::tryAGI.OpenAI.BetaInputTextContentParam? value) => new BetaResponsesUserInputContent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponsesUserInputContent(global::tryAGI.OpenAI.BetaInputImageContentParamAutoParam value) => new BetaResponsesUserInputContent((global::tryAGI.OpenAI.BetaInputImageContentParamAutoParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaInputImageContentParamAutoParam?(BetaResponsesUserInputContent @this) => @this.InputImage;

        /// <summary>
        ///
        /// </summary>
        public BetaResponsesUserInputContent(global::tryAGI.OpenAI.BetaInputImageContentParamAutoParam? value)
        {
            InputImage = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponsesUserInputContent FromInputImage(global::tryAGI.OpenAI.BetaInputImageContentParamAutoParam? value) => new BetaResponsesUserInputContent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponsesUserInputContent(global::tryAGI.OpenAI.BetaInputFileContentParam value) => new BetaResponsesUserInputContent((global::tryAGI.OpenAI.BetaInputFileContentParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaInputFileContentParam?(BetaResponsesUserInputContent @this) => @this.InputFile;

        /// <summary>
        ///
        /// </summary>
        public BetaResponsesUserInputContent(global::tryAGI.OpenAI.BetaInputFileContentParam? value)
        {
            InputFile = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponsesUserInputContent FromInputFile(global::tryAGI.OpenAI.BetaInputFileContentParam? value) => new BetaResponsesUserInputContent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponsesUserInputContent(global::tryAGI.OpenAI.BetaInputAudioParam value) => new BetaResponsesUserInputContent((global::tryAGI.OpenAI.BetaInputAudioParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaInputAudioParam?(BetaResponsesUserInputContent @this) => @this.AudioParam;

        /// <summary>
        ///
        /// </summary>
        public BetaResponsesUserInputContent(global::tryAGI.OpenAI.BetaInputAudioParam? value)
        {
            AudioParam = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponsesUserInputContent FromAudioParam(global::tryAGI.OpenAI.BetaInputAudioParam? value) => new BetaResponsesUserInputContent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponsesUserInputContent(global::tryAGI.OpenAI.BetaVideoReferenceParam value) => new BetaResponsesUserInputContent((global::tryAGI.OpenAI.BetaVideoReferenceParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaVideoReferenceParam?(BetaResponsesUserInputContent @this) => @this.VideoReferenceParam;

        /// <summary>
        ///
        /// </summary>
        public BetaResponsesUserInputContent(global::tryAGI.OpenAI.BetaVideoReferenceParam? value)
        {
            VideoReferenceParam = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponsesUserInputContent FromVideoReferenceParam(global::tryAGI.OpenAI.BetaVideoReferenceParam? value) => new BetaResponsesUserInputContent(value);

        /// <summary>
        ///
        /// </summary>
        public BetaResponsesUserInputContent(
            global::tryAGI.OpenAI.BetaInputTextContentParam? inputText,
            global::tryAGI.OpenAI.BetaInputImageContentParamAutoParam? inputImage,
            global::tryAGI.OpenAI.BetaInputFileContentParam? inputFile,
            global::tryAGI.OpenAI.BetaInputAudioParam? audioParam,
            global::tryAGI.OpenAI.BetaVideoReferenceParam? videoReferenceParam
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
            global::System.Func<global::tryAGI.OpenAI.BetaInputTextContentParam, TResult>? inputText = null,
            global::System.Func<global::tryAGI.OpenAI.BetaInputImageContentParamAutoParam, TResult>? inputImage = null,
            global::System.Func<global::tryAGI.OpenAI.BetaInputFileContentParam, TResult>? inputFile = null,
            global::System.Func<global::tryAGI.OpenAI.BetaInputAudioParam?, TResult>? audioParam = null,
            global::System.Func<global::tryAGI.OpenAI.BetaVideoReferenceParam?, TResult>? videoReferenceParam = null,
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
            global::System.Action<global::tryAGI.OpenAI.BetaInputTextContentParam>? inputText = null,

            global::System.Action<global::tryAGI.OpenAI.BetaInputImageContentParamAutoParam>? inputImage = null,

            global::System.Action<global::tryAGI.OpenAI.BetaInputFileContentParam>? inputFile = null,

            global::System.Action<global::tryAGI.OpenAI.BetaInputAudioParam?>? audioParam = null,

            global::System.Action<global::tryAGI.OpenAI.BetaVideoReferenceParam?>? videoReferenceParam = null,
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
            global::System.Action<global::tryAGI.OpenAI.BetaInputTextContentParam>? inputText = null,
            global::System.Action<global::tryAGI.OpenAI.BetaInputImageContentParamAutoParam>? inputImage = null,
            global::System.Action<global::tryAGI.OpenAI.BetaInputFileContentParam>? inputFile = null,
            global::System.Action<global::tryAGI.OpenAI.BetaInputAudioParam?>? audioParam = null,
            global::System.Action<global::tryAGI.OpenAI.BetaVideoReferenceParam?>? videoReferenceParam = null,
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
                typeof(global::tryAGI.OpenAI.BetaInputTextContentParam),
                InputImage,
                typeof(global::tryAGI.OpenAI.BetaInputImageContentParamAutoParam),
                InputFile,
                typeof(global::tryAGI.OpenAI.BetaInputFileContentParam),
                AudioParam,
                typeof(global::tryAGI.OpenAI.BetaInputAudioParam),
                VideoReferenceParam,
                typeof(global::tryAGI.OpenAI.BetaVideoReferenceParam),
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
        public bool Equals(BetaResponsesUserInputContent other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaInputTextContentParam?>.Default.Equals(InputText, other.InputText) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaInputImageContentParamAutoParam?>.Default.Equals(InputImage, other.InputImage) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaInputFileContentParam?>.Default.Equals(InputFile, other.InputFile) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaInputAudioParam?>.Default.Equals(AudioParam, other.AudioParam) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaVideoReferenceParam?>.Default.Equals(VideoReferenceParam, other.VideoReferenceParam)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaResponsesUserInputContent obj1, BetaResponsesUserInputContent obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaResponsesUserInputContent>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaResponsesUserInputContent obj1, BetaResponsesUserInputContent obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaResponsesUserInputContent o && Equals(o);
        }
    }
}
