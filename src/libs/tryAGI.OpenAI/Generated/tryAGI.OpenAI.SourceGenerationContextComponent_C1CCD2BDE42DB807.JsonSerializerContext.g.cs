
#nullable enable
namespace tryAGI.OpenAI
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_C1CCD2BDE42DB807
    {

        internal static readonly global::tryAGI.OpenAI.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::tryAGI.OpenAI.SourceGenerationContextMetadataScope>[] {
                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_20C102882D89C9C7.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_3845BFD2EA74B1B8.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_43641DD494C5831D.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_5FDE04467CF09325.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_9643455CA4959DE9.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_B2930BA2D0366519.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_E0886E676849EC52.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_E66DDE3812D8A211.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_F85B3DF4500DF515.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::tryAGI.OpenAI.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::tryAGI.OpenAI.JsonConverters.AgentToolResourceJsonConverter>(static () => new global::tryAGI.OpenAI.JsonConverters.AgentToolResourceJsonConverter());
            collector.AddEager<global::tryAGI.OpenAI.JsonConverters.UnixTimestampJsonConverter>(static () => new global::tryAGI.OpenAI.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::tryAGI.OpenAI.AgentToolResource))
                {
                    return global::tryAGI.OpenAI.SourceGenerationContextMetadata0FactoryBatch0003.Create_AgentToolResource2(options);
                }
                if (type == typeof(global::tryAGI.OpenAI.AgentToolResource?))
                {
                    return global::tryAGI.OpenAI.SourceGenerationContextMetadata0FactoryBatch0186.Create_NullableAgentToolResource2(options);
                }
                global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? additional = null;
                ResolveAdditionalTypeInfo(type, options, ref additional);
                return additional;
            }

            static partial void ResolveAdditionalTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options,
                ref global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? result);
        }

    }
}