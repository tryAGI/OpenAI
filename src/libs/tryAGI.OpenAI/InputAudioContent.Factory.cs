namespace tryAGI.OpenAI;

/// <summary>
/// Validated constructors for native Responses audio content.
/// </summary>
public sealed partial class InputAudioContent
{
    private const int MaxInlineDataUrlLength = 50 * 1024 * 1024;
    private const int MaxClipSeconds = 20 * 60;

    /// <summary>
    /// Creates an inline audio part from encoded container bytes or raw mono PCM16LE.
    /// </summary>
    /// <param name="audio">The source audio bytes.</param>
    /// <param name="format">The source audio format.</param>
    /// <param name="sampleRate">The source sample rate, required for raw PCM only.</param>
    /// <param name="cacheBreakpoint">An optional explicit prompt cache breakpoint.</param>
    public static InputAudioContent FromBytes(
        ReadOnlySpan<byte> audio,
        ResponseInputAudioFormatType format,
        int? sampleRate = null,
        PromptCacheBreakpointConfig? cacheBreakpoint = null)
    {
        if (audio.IsEmpty)
            throw new ArgumentException("Audio is empty.", nameof(audio));

        var audioFormat = ValidateFormat(format, sampleRate);
        if (format == ResponseInputAudioFormatType.AudioPcm)
        {
            if (audio.Length % sizeof(short) != 0)
                throw new ArgumentException("PCM16 must contain complete samples.", nameof(audio));
            if (audio.Length > (long)audioFormat.SampleRate.GetValueOrDefault() * sizeof(short) * MaxClipSeconds)
                throw new ArgumentException("PCM clip exceeds 20 minutes.", nameof(audio));
        }

        var prefix = $"data:{format.ToValueString()};base64,";
        var encodedLength = ((long)audio.Length + 2) / 3 * 4;
        if (prefix.Length + encodedLength > MaxInlineDataUrlLength)
            throw new ArgumentException("Inline audio data URL exceeds 50 MiB.", nameof(audio));

        return new InputAudioContent(
            prefix + Convert.ToBase64String(audio),
            fileId: null,
            format: audioFormat,
            promptCacheBreakpoint: cacheBreakpoint);
    }

    /// <summary>
    /// Creates a native audio part referencing an uploaded file.
    /// </summary>
    /// <param name="fileId">The uploaded audio file identifier.</param>
    /// <param name="format">An optional source format for a self-describing container.</param>
    /// <param name="sampleRate">The source sample rate, required for raw PCM only.</param>
    /// <param name="cacheBreakpoint">An optional explicit prompt cache breakpoint.</param>
    public static InputAudioContent FromFileId(
        string fileId,
        ResponseInputAudioFormatType? format = null,
        int? sampleRate = null,
        PromptCacheBreakpointConfig? cacheBreakpoint = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileId);
        if (format is null && sampleRate is not null)
            throw new ArgumentException("A sample rate requires raw PCM format.", nameof(sampleRate));

        return new InputAudioContent(
            audioUrl: null,
            fileId: fileId,
            format: format is { } value ? ValidateFormat(value, sampleRate) : null,
            promptCacheBreakpoint: cacheBreakpoint);
    }

    private static ResponseInputAudioFormat ValidateFormat(ResponseInputAudioFormatType format, int? sampleRate)
    {
        if (!Enum.IsDefined(format))
            throw new ArgumentOutOfRangeException(nameof(format));
        if (format == ResponseInputAudioFormatType.AudioPcm)
        {
            if (sampleRate is not (>= 8000 and <= 48000))
                throw new ArgumentOutOfRangeException(nameof(sampleRate), "Raw PCM requires a sample rate from 8000 to 48000 Hz.");
        }
        else if (sampleRate is not null)
        {
            throw new ArgumentException("Container audio carries its own sample rate.", nameof(sampleRate));
        }

        return new ResponseInputAudioFormat { Type = format, SampleRate = sampleRate };
    }
}
