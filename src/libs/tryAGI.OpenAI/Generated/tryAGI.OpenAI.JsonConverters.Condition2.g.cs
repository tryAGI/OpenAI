#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace tryAGI.OpenAI.JsonConverters
{
    /// <inheritdoc />
    public class Condition2JsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::tryAGI.OpenAI.Condition2>
    {
        /// <inheritdoc />
        public override global::tryAGI.OpenAI.Condition2 Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::tryAGI.OpenAI.AutoSDKJsonMetadataCachedResolver.Instance;


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::tryAGI.OpenAI.CreateHealthAlertRuleBodyConditionDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::tryAGI.OpenAI.CreateHealthAlertRuleBodyConditionDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::tryAGI.OpenAI.CreateHealthAlertRuleBodyConditionDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::tryAGI.OpenAI.ErrorRateConditionParams? errorRate = default;
            if (discriminator?.Type == global::tryAGI.OpenAI.CreateHealthAlertRuleBodyConditionDiscriminatorType.ErrorRate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::tryAGI.OpenAI.ErrorRateConditionParams), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::tryAGI.OpenAI.ErrorRateConditionParams> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::tryAGI.OpenAI.ErrorRateConditionParams)}");
                errorRate = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::tryAGI.OpenAI.PromptCacheHitRateConditionParams? promptCacheHitRate = default;
            if (discriminator?.Type == global::tryAGI.OpenAI.CreateHealthAlertRuleBodyConditionDiscriminatorType.PromptCacheHitRate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::tryAGI.OpenAI.PromptCacheHitRateConditionParams), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::tryAGI.OpenAI.PromptCacheHitRateConditionParams> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::tryAGI.OpenAI.PromptCacheHitRateConditionParams)}");
                promptCacheHitRate = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::tryAGI.OpenAI.RateLimitUtilizationConditionParams? rateLimitUtilization = default;
            if (discriminator?.Type == global::tryAGI.OpenAI.CreateHealthAlertRuleBodyConditionDiscriminatorType.RateLimitUtilization)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::tryAGI.OpenAI.RateLimitUtilizationConditionParams), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::tryAGI.OpenAI.RateLimitUtilizationConditionParams> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::tryAGI.OpenAI.RateLimitUtilizationConditionParams)}");
                rateLimitUtilization = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::tryAGI.OpenAI.ServiceTierFallbackConditionParams? serviceTierFallbackRate = default;
            if (discriminator?.Type == global::tryAGI.OpenAI.CreateHealthAlertRuleBodyConditionDiscriminatorType.ServiceTierFallbackRate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::tryAGI.OpenAI.ServiceTierFallbackConditionParams), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::tryAGI.OpenAI.ServiceTierFallbackConditionParams> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::tryAGI.OpenAI.ServiceTierFallbackConditionParams)}");
                serviceTierFallbackRate = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::tryAGI.OpenAI.Condition2(
                discriminator?.Type,
                errorRate,

                promptCacheHitRate,

                rateLimitUtilization,

                serviceTierFallbackRate
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::tryAGI.OpenAI.Condition2 value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::tryAGI.OpenAI.AutoSDKJsonMetadataCachedResolver.Instance;

            if (value.IsErrorRate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::tryAGI.OpenAI.ErrorRateConditionParams), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::tryAGI.OpenAI.ErrorRateConditionParams?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::tryAGI.OpenAI.ErrorRateConditionParams).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickErrorRate(), typeInfo);
            }
            else if (value.IsPromptCacheHitRate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::tryAGI.OpenAI.PromptCacheHitRateConditionParams), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::tryAGI.OpenAI.PromptCacheHitRateConditionParams?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::tryAGI.OpenAI.PromptCacheHitRateConditionParams).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickPromptCacheHitRate(), typeInfo);
            }
            else if (value.IsRateLimitUtilization)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::tryAGI.OpenAI.RateLimitUtilizationConditionParams), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::tryAGI.OpenAI.RateLimitUtilizationConditionParams?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::tryAGI.OpenAI.RateLimitUtilizationConditionParams).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickRateLimitUtilization(), typeInfo);
            }
            else if (value.IsServiceTierFallbackRate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::tryAGI.OpenAI.ServiceTierFallbackConditionParams), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::tryAGI.OpenAI.ServiceTierFallbackConditionParams?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::tryAGI.OpenAI.ServiceTierFallbackConditionParams).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickServiceTierFallbackRate(), typeInfo);
            }
        }
    }
}