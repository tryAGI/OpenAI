
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SessionExpirationResource
    {
        /// <summary>
        /// Session timestamp from which to measure inactivity.<br/>
        /// Default Value: last_active_at
        /// </summary>
        /// <default>"last_active_at"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("anchor")]
        public string Anchor { get; set; } = "last_active_at";

        /// <summary>
        /// Minutes of inactivity before the session expires.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("minutes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long Minutes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SessionExpirationResource" /> class.
        /// </summary>
        /// <param name="minutes">
        /// Minutes of inactivity before the session expires.
        /// </param>
        /// <param name="anchor">
        /// Session timestamp from which to measure inactivity.<br/>
        /// Default Value: last_active_at
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SessionExpirationResource(
            long minutes,
            string anchor = "last_active_at")
        {
            this.Anchor = anchor;
            this.Minutes = minutes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SessionExpirationResource" /> class.
        /// </summary>
        public SessionExpirationResource()
        {
        }

        /// <summary>
        /// Creates a new <see cref="SessionExpirationResource"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static SessionExpirationResource FromMinutes(long minutes)
        {
            return new SessionExpirationResource
            {
                Minutes = minutes,
            };
        }

    }
}