
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Emitted before the stream closes when the session expires.
    /// </summary>
    public sealed partial class SessionEventAgentSessionExpired
    {
        /// <summary>
        /// The type of the object. Always `agent.session.expired`.<br/>
        /// Default Value: agent.session.expired
        /// </summary>
        /// <default>"agent.session.expired"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "agent.session.expired";

        /// <summary>
        /// The unique ID of the event.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EventId { get; set; }

        /// <summary>
        /// The final session snapshot.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.SessionResource Session { get; set; }

        /// <summary>
        /// Random alphanumeric padding. Present when stream obfuscation is enabled.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("obfuscation")]
        public string? Obfuscation { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SessionEventAgentSessionExpired" /> class.
        /// </summary>
        /// <param name="eventId">
        /// The unique ID of the event.
        /// </param>
        /// <param name="session">
        /// The final session snapshot.
        /// </param>
        /// <param name="obfuscation">
        /// Random alphanumeric padding. Present when stream obfuscation is enabled.
        /// </param>
        /// <param name="type">
        /// The type of the object. Always `agent.session.expired`.<br/>
        /// Default Value: agent.session.expired
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SessionEventAgentSessionExpired(
            string eventId,
            global::tryAGI.OpenAI.SessionResource session,
            string? obfuscation,
            string type = "agent.session.expired")
        {
            this.Type = type;
            this.EventId = eventId ?? throw new global::System.ArgumentNullException(nameof(eventId));
            this.Session = session ?? throw new global::System.ArgumentNullException(nameof(session));
            this.Obfuscation = obfuscation;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SessionEventAgentSessionExpired" /> class.
        /// </summary>
        public SessionEventAgentSessionExpired()
        {
        }

    }
}