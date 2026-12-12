#!/usr/bin/env python3
"""Temporarily add native Responses audio while the official OpenAPI export lags."""

import argparse
from pathlib import Path

import yaml


REF = "#/components/schemas/InputAudioContent"
UNION = '''    InputContent:
      oneOf:
        - $ref: "#/components/schemas/InputTextContent"
        - $ref: "#/components/schemas/InputImageContent"
        - $ref: "#/components/schemas/InputFileContent"
      discriminator:
        propertyName: type
'''
AUDIO_SCHEMAS = '''    InputAudioContent:
      type: object
      title: Input audio
      description: >
        Native Responses audio input for a user message. Supply exactly one of
        audio_url or file_id. Container formats may omit format; raw PCM requires
        a mono signed 16-bit little-endian source and its actual sample rate.
      properties:
        type:
          type: string
          enum:
            - input_audio
          default: input_audio
          x-stainless-const: true
        audio_url:
          type: string
          description: Base64 data URL, not a remote URL.
          pattern: '^data:'
          maxLength: 52428800
        file_id:
          type: string
          description: Uploaded audio file ID.
          minLength: 1
        format:
          $ref: "#/components/schemas/ResponseInputAudioFormat"
        prompt_cache_breakpoint:
          $ref: "#/components/schemas/PromptCacheBreakpointConfig"
      required:
        - type
    ResponseInputAudioFormat:
      type: object
      description: Source format. sample_rate is required only for raw PCM.
      properties:
        type:
          type: string
          enum:
            - audio/wav
            - audio/mpeg
            - audio/mp4
            - audio/webm
            - audio/ogg
            - audio/pcm
        sample_rate:
          type: integer
          minimum: 8000
          maximum: 48000
          description: Source sample rate in Hz for raw PCM only.
      required:
        - type
'''


def add_audio(source: str) -> str:
    schemas = yaml.load(source, Loader=getattr(yaml, "CSafeLoader", yaml.SafeLoader))["components"]["schemas"]
    variants = schemas["InputContent"]["oneOf"]
    # The official media-input union requires a deliberate migration of the SDK's public factory.
    if all(name in schemas for name in ("ResponseMediaInputItem", "ResponseInputAudioURL", "ResponseInputAudioFile")):
        raise ValueError("Upstream native audio union is available; migrate and remove this compatibility overlay")
    if any(variant.get("$ref") == REF for variant in variants):
        expected = yaml.safe_load(AUDIO_SCHEMAS)
        if any(schemas.get(name) != schema for name, schema in expected.items()):
            raise ValueError("Existing native audio schema differs from the compatibility overlay")
        return source
    if "InputAudioContent" in schemas or "ResponseInputAudioFormat" in schemas:
        raise ValueError("Upstream audio schema changed; review the compatibility overlay")
    if "PromptCacheBreakpointConfig" not in schemas or source.count(UNION) != 1:
        raise ValueError("Responses input union changed; review the compatibility overlay")

    # Keep the upstream YAML formatting and unrelated schema definitions unchanged.
    updated = UNION.replace(
        '      discriminator:', f'        - $ref: "{REF}"\n      discriminator:', 1
    )
    return source.replace(UNION, AUDIO_SCHEMAS + updated, 1)


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("spec", type=Path)
    args = parser.parse_args()
    original = args.spec.read_text(encoding="utf-8")
    updated = add_audio(original)
    if updated != original:
        args.spec.write_text(updated, encoding="utf-8")
        print("Added native Responses audio compatibility schema.")
    else:
        print("Native Responses audio schema already present.")


if __name__ == "__main__":
    main()
