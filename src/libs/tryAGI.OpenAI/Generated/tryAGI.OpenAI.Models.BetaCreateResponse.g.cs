#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaCreateResponse : global::System.IEquatable<BetaCreateResponse>
    {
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
        public global::tryAGI.OpenAI.BetaCreateResponseVariant2? BetaCreateResponseVariant2 { get; init; }
#else
        public global::tryAGI.OpenAI.BetaCreateResponseVariant2? BetaCreateResponseVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(BetaCreateResponseVariant2))]
#endif
        public bool IsBetaCreateResponseVariant2 => BetaCreateResponseVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBetaCreateResponseVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaCreateResponseVariant2? value)
        {
            value = BetaCreateResponseVariant2;
            return IsBetaCreateResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaCreateResponseVariant2 PickBetaCreateResponseVariant2() => BetaCreateResponseVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'BetaCreateResponseVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaCreateResponse(global::tryAGI.OpenAI.BetaCreateResponseProperties value) => new BetaCreateResponse((global::tryAGI.OpenAI.BetaCreateResponseProperties?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaCreateResponseProperties?(BetaCreateResponse @this) => @this.Properties;

        /// <summary>
        ///
        /// </summary>
        public BetaCreateResponse(global::tryAGI.OpenAI.BetaCreateResponseProperties? value)
        {
            Properties = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaCreateResponse FromProperties(global::tryAGI.OpenAI.BetaCreateResponseProperties? value) => new BetaCreateResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaCreateResponse(global::tryAGI.OpenAI.BetaCreateResponseVariant2 value) => new BetaCreateResponse((global::tryAGI.OpenAI.BetaCreateResponseVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaCreateResponseVariant2?(BetaCreateResponse @this) => @this.BetaCreateResponseVariant2;

        /// <summary>
        ///
        /// </summary>
        public BetaCreateResponse(global::tryAGI.OpenAI.BetaCreateResponseVariant2? value)
        {
            BetaCreateResponseVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaCreateResponse FromBetaCreateResponseVariant2(global::tryAGI.OpenAI.BetaCreateResponseVariant2? value) => new BetaCreateResponse(value);

        /// <summary>
        ///
        /// </summary>
        public BetaCreateResponse(
            global::tryAGI.OpenAI.BetaCreateResponseProperties? properties,
            global::tryAGI.OpenAI.BetaCreateResponseVariant2? betaCreateResponseVariant2
            )
        {
            Properties = properties;
            BetaCreateResponseVariant2 = betaCreateResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            BetaCreateResponseVariant2 as object ??
            Properties as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Properties?.ToString() ??
            BetaCreateResponseVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsProperties && IsBetaCreateResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.BetaCreateResponseProperties?, TResult>? properties = null,
            global::System.Func<global::tryAGI.OpenAI.BetaCreateResponseVariant2, TResult>? betaCreateResponseVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Properties is { } __value0 && properties != null)
            {
                return properties(__value0);
            }
            else if (BetaCreateResponseVariant2 is { } __value1 && betaCreateResponseVariant2 != null)
            {
                return betaCreateResponseVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.BetaCreateResponseProperties?>? properties = null,

            global::System.Action<global::tryAGI.OpenAI.BetaCreateResponseVariant2>? betaCreateResponseVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Properties is { } __value0)
            {
                properties?.Invoke(__value0);
            }
            else if (BetaCreateResponseVariant2 is { } __value1)
            {
                betaCreateResponseVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.BetaCreateResponseProperties?>? properties = null,
            global::System.Action<global::tryAGI.OpenAI.BetaCreateResponseVariant2>? betaCreateResponseVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Properties is { } __value0)
            {
                properties?.Invoke(__value0);
            }
            else if (BetaCreateResponseVariant2 is { } __value1)
            {
                betaCreateResponseVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Properties,
                typeof(global::tryAGI.OpenAI.BetaCreateResponseProperties),
                BetaCreateResponseVariant2,
                typeof(global::tryAGI.OpenAI.BetaCreateResponseVariant2),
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
        public bool Equals(BetaCreateResponse other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaCreateResponseProperties?>.Default.Equals(Properties, other.Properties) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaCreateResponseVariant2?>.Default.Equals(BetaCreateResponseVariant2, other.BetaCreateResponseVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaCreateResponse obj1, BetaCreateResponse obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaCreateResponse>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaCreateResponse obj1, BetaCreateResponse obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaCreateResponse o && Equals(o);
        }
    }
}
