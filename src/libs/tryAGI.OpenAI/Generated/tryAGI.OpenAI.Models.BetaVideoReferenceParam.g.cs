#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A video source. Match its execution to the video_read tool when introducing it.
    /// </summary>
    public readonly partial struct BetaVideoReferenceParam : global::System.IEquatable<BetaVideoReferenceParam>
    {
        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaVideoReferenceParamDiscriminatorExecution? Execution { get; }

        /// <summary>
        /// A video the client reads locally.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaClientVideoReferenceParam? Client { get; init; }
#else
        public global::tryAGI.OpenAI.BetaClientVideoReferenceParam? Client { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Client))]
#endif
        public bool IsClient => Client != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickClient(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaClientVideoReferenceParam? value)
        {
            value = Client;
            return IsClient;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaClientVideoReferenceParam PickClient() => Client is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Client' but the value was {ToString()}.");

        /// <summary>
        /// An uploaded video the server reads through the Files API.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::tryAGI.OpenAI.BetaHostedVideoReferenceParam? Server { get; init; }
#else
        public global::tryAGI.OpenAI.BetaHostedVideoReferenceParam? Server { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Server))]
#endif
        public bool IsServer => Server != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickServer(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::tryAGI.OpenAI.BetaHostedVideoReferenceParam? value)
        {
            value = Server;
            return IsServer;
        }

        /// <summary>
        ///
        /// </summary>
        public global::tryAGI.OpenAI.BetaHostedVideoReferenceParam PickServer() => Server is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Server' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaVideoReferenceParam(global::tryAGI.OpenAI.BetaClientVideoReferenceParam value) => new BetaVideoReferenceParam((global::tryAGI.OpenAI.BetaClientVideoReferenceParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaClientVideoReferenceParam?(BetaVideoReferenceParam @this) => @this.Client;

        /// <summary>
        ///
        /// </summary>
        public BetaVideoReferenceParam(global::tryAGI.OpenAI.BetaClientVideoReferenceParam? value)
        {
            Client = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaVideoReferenceParam FromClient(global::tryAGI.OpenAI.BetaClientVideoReferenceParam? value) => new BetaVideoReferenceParam(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaVideoReferenceParam(global::tryAGI.OpenAI.BetaHostedVideoReferenceParam value) => new BetaVideoReferenceParam((global::tryAGI.OpenAI.BetaHostedVideoReferenceParam?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::tryAGI.OpenAI.BetaHostedVideoReferenceParam?(BetaVideoReferenceParam @this) => @this.Server;

        /// <summary>
        ///
        /// </summary>
        public BetaVideoReferenceParam(global::tryAGI.OpenAI.BetaHostedVideoReferenceParam? value)
        {
            Server = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaVideoReferenceParam FromServer(global::tryAGI.OpenAI.BetaHostedVideoReferenceParam? value) => new BetaVideoReferenceParam(value);

        /// <summary>
        ///
        /// </summary>
        public BetaVideoReferenceParam(
            global::tryAGI.OpenAI.BetaVideoReferenceParamDiscriminatorExecution? execution,
            global::tryAGI.OpenAI.BetaClientVideoReferenceParam? client,
            global::tryAGI.OpenAI.BetaHostedVideoReferenceParam? server
            )
        {
            Execution = execution;

            Client = client;
            Server = server;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Server as object ??
            Client as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Client?.ToString() ??
            Server?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsClient && !IsServer || !IsClient && IsServer;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::tryAGI.OpenAI.BetaClientVideoReferenceParam, TResult>? client = null,
            global::System.Func<global::tryAGI.OpenAI.BetaHostedVideoReferenceParam, TResult>? server = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Client is { } __value0 && client != null)
            {
                return client(__value0);
            }
            else if (Server is { } __value1 && server != null)
            {
                return server(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::tryAGI.OpenAI.BetaClientVideoReferenceParam>? client = null,

            global::System.Action<global::tryAGI.OpenAI.BetaHostedVideoReferenceParam>? server = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Client is { } __value0)
            {
                client?.Invoke(__value0);
            }
            else if (Server is { } __value1)
            {
                server?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::tryAGI.OpenAI.BetaClientVideoReferenceParam>? client = null,
            global::System.Action<global::tryAGI.OpenAI.BetaHostedVideoReferenceParam>? server = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Client is { } __value0)
            {
                client?.Invoke(__value0);
            }
            else if (Server is { } __value1)
            {
                server?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Client,
                typeof(global::tryAGI.OpenAI.BetaClientVideoReferenceParam),
                Server,
                typeof(global::tryAGI.OpenAI.BetaHostedVideoReferenceParam),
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
        public bool Equals(BetaVideoReferenceParam other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaClientVideoReferenceParam?>.Default.Equals(Client, other.Client) &&
                global::System.Collections.Generic.EqualityComparer<global::tryAGI.OpenAI.BetaHostedVideoReferenceParam?>.Default.Equals(Server, other.Server)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaVideoReferenceParam obj1, BetaVideoReferenceParam obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaVideoReferenceParam>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaVideoReferenceParam obj1, BetaVideoReferenceParam obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaVideoReferenceParam o && Equals(o);
        }
    }
}
