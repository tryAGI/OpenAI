#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Update settings for the current condition type. To change the type, create a new alert rule.
    /// </summary>
    public readonly partial struct Condition3 : global::System.IEquatable<Condition3>
    {
        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.UpdateHealthAlertRuleBodyConditionDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ErrorRateConditionParams? ErrorRate { get; init; }
#else
        public global::tryAGI.OpenAI.ErrorRateConditionParams? ErrorRate { get; }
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
            out global::tryAGI.OpenAI.ErrorRateConditionParams? value)
        {
            value = ErrorRate;
            return IsErrorRate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ErrorRateConditionParams PickErrorRate() => ErrorRate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ErrorRate' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.PromptCacheHitRateConditionParams? PromptCacheHitRate { get; init; }
#else
        public global::tryAGI.OpenAI.PromptCacheHitRateConditionParams? PromptCacheHitRate { get; }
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
            out global::tryAGI.OpenAI.PromptCacheHitRateConditionParams? value)
        {
            value = PromptCacheHitRate;
            return IsPromptCacheHitRate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PromptCacheHitRateConditionParams PickPromptCacheHitRate() => PromptCacheHitRate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'PromptCacheHitRate' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.RateLimitUtilizationConditionParams? RateLimitUtilization { get; init; }
#else
        public global::tryAGI.OpenAI.RateLimitUtilizationConditionParams? RateLimitUtilization { get; }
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
            out global::tryAGI.OpenAI.RateLimitUtilizationConditionParams? value)
        {
            value = RateLimitUtilization;
            return IsRateLimitUtilization;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.RateLimitUtilizationConditionParams PickRateLimitUtilization() => RateLimitUtilization is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RateLimitUtilization' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ServiceTierFallbackConditionParams? ServiceTierFallbackRate { get; init; }
#else
        public global::tryAGI.OpenAI.ServiceTierFallbackConditionParams? ServiceTierFallbackRate { get; }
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
            out global::tryAGI.OpenAI.ServiceTierFallbackConditionParams? value)
        {
            value = ServiceTierFallbackRate;
            return IsServiceTierFallbackRate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ServiceTierFallbackConditionParams PickServiceTierFallbackRate() => ServiceTierFallbackRate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ServiceTierFallbackRate' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Condition3(global::tryAGI.OpenAI.ErrorRateConditionParams value) => new Condition3((global::tryAGI.OpenAI.ErrorRateConditionParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ErrorRateConditionParams?(Condition3 @this) => @this.ErrorRate;

        /// <summary>
        ///
        /// </summary>
        public Condition3(global::tryAGI.OpenAI.ErrorRateConditionParams? value)
        {
            ErrorRate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Condition3 FromErrorRate(global::tryAGI.OpenAI.ErrorRateConditionParams? value) => new Condition3(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Condition3(global::tryAGI.OpenAI.PromptCacheHitRateConditionParams value) => new Condition3((global::tryAGI.OpenAI.PromptCacheHitRateConditionParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.PromptCacheHitRateConditionParams?(Condition3 @this) => @this.PromptCacheHitRate;

        /// <summary>
        ///
        /// </summary>
        public Condition3(global::tryAGI.OpenAI.PromptCacheHitRateConditionParams? value)
        {
            PromptCacheHitRate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Condition3 FromPromptCacheHitRate(global::tryAGI.OpenAI.PromptCacheHitRateConditionParams? value) => new Condition3(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Condition3(global::tryAGI.OpenAI.RateLimitUtilizationConditionParams value) => new Condition3((global::tryAGI.OpenAI.RateLimitUtilizationConditionParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.RateLimitUtilizationConditionParams?(Condition3 @this) => @this.RateLimitUtilization;

        /// <summary>
        ///
        /// </summary>
        public Condition3(global::tryAGI.OpenAI.RateLimitUtilizationConditionParams? value)
        {
            RateLimitUtilization = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Condition3 FromRateLimitUtilization(global::tryAGI.OpenAI.RateLimitUtilizationConditionParams? value) => new Condition3(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Condition3(global::tryAGI.OpenAI.ServiceTierFallbackConditionParams value) => new Condition3((global::tryAGI.OpenAI.ServiceTierFallbackConditionParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ServiceTierFallbackConditionParams?(Condition3 @this) => @this.ServiceTierFallbackRate;

        /// <summary>
        ///
        /// </summary>
        public Condition3(global::tryAGI.OpenAI.ServiceTierFallbackConditionParams? value)
        {
            ServiceTierFallbackRate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Condition3 FromServiceTierFallbackRate(global::tryAGI.OpenAI.ServiceTierFallbackConditionParams? value) => new Condition3(value);

        /// <summary>
        ///
        /// </summary>
        public Condition3(
            global::tryAGI.OpenAI.UpdateHealthAlertRuleBodyConditionDiscriminatorType? type,
            global::tryAGI.OpenAI.ErrorRateConditionParams? errorRate,
            global::tryAGI.OpenAI.PromptCacheHitRateConditionParams? promptCacheHitRate,
            global::tryAGI.OpenAI.RateLimitUtilizationConditionParams? rateLimitUtilization,
            global::tryAGI.OpenAI.ServiceTierFallbackConditionParams? serviceTierFallbackRate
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
            global::System.Func<global::tryAGI.OpenAI.ErrorRateConditionParams, TResult>? errorRate = null,
            global::System.Func<global::tryAGI.OpenAI.PromptCacheHitRateConditionParams, TResult>? promptCacheHitRate = null,
            global::System.Func<global::tryAGI.OpenAI.RateLimitUtilizationConditionParams, TResult>? rateLimitUtilization = null,
            global::System.Func<global::tryAGI.OpenAI.ServiceTierFallbackConditionParams, TResult>? serviceTierFallbackRate = null,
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
            global::System.Action<global::tryAGI.OpenAI.ErrorRateConditionParams>? errorRate = null,

            global::System.Action<global::tryAGI.OpenAI.PromptCacheHitRateConditionParams>? promptCacheHitRate = null,

            global::System.Action<global::tryAGI.OpenAI.RateLimitUtilizationConditionParams>? rateLimitUtilization = null,

            global::System.Action<global::tryAGI.OpenAI.ServiceTierFallbackConditionParams>? serviceTierFallbackRate = null,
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
            global::System.Action<global::tryAGI.OpenAI.ErrorRateConditionParams>? errorRate = null,
            global::System.Action<global::tryAGI.OpenAI.PromptCacheHitRateConditionParams>? promptCacheHitRate = null,
            global::System.Action<global::tryAGI.OpenAI.RateLimitUtilizationConditionParams>? rateLimitUtilization = null,
            global::System.Action<global::tryAGI.OpenAI.ServiceTierFallbackConditionParams>? serviceTierFallbackRate = null,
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
                typeof(global::tryAGI.OpenAI.ErrorRateConditionParams),
                PromptCacheHitRate,
                typeof(global::tryAGI.OpenAI.PromptCacheHitRateConditionParams),
                RateLimitUtilization,
                typeof(global::tryAGI.OpenAI.RateLimitUtilizationConditionParams),
                ServiceTierFallbackRate,
                typeof(global::tryAGI.OpenAI.ServiceTierFallbackConditionParams),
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
        public bool Equals(Condition3 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ErrorRateConditionParams?>.Default.Equals(ErrorRate, other.ErrorRate) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.PromptCacheHitRateConditionParams?>.Default.Equals(PromptCacheHitRate, other.PromptCacheHitRate) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.RateLimitUtilizationConditionParams?>.Default.Equals(RateLimitUtilization, other.RateLimitUtilization) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ServiceTierFallbackConditionParams?>.Default.Equals(ServiceTierFallbackRate, other.ServiceTierFallbackRate)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Condition3 obj1, Condition3 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Condition3>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Condition3 obj1, Condition3 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Condition3 o && Equals(o);
        }
    }
}
