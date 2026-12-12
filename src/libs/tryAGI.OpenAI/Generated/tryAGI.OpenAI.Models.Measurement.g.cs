#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct Measurement : global::System.IEquatable<Measurement>
    {
        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.HealthAlertResourceMeasurementDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ErrorRateMeasurement? ErrorRate { get; init; }
#else
        public global::tryAGI.OpenAI.ErrorRateMeasurement? ErrorRate { get; }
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
            out global::tryAGI.OpenAI.ErrorRateMeasurement? value)
        {
            value = ErrorRate;
            return IsErrorRate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ErrorRateMeasurement PickErrorRate() => ErrorRate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ErrorRate' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.PromptCacheHitRateMeasurement? PromptCacheHitRate { get; init; }
#else
        public global::tryAGI.OpenAI.PromptCacheHitRateMeasurement? PromptCacheHitRate { get; }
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
            out global::tryAGI.OpenAI.PromptCacheHitRateMeasurement? value)
        {
            value = PromptCacheHitRate;
            return IsPromptCacheHitRate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.PromptCacheHitRateMeasurement PickPromptCacheHitRate() => PromptCacheHitRate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'PromptCacheHitRate' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.RateLimitUtilizationMeasurement? RateLimitUtilization { get; init; }
#else
        public global::tryAGI.OpenAI.RateLimitUtilizationMeasurement? RateLimitUtilization { get; }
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
            out global::tryAGI.OpenAI.RateLimitUtilizationMeasurement? value)
        {
            value = RateLimitUtilization;
            return IsRateLimitUtilization;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.RateLimitUtilizationMeasurement PickRateLimitUtilization() => RateLimitUtilization is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RateLimitUtilization' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ServiceTierFallbackRateMeasurement? ServiceTierFallbackRate { get; init; }
#else
        public global::tryAGI.OpenAI.ServiceTierFallbackRateMeasurement? ServiceTierFallbackRate { get; }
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
            out global::tryAGI.OpenAI.ServiceTierFallbackRateMeasurement? value)
        {
            value = ServiceTierFallbackRate;
            return IsServiceTierFallbackRate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ServiceTierFallbackRateMeasurement PickServiceTierFallbackRate() => ServiceTierFallbackRate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ServiceTierFallbackRate' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Measurement(global::tryAGI.OpenAI.ErrorRateMeasurement value) => new Measurement((global::tryAGI.OpenAI.ErrorRateMeasurement?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ErrorRateMeasurement?(Measurement @this) => @this.ErrorRate;

        /// <summary>
        ///
        /// </summary>
        public Measurement(global::tryAGI.OpenAI.ErrorRateMeasurement? value)
        {
            ErrorRate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Measurement FromErrorRate(global::tryAGI.OpenAI.ErrorRateMeasurement? value) => new Measurement(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Measurement(global::tryAGI.OpenAI.PromptCacheHitRateMeasurement value) => new Measurement((global::tryAGI.OpenAI.PromptCacheHitRateMeasurement?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.PromptCacheHitRateMeasurement?(Measurement @this) => @this.PromptCacheHitRate;

        /// <summary>
        ///
        /// </summary>
        public Measurement(global::tryAGI.OpenAI.PromptCacheHitRateMeasurement? value)
        {
            PromptCacheHitRate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Measurement FromPromptCacheHitRate(global::tryAGI.OpenAI.PromptCacheHitRateMeasurement? value) => new Measurement(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Measurement(global::tryAGI.OpenAI.RateLimitUtilizationMeasurement value) => new Measurement((global::tryAGI.OpenAI.RateLimitUtilizationMeasurement?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.RateLimitUtilizationMeasurement?(Measurement @this) => @this.RateLimitUtilization;

        /// <summary>
        ///
        /// </summary>
        public Measurement(global::tryAGI.OpenAI.RateLimitUtilizationMeasurement? value)
        {
            RateLimitUtilization = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Measurement FromRateLimitUtilization(global::tryAGI.OpenAI.RateLimitUtilizationMeasurement? value) => new Measurement(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Measurement(global::tryAGI.OpenAI.ServiceTierFallbackRateMeasurement value) => new Measurement((global::tryAGI.OpenAI.ServiceTierFallbackRateMeasurement?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ServiceTierFallbackRateMeasurement?(Measurement @this) => @this.ServiceTierFallbackRate;

        /// <summary>
        ///
        /// </summary>
        public Measurement(global::tryAGI.OpenAI.ServiceTierFallbackRateMeasurement? value)
        {
            ServiceTierFallbackRate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Measurement FromServiceTierFallbackRate(global::tryAGI.OpenAI.ServiceTierFallbackRateMeasurement? value) => new Measurement(value);

        /// <summary>
        ///
        /// </summary>
        public Measurement(
            global::tryAGI.OpenAI.HealthAlertResourceMeasurementDiscriminatorType? type,
            global::tryAGI.OpenAI.ErrorRateMeasurement? errorRate,
            global::tryAGI.OpenAI.PromptCacheHitRateMeasurement? promptCacheHitRate,
            global::tryAGI.OpenAI.RateLimitUtilizationMeasurement? rateLimitUtilization,
            global::tryAGI.OpenAI.ServiceTierFallbackRateMeasurement? serviceTierFallbackRate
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
            global::System.Func<global::tryAGI.OpenAI.ErrorRateMeasurement, TResult>? errorRate = null,
            global::System.Func<global::tryAGI.OpenAI.PromptCacheHitRateMeasurement, TResult>? promptCacheHitRate = null,
            global::System.Func<global::tryAGI.OpenAI.RateLimitUtilizationMeasurement, TResult>? rateLimitUtilization = null,
            global::System.Func<global::tryAGI.OpenAI.ServiceTierFallbackRateMeasurement, TResult>? serviceTierFallbackRate = null,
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
            global::System.Action<global::tryAGI.OpenAI.ErrorRateMeasurement>? errorRate = null,

            global::System.Action<global::tryAGI.OpenAI.PromptCacheHitRateMeasurement>? promptCacheHitRate = null,

            global::System.Action<global::tryAGI.OpenAI.RateLimitUtilizationMeasurement>? rateLimitUtilization = null,

            global::System.Action<global::tryAGI.OpenAI.ServiceTierFallbackRateMeasurement>? serviceTierFallbackRate = null,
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
            global::System.Action<global::tryAGI.OpenAI.ErrorRateMeasurement>? errorRate = null,
            global::System.Action<global::tryAGI.OpenAI.PromptCacheHitRateMeasurement>? promptCacheHitRate = null,
            global::System.Action<global::tryAGI.OpenAI.RateLimitUtilizationMeasurement>? rateLimitUtilization = null,
            global::System.Action<global::tryAGI.OpenAI.ServiceTierFallbackRateMeasurement>? serviceTierFallbackRate = null,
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
                typeof(global::tryAGI.OpenAI.ErrorRateMeasurement),
                PromptCacheHitRate,
                typeof(global::tryAGI.OpenAI.PromptCacheHitRateMeasurement),
                RateLimitUtilization,
                typeof(global::tryAGI.OpenAI.RateLimitUtilizationMeasurement),
                ServiceTierFallbackRate,
                typeof(global::tryAGI.OpenAI.ServiceTierFallbackRateMeasurement),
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
        public bool Equals(Measurement other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ErrorRateMeasurement?>.Default.Equals(ErrorRate, other.ErrorRate) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.PromptCacheHitRateMeasurement?>.Default.Equals(PromptCacheHitRate, other.PromptCacheHitRate) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.RateLimitUtilizationMeasurement?>.Default.Equals(RateLimitUtilization, other.RateLimitUtilization) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ServiceTierFallbackRateMeasurement?>.Default.Equals(ServiceTierFallbackRate, other.ServiceTierFallbackRate)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Measurement obj1, Measurement obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Measurement>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Measurement obj1, Measurement obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Measurement o && Equals(o);
        }
    }
}
