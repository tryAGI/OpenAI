#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct SessionInputTextParam : global::System.IEquatable<SessionInputTextParam>
    {
        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.SessionInputTextParamDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.SessionInputTextParamInputText? InputText { get; init; }
#else
        public global::tryAGI.OpenAI.SessionInputTextParamInputText? InputText { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(InputText))]
#endif
        public bool IsInputText => InputText != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInputText(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.SessionInputTextParamInputText? value)
        {
            value = InputText;
            return IsInputText;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.SessionInputTextParamInputText PickInputText() => InputText is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputText' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator SessionInputTextParam(global::tryAGI.OpenAI.SessionInputTextParamInputText value) => new SessionInputTextParam((global::tryAGI.OpenAI.SessionInputTextParamInputText?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.SessionInputTextParamInputText?(SessionInputTextParam @this) => @this.InputText;

        /// <summary>
        ///
        /// </summary>
        public SessionInputTextParam(global::tryAGI.OpenAI.SessionInputTextParamInputText? value)
        {
            InputText = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static SessionInputTextParam FromInputText(global::tryAGI.OpenAI.SessionInputTextParamInputText? value) => new SessionInputTextParam(value);

        /// <summary>
        ///
        /// </summary>
        public SessionInputTextParam(
            global::tryAGI.OpenAI.SessionInputTextParamDiscriminatorType? type,
            global::tryAGI.OpenAI.SessionInputTextParamInputText? inputText
            )
        {
            Type = type;

            InputText = inputText;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            InputText as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            InputText?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsInputText;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.SessionInputTextParamInputText, TResult>? inputText = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (InputText is { } __value0 && inputText != null)
            {
                return inputText(__value0);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.SessionInputTextParamInputText>? inputText = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (InputText is { } __value0)
            {
                inputText?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.SessionInputTextParamInputText>? inputText = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (InputText is { } __value0)
            {
                inputText?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                InputText,
                typeof(global::tryAGI.OpenAI.SessionInputTextParamInputText),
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
        public bool Equals(SessionInputTextParam other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.SessionInputTextParamInputText?>.Default.Equals(InputText, other.InputText)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(SessionInputTextParam obj1, SessionInputTextParam obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<SessionInputTextParam>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(SessionInputTextParam obj1, SessionInputTextParam obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is SessionInputTextParam o && Equals(o);
        }
    }
}
