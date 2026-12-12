#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Client events accepted by the Responses WebSocket server.
    /// </summary>
    public readonly partial struct ResponsesClientEvent : global::System.IEquatable<ResponsesClientEvent>
    {
        /// <summary>
        /// Client event for creating a response over a persistent WebSocket connection.<br/>
        /// This payload uses the same top-level fields as `POST /v1/responses`, plus<br/>
        /// WebSocket-only envelope metadata and content buffer references in user messages.<br/>
        /// A referenced buffer must belong to this connection and lane. The server consumes<br/>
        /// it once when accepting the request; no separate commit event is needed.<br/>
        /// Do not automatically resend a request after an error or connection loss when<br/>
        /// acceptance is uncertain.<br/>
        /// Notes:<br/>
        /// - `stream` is implicit over WebSocket and should not be sent.<br/>
        /// - `background` is not supported over WebSocket.<br/>
        /// - `stream_id` is WebSocket-only and is not part of `POST /v1/responses`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ResponsesClientEventResponseCreate? ResponseCreate { get; init; }
#else
        public global::tryAGI.OpenAI.ResponsesClientEventResponseCreate? ResponseCreate { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ResponseCreate))]
#endif
        public bool IsResponseCreate => ResponseCreate != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickResponseCreate(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ResponsesClientEventResponseCreate? value)
        {
            value = ResponseCreate;
            return IsResponseCreate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ResponsesClientEventResponseCreate PickResponseCreate() => ResponseCreate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ResponseCreate' but the value was {ToString()}.");

        /// <summary>
        /// Queues user input to steer a response on this WebSocket connection. Input<br/>
        /// can contain text, images, and files. Steering is supported only for<br/>
        /// single-agent responses on models and execution modes that support steering.<br/>
        /// Responses bound to a conversation or using automatic compaction do not<br/>
        /// support steering.<br/>
        /// A `response.steer.accepted` event acknowledges that the server owns the<br/>
        /// queued input, not that it has been applied. The successor's `response.created`<br/>
        /// event is the commit point. Input that cannot be committed is returned in<br/>
        /// `response.steer.failed`.<br/>
        /// Steering may cause the active response to finish at a safe output boundary<br/>
        /// with `response.incomplete` and `incomplete_details.reason` set to `steered`,<br/>
        /// followed automatically by a successor `response.created`. Normal completion<br/>
        /// can also be followed by an automatic successor. Automatic successors inherit<br/>
        /// the previous response's settings and continue from it with the queued input.<br/>
        /// If the response stops for client-owned tool output or approval, accepted<br/>
        /// steering input remains queued and `response.steer.pending` is emitted after<br/>
        /// `response.completed`. Fill the `required_input` stubs from that event with<br/>
        /// saved tool results or approval decisions, and send one explicit<br/>
        /// `response.create` per parent with the same `previous_response_id` and<br/>
        /// WebSocket lane. Do not rerun tools or resend accepted steering input. The<br/>
        /// queued input is prepended in submission order to that request's input, and<br/>
        /// the explicit request retains its own settings.<br/>
        /// This event accepts only `type`, `previous_response_id`, and `input`. Do not<br/>
        /// send `stream_id`; the target response determines the WebSocket lane.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ResponseSteerEvent? ResponseSteer { get; init; }
#else
        public global::tryAGI.OpenAI.ResponseSteerEvent? ResponseSteer { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ResponseSteer))]
#endif
        public bool IsResponseSteer => ResponseSteer != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickResponseSteer(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ResponseSteerEvent? value)
        {
            value = ResponseSteer;
            return IsResponseSteer;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ResponseSteerEvent PickResponseSteer() => ResponseSteer is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ResponseSteer' but the value was {ToString()}.");

        /// <summary>
        /// Create a temporary audio buffer on this connection and lane. Declare the actual<br/>
        /// source format and wait for `content_part_buffer.created` before appending.<br/>
        /// The buffer expires five minutes after creation or the last successful append.<br/>
        /// At most 16 buffers may be live on one connection. Live buffers and accepted<br/>
        /// in-flight buffered responses share a 64 MiB audio budget. Closing the connection<br/>
        /// discards its buffers. Each control event must fit within 512 KiB of JSON.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ResponseContentPartBufferCreateEvent? ContentPartBufferCreate { get; init; }
#else
        public global::tryAGI.OpenAI.ResponseContentPartBufferCreateEvent? ContentPartBufferCreate { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ContentPartBufferCreate))]
#endif
        public bool IsContentPartBufferCreate => ContentPartBufferCreate != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickContentPartBufferCreate(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ResponseContentPartBufferCreateEvent? value)
        {
            value = ContentPartBufferCreate;
            return IsContentPartBufferCreate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ResponseContentPartBufferCreateEvent PickContentPartBufferCreate() => ContentPartBufferCreate is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ContentPartBufferCreate' but the value was {ToString()}.");

        /// <summary>
        /// Append successive chunks of one recording in order. Encode each chunk<br/>
        /// independently as standard base64, without a data URL prefix, and wait for<br/>
        /// `content_part_buffer.appended` before appending again or creating a response.<br/>
        /// Each append is limited to 256 KiB of decoded audio and 512 KiB of control-event<br/>
        /// JSON. The complete clip must be at most 20 minutes and fit within the 50 MiB<br/>
        /// data URL limit after base64 encoding, including its prefix. Do not replay an<br/>
        /// append after an error or connection loss when acceptance is uncertain.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ResponseContentPartBufferAppendEvent? ContentPartBufferAppend { get; init; }
#else
        public global::tryAGI.OpenAI.ResponseContentPartBufferAppendEvent? ContentPartBufferAppend { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ContentPartBufferAppend))]
#endif
        public bool IsContentPartBufferAppend => ContentPartBufferAppend != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickContentPartBufferAppend(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ResponseContentPartBufferAppendEvent? value)
        {
            value = ContentPartBufferAppend;
            return IsContentPartBufferAppend;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ResponseContentPartBufferAppendEvent PickContentPartBufferAppend() => ContentPartBufferAppend is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ContentPartBufferAppend' but the value was {ToString()}.");

        /// <summary>
        /// Discard a live, unused audio buffer on this connection and lane.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.ResponseContentPartBufferDeleteEvent? ContentPartBufferDelete { get; init; }
#else
        public global::tryAGI.OpenAI.ResponseContentPartBufferDeleteEvent? ContentPartBufferDelete { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ContentPartBufferDelete))]
#endif
        public bool IsContentPartBufferDelete => ContentPartBufferDelete != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickContentPartBufferDelete(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.ResponseContentPartBufferDeleteEvent? value)
        {
            value = ContentPartBufferDelete;
            return IsContentPartBufferDelete;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.ResponseContentPartBufferDeleteEvent PickContentPartBufferDelete() => ContentPartBufferDelete is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ContentPartBufferDelete' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesClientEvent(global::tryAGI.OpenAI.ResponsesClientEventResponseCreate value) => new ResponsesClientEvent((global::tryAGI.OpenAI.ResponsesClientEventResponseCreate?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ResponsesClientEventResponseCreate?(ResponsesClientEvent @this) => @this.ResponseCreate;

        /// <summary>
        ///
        /// </summary>
        public ResponsesClientEvent(global::tryAGI.OpenAI.ResponsesClientEventResponseCreate? value)
        {
            ResponseCreate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesClientEvent FromResponseCreate(global::tryAGI.OpenAI.ResponsesClientEventResponseCreate? value) => new ResponsesClientEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesClientEvent(global::tryAGI.OpenAI.ResponseSteerEvent value) => new ResponsesClientEvent((global::tryAGI.OpenAI.ResponseSteerEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ResponseSteerEvent?(ResponsesClientEvent @this) => @this.ResponseSteer;

        /// <summary>
        ///
        /// </summary>
        public ResponsesClientEvent(global::tryAGI.OpenAI.ResponseSteerEvent? value)
        {
            ResponseSteer = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesClientEvent FromResponseSteer(global::tryAGI.OpenAI.ResponseSteerEvent? value) => new ResponsesClientEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesClientEvent(global::tryAGI.OpenAI.ResponseContentPartBufferCreateEvent value) => new ResponsesClientEvent((global::tryAGI.OpenAI.ResponseContentPartBufferCreateEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ResponseContentPartBufferCreateEvent?(ResponsesClientEvent @this) => @this.ContentPartBufferCreate;

        /// <summary>
        ///
        /// </summary>
        public ResponsesClientEvent(global::tryAGI.OpenAI.ResponseContentPartBufferCreateEvent? value)
        {
            ContentPartBufferCreate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesClientEvent FromContentPartBufferCreate(global::tryAGI.OpenAI.ResponseContentPartBufferCreateEvent? value) => new ResponsesClientEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesClientEvent(global::tryAGI.OpenAI.ResponseContentPartBufferAppendEvent value) => new ResponsesClientEvent((global::tryAGI.OpenAI.ResponseContentPartBufferAppendEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ResponseContentPartBufferAppendEvent?(ResponsesClientEvent @this) => @this.ContentPartBufferAppend;

        /// <summary>
        ///
        /// </summary>
        public ResponsesClientEvent(global::tryAGI.OpenAI.ResponseContentPartBufferAppendEvent? value)
        {
            ContentPartBufferAppend = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesClientEvent FromContentPartBufferAppend(global::tryAGI.OpenAI.ResponseContentPartBufferAppendEvent? value) => new ResponsesClientEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ResponsesClientEvent(global::tryAGI.OpenAI.ResponseContentPartBufferDeleteEvent value) => new ResponsesClientEvent((global::tryAGI.OpenAI.ResponseContentPartBufferDeleteEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.ResponseContentPartBufferDeleteEvent?(ResponsesClientEvent @this) => @this.ContentPartBufferDelete;

        /// <summary>
        ///
        /// </summary>
        public ResponsesClientEvent(global::tryAGI.OpenAI.ResponseContentPartBufferDeleteEvent? value)
        {
            ContentPartBufferDelete = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ResponsesClientEvent FromContentPartBufferDelete(global::tryAGI.OpenAI.ResponseContentPartBufferDeleteEvent? value) => new ResponsesClientEvent(value);

        /// <summary>
        ///
        /// </summary>
        public ResponsesClientEvent(
            global::tryAGI.OpenAI.ResponsesClientEventResponseCreate? responseCreate,
            global::tryAGI.OpenAI.ResponseSteerEvent? responseSteer,
            global::tryAGI.OpenAI.ResponseContentPartBufferCreateEvent? contentPartBufferCreate,
            global::tryAGI.OpenAI.ResponseContentPartBufferAppendEvent? contentPartBufferAppend,
            global::tryAGI.OpenAI.ResponseContentPartBufferDeleteEvent? contentPartBufferDelete
            )
        {
            ResponseCreate = responseCreate;
            ResponseSteer = responseSteer;
            ContentPartBufferCreate = contentPartBufferCreate;
            ContentPartBufferAppend = contentPartBufferAppend;
            ContentPartBufferDelete = contentPartBufferDelete;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ContentPartBufferDelete as object ??
            ContentPartBufferAppend as object ??
            ContentPartBufferCreate as object ??
            ResponseSteer as object ??
            ResponseCreate as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            ResponseCreate?.ToString() ??
            ResponseSteer?.ToString() ??
            ContentPartBufferCreate?.ToString() ??
            ContentPartBufferAppend?.ToString() ??
            ContentPartBufferDelete?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsResponseCreate || IsResponseSteer || IsContentPartBufferCreate || IsContentPartBufferAppend || IsContentPartBufferDelete;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.ResponsesClientEventResponseCreate?, TResult>? responseCreate = null,
            global::System.Func<global::tryAGI.OpenAI.ResponseSteerEvent, TResult>? responseSteer = null,
            global::System.Func<global::tryAGI.OpenAI.ResponseContentPartBufferCreateEvent, TResult>? contentPartBufferCreate = null,
            global::System.Func<global::tryAGI.OpenAI.ResponseContentPartBufferAppendEvent, TResult>? contentPartBufferAppend = null,
            global::System.Func<global::tryAGI.OpenAI.ResponseContentPartBufferDeleteEvent, TResult>? contentPartBufferDelete = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ResponseCreate is { } __value0 && responseCreate != null)
            {
                return responseCreate(__value0);
            }
            else if (ResponseSteer is { } __value1 && responseSteer != null)
            {
                return responseSteer(__value1);
            }
            else if (ContentPartBufferCreate is { } __value2 && contentPartBufferCreate != null)
            {
                return contentPartBufferCreate(__value2);
            }
            else if (ContentPartBufferAppend is { } __value3 && contentPartBufferAppend != null)
            {
                return contentPartBufferAppend(__value3);
            }
            else if (ContentPartBufferDelete is { } __value4 && contentPartBufferDelete != null)
            {
                return contentPartBufferDelete(__value4);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.ResponsesClientEventResponseCreate?>? responseCreate = null,

            global::System.Action<global::tryAGI.OpenAI.ResponseSteerEvent>? responseSteer = null,

            global::System.Action<global::tryAGI.OpenAI.ResponseContentPartBufferCreateEvent>? contentPartBufferCreate = null,

            global::System.Action<global::tryAGI.OpenAI.ResponseContentPartBufferAppendEvent>? contentPartBufferAppend = null,

            global::System.Action<global::tryAGI.OpenAI.ResponseContentPartBufferDeleteEvent>? contentPartBufferDelete = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ResponseCreate is { } __value0)
            {
                responseCreate?.Invoke(__value0);
            }
            else if (ResponseSteer is { } __value1)
            {
                responseSteer?.Invoke(__value1);
            }
            else if (ContentPartBufferCreate is { } __value2)
            {
                contentPartBufferCreate?.Invoke(__value2);
            }
            else if (ContentPartBufferAppend is { } __value3)
            {
                contentPartBufferAppend?.Invoke(__value3);
            }
            else if (ContentPartBufferDelete is { } __value4)
            {
                contentPartBufferDelete?.Invoke(__value4);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.ResponsesClientEventResponseCreate?>? responseCreate = null,
            global::System.Action<global::tryAGI.OpenAI.ResponseSteerEvent>? responseSteer = null,
            global::System.Action<global::tryAGI.OpenAI.ResponseContentPartBufferCreateEvent>? contentPartBufferCreate = null,
            global::System.Action<global::tryAGI.OpenAI.ResponseContentPartBufferAppendEvent>? contentPartBufferAppend = null,
            global::System.Action<global::tryAGI.OpenAI.ResponseContentPartBufferDeleteEvent>? contentPartBufferDelete = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ResponseCreate is { } __value0)
            {
                responseCreate?.Invoke(__value0);
            }
            else if (ResponseSteer is { } __value1)
            {
                responseSteer?.Invoke(__value1);
            }
            else if (ContentPartBufferCreate is { } __value2)
            {
                contentPartBufferCreate?.Invoke(__value2);
            }
            else if (ContentPartBufferAppend is { } __value3)
            {
                contentPartBufferAppend?.Invoke(__value3);
            }
            else if (ContentPartBufferDelete is { } __value4)
            {
                contentPartBufferDelete?.Invoke(__value4);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                ResponseCreate,
                typeof(global::tryAGI.OpenAI.ResponsesClientEventResponseCreate),
                ResponseSteer,
                typeof(global::tryAGI.OpenAI.ResponseSteerEvent),
                ContentPartBufferCreate,
                typeof(global::tryAGI.OpenAI.ResponseContentPartBufferCreateEvent),
                ContentPartBufferAppend,
                typeof(global::tryAGI.OpenAI.ResponseContentPartBufferAppendEvent),
                ContentPartBufferDelete,
                typeof(global::tryAGI.OpenAI.ResponseContentPartBufferDeleteEvent),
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
        public bool Equals(ResponsesClientEvent other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ResponsesClientEventResponseCreate?>.Default.Equals(ResponseCreate, other.ResponseCreate) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ResponseSteerEvent?>.Default.Equals(ResponseSteer, other.ResponseSteer) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ResponseContentPartBufferCreateEvent?>.Default.Equals(ContentPartBufferCreate, other.ContentPartBufferCreate) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ResponseContentPartBufferAppendEvent?>.Default.Equals(ContentPartBufferAppend, other.ContentPartBufferAppend) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.ResponseContentPartBufferDeleteEvent?>.Default.Equals(ContentPartBufferDelete, other.ContentPartBufferDelete)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ResponsesClientEvent obj1, ResponsesClientEvent obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ResponsesClientEvent>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ResponsesClientEvent obj1, ResponsesClientEvent obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ResponsesClientEvent o && Equals(o);
        }
    }
}
