#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Client event for creating a response over a persistent WebSocket connection.<br/>
    /// This payload uses the same top-level fields as `POST /v1/responses`, plus<br/>
    /// WebSocket-only envelope metadata and content buffer references in user messages.<br/>
    /// A referenced buffer must belong to this connection and lane. The server consumes<br/>
    /// it once when accepting the request; no separate commit event is needed.<br/>
    /// Do not automatically resend a request after an error or connection loss when<br/>
    /// acceptance is uncertain.<br/>
    /// Notes:<br/>
    /// - `stream` is implicit over WebSocket and should not be sent.<br/>
    /// - `background` is not supported over WebSocket.<br/>
    /// - `stream_id` is WebSocket-only and is not part of `POST /v1/responses`.
    /// </summary>
    public readonly partial struct ResponsesClientEventResponseCreate : global::System.IEquatable<ResponsesClientEventResponseCreate>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant1? ResponsesClientEventResponseCreateVariant1 { get; init; }
#else
        public global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant1? ResponsesClientEventResponseCreateVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ResponsesClientEventResponseCreateVariant1))]
#endif
        public bool IsResponsesClientEventResponseCreateVariant1 => ResponsesClientEventResponseCreateVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickResponsesClientEventResponseCreateVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant1? value)
        {
            value = ResponsesClientEventResponseCreateVariant1;
            return IsResponsesClientEventResponseCreateVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant1 PickResponsesClientEventResponseCreateVariant1() => ResponsesClientEventResponseCreateVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ResponsesClientEventResponseCreateVariant1' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.CreateResponseProperties? Properties { get; init; }
#else
        public global::tryAGI.OpenAI.CreateResponseProperties? Properties { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Properties))]
#endif
        public bool IsProperties => Properties != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickProperties(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.CreateResponseProperties? value)
        {
            value = Properties;
            return IsProperties;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.CreateResponseProperties PickProperties() => Properties is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Properties' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant3? ResponsesClientEventResponseCreateVariant3 { get; init; }
#else
        public global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant3? ResponsesClientEventResponseCreateVariant3 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ResponsesClientEventResponseCreateVariant3))]
#endif
        public bool IsResponsesClientEventResponseCreateVariant3 => ResponsesClientEventResponseCreateVariant3 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickResponsesClientEventResponseCreateVariant3(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant3? value)
        {
            value = ResponsesClientEventResponseCreateVariant3;
            return IsResponsesClientEventResponseCreateVariant3;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant3 PickResponsesClientEventResponseCreateVariant3() => ResponsesClientEventResponseCreateVariant3 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ResponsesClientEventResponseCreateVariant3' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesClientEventResponseCreate(global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant1 value) => new ResponsesClientEventResponseCreate((global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant1?(ResponsesClientEventResponseCreate @this) => @this.ResponsesClientEventResponseCreateVariant1;

        /// <summary>
        ///
        /// </summary>
        public ResponsesClientEventResponseCreate(global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant1? value)
        {
            ResponsesClientEventResponseCreateVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesClientEventResponseCreate FromResponsesClientEventResponseCreateVariant1(global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant1? value) => new ResponsesClientEventResponseCreate(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesClientEventResponseCreate(global::tryAGI.OpenAI.CreateResponseProperties value) => new ResponsesClientEventResponseCreate((global::tryAGI.OpenAI.CreateResponseProperties?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.CreateResponseProperties?(ResponsesClientEventResponseCreate @this) => @this.Properties;

        /// <summary>
        ///
        /// </summary>
        public ResponsesClientEventResponseCreate(global::tryAGI.OpenAI.CreateResponseProperties? value)
        {
            Properties = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesClientEventResponseCreate FromProperties(global::tryAGI.OpenAI.CreateResponseProperties? value) => new ResponsesClientEventResponseCreate(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesClientEventResponseCreate(global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant3 value) => new ResponsesClientEventResponseCreate((global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant3?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant3?(ResponsesClientEventResponseCreate @this) => @this.ResponsesClientEventResponseCreateVariant3;

        /// <summary>
        ///
        /// </summary>
        public ResponsesClientEventResponseCreate(global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant3? value)
        {
            ResponsesClientEventResponseCreateVariant3 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesClientEventResponseCreate FromResponsesClientEventResponseCreateVariant3(global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant3? value) => new ResponsesClientEventResponseCreate(value);

        /// <summary>
        ///
        /// </summary>
        public ResponsesClientEventResponseCreate(
            global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant1? responsesClientEventResponseCreateVariant1,
            global::tryAGI.OpenAI.CreateResponseProperties? properties,
            global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant3? responsesClientEventResponseCreateVariant3
            )
        {
            ResponsesClientEventResponseCreateVariant1 = responsesClientEventResponseCreateVariant1;
            Properties = properties;
            ResponsesClientEventResponseCreateVariant3 = responsesClientEventResponseCreateVariant3;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ResponsesClientEventResponseCreateVariant3 as object ??
            Properties as object ??
            ResponsesClientEventResponseCreateVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            ResponsesClientEventResponseCreateVariant1?.ToString() ??
            Properties?.ToString() ??
            ResponsesClientEventResponseCreateVariant3?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsResponsesClientEventResponseCreateVariant1 && IsProperties && IsResponsesClientEventResponseCreateVariant3;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant1, TResult>? responsesClientEventResponseCreateVariant1 = null,
            global::System.Func<global::tryAGI.OpenAI.CreateResponseProperties?, TResult>? properties = null,
            global::System.Func<global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant3, TResult>? responsesClientEventResponseCreateVariant3 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ResponsesClientEventResponseCreateVariant1 is { } __value0 && responsesClientEventResponseCreateVariant1 != null)
            {
                return responsesClientEventResponseCreateVariant1(__value0);
            }
            else if (Properties is { } __value1 && properties != null)
            {
                return properties(__value1);
            }
            else if (ResponsesClientEventResponseCreateVariant3 is { } __value2 && responsesClientEventResponseCreateVariant3 != null)
            {
                return responsesClientEventResponseCreateVariant3(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant1>? responsesClientEventResponseCreateVariant1 = null,

            global::System.Action<global::tryAGI.OpenAI.CreateResponseProperties?>? properties = null,

            global::System.Action<global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant3>? responsesClientEventResponseCreateVariant3 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ResponsesClientEventResponseCreateVariant1 is { } __value0)
            {
                responsesClientEventResponseCreateVariant1?.Invoke(__value0);
            }
            else if (Properties is { } __value1)
            {
                properties?.Invoke(__value1);
            }
            else if (ResponsesClientEventResponseCreateVariant3 is { } __value2)
            {
                responsesClientEventResponseCreateVariant3?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant1>? responsesClientEventResponseCreateVariant1 = null,
            global::System.Action<global::tryAGI.OpenAI.CreateResponseProperties?>? properties = null,
            global::System.Action<global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant3>? responsesClientEventResponseCreateVariant3 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ResponsesClientEventResponseCreateVariant1 is { } __value0)
            {
                responsesClientEventResponseCreateVariant1?.Invoke(__value0);
            }
            else if (Properties is { } __value1)
            {
                properties?.Invoke(__value1);
            }
            else if (ResponsesClientEventResponseCreateVariant3 is { } __value2)
            {
                responsesClientEventResponseCreateVariant3?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                ResponsesClientEventResponseCreateVariant1,
                typeof(global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant1),
                Properties,
                typeof(global::tryAGI.OpenAI.CreateResponseProperties),
                ResponsesClientEventResponseCreateVariant3,
                typeof(global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant3),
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
        public bool Equals(ResponsesClientEventResponseCreate other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant1?>.Default.Equals(ResponsesClientEventResponseCreateVariant1, other.ResponsesClientEventResponseCreateVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.CreateResponseProperties?>.Default.Equals(Properties, other.Properties) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ResponsesClientEventResponseCreateVariant3?>.Default.Equals(ResponsesClientEventResponseCreateVariant3, other.ResponsesClientEventResponseCreateVariant3)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ResponsesClientEventResponseCreate obj1, ResponsesClientEventResponseCreate obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ResponsesClientEventResponseCreate>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ResponsesClientEventResponseCreate obj1, ResponsesClientEventResponseCreate obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ResponsesClientEventResponseCreate o && Equals(o);
        }
    }
}
