#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaReturnedInputContent : global::System.IEquatable<BetaReturnedInputContent>
    {
        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaReturnedInputContentDiscriminatorType? Type { get; }

        /// <summary>
        /// A text input to the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaInputTextContent? InputText { get; init; }
#else
        public global::tryAGI.OpenAI.BetaInputTextContent? InputText { get; }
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
            out global::tryAGI.OpenAI.BetaInputTextContent? value)
        {
            value = InputText;
            return IsInputText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaInputTextContent PickInputText() => InputText is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputText' but the value was {ToString()}.");

        /// <summary>
        /// An image input to the model. Learn about [image inputs](https://developers.openai.com/api/docs/guides/images-vision).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaInputImageContent? InputImage { get; init; }
#else
        public global::tryAGI.OpenAI.BetaInputImageContent? InputImage { get; }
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
            out global::tryAGI.OpenAI.BetaInputImageContent? value)
        {
            value = InputImage;
            return IsInputImage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaInputImageContent PickInputImage() => InputImage is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputImage' but the value was {ToString()}.");

        /// <summary>
        /// A file input to the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaInputFileContent? InputFile { get; init; }
#else
        public global::tryAGI.OpenAI.BetaInputFileContent? InputFile { get; }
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
            out global::tryAGI.OpenAI.BetaInputFileContent? value)
        {
            value = InputFile;
            return IsInputFile;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaInputFileContent PickInputFile() => InputFile is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputFile' but the value was {ToString()}.");

        /// <summary>
        /// An audio input to the model.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaInputAudioContent? InputAudio { get; init; }
#else
        public global::tryAGI.OpenAI.BetaInputAudioContent? InputAudio { get; }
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
            out global::tryAGI.OpenAI.BetaInputAudioContent? value)
        {
            value = InputAudio;
            return IsInputAudio;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaInputAudioContent PickInputAudio() => InputAudio is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputAudio' but the value was {ToString()}.");

        /// <summary>
        /// A stored video reference with its resolved execution mode and source ID.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaInputVideoReference? InputVideoReference { get; init; }
#else
        public global::tryAGI.OpenAI.BetaInputVideoReference? InputVideoReference { get; }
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
            out global::tryAGI.OpenAI.BetaInputVideoReference? value)
        {
            value = InputVideoReference;
            return IsInputVideoReference;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaInputVideoReference PickInputVideoReference() => InputVideoReference is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputVideoReference' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaReturnedInputContent(global::tryAGI.OpenAI.BetaInputTextContent value) => new BetaReturnedInputContent((global::tryAGI.OpenAI.BetaInputTextContent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaInputTextContent?(BetaReturnedInputContent @this) => @this.InputText;

        /// <summary>
        ///
        /// </summary>
        public BetaReturnedInputContent(global::tryAGI.OpenAI.BetaInputTextContent? value)
        {
            InputText = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaReturnedInputContent FromInputText(global::tryAGI.OpenAI.BetaInputTextContent? value) => new BetaReturnedInputContent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaReturnedInputContent(global::tryAGI.OpenAI.BetaInputImageContent value) => new BetaReturnedInputContent((global::tryAGI.OpenAI.BetaInputImageContent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaInputImageContent?(BetaReturnedInputContent @this) => @this.InputImage;

        /// <summary>
        ///
        /// </summary>
        public BetaReturnedInputContent(global::tryAGI.OpenAI.BetaInputImageContent? value)
        {
            InputImage = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaReturnedInputContent FromInputImage(global::tryAGI.OpenAI.BetaInputImageContent? value) => new BetaReturnedInputContent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaReturnedInputContent(global::tryAGI.OpenAI.BetaInputFileContent value) => new BetaReturnedInputContent((global::tryAGI.OpenAI.BetaInputFileContent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaInputFileContent?(BetaReturnedInputContent @this) => @this.InputFile;

        /// <summary>
        ///
        /// </summary>
        public BetaReturnedInputContent(global::tryAGI.OpenAI.BetaInputFileContent? value)
        {
            InputFile = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaReturnedInputContent FromInputFile(global::tryAGI.OpenAI.BetaInputFileContent? value) => new BetaReturnedInputContent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaReturnedInputContent(global::tryAGI.OpenAI.BetaInputAudioContent value) => new BetaReturnedInputContent((global::tryAGI.OpenAI.BetaInputAudioContent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaInputAudioContent?(BetaReturnedInputContent @this) => @this.InputAudio;

        /// <summary>
        ///
        /// </summary>
        public BetaReturnedInputContent(global::tryAGI.OpenAI.BetaInputAudioContent? value)
        {
            InputAudio = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaReturnedInputContent FromInputAudio(global::tryAGI.OpenAI.BetaInputAudioContent? value) => new BetaReturnedInputContent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaReturnedInputContent(global::tryAGI.OpenAI.BetaInputVideoReference value) => new BetaReturnedInputContent((global::tryAGI.OpenAI.BetaInputVideoReference?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaInputVideoReference?(BetaReturnedInputContent @this) => @this.InputVideoReference;

        /// <summary>
        ///
        /// </summary>
        public BetaReturnedInputContent(global::tryAGI.OpenAI.BetaInputVideoReference? value)
        {
            InputVideoReference = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaReturnedInputContent FromInputVideoReference(global::tryAGI.OpenAI.BetaInputVideoReference? value) => new BetaReturnedInputContent(value);

        /// <summary>
        ///
        /// </summary>
        public BetaReturnedInputContent(
            global::tryAGI.OpenAI.BetaReturnedInputContentDiscriminatorType? type,
            global::tryAGI.OpenAI.BetaInputTextContent? inputText,
            global::tryAGI.OpenAI.BetaInputImageContent? inputImage,
            global::tryAGI.OpenAI.BetaInputFileContent? inputFile,
            global::tryAGI.OpenAI.BetaInputAudioContent? inputAudio,
            global::tryAGI.OpenAI.BetaInputVideoReference? inputVideoReference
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
            global::System.Func<global::tryAGI.OpenAI.BetaInputTextContent, TResult>? inputText = null,
            global::System.Func<global::tryAGI.OpenAI.BetaInputImageContent, TResult>? inputImage = null,
            global::System.Func<global::tryAGI.OpenAI.BetaInputFileContent, TResult>? inputFile = null,
            global::System.Func<global::tryAGI.OpenAI.BetaInputAudioContent, TResult>? inputAudio = null,
            global::System.Func<global::tryAGI.OpenAI.BetaInputVideoReference, TResult>? inputVideoReference = null,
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
            global::System.Action<global::tryAGI.OpenAI.BetaInputTextContent>? inputText = null,

            global::System.Action<global::tryAGI.OpenAI.BetaInputImageContent>? inputImage = null,

            global::System.Action<global::tryAGI.OpenAI.BetaInputFileContent>? inputFile = null,

            global::System.Action<global::tryAGI.OpenAI.BetaInputAudioContent>? inputAudio = null,

            global::System.Action<global::tryAGI.OpenAI.BetaInputVideoReference>? inputVideoReference = null,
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
            global::System.Action<global::tryAGI.OpenAI.BetaInputTextContent>? inputText = null,
            global::System.Action<global::tryAGI.OpenAI.BetaInputImageContent>? inputImage = null,
            global::System.Action<global::tryAGI.OpenAI.BetaInputFileContent>? inputFile = null,
            global::System.Action<global::tryAGI.OpenAI.BetaInputAudioContent>? inputAudio = null,
            global::System.Action<global::tryAGI.OpenAI.BetaInputVideoReference>? inputVideoReference = null,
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
                typeof(global::tryAGI.OpenAI.BetaInputTextContent),
                InputImage,
                typeof(global::tryAGI.OpenAI.BetaInputImageContent),
                InputFile,
                typeof(global::tryAGI.OpenAI.BetaInputFileContent),
                InputAudio,
                typeof(global::tryAGI.OpenAI.BetaInputAudioContent),
                InputVideoReference,
                typeof(global::tryAGI.OpenAI.BetaInputVideoReference),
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
        public bool Equals(BetaReturnedInputContent other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaInputTextContent?>.Default.Equals(InputText, other.InputText) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaInputImageContent?>.Default.Equals(InputImage, other.InputImage) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaInputFileContent?>.Default.Equals(InputFile, other.InputFile) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaInputAudioContent?>.Default.Equals(InputAudio, other.InputAudio) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaInputVideoReference?>.Default.Equals(InputVideoReference, other.InputVideoReference)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaReturnedInputContent obj1, BetaReturnedInputContent obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaReturnedInputContent>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaReturnedInputContent obj1, BetaReturnedInputContent obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaReturnedInputContent o && Equals(o);
        }
    }
}
