using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using tryAGI.OpenAI;
using Assert = Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace OpenAI.IntegrationTests;

[TestClass]
public sealed class ResponsesAudioContractTests
{
    [TestMethod]
    public void InlinePcmIsSerializedAsNativeAudioWithCacheBreakpoint()
    {
        var audio = InputAudioContent.FromBytes(
            [0, 1, 2, 3],
            ResponseInputAudioFormatType.AudioPcm,
            sampleRate: 16000,
            cacheBreakpoint: new PromptCacheBreakpointConfig(null));

        var message = new EasyInputMessage(
            EasyInputMessageRole.User,
            new OneOf<string, IList<InputContent>>(
                [new InputContent(audio), new InputContent(new InputTextContent("Describe the sound.", null))]),
            null,
            null);

        using var json = JsonDocument.Parse(message.ToJson());
        var content = json.RootElement.GetProperty("content");
        var part = content[0];
        Assert.AreEqual("input_audio", part.GetProperty("type").GetString());
        Assert.AreEqual("data:audio/pcm;base64,AAECAw==", part.GetProperty("audio_url").GetString());
        Assert.IsFalse(part.TryGetProperty("input_audio", out _));
        Assert.IsFalse(part.TryGetProperty("file_id", out _));
        Assert.AreEqual("audio/pcm", part.GetProperty("format").GetProperty("type").GetString());
        Assert.AreEqual(16000, part.GetProperty("format").GetProperty("sample_rate").GetInt32());
        Assert.AreEqual("explicit", part.GetProperty("prompt_cache_breakpoint").GetProperty("mode").GetString());
        Assert.AreEqual("Describe the sound.", content[1].GetProperty("text").GetString());

        var parsed = EasyInputMessage.FromJson(message.ToJson())
            ?? throw new InvalidOperationException("Native audio message did not deserialize.");
        using var roundTrip = JsonDocument.Parse(parsed.ToJson());
        Assert.AreEqual("data:audio/pcm;base64,AAECAw==",
            roundTrip.RootElement.GetProperty("content")[0].GetProperty("audio_url").GetString());
    }

    [TestMethod]
    public void UploadedFileAndEncodedAudioDoNotInventSampleRates()
    {
        var file = InputAudioContent.FromFileId("file-test");
        using var fileJson = JsonDocument.Parse(file.ToJson());
        Assert.AreEqual("file-test", fileJson.RootElement.GetProperty("file_id").GetString());
        Assert.IsFalse(fileJson.RootElement.TryGetProperty("audio_url", out _));
        Assert.IsFalse(fileJson.RootElement.TryGetProperty("format", out _));

        var encoded = InputAudioContent.FromBytes([79, 103, 103, 83], ResponseInputAudioFormatType.AudioOgg);
        using var encodedJson = JsonDocument.Parse(encoded.ToJson());
        Assert.AreEqual("data:audio/ogg;base64,T2dnUw==", encodedJson.RootElement.GetProperty("audio_url").GetString());
        Assert.IsFalse(encodedJson.RootElement.GetProperty("format").TryGetProperty("sample_rate", out _));
    }

    [TestMethod]
    public void InvalidAudioIsRejectedBeforeSerialization()
    {
        Assert.ThrowsExactly<ArgumentException>(() => InputAudioContent.FromBytes([], ResponseInputAudioFormatType.AudioWav));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => InputAudioContent.FromBytes([0, 1], ResponseInputAudioFormatType.AudioPcm));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => InputAudioContent.FromBytes([0, 1], ResponseInputAudioFormatType.AudioPcm, 7999));
        Assert.ThrowsExactly<ArgumentException>(() => InputAudioContent.FromBytes([0], ResponseInputAudioFormatType.AudioPcm, 16000));
        Assert.ThrowsExactly<ArgumentException>(() => InputAudioContent.FromBytes([0, 1], ResponseInputAudioFormatType.AudioOgg, 16000));
    }
}
