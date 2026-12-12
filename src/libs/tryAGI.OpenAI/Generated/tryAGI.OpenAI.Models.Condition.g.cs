#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct Condition : global::System.IEquatable<Condition>
    {
        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.HealthAlertRuleResourceConditionDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ErrorRateCondition? ErrorRate { get; init; }
#else
        public global::tryAGI.OpenAI.ErrorRateCondition? ErrorRate { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ErrorRate))]
#endif
        public bool IsErrorRate => ErrorRate != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickErrorRate(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ErrorRateCondition? value)
        {
            value = ErrorRate;
            return IsErrorRate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ErrorRateCondition PickErrorRate() => ErrorRate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ErrorRate' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.PromptCacheHitRateCondition? PromptCacheHitRate { get; init; }
#else
        public global::tryAGI.OpenAI.PromptCacheHitRateCondition? PromptCacheHitRate { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(PromptCacheHitRate))]
#endif
        public bool IsPromptCacheHitRate => PromptCacheHitRate != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPromptCacheHitRate(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.PromptCacheHitRateCondition? value)
        {
            value = PromptCacheHitRate;
            return IsPromptCacheHitRate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PromptCacheHitRateCondition PickPromptCacheHitRate() => PromptCacheHitRate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'PromptCacheHitRate' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.RateLimitUtilizationCondition? RateLimitUtilization { get; init; }
#else
        public global::tryAGI.OpenAI.RateLimitUtilizationCondition? RateLimitUtilization { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RateLimitUtilization))]
#endif
        public bool IsRateLimitUtilization => RateLimitUtilization != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRateLimitUtilization(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.RateLimitUtilizationCondition? value)
        {
            value = RateLimitUtilization;
            return IsRateLimitUtilization;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.RateLimitUtilizationCondition PickRateLimitUtilization() => RateLimitUtilization is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RateLimitUtilization' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ServiceTierFallbackCondition? ServiceTierFallbackRate { get; init; }
#else
        public global::tryAGI.OpenAI.ServiceTierFallbackCondition? ServiceTierFallbackRate { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ServiceTierFallbackRate))]
#endif
        public bool IsServiceTierFallbackRate => ServiceTierFallbackRate != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickServiceTierFallbackRate(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ServiceTierFallbackCondition? value)
        {
            value = ServiceTierFallbackRate;
            return IsServiceTierFallbackRate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ServiceTierFallbackCondition PickServiceTierFallbackRate() => ServiceTierFallbackRate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ServiceTierFallbackRate' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Condition(global::tryAGI.OpenAI.ErrorRateCondition value) => new Condition((global::tryAGI.OpenAI.ErrorRateCondition?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ErrorRateCondition?(Condition @this) => @this.ErrorRate;

        /// <summary>
        ///
        /// </summary>
        public Condition(global::tryAGI.OpenAI.ErrorRateCondition? value)
        {
            ErrorRate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Condition FromErrorRate(global::tryAGI.OpenAI.ErrorRateCondition? value) => new Condition(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Condition(global::tryAGI.OpenAI.PromptCacheHitRateCondition value) => new Condition((global::tryAGI.OpenAI.PromptCacheHitRateCondition?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.PromptCacheHitRateCondition?(Condition @this) => @this.PromptCacheHitRate;

        /// <summary>
        ///
        /// </summary>
        public Condition(global::tryAGI.OpenAI.PromptCacheHitRateCondition? value)
        {
            PromptCacheHitRate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Condition FromPromptCacheHitRate(global::tryAGI.OpenAI.PromptCacheHitRateCondition? value) => new Condition(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Condition(global::tryAGI.OpenAI.RateLimitUtilizationCondition value) => new Condition((global::tryAGI.OpenAI.RateLimitUtilizationCondition?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.RateLimitUtilizationCondition?(Condition @this) => @this.RateLimitUtilization;

        /// <summary>
        ///
        /// </summary>
        public Condition(global::tryAGI.OpenAI.RateLimitUtilizationCondition? value)
        {
            RateLimitUtilization = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Condition FromRateLimitUtilization(global::tryAGI.OpenAI.RateLimitUtilizationCondition? value) => new Condition(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Condition(global::tryAGI.OpenAI.ServiceTierFallbackCondition value) => new Condition((global::tryAGI.OpenAI.ServiceTierFallbackCondition?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ServiceTierFallbackCondition?(Condition @this) => @this.ServiceTierFallbackRate;

        /// <summary>
        ///
        /// </summary>
        public Condition(global::tryAGI.OpenAI.ServiceTierFallbackCondition? value)
        {
            ServiceTierFallbackRate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Condition FromServiceTierFallbackRate(global::tryAGI.OpenAI.ServiceTierFallbackCondition? value) => new Condition(value);

        /// <summary>
        ///
        /// </summary>
        public Condition(
            global::tryAGI.OpenAI.HealthAlertRuleResourceConditionDiscriminatorType? type,
            global::tryAGI.OpenAI.ErrorRateCondition? errorRate,
            global::tryAGI.OpenAI.PromptCacheHitRateCondition? promptCacheHitRate,
            global::tryAGI.OpenAI.RateLimitUtilizationCondition? rateLimitUtilization,
            global::tryAGI.OpenAI.ServiceTierFallbackCondition? serviceTierFallbackRate
            )
        {
            Type = type;

            ErrorRate = errorRate;
            PromptCacheHitRate = promptCacheHitRate;
            RateLimitUtilization = rateLimitUtilization;
            ServiceTierFallbackRate = serviceTierFallbackRate;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ServiceTierFallbackRate as object ??
            RateLimitUtilization as object ??
            PromptCacheHitRate as object ??
            ErrorRate as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            ErrorRate?.ToString() ??
            PromptCacheHitRate?.ToString() ??
            RateLimitUtilization?.ToString() ??
            ServiceTierFallbackRate?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsErrorRate && !IsPromptCacheHitRate && !IsRateLimitUtilization && !IsServiceTierFallbackRate || !IsErrorRate && IsPromptCacheHitRate && !IsRateLimitUtilization && !IsServiceTierFallbackRate || !IsErrorRate && !IsPromptCacheHitRate && IsRateLimitUtilization && !IsServiceTierFallbackRate || !IsErrorRate && !IsPromptCacheHitRate && !IsRateLimitUtilization && IsServiceTierFallbackRate;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.ErrorRateCondition, TResult>? errorRate = null,
            global::System.Func<global::tryAGI.OpenAI.PromptCacheHitRateCondition, TResult>? promptCacheHitRate = null,
            global::System.Func<global::tryAGI.OpenAI.RateLimitUtilizationCondition, TResult>? rateLimitUtilization = null,
            global::System.Func<global::tryAGI.OpenAI.ServiceTierFallbackCondition, TResult>? serviceTierFallbackRate = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ErrorRate is { } __value0 && errorRate != null)
            {
                return errorRate(__value0);
            }
            else if (PromptCacheHitRate is { } __value1 && promptCacheHitRate != null)
            {
                return promptCacheHitRate(__value1);
            }
            else if (RateLimitUtilization is { } __value2 && rateLimitUtilization != null)
            {
                return rateLimitUtilization(__value2);
            }
            else if (ServiceTierFallbackRate is { } __value3 && serviceTierFallbackRate != null)
            {
                return serviceTierFallbackRate(__value3);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.ErrorRateCondition>? errorRate = null,

            global::System.Action<global::tryAGI.OpenAI.PromptCacheHitRateCondition>? promptCacheHitRate = null,

            global::System.Action<global::tryAGI.OpenAI.RateLimitUtilizationCondition>? rateLimitUtilization = null,

            global::System.Action<global::tryAGI.OpenAI.ServiceTierFallbackCondition>? serviceTierFallbackRate = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ErrorRate is { } __value0)
            {
                errorRate?.Invoke(__value0);
            }
            else if (PromptCacheHitRate is { } __value1)
            {
                promptCacheHitRate?.Invoke(__value1);
            }
            else if (RateLimitUtilization is { } __value2)
            {
                rateLimitUtilization?.Invoke(__value2);
            }
            else if (ServiceTierFallbackRate is { } __value3)
            {
                serviceTierFallbackRate?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.ErrorRateCondition>? errorRate = null,
            global::System.Action<global::tryAGI.OpenAI.PromptCacheHitRateCondition>? promptCacheHitRate = null,
            global::System.Action<global::tryAGI.OpenAI.RateLimitUtilizationCondition>? rateLimitUtilization = null,
            global::System.Action<global::tryAGI.OpenAI.ServiceTierFallbackCondition>? serviceTierFallbackRate = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ErrorRate is { } __value0)
            {
                errorRate?.Invoke(__value0);
            }
            else if (PromptCacheHitRate is { } __value1)
            {
                promptCacheHitRate?.Invoke(__value1);
            }
            else if (RateLimitUtilization is { } __value2)
            {
                rateLimitUtilization?.Invoke(__value2);
            }
            else if (ServiceTierFallbackRate is { } __value3)
            {
                serviceTierFallbackRate?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                ErrorRate,
                typeof(global::tryAGI.OpenAI.ErrorRateCondition),
                PromptCacheHitRate,
                typeof(global::tryAGI.OpenAI.PromptCacheHitRateCondition),
                RateLimitUtilization,
                typeof(global::tryAGI.OpenAI.RateLimitUtilizationCondition),
                ServiceTierFallbackRate,
                typeof(global::tryAGI.OpenAI.ServiceTierFallbackCondition),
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
        public bool Equals(Condition other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ErrorRateCondition?>.Default.Equals(ErrorRate, other.ErrorRate) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.PromptCacheHitRateCondition?>.Default.Equals(PromptCacheHitRate, other.PromptCacheHitRate) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.RateLimitUtilizationCondition?>.Default.Equals(RateLimitUtilization, other.RateLimitUtilization) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ServiceTierFallbackCondition?>.Default.Equals(ServiceTierFallbackRate, other.ServiceTierFallbackRate)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Condition obj1, Condition obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Condition>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Condition obj1, Condition obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Condition o && Equals(o);
        }
    }
}
