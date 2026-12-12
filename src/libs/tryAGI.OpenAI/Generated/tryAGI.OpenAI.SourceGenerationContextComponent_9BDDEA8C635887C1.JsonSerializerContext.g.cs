
#nullable enable
namespace tryAGI.OpenAI
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_9BDDEA8C635887C1
    {

        internal static readonly global::tryAGI.OpenAI.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::tryAGI.OpenAI.SourceGenerationContextMetadataScope>[] {
                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_0F645632F50D2ED0.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_201DBB258C0409D0.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_305522270D47BF9E.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_642A7149D1F90A66.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_6EEE01BE6928E7F1.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_7E5A99629FE4B710.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_9AFDEEC2F5ACCAD9.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_A11FFC647B94E303.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_CFCE15A0007F6B27.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_D432DB8B2DE88652.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::tryAGI.OpenAI.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::tryAGI.OpenAI.JsonConverters.PersistedAgentToolResourceJsonConverter>(static () => new global::tryAGI.OpenAI.JsonConverters.PersistedAgentToolResourceJsonConverter());
            collector.AddEager<global::tryAGI.OpenAI.JsonConverters.UnixTimestampJsonConverter>(static () => new global::tryAGI.OpenAI.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::tryAGI.OpenAI.PersistedAgentToolResource))
                {
                    return global::tryAGI.OpenAI.SourceGenerationContextMetadata0FactoryBatch0290.Create_PersistedAgentToolResource2(options);
                }
                if (type == typeof(global::tryAGI.OpenAI.PersistedAgentToolResource?))
                {
                    return global::tryAGI.OpenAI.SourceGenerationContextMetadata0FactoryBatch0255.Create_NullablePersistedAgentToolResource2(options);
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