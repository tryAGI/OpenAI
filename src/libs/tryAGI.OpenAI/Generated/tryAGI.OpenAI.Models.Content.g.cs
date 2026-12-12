#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Multi-modal input and output contents.
    /// </summary>
    public readonly partial struct Content : global::System.IEquatable<Content>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ReturnedInputContent? InputContentTypes { get; init; }
#else
        public global::tryAGI.OpenAI.ReturnedInputContent? InputContentTypes { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(InputContentTypes))]
#endif
        public bool IsInputContentTypes => InputContentTypes != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInputContentTypes(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ReturnedInputContent? value)
        {
            value = InputContentTypes;
            return IsInputContentTypes;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ReturnedInputContent PickInputContentTypes() => InputContentTypes is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputContentTypes' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.OutputContent? OutputContentTypes { get; init; }
#else
        public global::tryAGI.OpenAI.OutputContent? OutputContentTypes { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(OutputContentTypes))]
#endif
        public bool IsOutputContentTypes => OutputContentTypes != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOutputContentTypes(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.OutputContent? value)
        {
            value = OutputContentTypes;
            return IsOutputContentTypes;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.OutputContent PickOutputContentTypes() => OutputContentTypes is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'OutputContentTypes' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Content(global::tryAGI.OpenAI.ReturnedInputContent value) => new Content((global::tryAGI.OpenAI.ReturnedInputContent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ReturnedInputContent?(Content @this) => @this.InputContentTypes;

        /// <summary>
        ///
        /// </summary>
        public Content(global::tryAGI.OpenAI.ReturnedInputContent? value)
        {
            InputContentTypes = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Content FromInputContentTypes(global::tryAGI.OpenAI.ReturnedInputContent? value) => new Content(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Content(global::tryAGI.OpenAI.OutputContent value) => new Content((global::tryAGI.OpenAI.OutputContent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.OutputContent?(Content @this) => @this.OutputContentTypes;

        /// <summary>
        ///
        /// </summary>
        public Content(global::tryAGI.OpenAI.OutputContent? value)
        {
            OutputContentTypes = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Content FromOutputContentTypes(global::tryAGI.OpenAI.OutputContent? value) => new Content(value);

        /// <summary>
        ///
        /// </summary>
        public Content(
            global::tryAGI.OpenAI.ReturnedInputContent? inputContentTypes,
            global::tryAGI.OpenAI.OutputContent? outputContentTypes
            )
        {
            InputContentTypes = inputContentTypes;
            OutputContentTypes = outputContentTypes;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            OutputContentTypes as object ??
            InputContentTypes as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            InputContentTypes?.ToString() ??
            OutputContentTypes?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsInputContentTypes && !IsOutputContentTypes || !IsInputContentTypes && IsOutputContentTypes;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.ReturnedInputContent?, TResult>? inputContentTypes = null,
            global::System.Func<global::tryAGI.OpenAI.OutputContent?, TResult>? outputContentTypes = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (InputContentTypes is { } __value0 && inputContentTypes != null)
            {
                return inputContentTypes(__value0);
            }
            else if (OutputContentTypes is { } __value1 && outputContentTypes != null)
            {
                return outputContentTypes(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.ReturnedInputContent?>? inputContentTypes = null,

            global::System.Action<global::tryAGI.OpenAI.OutputContent?>? outputContentTypes = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (InputContentTypes is { } __value0)
            {
                inputContentTypes?.Invoke(__value0);
            }
            else if (OutputContentTypes is { } __value1)
            {
                outputContentTypes?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.ReturnedInputContent?>? inputContentTypes = null,
            global::System.Action<global::tryAGI.OpenAI.OutputContent?>? outputContentTypes = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (InputContentTypes is { } __value0)
            {
                inputContentTypes?.Invoke(__value0);
            }
            else if (OutputContentTypes is { } __value1)
            {
                outputContentTypes?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                InputContentTypes,
                typeof(global::tryAGI.OpenAI.ReturnedInputContent),
                OutputContentTypes,
                typeof(global::tryAGI.OpenAI.OutputContent),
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
        public bool Equals(Content other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ReturnedInputContent?>.Default.Equals(InputContentTypes, other.InputContentTypes) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.OutputContent?>.Default.Equals(OutputContentTypes, other.OutputContentTypes)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Content obj1, Content obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Content>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Content obj1, Content obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Content o && Equals(o);
        }
    }
}
