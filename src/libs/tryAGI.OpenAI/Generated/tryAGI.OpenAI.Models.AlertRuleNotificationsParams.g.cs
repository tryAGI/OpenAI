
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AlertRuleNotificationsParams
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook")]
        public global::tryAGI.OpenAI.WebhookParams? Webhook { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public global::tryAGI.OpenAI.EmailParams? Email { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertRuleNotificationsParams" /> class.
        /// </summary>
        /// <param name="webhook"></param>
        /// <param name="email"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AlertRuleNotificationsParams(
            global::tryAGI.OpenAI.WebhookParams? webhook,
            global::tryAGI.OpenAI.EmailParams? email)
        {
            this.Webhook = webhook;
            this.Email = email;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertRuleNotificationsParams" /> class.
        /// </summary>
        public AlertRuleNotificationsParams()
        {
        }

    }
}