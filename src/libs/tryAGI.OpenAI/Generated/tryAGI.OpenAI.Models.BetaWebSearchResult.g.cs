#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaWebSearchResult : global::System.IEquatable<BetaWebSearchResult>
    {
        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaWebSearchResultDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaWebSearchResultVariant1? TextResult { get; init; }
#else
        public global::tryAGI.OpenAI.BetaWebSearchResultVariant1? TextResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TextResult))]
#endif
        public bool IsTextResult => TextResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTextResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaWebSearchResultVariant1? value)
        {
            value = TextResult;
            return IsTextResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaWebSearchResultVariant1 PickTextResult() => TextResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TextResult' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaWebSearchImageResult? ImageResult { get; init; }
#else
        public global::tryAGI.OpenAI.BetaWebSearchImageResult? ImageResult { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ImageResult))]
#endif
        public bool IsImageResult => ImageResult != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickImageResult(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaWebSearchImageResult? value)
        {
            value = ImageResult;
            return IsImageResult;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaWebSearchImageResult PickImageResult() => ImageResult is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ImageResult' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaWebSearchResult(global::tryAGI.OpenAI.BetaWebSearchResultVariant1 value) => new BetaWebSearchResult((global::tryAGI.OpenAI.BetaWebSearchResultVariant1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaWebSearchResultVariant1?(BetaWebSearchResult @this) => @this.TextResult;

        /// <summary>
        ///
        /// </summary>
        public BetaWebSearchResult(global::tryAGI.OpenAI.BetaWebSearchResultVariant1? value)
        {
            TextResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaWebSearchResult FromTextResult(global::tryAGI.OpenAI.BetaWebSearchResultVariant1? value) => new BetaWebSearchResult(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaWebSearchResult(global::tryAGI.OpenAI.BetaWebSearchImageResult value) => new BetaWebSearchResult((global::tryAGI.OpenAI.BetaWebSearchImageResult?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaWebSearchImageResult?(BetaWebSearchResult @this) => @this.ImageResult;

        /// <summary>
        ///
        /// </summary>
        public BetaWebSearchResult(global::tryAGI.OpenAI.BetaWebSearchImageResult? value)
        {
            ImageResult = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaWebSearchResult FromImageResult(global::tryAGI.OpenAI.BetaWebSearchImageResult? value) => new BetaWebSearchResult(value);

        /// <summary>
        ///
        /// </summary>
        public BetaWebSearchResult(
            global::tryAGI.OpenAI.BetaWebSearchResultDiscriminatorType? type,
            global::tryAGI.OpenAI.BetaWebSearchResultVariant1? textResult,
            global::tryAGI.OpenAI.BetaWebSearchImageResult? imageResult
            )
        {
            Type = type;

            TextResult = textResult;
            ImageResult = imageResult;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ImageResult as object ??
            TextResult as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            TextResult?.ToString() ??
            ImageResult?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsTextResult && !IsImageResult || !IsTextResult && IsImageResult;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.BetaWebSearchResultVariant1, TResult>? textResult = null,
            global::System.Func<global::tryAGI.OpenAI.BetaWebSearchImageResult, TResult>? imageResult = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TextResult is { } __value0 && textResult != null)
            {
                return textResult(__value0);
            }
            else if (ImageResult is { } __value1 && imageResult != null)
            {
                return imageResult(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.BetaWebSearchResultVariant1>? textResult = null,

            global::System.Action<global::tryAGI.OpenAI.BetaWebSearchImageResult>? imageResult = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TextResult is { } __value0)
            {
                textResult?.Invoke(__value0);
            }
            else if (ImageResult is { } __value1)
            {
                imageResult?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.BetaWebSearchResultVariant1>? textResult = null,
            global::System.Action<global::tryAGI.OpenAI.BetaWebSearchImageResult>? imageResult = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TextResult is { } __value0)
            {
                textResult?.Invoke(__value0);
            }
            else if (ImageResult is { } __value1)
            {
                imageResult?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                TextResult,
                typeof(global::tryAGI.OpenAI.BetaWebSearchResultVariant1),
                ImageResult,
                typeof(global::tryAGI.OpenAI.BetaWebSearchImageResult),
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
        public bool Equals(BetaWebSearchResult other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaWebSearchResultVariant1?>.Default.Equals(TextResult, other.TextResult) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaWebSearchImageResult?>.Default.Equals(ImageResult, other.ImageResult)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaWebSearchResult obj1, BetaWebSearchResult obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaWebSearchResult>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaWebSearchResult obj1, BetaWebSearchResult obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaWebSearchResult o && Equals(o);
        }
    }
}
