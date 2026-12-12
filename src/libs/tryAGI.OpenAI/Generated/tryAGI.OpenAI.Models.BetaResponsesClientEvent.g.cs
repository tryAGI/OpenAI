#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Client events accepted by the Responses WebSocket server.
    /// </summary>
    public readonly partial struct BetaResponsesClientEvent : global::System.IEquatable<BetaResponsesClientEvent>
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
        public global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreate? ResponseCreate { get; init; }
#else
        public global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreate? ResponseCreate { get; }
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
            out global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreate? value)
        {
            value = ResponseCreate;
            return IsResponseCreate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreate PickResponseCreate() => ResponseCreate is { } value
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
        public global::tryAGI.OpenAI.BetaResponseSteerEvent? ResponseSteer { get; init; }
#else
        public global::tryAGI.OpenAI.BetaResponseSteerEvent? ResponseSteer { get; }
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
            out global::tryAGI.OpenAI.BetaResponseSteerEvent? value)
        {
            value = ResponseSteer;
            return IsResponseSteer;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaResponseSteerEvent PickResponseSteer() => ResponseSteer is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ResponseSteer' but the value was {ToString()}.");

        /// <summary>
        /// Injects input items into an active response over a WebSocket connection.<br/>
        /// The items are validated and committed atomically. Currently, the server<br/>
        /// accepts client-owned tool outputs that resume a waiting agent.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaResponseInjectEvent? ResponseInject { get; init; }
#else
        public global::tryAGI.OpenAI.BetaResponseInjectEvent? ResponseInject { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ResponseInject))]
#endif
        public bool IsResponseInject => ResponseInject != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickResponseInject(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaResponseInjectEvent? value)
        {
            value = ResponseInject;
            return IsResponseInject;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaResponseInjectEvent PickResponseInject() => ResponseInject is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ResponseInject' but the value was {ToString()}.");

        /// <summary>
        /// Create a temporary audio buffer on this connection and lane. Declare the actual<br/>
        /// source format and wait for `content_part_buffer.created` before appending.<br/>
        /// The buffer expires five minutes after creation or the last successful append.<br/>
        /// At most 16 buffers may be live on one connection. Live buffers and accepted<br/>
        /// in-flight buffered responses share a 64 MiB audio budget. Closing the connection<br/>
        /// discards its buffers. Each control event must fit within 512 KiB of JSON.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaResponseContentPartBufferCreateEvent? ContentPartBufferCreate { get; init; }
#else
        public global::tryAGI.OpenAI.BetaResponseContentPartBufferCreateEvent? ContentPartBufferCreate { get; }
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
            out global::tryAGI.OpenAI.BetaResponseContentPartBufferCreateEvent? value)
        {
            value = ContentPartBufferCreate;
            return IsContentPartBufferCreate;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaResponseContentPartBufferCreateEvent PickContentPartBufferCreate() => ContentPartBufferCreate is { } value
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
        public global::tryAGI.OpenAI.BetaResponseContentPartBufferAppendEvent? ContentPartBufferAppend { get; init; }
#else
        public global::tryAGI.OpenAI.BetaResponseContentPartBufferAppendEvent? ContentPartBufferAppend { get; }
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
            out global::tryAGI.OpenAI.BetaResponseContentPartBufferAppendEvent? value)
        {
            value = ContentPartBufferAppend;
            return IsContentPartBufferAppend;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaResponseContentPartBufferAppendEvent PickContentPartBufferAppend() => ContentPartBufferAppend is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ContentPartBufferAppend' but the value was {ToString()}.");

        /// <summary>
        /// Discard a live, unused audio buffer on this connection and lane.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaResponseContentPartBufferDeleteEvent? ContentPartBufferDelete { get; init; }
#else
        public global::tryAGI.OpenAI.BetaResponseContentPartBufferDeleteEvent? ContentPartBufferDelete { get; }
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
            out global::tryAGI.OpenAI.BetaResponseContentPartBufferDeleteEvent? value)
        {
            value = ContentPartBufferDelete;
            return IsContentPartBufferDelete;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaResponseContentPartBufferDeleteEvent PickContentPartBufferDelete() => ContentPartBufferDelete is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ContentPartBufferDelete' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponsesClientEvent(global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreate value) => new BetaResponsesClientEvent((global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreate?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreate?(BetaResponsesClientEvent @this) => @this.ResponseCreate;

        /// <summary>
        ///
        /// </summary>
        public BetaResponsesClientEvent(global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreate? value)
        {
            ResponseCreate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponsesClientEvent FromResponseCreate(global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreate? value) => new BetaResponsesClientEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponsesClientEvent(global::tryAGI.OpenAI.BetaResponseSteerEvent value) => new BetaResponsesClientEvent((global::tryAGI.OpenAI.BetaResponseSteerEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaResponseSteerEvent?(BetaResponsesClientEvent @this) => @this.ResponseSteer;

        /// <summary>
        ///
        /// </summary>
        public BetaResponsesClientEvent(global::tryAGI.OpenAI.BetaResponseSteerEvent? value)
        {
            ResponseSteer = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponsesClientEvent FromResponseSteer(global::tryAGI.OpenAI.BetaResponseSteerEvent? value) => new BetaResponsesClientEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponsesClientEvent(global::tryAGI.OpenAI.BetaResponseInjectEvent value) => new BetaResponsesClientEvent((global::tryAGI.OpenAI.BetaResponseInjectEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaResponseInjectEvent?(BetaResponsesClientEvent @this) => @this.ResponseInject;

        /// <summary>
        ///
        /// </summary>
        public BetaResponsesClientEvent(global::tryAGI.OpenAI.BetaResponseInjectEvent? value)
        {
            ResponseInject = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponsesClientEvent FromResponseInject(global::tryAGI.OpenAI.BetaResponseInjectEvent? value) => new BetaResponsesClientEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponsesClientEvent(global::tryAGI.OpenAI.BetaResponseContentPartBufferCreateEvent value) => new BetaResponsesClientEvent((global::tryAGI.OpenAI.BetaResponseContentPartBufferCreateEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaResponseContentPartBufferCreateEvent?(BetaResponsesClientEvent @this) => @this.ContentPartBufferCreate;

        /// <summary>
        ///
        /// </summary>
        public BetaResponsesClientEvent(global::tryAGI.OpenAI.BetaResponseContentPartBufferCreateEvent? value)
        {
            ContentPartBufferCreate = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponsesClientEvent FromContentPartBufferCreate(global::tryAGI.OpenAI.BetaResponseContentPartBufferCreateEvent? value) => new BetaResponsesClientEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponsesClientEvent(global::tryAGI.OpenAI.BetaResponseContentPartBufferAppendEvent value) => new BetaResponsesClientEvent((global::tryAGI.OpenAI.BetaResponseContentPartBufferAppendEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaResponseContentPartBufferAppendEvent?(BetaResponsesClientEvent @this) => @this.ContentPartBufferAppend;

        /// <summary>
        ///
        /// </summary>
        public BetaResponsesClientEvent(global::tryAGI.OpenAI.BetaResponseContentPartBufferAppendEvent? value)
        {
            ContentPartBufferAppend = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponsesClientEvent FromContentPartBufferAppend(global::tryAGI.OpenAI.BetaResponseContentPartBufferAppendEvent? value) => new BetaResponsesClientEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaResponsesClientEvent(global::tryAGI.OpenAI.BetaResponseContentPartBufferDeleteEvent value) => new BetaResponsesClientEvent((global::tryAGI.OpenAI.BetaResponseContentPartBufferDeleteEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaResponseContentPartBufferDeleteEvent?(BetaResponsesClientEvent @this) => @this.ContentPartBufferDelete;

        /// <summary>
        ///
        /// </summary>
        public BetaResponsesClientEvent(global::tryAGI.OpenAI.BetaResponseContentPartBufferDeleteEvent? value)
        {
            ContentPartBufferDelete = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaResponsesClientEvent FromContentPartBufferDelete(global::tryAGI.OpenAI.BetaResponseContentPartBufferDeleteEvent? value) => new BetaResponsesClientEvent(value);

        /// <summary>
        ///
        /// </summary>
        public BetaResponsesClientEvent(
            global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreate? responseCreate,
            global::tryAGI.OpenAI.BetaResponseSteerEvent? responseSteer,
            global::tryAGI.OpenAI.BetaResponseInjectEvent? responseInject,
            global::tryAGI.OpenAI.BetaResponseContentPartBufferCreateEvent? contentPartBufferCreate,
            global::tryAGI.OpenAI.BetaResponseContentPartBufferAppendEvent? contentPartBufferAppend,
            global::tryAGI.OpenAI.BetaResponseContentPartBufferDeleteEvent? contentPartBufferDelete
            )
        {
            ResponseCreate = responseCreate;
            ResponseSteer = responseSteer;
            ResponseInject = responseInject;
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
            ResponseInject as object ??
            ResponseSteer as object ??
            ResponseCreate as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            ResponseCreate?.ToString() ??
            ResponseSteer?.ToString() ??
            ResponseInject?.ToString() ??
            ContentPartBufferCreate?.ToString() ??
            ContentPartBufferAppend?.ToString() ??
            ContentPartBufferDelete?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsResponseCreate || IsResponseSteer || IsResponseInject || IsContentPartBufferCreate || IsContentPartBufferAppend || IsContentPartBufferDelete;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreate?, TResult>? responseCreate = null,
            global::System.Func<global::tryAGI.OpenAI.BetaResponseSteerEvent, TResult>? responseSteer = null,
            global::System.Func<global::tryAGI.OpenAI.BetaResponseInjectEvent, TResult>? responseInject = null,
            global::System.Func<global::tryAGI.OpenAI.BetaResponseContentPartBufferCreateEvent, TResult>? contentPartBufferCreate = null,
            global::System.Func<global::tryAGI.OpenAI.BetaResponseContentPartBufferAppendEvent, TResult>? contentPartBufferAppend = null,
            global::System.Func<global::tryAGI.OpenAI.BetaResponseContentPartBufferDeleteEvent, TResult>? contentPartBufferDelete = null,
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
            else if (ResponseInject is { } __value2 && responseInject != null)
            {
                return responseInject(__value2);
            }
            else if (ContentPartBufferCreate is { } __value3 && contentPartBufferCreate != null)
            {
                return contentPartBufferCreate(__value3);
            }
            else if (ContentPartBufferAppend is { } __value4 && contentPartBufferAppend != null)
            {
                return contentPartBufferAppend(__value4);
            }
            else if (ContentPartBufferDelete is { } __value5 && contentPartBufferDelete != null)
            {
                return contentPartBufferDelete(__value5);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreate?>? responseCreate = null,

            global::System.Action<global::tryAGI.OpenAI.BetaResponseSteerEvent>? responseSteer = null,

            global::System.Action<global::tryAGI.OpenAI.BetaResponseInjectEvent>? responseInject = null,

            global::System.Action<global::tryAGI.OpenAI.BetaResponseContentPartBufferCreateEvent>? contentPartBufferCreate = null,

            global::System.Action<global::tryAGI.OpenAI.BetaResponseContentPartBufferAppendEvent>? contentPartBufferAppend = null,

            global::System.Action<global::tryAGI.OpenAI.BetaResponseContentPartBufferDeleteEvent>? contentPartBufferDelete = null,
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
            else if (ResponseInject is { } __value2)
            {
                responseInject?.Invoke(__value2);
            }
            else if (ContentPartBufferCreate is { } __value3)
            {
                contentPartBufferCreate?.Invoke(__value3);
            }
            else if (ContentPartBufferAppend is { } __value4)
            {
                contentPartBufferAppend?.Invoke(__value4);
            }
            else if (ContentPartBufferDelete is { } __value5)
            {
                contentPartBufferDelete?.Invoke(__value5);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreate?>? responseCreate = null,
            global::System.Action<global::tryAGI.OpenAI.BetaResponseSteerEvent>? responseSteer = null,
            global::System.Action<global::tryAGI.OpenAI.BetaResponseInjectEvent>? responseInject = null,
            global::System.Action<global::tryAGI.OpenAI.BetaResponseContentPartBufferCreateEvent>? contentPartBufferCreate = null,
            global::System.Action<global::tryAGI.OpenAI.BetaResponseContentPartBufferAppendEvent>? contentPartBufferAppend = null,
            global::System.Action<global::tryAGI.OpenAI.BetaResponseContentPartBufferDeleteEvent>? contentPartBufferDelete = null,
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
            else if (ResponseInject is { } __value2)
            {
                responseInject?.Invoke(__value2);
            }
            else if (ContentPartBufferCreate is { } __value3)
            {
                contentPartBufferCreate?.Invoke(__value3);
            }
            else if (ContentPartBufferAppend is { } __value4)
            {
                contentPartBufferAppend?.Invoke(__value4);
            }
            else if (ContentPartBufferDelete is { } __value5)
            {
                contentPartBufferDelete?.Invoke(__value5);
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
                typeof(global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreate),
                ResponseSteer,
                typeof(global::tryAGI.OpenAI.BetaResponseSteerEvent),
                ResponseInject,
                typeof(global::tryAGI.OpenAI.BetaResponseInjectEvent),
                ContentPartBufferCreate,
                typeof(global::tryAGI.OpenAI.BetaResponseContentPartBufferCreateEvent),
                ContentPartBufferAppend,
                typeof(global::tryAGI.OpenAI.BetaResponseContentPartBufferAppendEvent),
                ContentPartBufferDelete,
                typeof(global::tryAGI.OpenAI.BetaResponseContentPartBufferDeleteEvent),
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
        public bool Equals(BetaResponsesClientEvent other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaResponsesClientEventResponseCreate?>.Default.Equals(ResponseCreate, other.ResponseCreate) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaResponseSteerEvent?>.Default.Equals(ResponseSteer, other.ResponseSteer) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaResponseInjectEvent?>.Default.Equals(ResponseInject, other.ResponseInject) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaResponseContentPartBufferCreateEvent?>.Default.Equals(ContentPartBufferCreate, other.ContentPartBufferCreate) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaResponseContentPartBufferAppendEvent?>.Default.Equals(ContentPartBufferAppend, other.ContentPartBufferAppend) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaResponseContentPartBufferDeleteEvent?>.Default.Equals(ContentPartBufferDelete, other.ContentPartBufferDelete)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaResponsesClientEvent obj1, BetaResponsesClientEvent obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaResponsesClientEvent>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaResponsesClientEvent obj1, BetaResponsesClientEvent obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaResponsesClientEvent o && Equals(o);
        }
    }
}
