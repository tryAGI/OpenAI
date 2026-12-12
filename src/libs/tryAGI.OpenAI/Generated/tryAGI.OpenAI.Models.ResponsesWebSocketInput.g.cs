#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Input for a response over WebSocket. User messages may reference temporary<br/>
    /// content buffers on this connection and lane.
    /// </summary>
    public readonly partial struct ResponsesWebSocketInput : global::System.IEquatable<ResponsesWebSocketInput>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public string? TextInput { get; init; }
#else
        public string? TextInput { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TextInput))]
#endif
        public bool IsTextInput => TextInput != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTextInput(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out string? value)
        {
            value = TextInput;
            return IsTextInput;
        }

        /// <summary>
        ///
        /// </summary>
        public string PickTextInput() => TextInput is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TextInput' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.InputItem>? InputItemList { get; init; }
#else
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.InputItem>? InputItemList { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(InputItemList))]
#endif
        public bool IsInputItemList => InputItemList != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInputItemList(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::System.Collections.Generic.IList<global::tryAGI.OpenAI.InputItem>? value)
        {
            value = InputItemList;
            return IsInputItemList;
        }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.InputItem> PickInputItemList() => InputItemList is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InputItemList' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponsesWebSocketInputItem>? WebSocketInputItemList { get; init; }
#else
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponsesWebSocketInputItem>? WebSocketInputItemList { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WebSocketInputItemList))]
#endif
        public bool IsWebSocketInputItemList => WebSocketInputItemList != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWebSocketInputItemList(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponsesWebSocketInputItem>? value)
        {
            value = WebSocketInputItemList;
            return IsWebSocketInputItemList;
        }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponsesWebSocketInputItem> PickWebSocketInputItemList() => WebSocketInputItemList is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WebSocketInputItemList' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesWebSocketInput(string value) => new ResponsesWebSocketInput((string?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator string?(ResponsesWebSocketInput @this) => @this.TextInput;

        /// <summary>
        ///
        /// </summary>
        public ResponsesWebSocketInput(string? value)
        {
            TextInput = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesWebSocketInput FromTextInput(string? value) => new ResponsesWebSocketInput(value);

        /// <summary>
        ///
        /// </summary>
        public ResponsesWebSocketInput(
            string? textInput,
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.InputItem>? inputItemList,
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponsesWebSocketInputItem>? webSocketInputItemList
            )
        {
            TextInput = textInput;
            InputItemList = inputItemList;
            WebSocketInputItemList = webSocketInputItemList;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            WebSocketInputItemList as object ??
            InputItemList as object ??
            TextInput as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            TextInput?.ToString() ??
            InputItemList?.ToString() ??
            WebSocketInputItemList?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsTextInput || IsInputItemList || IsWebSocketInputItemList;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<string, TResult>? textInput = null,
            global::System.Func<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.InputItem>, TResult>? inputItemList = null,
            global::System.Func<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponsesWebSocketInputItem>, TResult>? webSocketInputItemList = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TextInput is { } __value0 && textInput != null)
            {
                return textInput(__value0);
            }
            else if (InputItemList is { } __value1 && inputItemList != null)
            {
                return inputItemList(__value1);
            }
            else if (WebSocketInputItemList is { } __value2 && webSocketInputItemList != null)
            {
                return webSocketInputItemList(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<string>? textInput = null,

            global::System.Action<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.InputItem>>? inputItemList = null,

            global::System.Action<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponsesWebSocketInputItem>>? webSocketInputItemList = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TextInput is { } __value0)
            {
                textInput?.Invoke(__value0);
            }
            else if (InputItemList is { } __value1)
            {
                inputItemList?.Invoke(__value1);
            }
            else if (WebSocketInputItemList is { } __value2)
            {
                webSocketInputItemList?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<string>? textInput = null,
            global::System.Action<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.InputItem>>? inputItemList = null,
            global::System.Action<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponsesWebSocketInputItem>>? webSocketInputItemList = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TextInput is { } __value0)
            {
                textInput?.Invoke(__value0);
            }
            else if (InputItemList is { } __value1)
            {
                inputItemList?.Invoke(__value1);
            }
            else if (WebSocketInputItemList is { } __value2)
            {
                webSocketInputItemList?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                TextInput,
                typeof(string),
                InputItemList,
                typeof(global::System.Collections.Generic.IList<global::tryAGI.OpenAI.InputItem>),
                WebSocketInputItemList,
                typeof(global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponsesWebSocketInputItem>),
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
        public bool Equals(ResponsesWebSocketInput other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<string?>.Default.Equals(TextInput, other.TextInput) &&
                global::System.Collections.Generic.EqualityComparer<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.InputItem>?>.Default.Equals(InputItemList, other.InputItemList) &&
                global::System.Collections.Generic.EqualityComparer<global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponsesWebSocketInputItem>?>.Default.Equals(WebSocketInputItemList, other.WebSocketInputItemList)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ResponsesWebSocketInput obj1, ResponsesWebSocketInput obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ResponsesWebSocketInput>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ResponsesWebSocketInput obj1, ResponsesWebSocketInput obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ResponsesWebSocketInput o && Equals(o);
        }
    }
}
