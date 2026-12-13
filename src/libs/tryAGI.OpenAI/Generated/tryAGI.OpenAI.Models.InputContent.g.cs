#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct InputContent : global::System.IEquatable<InputContent>
    {
        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.InputContentDiscriminatorType? Type { get; }

        /// <summary>
        /// A text input to the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.InputTextContent? InputText { get; init; }
#else
        public global::tryAGI.OpenAI.InputTextContent? InputText { get; }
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
            out global::tryAGI.OpenAI.InputTextContent? value)
        {
            value = InputText;
            return IsInputText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.InputTextContent PickInputText() => InputText is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputText' but the value was {ToString()}.");

        /// <summary>
        /// An image input to the model. Learn about [image inputs](https://developers.openai.com/api/docs/guides/images-vision).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.InputImageContent? InputImage { get; init; }
#else
        public global::tryAGI.OpenAI.InputImageContent? InputImage { get; }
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
            out global::tryAGI.OpenAI.InputImageContent? value)
        {
            value = InputImage;
            return IsInputImage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.InputImageContent PickInputImage() => InputImage is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputImage' but the value was {ToString()}.");

        /// <summary>
        /// A file input to the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.InputFileContent? InputFile { get; init; }
#else
        public global::tryAGI.OpenAI.InputFileContent? InputFile { get; }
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
            out global::tryAGI.OpenAI.InputFileContent? value)
        {
            value = InputFile;
            return IsInputFile;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.InputFileContent PickInputFile() => InputFile is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputFile' but the value was {ToString()}.");

        /// <summary>
        /// Native Responses audio input for a user message. Supply exactly one of audio_url or file_id. Container formats may omit format; raw PCM requires a mono signed 16-bit little-endian source and its actual sample rate.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.InputAudioContent? InputAudio { get; init; }
#else
        public global::tryAGI.OpenAI.InputAudioContent? InputAudio { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(InputAudio))]
#endif
        public bool IsInputAudio => InputAudio != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInputAudio(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.InputAudioContent? value)
        {
            value = InputAudio;
            return IsInputAudio;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.InputAudioContent PickInputAudio() => InputAudio is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputAudio' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ResponseHostedVideoReference? InputVideoReference { get; init; }
#else
        public global::tryAGI.OpenAI.ResponseHostedVideoReference? InputVideoReference { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(InputVideoReference))]
#endif
        public bool IsInputVideoReference => InputVideoReference != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInputVideoReference(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ResponseHostedVideoReference? value)
        {
            value = InputVideoReference;
            return IsInputVideoReference;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ResponseHostedVideoReference PickInputVideoReference() => InputVideoReference is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputVideoReference' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator InputContent(global::tryAGI.OpenAI.InputTextContent value) => new InputContent((global::tryAGI.OpenAI.InputTextContent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.InputTextContent?(InputContent @this) => @this.InputText;

        /// <summary>
        ///
        /// </summary>
        public InputContent(global::tryAGI.OpenAI.InputTextContent? value)
        {
            InputText = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static InputContent FromInputText(global::tryAGI.OpenAI.InputTextContent? value) => new InputContent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator InputContent(global::tryAGI.OpenAI.InputImageContent value) => new InputContent((global::tryAGI.OpenAI.InputImageContent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.InputImageContent?(InputContent @this) => @this.InputImage;

        /// <summary>
        ///
        /// </summary>
        public InputContent(global::tryAGI.OpenAI.InputImageContent? value)
        {
            InputImage = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static InputContent FromInputImage(global::tryAGI.OpenAI.InputImageContent? value) => new InputContent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator InputContent(global::tryAGI.OpenAI.InputFileContent value) => new InputContent((global::tryAGI.OpenAI.InputFileContent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.InputFileContent?(InputContent @this) => @this.InputFile;

        /// <summary>
        ///
        /// </summary>
        public InputContent(global::tryAGI.OpenAI.InputFileContent? value)
        {
            InputFile = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static InputContent FromInputFile(global::tryAGI.OpenAI.InputFileContent? value) => new InputContent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator InputContent(global::tryAGI.OpenAI.InputAudioContent value) => new InputContent((global::tryAGI.OpenAI.InputAudioContent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.InputAudioContent?(InputContent @this) => @this.InputAudio;

        /// <summary>
        ///
        /// </summary>
        public InputContent(global::tryAGI.OpenAI.InputAudioContent? value)
        {
            InputAudio = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static InputContent FromInputAudio(global::tryAGI.OpenAI.InputAudioContent? value) => new InputContent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator InputContent(global::tryAGI.OpenAI.ResponseHostedVideoReference value) => new InputContent((global::tryAGI.OpenAI.ResponseHostedVideoReference?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ResponseHostedVideoReference?(InputContent @this) => @this.InputVideoReference;

        /// <summary>
        ///
        /// </summary>
        public InputContent(global::tryAGI.OpenAI.ResponseHostedVideoReference? value)
        {
            InputVideoReference = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static InputContent FromInputVideoReference(global::tryAGI.OpenAI.ResponseHostedVideoReference? value) => new InputContent(value);

        /// <summary>
        ///
        /// </summary>
        public InputContent(
            global::tryAGI.OpenAI.InputContentDiscriminatorType? type,
            global::tryAGI.OpenAI.InputTextContent? inputText,
            global::tryAGI.OpenAI.InputImageContent? inputImage,
            global::tryAGI.OpenAI.InputFileContent? inputFile,
            global::tryAGI.OpenAI.InputAudioContent? inputAudio,
            global::tryAGI.OpenAI.ResponseHostedVideoReference? inputVideoReference
            )
        {
            Type = type;

            InputText = inputText;
            InputImage = inputImage;
            InputFile = inputFile;
            InputAudio = inputAudio;
            InputVideoReference = inputVideoReference;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            InputVideoReference as object ??
            InputAudio as object ??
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
            InputAudio?.ToString() ??
            InputVideoReference?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsInputText && !IsInputImage && !IsInputFile && !IsInputAudio && !IsInputVideoReference || !IsInputText && IsInputImage && !IsInputFile && !IsInputAudio && !IsInputVideoReference || !IsInputText && !IsInputImage && IsInputFile && !IsInputAudio && !IsInputVideoReference || !IsInputText && !IsInputImage && !IsInputFile && IsInputAudio && !IsInputVideoReference || !IsInputText && !IsInputImage && !IsInputFile && !IsInputAudio && IsInputVideoReference;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.InputTextContent, TResult>? inputText = null,
            global::System.Func<global::tryAGI.OpenAI.InputImageContent, TResult>? inputImage = null,
            global::System.Func<global::tryAGI.OpenAI.InputFileContent, TResult>? inputFile = null,
            global::System.Func<global::tryAGI.OpenAI.InputAudioContent, TResult>? inputAudio = null,
            global::System.Func<global::tryAGI.OpenAI.ResponseHostedVideoReference, TResult>? inputVideoReference = null,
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
            else if (InputAudio is { } __value3 && inputAudio != null)
            {
                return inputAudio(__value3);
            }
            else if (InputVideoReference is { } __value4 && inputVideoReference != null)
            {
                return inputVideoReference(__value4);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.InputTextContent>? inputText = null,

            global::System.Action<global::tryAGI.OpenAI.InputImageContent>? inputImage = null,

            global::System.Action<global::tryAGI.OpenAI.InputFileContent>? inputFile = null,

            global::System.Action<global::tryAGI.OpenAI.InputAudioContent>? inputAudio = null,

            global::System.Action<global::tryAGI.OpenAI.ResponseHostedVideoReference>? inputVideoReference = null,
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
            else if (InputAudio is { } __value3)
            {
                inputAudio?.Invoke(__value3);
            }
            else if (InputVideoReference is { } __value4)
            {
                inputVideoReference?.Invoke(__value4);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.InputTextContent>? inputText = null,
            global::System.Action<global::tryAGI.OpenAI.InputImageContent>? inputImage = null,
            global::System.Action<global::tryAGI.OpenAI.InputFileContent>? inputFile = null,
            global::System.Action<global::tryAGI.OpenAI.InputAudioContent>? inputAudio = null,
            global::System.Action<global::tryAGI.OpenAI.ResponseHostedVideoReference>? inputVideoReference = null,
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
            else if (InputAudio is { } __value3)
            {
                inputAudio?.Invoke(__value3);
            }
            else if (InputVideoReference is { } __value4)
            {
                inputVideoReference?.Invoke(__value4);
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
                typeof(global::tryAGI.OpenAI.InputTextContent),
                InputImage,
                typeof(global::tryAGI.OpenAI.InputImageContent),
                InputFile,
                typeof(global::tryAGI.OpenAI.InputFileContent),
                InputAudio,
                typeof(global::tryAGI.OpenAI.InputAudioContent),
                InputVideoReference,
                typeof(global::tryAGI.OpenAI.ResponseHostedVideoReference),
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
        public bool Equals(InputContent other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.InputTextContent?>.Default.Equals(InputText, other.InputText) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.InputImageContent?>.Default.Equals(InputImage, other.InputImage) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.InputFileContent?>.Default.Equals(InputFile, other.InputFile) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.InputAudioContent?>.Default.Equals(InputAudio, other.InputAudio) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ResponseHostedVideoReference?>.Default.Equals(InputVideoReference, other.InputVideoReference)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(InputContent obj1, InputContent obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<InputContent>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(InputContent obj1, InputContent obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is InputContent o && Equals(o);
        }
    }
}
