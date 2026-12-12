
#nullable enable
namespace tryAGI.OpenAI
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_2F988D350F113E8C
    {

        internal static readonly global::tryAGI.OpenAI.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::tryAGI.OpenAI.SourceGenerationContextMetadataScope>[] {
                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_02C9B4E931291FA8.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_02FD9B3669099389.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_176FF7FF1FDE27BE.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_24264310A5F5844E.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_247D209EFF727AAE.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_35E01D045246FBAA.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_3A181B0A3DE100F2.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_4211282F3597B573.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_4747639BA57D9386.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_4A3EA690A8943CCF.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_508ACFF0E2150AC9.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_51168E8ED23B6B81.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_54515F7B0BBED5D7.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_61ABDD57CF5A1B32.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_75DFC455792C4960.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_7BC5EE3390CD68B4.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_8C07E45F45E7F765.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_9411576DDF14A2BD.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_A4E06BB9E494D86F.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_A5F5F690BC7AD5AD.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_B4443219B7E5572B.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_BCF6A11C8696D6A1.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_C19685CFBB7B1B70.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_C5B307E60AD6BDE4.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_D62DE0118CBC8F75.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_D7C71752DBF3CBED.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_E2218D2F9F7DD836.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_E35C7C88EE224249.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_E443B33E789D83BE.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_F58181BB3B8AE9CA.MetadataScope,                    static () => global::tryAGI.OpenAI.SourceGenerationContextComponent_FA5109E2B96118C5.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::tryAGI.OpenAI.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::tryAGI.OpenAI.JsonConverters.ConversationInputItemJsonConverter>(static () => new global::tryAGI.OpenAI.JsonConverters.ConversationInputItemJsonConverter());
            collector.AddEager<global::tryAGI.OpenAI.JsonConverters.UnixTimestampJsonConverter>(static () => new global::tryAGI.OpenAI.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::tryAGI.OpenAI.ConversationInputItem))
                {
                    return global::tryAGI.OpenAI.SourceGenerationContextMetadata0FactoryBatch0085.Create_ConversationInputItem2(options);
                }
                if (type == typeof(global::tryAGI.OpenAI.ConversationInputItem?))
                {
                    return global::tryAGI.OpenAI.SourceGenerationContextMetadata0FactoryBatch0211.Create_NullableConversationInputItem2(options);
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