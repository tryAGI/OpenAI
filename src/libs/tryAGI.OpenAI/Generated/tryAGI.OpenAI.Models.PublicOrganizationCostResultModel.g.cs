
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicOrganizationCostResultModel
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("completion_window")]
        public global::tryAGI.OpenAI.ReportedCompletionWindow? CompletionWindow { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_source")]
        public string? ApiSource { get; set; }

        /// <summary>
        /// Default Value: organization.costs.result
        /// </summary>
        /// <default>global::tryAGI.OpenAI.PublicOrganizationCostResultModelObject.OrganizationCostsResult</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.PublicOrganizationCostResultModelObjectJsonConverter))]
        public global::tryAGI.OpenAI.PublicOrganizationCostResultModelObject Object { get; set; } = global::tryAGI.OpenAI.PublicOrganizationCostResultModelObject.OrganizationCostsResult;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("amount")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.OrganizationCostAmountModel Amount { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("line_item")]
        public string? LineItem { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string? Model { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("token_type")]
        public string? TokenType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_id")]
        public string? ProjectId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        public string? UserId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_key_id")]
        public string? ApiKeyId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("quantity")]
        public double? Quantity { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("quantity_unit")]
        public global::tryAGI.OpenAI.OrganizationCostQuantityUnit? QuantityUnit { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicOrganizationCostResultModel" /> class.
        /// </summary>
        /// <param name="amount"></param>
        /// <param name="completionWindow"></param>
        /// <param name="apiSource"></param>
        /// <param name="lineItem"></param>
        /// <param name="model"></param>
        /// <param name="tokenType"></param>
        /// <param name="projectId"></param>
        /// <param name="userId"></param>
        /// <param name="apiKeyId"></param>
        /// <param name="quantity"></param>
        /// <param name="quantityUnit"></param>
        /// <param name="object">
        /// Default Value: organization.costs.result
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicOrganizationCostResultModel(
            global::tryAGI.OpenAI.OrganizationCostAmountModel amount,
            global::tryAGI.OpenAI.ReportedCompletionWindow? completionWindow,
            string? apiSource,
            string? lineItem,
            string? model,
            string? tokenType,
            string? projectId,
            string? userId,
            string? apiKeyId,
            double? quantity,
            global::tryAGI.OpenAI.OrganizationCostQuantityUnit? quantityUnit,
            global::tryAGI.OpenAI.PublicOrganizationCostResultModelObject @object = global::tryAGI.OpenAI.PublicOrganizationCostResultModelObject.OrganizationCostsResult)
        {
            this.CompletionWindow = completionWindow;
            this.ApiSource = apiSource;
            this.Object = @object;
            this.Amount = amount ?? throw new global::System.ArgumentNullException(nameof(amount));
            this.LineItem = lineItem;
            this.Model = model;
            this.TokenType = tokenType;
            this.ProjectId = projectId;
            this.UserId = userId;
            this.ApiKeyId = apiKeyId;
            this.Quantity = quantity;
            this.QuantityUnit = quantityUnit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicOrganizationCostResultModel" /> class.
        /// </summary>
        public PublicOrganizationCostResultModel()
        {
        }

        /// <summary>
        /// Creates a new <see cref="PublicOrganizationCostResultModel"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static PublicOrganizationCostResultModel FromAmount(global::tryAGI.OpenAI.OrganizationCostAmountModel amount)
        {
            return new PublicOrganizationCostResultModel
            {
                Amount = amount,
            };
        }

    }
}