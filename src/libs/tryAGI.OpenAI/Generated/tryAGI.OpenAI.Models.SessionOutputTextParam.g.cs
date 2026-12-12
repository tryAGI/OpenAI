#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct SessionOutputTextParam : global::System.IEquatable<SessionOutputTextParam>
    {
        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.SessionOutputTextParamDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.SessionOutputTextParamOutputText? OutputText { get; init; }
#else
        public global::tryAGI.OpenAI.SessionOutputTextParamOutputText? OutputText { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OutputText))]
#endif
        public bool IsOutputText => OutputText != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOutputText(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.SessionOutputTextParamOutputText? value)
        {
            value = OutputText;
            return IsOutputText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.SessionOutputTextParamOutputText PickOutputText() => OutputText is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OutputText' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator SessionOutputTextParam(global::tryAGI.OpenAI.SessionOutputTextParamOutputText value) => new SessionOutputTextParam((global::tryAGI.OpenAI.SessionOutputTextParamOutputText?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.SessionOutputTextParamOutputText?(SessionOutputTextParam @this) => @this.OutputText;

        /// <summary>
        ///
        /// </summary>
        public SessionOutputTextParam(global::tryAGI.OpenAI.SessionOutputTextParamOutputText? value)
        {
            OutputText = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static SessionOutputTextParam FromOutputText(global::tryAGI.OpenAI.SessionOutputTextParamOutputText? value) => new SessionOutputTextParam(value);

        /// <summary>
        ///
        /// </summary>
        public SessionOutputTextParam(
            global::tryAGI.OpenAI.SessionOutputTextParamDiscriminatorType? type,
            global::tryAGI.OpenAI.SessionOutputTextParamOutputText? outputText
            )
        {
            Type = type;

            OutputText = outputText;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            OutputText as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            OutputText?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsOutputText;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.SessionOutputTextParamOutputText, TResult>? outputText = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (OutputText is { } __value0 && outputText != null)
            {
                return outputText(__value0);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.SessionOutputTextParamOutputText>? outputText = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (OutputText is { } __value0)
            {
                outputText?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.SessionOutputTextParamOutputText>? outputText = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (OutputText is { } __value0)
            {
                outputText?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                OutputText,
                typeof(global::tryAGI.OpenAI.SessionOutputTextParamOutputText),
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
        public bool Equals(SessionOutputTextParam other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.SessionOutputTextParamOutputText?>.Default.Equals(OutputText, other.OutputText)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(SessionOutputTextParam obj1, SessionOutputTextParam obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<SessionOutputTextParam>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(SessionOutputTextParam obj1, SessionOutputTextParam obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is SessionOutputTextParam o && Equals(o);
        }
    }
}
