
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ErrorRateMeasurement
    {
        /// <summary>
        /// Default Value: error_rate
        /// </summary>
        /// <default>global::tryAGI.OpenAI.ErrorRateMeasurementType.ErrorRate</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ErrorRateMeasurementTypeJsonConverter))]
        public global::tryAGI.OpenAI.ErrorRateMeasurementType Type { get; set; } = global::tryAGI.OpenAI.ErrorRateMeasurementType.ErrorRate;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Value { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("threshold")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Threshold { get; set; }

        /// <summary>
        /// All matching requests, including successes and other HTTP statuses.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int RequestCount { get; set; }

        /// <summary>
        /// Requests with dimensions.http_status for per-status rules; all 5xx errors for legacy aggregate snapshots.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int ErrorCount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorRateMeasurement" /> class.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="threshold"></param>
        /// <param name="requestCount">
        /// All matching requests, including successes and other HTTP statuses.
        /// </param>
        /// <param name="errorCount">
        /// Requests with dimensions.http_status for per-status rules; all 5xx errors for legacy aggregate snapshots.
        /// </param>
        /// <param name="type">
        /// Default Value: error_rate
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ErrorRateMeasurement(
            double value,
            double threshold,
            int requestCount,
            int errorCount,
            global::tryAGI.OpenAI.ErrorRateMeasurementType type = global::tryAGI.OpenAI.ErrorRateMeasurementType.ErrorRate)
        {
            this.Type = type;
            this.Value = value;
            this.Threshold = threshold;
            this.RequestCount = requestCount;
            this.ErrorCount = errorCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorRateMeasurement" /> class.
        /// </summary>
        public ErrorRateMeasurement()
        {
        }

    }
}