#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct AssistantTextParam : global::System.IEquatable<AssistantTextParam>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.SessionTextParam? Session { get; init; }
#else
        public global::tryAGI.OpenAI.SessionTextParam? Session { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Session))]
#endif
        public bool IsSession => Session != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSession(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.SessionTextParam? value)
        {
            value = Session;
            return IsSession;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.SessionTextParam PickSession() => Session is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Session' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionOutputTextParam>? OutputTextParts { get; init; }
#else
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionOutputTextParam>? OutputTextParts { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OutputTextParts))]
#endif
        public bool IsOutputTextParts => OutputTextParts != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOutputTextParts(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionOutputTextParam>? value)
        {
            value = OutputTextParts;
            return IsOutputTextParts;
        }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionOutputTextParam> PickOutputTextParts() => OutputTextParts is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OutputTextParts' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator AssistantTextParam(global::tryAGI.OpenAI.SessionTextParam value) => new AssistantTextParam((global::tryAGI.OpenAI.SessionTextParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.SessionTextParam?(AssistantTextParam @this) => @this.Session;

        /// <summary>
        ///
        /// </summary>
        public AssistantTextParam(global::tryAGI.OpenAI.SessionTextParam? value)
        {
            Session = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AssistantTextParam FromSession(global::tryAGI.OpenAI.SessionTextParam? value) => new AssistantTextParam(value);

        /// <summary>
        ///
        /// </summary>
        public AssistantTextParam(
            global::tryAGI.OpenAI.SessionTextParam? session,
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionOutputTextParam>? outputTextParts
            )
        {
            Session = session;
            OutputTextParts = outputTextParts;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            OutputTextParts as object ??
            Session as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Session?.ToString() ??
            OutputTextParts?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsSession && !IsOutputTextParts || !IsSession && IsOutputTextParts;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.SessionTextParam?, TResult>? session = null,
            global::System.Func<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionOutputTextParam>, TResult>? outputTextParts = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Session is { } __value0 && session != null)
            {
                return session(__value0);
            }
            else if (OutputTextParts is { } __value1 && outputTextParts != null)
            {
                return outputTextParts(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.SessionTextParam?>? session = null,

            global::System.Action<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionOutputTextParam>>? outputTextParts = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Session is { } __value0)
            {
                session?.Invoke(__value0);
            }
            else if (OutputTextParts is { } __value1)
            {
                outputTextParts?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.SessionTextParam?>? session = null,
            global::System.Action<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionOutputTextParam>>? outputTextParts = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Session is { } __value0)
            {
                session?.Invoke(__value0);
            }
            else if (OutputTextParts is { } __value1)
            {
                outputTextParts?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Session,
                typeof(global::tryAGI.OpenAI.SessionTextParam),
                OutputTextParts,
                typeof(global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionOutputTextParam>),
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
        public bool Equals(AssistantTextParam other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.SessionTextParam?>.Default.Equals(Session, other.Session) &&
                global::System.Collections.Generic.EqualityComparer<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionOutputTextParam>?>.Default.Equals(OutputTextParts, other.OutputTextParts)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AssistantTextParam obj1, AssistantTextParam obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AssistantTextParam>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AssistantTextParam obj1, AssistantTextParam obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AssistantTextParam o && Equals(o);
        }
    }
}
