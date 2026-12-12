
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Partially update notification settings. Omitted channels and fields retain their current values. An empty object resets both channels to disabled.
    /// </summary>
    public sealed partial class UpdateAlertRuleNotificationsParams
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook")]
        public global::tryAGI.OpenAI.UpdateWebhookParams? Webhook { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public global::tryAGI.OpenAI.UpdateEmailParams? Email { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAlertRuleNotificationsParams" /> class.
        /// </summary>
        /// <param name="webhook"></param>
        /// <param name="email"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateAlertRuleNotificationsParams(
            global::tryAGI.OpenAI.UpdateWebhookParams? webhook,
            global::tryAGI.OpenAI.UpdateEmailParams? email)
        {
            this.Webhook = webhook;
            this.Email = email;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAlertRuleNotificationsParams" /> class.
        /// </summary>
        public UpdateAlertRuleNotificationsParams()
        {
        }

    }
}