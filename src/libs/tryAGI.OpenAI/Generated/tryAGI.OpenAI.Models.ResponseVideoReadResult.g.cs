#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ResponseVideoReadResult : global::System.IEquatable<ResponseVideoReadResult>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ResponseVideoMedia? Media { get; init; }
#else
        public global::tryAGI.OpenAI.ResponseVideoMedia? Media { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Media))]
#endif
        public bool IsMedia => Media != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMedia(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ResponseVideoMedia? value)
        {
            value = Media;
            return IsMedia;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ResponseVideoMedia PickMedia() => Media is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Media' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public string? ResponseVideoReadResultVariant2 { get; init; }
#else
        public string? ResponseVideoReadResultVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ResponseVideoReadResultVariant2))]
#endif
        public bool IsResponseVideoReadResultVariant2 => ResponseVideoReadResultVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickResponseVideoReadResultVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out string? value)
        {
            value = ResponseVideoReadResultVariant2;
            return IsResponseVideoReadResultVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public string PickResponseVideoReadResultVariant2() => ResponseVideoReadResultVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ResponseVideoReadResultVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponseVideoReadResult(global::tryAGI.OpenAI.ResponseVideoMedia value) => new ResponseVideoReadResult((global::tryAGI.OpenAI.ResponseVideoMedia?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ResponseVideoMedia?(ResponseVideoReadResult @this) => @this.Media;

        /// <summary>
        ///
        /// </summary>
        public ResponseVideoReadResult(global::tryAGI.OpenAI.ResponseVideoMedia? value)
        {
            Media = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponseVideoReadResult FromMedia(global::tryAGI.OpenAI.ResponseVideoMedia? value) => new ResponseVideoReadResult(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponseVideoReadResult(string value) => new ResponseVideoReadResult((string?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator string?(ResponseVideoReadResult @this) => @this.ResponseVideoReadResultVariant2;

        /// <summary>
        ///
        /// </summary>
        public ResponseVideoReadResult(string? value)
        {
            ResponseVideoReadResultVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponseVideoReadResult FromResponseVideoReadResultVariant2(string? value) => new ResponseVideoReadResult(value);

        /// <summary>
        ///
        /// </summary>
        public ResponseVideoReadResult(
            global::tryAGI.OpenAI.ResponseVideoMedia? media,
            string? responseVideoReadResultVariant2
            )
        {
            Media = media;
            ResponseVideoReadResultVariant2 = responseVideoReadResultVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ResponseVideoReadResultVariant2 as object ??
            Media as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Media?.ToString() ??
            ResponseVideoReadResultVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsMedia && !IsResponseVideoReadResultVariant2 || !IsMedia && IsResponseVideoReadResultVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.ResponseVideoMedia, TResult>? media = null,
            global::System.Func<string, TResult>? responseVideoReadResultVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Media is { } __value0 && media != null)
            {
                return media(__value0);
            }
            else if (ResponseVideoReadResultVariant2 is { } __value1 && responseVideoReadResultVariant2 != null)
            {
                return responseVideoReadResultVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.ResponseVideoMedia>? media = null,

            global::System.Action<string>? responseVideoReadResultVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Media is { } __value0)
            {
                media?.Invoke(__value0);
            }
            else if (ResponseVideoReadResultVariant2 is { } __value1)
            {
                responseVideoReadResultVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.ResponseVideoMedia>? media = null,
            global::System.Action<string>? responseVideoReadResultVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Media is { } __value0)
            {
                media?.Invoke(__value0);
            }
            else if (ResponseVideoReadResultVariant2 is { } __value1)
            {
                responseVideoReadResultVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Media,
                typeof(global::tryAGI.OpenAI.ResponseVideoMedia),
                ResponseVideoReadResultVariant2,
                typeof(string),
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
        public bool Equals(ResponseVideoReadResult other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ResponseVideoMedia?>.Default.Equals(Media, other.Media) &&
                global::System.Collections.Generic.EqualityComparer<string?>.Default.Equals(ResponseVideoReadResultVariant2, other.ResponseVideoReadResultVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ResponseVideoReadResult obj1, ResponseVideoReadResult obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ResponseVideoReadResult>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ResponseVideoReadResult obj1, ResponseVideoReadResult obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ResponseVideoReadResult o && Equals(o);
        }
    }
}
