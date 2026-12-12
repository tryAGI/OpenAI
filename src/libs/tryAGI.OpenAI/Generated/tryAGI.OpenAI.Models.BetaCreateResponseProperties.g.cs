#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaCreateResponseProperties : global::System.IEquatable<BetaCreateResponseProperties>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaCreateModelResponseProperties? Model { get; init; }
#else
        public global::tryAGI.OpenAI.BetaCreateModelResponseProperties? Model { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Model))]
#endif
        public bool IsModel => Model != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickModel(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaCreateModelResponseProperties? value)
        {
            value = Model;
            return IsModel;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaCreateModelResponseProperties PickModel() => Model is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Model' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaResponseProperties? BetaResponseProperties { get; init; }
#else
        public global::tryAGI.OpenAI.BetaResponseProperties? BetaResponseProperties { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(BetaResponseProperties))]
#endif
        public bool IsBetaResponseProperties => BetaResponseProperties != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBetaResponseProperties(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaResponseProperties? value)
        {
            value = BetaResponseProperties;
            return IsBetaResponseProperties;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaResponseProperties PickBetaResponseProperties() => BetaResponseProperties is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'BetaResponseProperties' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaCreateResponsePropertiesVariant3? BetaCreateResponsePropertiesVariant3 { get; init; }
#else
        public global::tryAGI.OpenAI.BetaCreateResponsePropertiesVariant3? BetaCreateResponsePropertiesVariant3 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(BetaCreateResponsePropertiesVariant3))]
#endif
        public bool IsBetaCreateResponsePropertiesVariant3 => BetaCreateResponsePropertiesVariant3 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBetaCreateResponsePropertiesVariant3(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaCreateResponsePropertiesVariant3? value)
        {
            value = BetaCreateResponsePropertiesVariant3;
            return IsBetaCreateResponsePropertiesVariant3;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaCreateResponsePropertiesVariant3 PickBetaCreateResponsePropertiesVariant3() => BetaCreateResponsePropertiesVariant3 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'BetaCreateResponsePropertiesVariant3' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaCreateResponseProperties(global::tryAGI.OpenAI.BetaCreateModelResponseProperties value) => new BetaCreateResponseProperties((global::tryAGI.OpenAI.BetaCreateModelResponseProperties?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaCreateModelResponseProperties?(BetaCreateResponseProperties @this) => @this.Model;

        /// <summary>
        ///
        /// </summary>
        public BetaCreateResponseProperties(global::tryAGI.OpenAI.BetaCreateModelResponseProperties? value)
        {
            Model = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaCreateResponseProperties FromModel(global::tryAGI.OpenAI.BetaCreateModelResponseProperties? value) => new BetaCreateResponseProperties(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaCreateResponseProperties(global::tryAGI.OpenAI.BetaResponseProperties value) => new BetaCreateResponseProperties((global::tryAGI.OpenAI.BetaResponseProperties?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaResponseProperties?(BetaCreateResponseProperties @this) => @this.BetaResponseProperties;

        /// <summary>
        ///
        /// </summary>
        public BetaCreateResponseProperties(global::tryAGI.OpenAI.BetaResponseProperties? value)
        {
            BetaResponseProperties = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaCreateResponseProperties FromBetaResponseProperties(global::tryAGI.OpenAI.BetaResponseProperties? value) => new BetaCreateResponseProperties(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaCreateResponseProperties(global::tryAGI.OpenAI.BetaCreateResponsePropertiesVariant3 value) => new BetaCreateResponseProperties((global::tryAGI.OpenAI.BetaCreateResponsePropertiesVariant3?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaCreateResponsePropertiesVariant3?(BetaCreateResponseProperties @this) => @this.BetaCreateResponsePropertiesVariant3;

        /// <summary>
        ///
        /// </summary>
        public BetaCreateResponseProperties(global::tryAGI.OpenAI.BetaCreateResponsePropertiesVariant3? value)
        {
            BetaCreateResponsePropertiesVariant3 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaCreateResponseProperties FromBetaCreateResponsePropertiesVariant3(global::tryAGI.OpenAI.BetaCreateResponsePropertiesVariant3? value) => new BetaCreateResponseProperties(value);

        /// <summary>
        ///
        /// </summary>
        public BetaCreateResponseProperties(
            global::tryAGI.OpenAI.BetaCreateModelResponseProperties? model,
            global::tryAGI.OpenAI.BetaResponseProperties? betaResponseProperties,
            global::tryAGI.OpenAI.BetaCreateResponsePropertiesVariant3? betaCreateResponsePropertiesVariant3
            )
        {
            Model = model;
            BetaResponseProperties = betaResponseProperties;
            BetaCreateResponsePropertiesVariant3 = betaCreateResponsePropertiesVariant3;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            BetaCreateResponsePropertiesVariant3 as object ??
            BetaResponseProperties as object ??
            Model as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Model?.ToString() ??
            BetaResponseProperties?.ToString() ??
            BetaCreateResponsePropertiesVariant3?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsModel && IsBetaResponseProperties && IsBetaCreateResponsePropertiesVariant3;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.BetaCreateModelResponseProperties?, TResult>? model = null,
            global::System.Func<global::tryAGI.OpenAI.BetaResponseProperties, TResult>? betaResponseProperties = null,
            global::System.Func<global::tryAGI.OpenAI.BetaCreateResponsePropertiesVariant3, TResult>? betaCreateResponsePropertiesVariant3 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Model is { } __value0 && model != null)
            {
                return model(__value0);
            }
            else if (BetaResponseProperties is { } __value1 && betaResponseProperties != null)
            {
                return betaResponseProperties(__value1);
            }
            else if (BetaCreateResponsePropertiesVariant3 is { } __value2 && betaCreateResponsePropertiesVariant3 != null)
            {
                return betaCreateResponsePropertiesVariant3(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.BetaCreateModelResponseProperties?>? model = null,

            global::System.Action<global::tryAGI.OpenAI.BetaResponseProperties>? betaResponseProperties = null,

            global::System.Action<global::tryAGI.OpenAI.BetaCreateResponsePropertiesVariant3>? betaCreateResponsePropertiesVariant3 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Model is { } __value0)
            {
                model?.Invoke(__value0);
            }
            else if (BetaResponseProperties is { } __value1)
            {
                betaResponseProperties?.Invoke(__value1);
            }
            else if (BetaCreateResponsePropertiesVariant3 is { } __value2)
            {
                betaCreateResponsePropertiesVariant3?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.BetaCreateModelResponseProperties?>? model = null,
            global::System.Action<global::tryAGI.OpenAI.BetaResponseProperties>? betaResponseProperties = null,
            global::System.Action<global::tryAGI.OpenAI.BetaCreateResponsePropertiesVariant3>? betaCreateResponsePropertiesVariant3 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Model is { } __value0)
            {
                model?.Invoke(__value0);
            }
            else if (BetaResponseProperties is { } __value1)
            {
                betaResponseProperties?.Invoke(__value1);
            }
            else if (BetaCreateResponsePropertiesVariant3 is { } __value2)
            {
                betaCreateResponsePropertiesVariant3?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Model,
                typeof(global::tryAGI.OpenAI.BetaCreateModelResponseProperties),
                BetaResponseProperties,
                typeof(global::tryAGI.OpenAI.BetaResponseProperties),
                BetaCreateResponsePropertiesVariant3,
                typeof(global::tryAGI.OpenAI.BetaCreateResponsePropertiesVariant3),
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
        public bool Equals(BetaCreateResponseProperties other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaCreateModelResponseProperties?>.Default.Equals(Model, other.Model) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaResponseProperties?>.Default.Equals(BetaResponseProperties, other.BetaResponseProperties) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaCreateResponsePropertiesVariant3?>.Default.Equals(BetaCreateResponsePropertiesVariant3, other.BetaCreateResponsePropertiesVariant3)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaCreateResponseProperties obj1, BetaCreateResponseProperties obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaCreateResponseProperties>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaCreateResponseProperties obj1, BetaCreateResponseProperties obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaCreateResponseProperties o && Equals(o);
        }
    }
}
