#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct SessionTextParam : global::System.IEquatable<SessionTextParam>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public string? SessionTextParamVariant1 { get; init; }
#else
        public string? SessionTextParamVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SessionTextParamVariant1))]
#endif
        public bool IsSessionTextParamVariant1 => SessionTextParamVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSessionTextParamVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out string? value)
        {
            value = SessionTextParamVariant1;
            return IsSessionTextParamVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public string PickSessionTextParamVariant1() => SessionTextParamVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SessionTextParamVariant1' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionInputTextParam>? InputTextParts { get; init; }
#else
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionInputTextParam>? InputTextParts { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(InputTextParts))]
#endif
        public bool IsInputTextParts => InputTextParts != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInputTextParts(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionInputTextParam>? value)
        {
            value = InputTextParts;
            return IsInputTextParts;
        }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionInputTextParam> PickInputTextParts() => InputTextParts is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputTextParts' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator SessionTextParam(string value) => new SessionTextParam((string?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator string?(SessionTextParam @this) => @this.SessionTextParamVariant1;

        /// <summary>
        ///
        /// </summary>
        public SessionTextParam(string? value)
        {
            SessionTextParamVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static SessionTextParam FromSessionTextParamVariant1(string? value) => new SessionTextParam(value);

        /// <summary>
        ///
        /// </summary>
        public SessionTextParam(
            string? sessionTextParamVariant1,
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionInputTextParam>? inputTextParts
            )
        {
            SessionTextParamVariant1 = sessionTextParamVariant1;
            InputTextParts = inputTextParts;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            InputTextParts as object ??
            SessionTextParamVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            SessionTextParamVariant1?.ToString() ??
            InputTextParts?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsSessionTextParamVariant1 && !IsInputTextParts || !IsSessionTextParamVariant1 && IsInputTextParts;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<string, TResult>? sessionTextParamVariant1 = null,
            global::System.Func<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionInputTextParam>, TResult>? inputTextParts = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SessionTextParamVariant1 is { } __value0 && sessionTextParamVariant1 != null)
            {
                return sessionTextParamVariant1(__value0);
            }
            else if (InputTextParts is { } __value1 && inputTextParts != null)
            {
                return inputTextParts(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<string>? sessionTextParamVariant1 = null,

            global::System.Action<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionInputTextParam>>? inputTextParts = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SessionTextParamVariant1 is { } __value0)
            {
                sessionTextParamVariant1?.Invoke(__value0);
            }
            else if (InputTextParts is { } __value1)
            {
                inputTextParts?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<string>? sessionTextParamVariant1 = null,
            global::System.Action<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionInputTextParam>>? inputTextParts = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SessionTextParamVariant1 is { } __value0)
            {
                sessionTextParamVariant1?.Invoke(__value0);
            }
            else if (InputTextParts is { } __value1)
            {
                inputTextParts?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                SessionTextParamVariant1,
                typeof(string),
                InputTextParts,
                typeof(global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionInputTextParam>),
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
        public bool Equals(SessionTextParam other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<string?>.Default.Equals(SessionTextParamVariant1, other.SessionTextParamVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionInputTextParam>?>.Default.Equals(InputTextParts, other.InputTextParts)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(SessionTextParam obj1, SessionTextParam obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<SessionTextParam>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(SessionTextParam obj1, SessionTextParam obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is SessionTextParam o && Equals(o);
        }
    }
}
