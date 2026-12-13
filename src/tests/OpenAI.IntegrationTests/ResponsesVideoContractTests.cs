using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using tryAGI.OpenAI;
using Assert = Microsoft.VisualStudio.TestTools.UnitTesting.Assert;

namespace OpenAI.IntegrationTests;

[TestClass]
public sealed class ResponsesVideoContractTests
{
    [TestMethod]
    public void HostedVideoUsesNativeReferenceAndMatchingTool()
    {
        var message = new EasyInputMessage(
            EasyInputMessageRole.User,
            new OneOf<string, IList<InputContent>>([
                new InputContent(new ResponseHostedVideoReference { FileId = "file-synthetic" }),
                new InputContent(new InputTextContent("Describe the sequence.", null)),
            ]),
            null, null);
        var properties = new ResponseProperties
        {
            Tools = [new Tool(new ResponseVideoReadTool(ResponseVideoReadToolExecution.Server))],
        };
        properties.AdditionalProperties["model"] = "gpt-6.3-astra";
        var request = new CreateResponse(null, properties, new CreateResponseVariant3
        {
            Input = new InputParam { InputItemList = [new InputItem(message)] },
            Store = false,
        });

        using var document = JsonDocument.Parse(request.ToJson());
        var root = document.RootElement;
        var video = root.GetProperty("input")[0].GetProperty("content")[0];
        Assert.AreEqual("input_video_reference", video.GetProperty("type").GetString());
        Assert.AreEqual("server", video.GetProperty("execution").GetString());
        Assert.AreEqual("file-synthetic", video.GetProperty("file_id").GetString());
        Assert.IsFalse(video.TryGetProperty("video_id", out _));
        Assert.IsFalse(root.GetProperty("store").GetBoolean());
        var tool = root.GetProperty("tools")[0];
        Assert.AreEqual("video_read", tool.GetProperty("type").GetString());
        Assert.AreEqual("server", tool.GetProperty("execution").GetString());

        var parsed = EasyInputMessage.FromJson(message.ToJson())
            ?? throw new InvalidOperationException("Video message did not deserialize.");
        using var roundTrip = JsonDocument.Parse(parsed.ToJson());
        Assert.AreEqual("file-synthetic", roundTrip.RootElement.GetProperty("content")[0].GetProperty("file_id").GetString());
    }

    [TestMethod]
    public void HostedMetadataAndReadOutputsRemainTypedInResponse()
    {
        const string fixture = """
            {
              "id":"resp_synthetic","object":"response","created_at":1,"status":"completed",
              "model":"gpt-6.3-astra","parallel_tool_calls":false,
              "output":[
                {"id":"vm_1","type":"video_metadata_call","call_id":"call_meta","execution":"server","file_id":"file-synthetic"},
                {"id":"vmo_1","type":"video_metadata_call_output","call_id":"call_meta","execution":"server","output":{"duration_seconds":3,"width":320,"height":240,"has_audio":true,"source_fps":12}},
                {"id":"vr_1","type":"video_read_call","call_id":"call_read","execution":"server","file_id":"file-synthetic","start_seconds":0,"end_seconds":2,"status":"completed","modalities":["frames","audio"],"frames":{"fps":1}},
                {"id":"vro_1","type":"video_read_call_output","call_id":"call_read","execution":"server","status":"completed","output":{"frames":[{"image_url":"data:image/png;base64,AQID","timestamp_seconds":0.5}],"audio":{"audio_url":"data:audio/pcm;base64,AAECAw==","start_seconds":0}}}
              ],
              "usage":{"input_tokens":300,"input_tokens_details":{"cached_tokens":0,"cache_write_tokens":0},"output_tokens":10,"output_tokens_details":{"reasoning_tokens":0},"total_tokens":310}
            }
            """;
        var response = Response.FromJson(fixture)
            ?? throw new InvalidOperationException("Video response did not deserialize.");
        var output = response.ResponseVariant3?.Output
            ?? throw new InvalidOperationException("Missing response output.");
        Assert.AreEqual(4, output.Count);
        Assert.IsNotNull(output[0].VideoMetadataCall);
        Assert.IsNotNull(output[1].VideoMetadataCallOutput);
        Assert.IsNotNull(output[2].VideoReadCall);
        Assert.IsNotNull(output[3].VideoReadCallOutput);
        Assert.AreEqual("call_read", output[3].VideoReadCallOutput?.CallId);
        using var json = JsonDocument.Parse(output[3].ToJson());
        Assert.AreEqual(0.5, json.RootElement.GetProperty("output").GetProperty("frames")[0].GetProperty("timestamp_seconds").GetDouble());
    }
}
