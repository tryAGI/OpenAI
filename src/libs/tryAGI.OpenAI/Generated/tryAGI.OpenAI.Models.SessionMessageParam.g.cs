#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct SessionMessageParam : global::System.IEquatable<SessionMessageParam>
    {
        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.SessionMessageParamDiscriminatorRole? Role { get; }

        /// <summary>
        /// A user message with text or structured content.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.SessionMessageParamUser? User { get; init; }
#else
        public global::tryAGI.OpenAI.SessionMessageParamUser? User { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(User))]
#endif
        public bool IsUser => User != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUser(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.SessionMessageParamUser? value)
        {
            value = User;
            return IsUser;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.SessionMessageParamUser PickUser() => User is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'User' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.SessionMessageParamDeveloper? Developer { get; init; }
#else
        public global::tryAGI.OpenAI.SessionMessageParamDeveloper? Developer { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Developer))]
#endif
        public bool IsDeveloper => Developer != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDeveloper(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.SessionMessageParamDeveloper? value)
        {
            value = Developer;
            return IsDeveloper;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.SessionMessageParamDeveloper PickDeveloper() => Developer is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Developer' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.SessionMessageParamAssistant? Assistant { get; init; }
#else
        public global::tryAGI.OpenAI.SessionMessageParamAssistant? Assistant { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Assistant))]
#endif
        public bool IsAssistant => Assistant != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAssistant(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.SessionMessageParamAssistant? value)
        {
            value = Assistant;
            return IsAssistant;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.SessionMessageParamAssistant PickAssistant() => Assistant is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Assistant' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator SessionMessageParam(global::tryAGI.OpenAI.SessionMessageParamUser value) => new SessionMessageParam((global::tryAGI.OpenAI.SessionMessageParamUser?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.SessionMessageParamUser?(SessionMessageParam @this) => @this.User;

        /// <summary>
        ///
        /// </summary>
        public SessionMessageParam(global::tryAGI.OpenAI.SessionMessageParamUser? value)
        {
            User = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static SessionMessageParam FromUser(global::tryAGI.OpenAI.SessionMessageParamUser? value) => new SessionMessageParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator SessionMessageParam(global::tryAGI.OpenAI.SessionMessageParamDeveloper value) => new SessionMessageParam((global::tryAGI.OpenAI.SessionMessageParamDeveloper?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.SessionMessageParamDeveloper?(SessionMessageParam @this) => @this.Developer;

        /// <summary>
        ///
        /// </summary>
        public SessionMessageParam(global::tryAGI.OpenAI.SessionMessageParamDeveloper? value)
        {
            Developer = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static SessionMessageParam FromDeveloper(global::tryAGI.OpenAI.SessionMessageParamDeveloper? value) => new SessionMessageParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator SessionMessageParam(global::tryAGI.OpenAI.SessionMessageParamAssistant value) => new SessionMessageParam((global::tryAGI.OpenAI.SessionMessageParamAssistant?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.SessionMessageParamAssistant?(SessionMessageParam @this) => @this.Assistant;

        /// <summary>
        ///
        /// </summary>
        public SessionMessageParam(global::tryAGI.OpenAI.SessionMessageParamAssistant? value)
        {
            Assistant = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static SessionMessageParam FromAssistant(global::tryAGI.OpenAI.SessionMessageParamAssistant? value) => new SessionMessageParam(value);

        /// <summary>
        ///
        /// </summary>
        public SessionMessageParam(
            global::tryAGI.OpenAI.SessionMessageParamDiscriminatorRole? role,
            global::tryAGI.OpenAI.SessionMessageParamUser? user,
            global::tryAGI.OpenAI.SessionMessageParamDeveloper? developer,
            global::tryAGI.OpenAI.SessionMessageParamAssistant? assistant
            )
        {
            Role = role;

            User = user;
            Developer = developer;
            Assistant = assistant;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Assistant as object ??
            Developer as object ??
            User as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            User?.ToString() ??
            Developer?.ToString() ??
            Assistant?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsUser && !IsDeveloper && !IsAssistant || !IsUser && IsDeveloper && !IsAssistant || !IsUser && !IsDeveloper && IsAssistant;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.SessionMessageParamUser, TResult>? user = null,
            global::System.Func<global::tryAGI.OpenAI.SessionMessageParamDeveloper, TResult>? developer = null,
            global::System.Func<global::tryAGI.OpenAI.SessionMessageParamAssistant, TResult>? assistant = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (User is { } __value0 && user != null)
            {
                return user(__value0);
            }
            else if (Developer is { } __value1 && developer != null)
            {
                return developer(__value1);
            }
            else if (Assistant is { } __value2 && assistant != null)
            {
                return assistant(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.SessionMessageParamUser>? user = null,

            global::System.Action<global::tryAGI.OpenAI.SessionMessageParamDeveloper>? developer = null,

            global::System.Action<global::tryAGI.OpenAI.SessionMessageParamAssistant>? assistant = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (User is { } __value0)
            {
                user?.Invoke(__value0);
            }
            else if (Developer is { } __value1)
            {
                developer?.Invoke(__value1);
            }
            else if (Assistant is { } __value2)
            {
                assistant?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.SessionMessageParamUser>? user = null,
            global::System.Action<global::tryAGI.OpenAI.SessionMessageParamDeveloper>? developer = null,
            global::System.Action<global::tryAGI.OpenAI.SessionMessageParamAssistant>? assistant = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (User is { } __value0)
            {
                user?.Invoke(__value0);
            }
            else if (Developer is { } __value1)
            {
                developer?.Invoke(__value1);
            }
            else if (Assistant is { } __value2)
            {
                assistant?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                User,
                typeof(global::tryAGI.OpenAI.SessionMessageParamUser),
                Developer,
                typeof(global::tryAGI.OpenAI.SessionMessageParamDeveloper),
                Assistant,
                typeof(global::tryAGI.OpenAI.SessionMessageParamAssistant),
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
        public bool Equals(SessionMessageParam other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.SessionMessageParamUser?>.Default.Equals(User, other.User) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.SessionMessageParamDeveloper?>.Default.Equals(Developer, other.Developer) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.SessionMessageParamAssistant?>.Default.Equals(Assistant, other.Assistant)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(SessionMessageParam obj1, SessionMessageParam obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<SessionMessageParam>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(SessionMessageParam obj1, SessionMessageParam obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is SessionMessageParam o && Equals(o);
        }
    }
}
