#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct CreateSessionItemParam : global::System.IEquatable<CreateSessionItemParam>
    {
        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.CreateSessionItemParamDiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.SessionMessageParam? Message { get; init; }
#else
        public global::tryAGI.OpenAI.SessionMessageParam? Message { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Message))]
#endif
        public bool IsMessage => Message != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickMessage(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.SessionMessageParam? value)
        {
            value = Message;
            return IsMessage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.SessionMessageParam PickMessage() => Message is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Message' but the value was {ToString()}.");

        /// <summary>
        /// A historical call. If a result is supplied, it must follow the call and use its ID.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.SessionFunctionParamFunctionCall? FunctionCall { get; init; }
#else
        public global::tryAGI.OpenAI.SessionFunctionParamFunctionCall? FunctionCall { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FunctionCall))]
#endif
        public bool IsFunctionCall => FunctionCall != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFunctionCall(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.SessionFunctionParamFunctionCall? value)
        {
            value = FunctionCall;
            return IsFunctionCall;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.SessionFunctionParamFunctionCall PickFunctionCall() => FunctionCall is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FunctionCall' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.SessionFunctionParamFunctionCallOutput? FunctionCallOutput { get; init; }
#else
        public global::tryAGI.OpenAI.SessionFunctionParamFunctionCallOutput? FunctionCallOutput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FunctionCallOutput))]
#endif
        public bool IsFunctionCallOutput => FunctionCallOutput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFunctionCallOutput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.SessionFunctionParamFunctionCallOutput? value)
        {
            value = FunctionCallOutput;
            return IsFunctionCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.SessionFunctionParamFunctionCallOutput PickFunctionCallOutput() => FunctionCallOutput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FunctionCallOutput' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateSessionItemParam(global::tryAGI.OpenAI.SessionMessageParam value) => new CreateSessionItemParam((global::tryAGI.OpenAI.SessionMessageParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.SessionMessageParam?(CreateSessionItemParam @this) => @this.Message;

        /// <summary>
        ///
        /// </summary>
        public CreateSessionItemParam(global::tryAGI.OpenAI.SessionMessageParam? value)
        {
            Message = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateSessionItemParam FromMessage(global::tryAGI.OpenAI.SessionMessageParam? value) => new CreateSessionItemParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateSessionItemParam(global::tryAGI.OpenAI.SessionFunctionParamFunctionCall value) => new CreateSessionItemParam((global::tryAGI.OpenAI.SessionFunctionParamFunctionCall?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.SessionFunctionParamFunctionCall?(CreateSessionItemParam @this) => @this.FunctionCall;

        /// <summary>
        ///
        /// </summary>
        public CreateSessionItemParam(global::tryAGI.OpenAI.SessionFunctionParamFunctionCall? value)
        {
            FunctionCall = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateSessionItemParam FromFunctionCall(global::tryAGI.OpenAI.SessionFunctionParamFunctionCall? value) => new CreateSessionItemParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateSessionItemParam(global::tryAGI.OpenAI.SessionFunctionParamFunctionCallOutput value) => new CreateSessionItemParam((global::tryAGI.OpenAI.SessionFunctionParamFunctionCallOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.SessionFunctionParamFunctionCallOutput?(CreateSessionItemParam @this) => @this.FunctionCallOutput;

        /// <summary>
        ///
        /// </summary>
        public CreateSessionItemParam(global::tryAGI.OpenAI.SessionFunctionParamFunctionCallOutput? value)
        {
            FunctionCallOutput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateSessionItemParam FromFunctionCallOutput(global::tryAGI.OpenAI.SessionFunctionParamFunctionCallOutput? value) => new CreateSessionItemParam(value);

        /// <summary>
        ///
        /// </summary>
        public CreateSessionItemParam(
            global::tryAGI.OpenAI.CreateSessionItemParamDiscriminatorType? type,
            global::tryAGI.OpenAI.SessionMessageParam? message,
            global::tryAGI.OpenAI.SessionFunctionParamFunctionCall? functionCall,
            global::tryAGI.OpenAI.SessionFunctionParamFunctionCallOutput? functionCallOutput
            )
        {
            Type = type;

            Message = message;
            FunctionCall = functionCall;
            FunctionCallOutput = functionCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            FunctionCallOutput as object ??
            FunctionCall as object ??
            Message as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Message?.ToString() ??
            FunctionCall?.ToString() ??
            FunctionCallOutput?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsMessage && !IsFunctionCall && !IsFunctionCallOutput || !IsMessage && IsFunctionCall && !IsFunctionCallOutput || !IsMessage && !IsFunctionCall && IsFunctionCallOutput;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.SessionMessageParam?, TResult>? message = null,
            global::System.Func<global::tryAGI.OpenAI.SessionFunctionParamFunctionCall, TResult>? functionCall = null,
            global::System.Func<global::tryAGI.OpenAI.SessionFunctionParamFunctionCallOutput, TResult>? functionCallOutput = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Message is { } __value0 && message != null)
            {
                return message(__value0);
            }
            else if (FunctionCall is { } __value1 && functionCall != null)
            {
                return functionCall(__value1);
            }
            else if (FunctionCallOutput is { } __value2 && functionCallOutput != null)
            {
                return functionCallOutput(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.SessionMessageParam?>? message = null,

            global::System.Action<global::tryAGI.OpenAI.SessionFunctionParamFunctionCall>? functionCall = null,

            global::System.Action<global::tryAGI.OpenAI.SessionFunctionParamFunctionCallOutput>? functionCallOutput = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Message is { } __value0)
            {
                message?.Invoke(__value0);
            }
            else if (FunctionCall is { } __value1)
            {
                functionCall?.Invoke(__value1);
            }
            else if (FunctionCallOutput is { } __value2)
            {
                functionCallOutput?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.SessionMessageParam?>? message = null,
            global::System.Action<global::tryAGI.OpenAI.SessionFunctionParamFunctionCall>? functionCall = null,
            global::System.Action<global::tryAGI.OpenAI.SessionFunctionParamFunctionCallOutput>? functionCallOutput = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Message is { } __value0)
            {
                message?.Invoke(__value0);
            }
            else if (FunctionCall is { } __value1)
            {
                functionCall?.Invoke(__value1);
            }
            else if (FunctionCallOutput is { } __value2)
            {
                functionCallOutput?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Message,
                typeof(global::tryAGI.OpenAI.SessionMessageParam),
                FunctionCall,
                typeof(global::tryAGI.OpenAI.SessionFunctionParamFunctionCall),
                FunctionCallOutput,
                typeof(global::tryAGI.OpenAI.SessionFunctionParamFunctionCallOutput),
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
        public bool Equals(CreateSessionItemParam other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.SessionMessageParam?>.Default.Equals(Message, other.Message) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.SessionFunctionParamFunctionCall?>.Default.Equals(FunctionCall, other.FunctionCall) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.SessionFunctionParamFunctionCallOutput?>.Default.Equals(FunctionCallOutput, other.FunctionCallOutput)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CreateSessionItemParam obj1, CreateSessionItemParam obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<CreateSessionItemParam>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CreateSessionItemParam obj1, CreateSessionItemParam obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CreateSessionItemParam o && Equals(o);
        }
    }
}
