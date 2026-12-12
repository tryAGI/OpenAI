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
    public readonly partial struct BetaResponsesClientEventResponseCreate : global::System.IEquatable<BetaResponsesClientEventResponseCreate>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant1? BetaResponsesClientEventResponseCreateVariant1 { get; init; }
#else
        public global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant1? BetaResponsesClientEventResponseCreateVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(BetaResponsesClientEventResponseCreateVariant1))]
#endif
        public bool IsBetaResponsesClientEventResponseCreateVariant1 => BetaResponsesClientEventResponseCreateVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBetaResponsesClientEventResponseCreateVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant1? value)
        {
            value = BetaResponsesClientEventResponseCreateVariant1;
            return IsBetaResponsesClientEventResponseCreateVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant1 PickBetaResponsesClientEventResponseCreateVariant1() => BetaResponsesClientEventResponseCreateVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'BetaResponsesClientEventResponseCreateVariant1' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaCreateResponseProperties? Properties { get; init; }
#else
        public global::tryAGI.OpenAI.BetaCreateResponseProperties? Properties { get; }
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
            out global::tryAGI.OpenAI.BetaCreateResponseProperties? value)
        {
            value = Properties;
            return IsProperties;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaCreateResponseProperties PickProperties() => Properties is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Properties' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant3? BetaResponsesClientEventResponseCreateVariant3 { get; init; }
#else
        public global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant3? BetaResponsesClientEventResponseCreateVariant3 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(BetaResponsesClientEventResponseCreateVariant3))]
#endif
        public bool IsBetaResponsesClientEventResponseCreateVariant3 => BetaResponsesClientEventResponseCreateVariant3 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBetaResponsesClientEventResponseCreateVariant3(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant3? value)
        {
            value = BetaResponsesClientEventResponseCreateVariant3;
            return IsBetaResponsesClientEventResponseCreateVariant3;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant3 PickBetaResponsesClientEventResponseCreateVariant3() => BetaResponsesClientEventResponseCreateVariant3 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'BetaResponsesClientEventResponseCreateVariant3' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponsesClientEventResponseCreate(global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant1 value) => new BetaResponsesClientEventResponseCreate((global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant1?(BetaResponsesClientEventResponseCreate @this) => @this.BetaResponsesClientEventResponseCreateVariant1;

        /// <summary>
        ///
        /// </summary>
        public BetaResponsesClientEventResponseCreate(global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant1? value)
        {
            BetaResponsesClientEventResponseCreateVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponsesClientEventResponseCreate FromBetaResponsesClientEventResponseCreateVariant1(global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant1? value) => new BetaResponsesClientEventResponseCreate(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponsesClientEventResponseCreate(global::tryAGI.OpenAI.BetaCreateResponseProperties value) => new BetaResponsesClientEventResponseCreate((global::tryAGI.OpenAI.BetaCreateResponseProperties?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaCreateResponseProperties?(BetaResponsesClientEventResponseCreate @this) => @this.Properties;

        /// <summary>
        ///
        /// </summary>
        public BetaResponsesClientEventResponseCreate(global::tryAGI.OpenAI.BetaCreateResponseProperties? value)
        {
            Properties = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponsesClientEventResponseCreate FromProperties(global::tryAGI.OpenAI.BetaCreateResponseProperties? value) => new BetaResponsesClientEventResponseCreate(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponsesClientEventResponseCreate(global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant3 value) => new BetaResponsesClientEventResponseCreate((global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant3?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant3?(BetaResponsesClientEventResponseCreate @this) => @this.BetaResponsesClientEventResponseCreateVariant3;

        /// <summary>
        ///
        /// </summary>
        public BetaResponsesClientEventResponseCreate(global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant3? value)
        {
            BetaResponsesClientEventResponseCreateVariant3 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponsesClientEventResponseCreate FromBetaResponsesClientEventResponseCreateVariant3(global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant3? value) => new BetaResponsesClientEventResponseCreate(value);

        /// <summary>
        ///
        /// </summary>
        public BetaResponsesClientEventResponseCreate(
            global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant1? betaResponsesClientEventResponseCreateVariant1,
            global::tryAGI.OpenAI.BetaCreateResponseProperties? properties,
            global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant3? betaResponsesClientEventResponseCreateVariant3
            )
        {
            BetaResponsesClientEventResponseCreateVariant1 = betaResponsesClientEventResponseCreateVariant1;
            Properties = properties;
            BetaResponsesClientEventResponseCreateVariant3 = betaResponsesClientEventResponseCreateVariant3;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            BetaResponsesClientEventResponseCreateVariant3 as object ??
            Properties as object ??
            BetaResponsesClientEventResponseCreateVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            BetaResponsesClientEventResponseCreateVariant1?.ToString() ??
            Properties?.ToString() ??
            BetaResponsesClientEventResponseCreateVariant3?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBetaResponsesClientEventResponseCreateVariant1 && IsProperties && IsBetaResponsesClientEventResponseCreateVariant3;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant1, TResult>? betaResponsesClientEventResponseCreateVariant1 = null,
            global::System.Func<global::tryAGI.OpenAI.BetaCreateResponseProperties?, TResult>? properties = null,
            global::System.Func<global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant3, TResult>? betaResponsesClientEventResponseCreateVariant3 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (BetaResponsesClientEventResponseCreateVariant1 is { } __value0 && betaResponsesClientEventResponseCreateVariant1 != null)
            {
                return betaResponsesClientEventResponseCreateVariant1(__value0);
            }
            else if (Properties is { } __value1 && properties != null)
            {
                return properties(__value1);
            }
            else if (BetaResponsesClientEventResponseCreateVariant3 is { } __value2 && betaResponsesClientEventResponseCreateVariant3 != null)
            {
                return betaResponsesClientEventResponseCreateVariant3(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant1>? betaResponsesClientEventResponseCreateVariant1 = null,

            global::System.Action<global::tryAGI.OpenAI.BetaCreateResponseProperties?>? properties = null,

            global::System.Action<global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant3>? betaResponsesClientEventResponseCreateVariant3 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (BetaResponsesClientEventResponseCreateVariant1 is { } __value0)
            {
                betaResponsesClientEventResponseCreateVariant1?.Invoke(__value0);
            }
            else if (Properties is { } __value1)
            {
                properties?.Invoke(__value1);
            }
            else if (BetaResponsesClientEventResponseCreateVariant3 is { } __value2)
            {
                betaResponsesClientEventResponseCreateVariant3?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant1>? betaResponsesClientEventResponseCreateVariant1 = null,
            global::System.Action<global::tryAGI.OpenAI.BetaCreateResponseProperties?>? properties = null,
            global::System.Action<global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant3>? betaResponsesClientEventResponseCreateVariant3 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (BetaResponsesClientEventResponseCreateVariant1 is { } __value0)
            {
                betaResponsesClientEventResponseCreateVariant1?.Invoke(__value0);
            }
            else if (Properties is { } __value1)
            {
                properties?.Invoke(__value1);
            }
            else if (BetaResponsesClientEventResponseCreateVariant3 is { } __value2)
            {
                betaResponsesClientEventResponseCreateVariant3?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                BetaResponsesClientEventResponseCreateVariant1,
                typeof(global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant1),
                Properties,
                typeof(global::tryAGI.OpenAI.BetaCreateResponseProperties),
                BetaResponsesClientEventResponseCreateVariant3,
                typeof(global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant3),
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
        public bool Equals(BetaResponsesClientEventResponseCreate other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant1?>.Default.Equals(BetaResponsesClientEventResponseCreateVariant1, other.BetaResponsesClientEventResponseCreateVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaCreateResponseProperties?>.Default.Equals(Properties, other.Properties) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreateVariant3?>.Default.Equals(BetaResponsesClientEventResponseCreateVariant3, other.BetaResponsesClientEventResponseCreateVariant3)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaResponsesClientEventResponseCreate obj1, BetaResponsesClientEventResponseCreate obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaResponsesClientEventResponseCreate>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaResponsesClientEventResponseCreate obj1, BetaResponsesClientEventResponseCreate obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaResponsesClientEventResponseCreate o && Equals(o);
        }
    }
}
