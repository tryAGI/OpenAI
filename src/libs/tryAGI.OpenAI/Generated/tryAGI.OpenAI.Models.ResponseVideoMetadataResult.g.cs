#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ResponseVideoMetadataResult : global::System.IEquatable<ResponseVideoMetadataResult>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ResponseVideoMetadata? ResponseVideoMetadata { get; init; }
#else
        public global::tryAGI.OpenAI.ResponseVideoMetadata? ResponseVideoMetadata { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ResponseVideoMetadata))]
#endif
        public bool IsResponseVideoMetadata => ResponseVideoMetadata != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickResponseVideoMetadata(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ResponseVideoMetadata? value)
        {
            value = ResponseVideoMetadata;
            return IsResponseVideoMetadata;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ResponseVideoMetadata PickResponseVideoMetadata() => ResponseVideoMetadata is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ResponseVideoMetadata' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public string? ResponseVideoMetadataResultVariant2 { get; init; }
#else
        public string? ResponseVideoMetadataResultVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ResponseVideoMetadataResultVariant2))]
#endif
        public bool IsResponseVideoMetadataResultVariant2 => ResponseVideoMetadataResultVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickResponseVideoMetadataResultVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out string? value)
        {
            value = ResponseVideoMetadataResultVariant2;
            return IsResponseVideoMetadataResultVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public string PickResponseVideoMetadataResultVariant2() => ResponseVideoMetadataResultVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ResponseVideoMetadataResultVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponseVideoMetadataResult(global::tryAGI.OpenAI.ResponseVideoMetadata value) => new ResponseVideoMetadataResult((global::tryAGI.OpenAI.ResponseVideoMetadata?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ResponseVideoMetadata?(ResponseVideoMetadataResult @this) => @this.ResponseVideoMetadata;

        /// <summary>
        ///
        /// </summary>
        public ResponseVideoMetadataResult(global::tryAGI.OpenAI.ResponseVideoMetadata? value)
        {
            ResponseVideoMetadata = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponseVideoMetadataResult FromResponseVideoMetadata(global::tryAGI.OpenAI.ResponseVideoMetadata? value) => new ResponseVideoMetadataResult(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponseVideoMetadataResult(string value) => new ResponseVideoMetadataResult((string?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator string?(ResponseVideoMetadataResult @this) => @this.ResponseVideoMetadataResultVariant2;

        /// <summary>
        ///
        /// </summary>
        public ResponseVideoMetadataResult(string? value)
        {
            ResponseVideoMetadataResultVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponseVideoMetadataResult FromResponseVideoMetadataResultVariant2(string? value) => new ResponseVideoMetadataResult(value);

        /// <summary>
        ///
        /// </summary>
        public ResponseVideoMetadataResult(
            global::tryAGI.OpenAI.ResponseVideoMetadata? responseVideoMetadata,
            string? responseVideoMetadataResultVariant2
            )
        {
            ResponseVideoMetadata = responseVideoMetadata;
            ResponseVideoMetadataResultVariant2 = responseVideoMetadataResultVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ResponseVideoMetadataResultVariant2 as object ??
            ResponseVideoMetadata as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            ResponseVideoMetadata?.ToString() ??
            ResponseVideoMetadataResultVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsResponseVideoMetadata && !IsResponseVideoMetadataResultVariant2 || !IsResponseVideoMetadata && IsResponseVideoMetadataResultVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.ResponseVideoMetadata, TResult>? responseVideoMetadata = null,
            global::System.Func<string, TResult>? responseVideoMetadataResultVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ResponseVideoMetadata is { } __value0 && responseVideoMetadata != null)
            {
                return responseVideoMetadata(__value0);
            }
            else if (ResponseVideoMetadataResultVariant2 is { } __value1 && responseVideoMetadataResultVariant2 != null)
            {
                return responseVideoMetadataResultVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.ResponseVideoMetadata>? responseVideoMetadata = null,

            global::System.Action<string>? responseVideoMetadataResultVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ResponseVideoMetadata is { } __value0)
            {
                responseVideoMetadata?.Invoke(__value0);
            }
            else if (ResponseVideoMetadataResultVariant2 is { } __value1)
            {
                responseVideoMetadataResultVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.ResponseVideoMetadata>? responseVideoMetadata = null,
            global::System.Action<string>? responseVideoMetadataResultVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ResponseVideoMetadata is { } __value0)
            {
                responseVideoMetadata?.Invoke(__value0);
            }
            else if (ResponseVideoMetadataResultVariant2 is { } __value1)
            {
                responseVideoMetadataResultVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                ResponseVideoMetadata,
                typeof(global::tryAGI.OpenAI.ResponseVideoMetadata),
                ResponseVideoMetadataResultVariant2,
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
        public bool Equals(ResponseVideoMetadataResult other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ResponseVideoMetadata?>.Default.Equals(ResponseVideoMetadata, other.ResponseVideoMetadata) &&
                global::System.Collections.Generic.EqualityComparer<string?>.Default.Equals(ResponseVideoMetadataResultVariant2, other.ResponseVideoMetadataResultVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ResponseVideoMetadataResult obj1, ResponseVideoMetadataResult obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ResponseVideoMetadataResult>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ResponseVideoMetadataResult obj1, ResponseVideoMetadataResult obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ResponseVideoMetadataResult o && Equals(o);
        }
    }
}
