#!/usr/bin/env python3
"""Temporarily bridge the documented hosted Responses video API into the older export."""

import argparse
import re
from pathlib import Path

import yaml


def ref(name):
    return {"$ref": "#/components/schemas/" + name}


def obj(properties, required):
    return {"type": "object", "properties": properties, "required": required}


def constant(value):
    return {"type": "string", "enum": [value], "default": value, "x-stainless-const": True}


STRING = {"type": "string"}
NUMBER = {"type": "number"}
INTEGER = {"type": "integer"}
EXECUTION = {"type": "string", "enum": ["server", "client"]}
IDENTITY = {"id": STRING, "call_id": STRING, "execution": EXECUTION}
SOURCE = {"file_id": STRING, "video_id": STRING}
SCHEMAS = {
    "ResponseHostedVideoReference": obj({
        "type": constant("input_video_reference"),
        "execution": constant("server"),
        "file_id": {"type": "string", "minLength": 1, "maxLength": 64},
        "prompt_cache_breakpoint": ref("PromptCacheBreakpointConfig"),
    }, ["type", "execution", "file_id"]),
    "ResponseVideoReadTool": obj({
        "type": constant("video_read"),
        "execution": EXECUTION,
    }, ["type", "execution"]),
    "ResponseVideoMetadataCall": obj({
        "type": constant("video_metadata_call"), **IDENTITY, **SOURCE,
    }, ["type", "id", "call_id", "execution"]),
    "ResponseVideoFrameOptions": obj({
        "fps": NUMBER,
        "crop": obj({"x": INTEGER, "y": INTEGER, "width": INTEGER, "height": INTEGER},
                    ["x", "y", "width", "height"]),
        "size": obj({"width": INTEGER, "height": INTEGER}, ["width", "height"]),
    }, ["fps"]),
    "ResponseVideoReadCall": obj({
        "type": constant("video_read_call"), **IDENTITY, **SOURCE,
        "start_seconds": NUMBER, "end_seconds": NUMBER,
        "status": {"type": "string", "enum": ["in_progress", "completed", "incomplete"]},
        "modalities": {"type": "array", "items": {"type": "string", "enum": ["frames", "audio"]}},
        "frames": ref("ResponseVideoFrameOptions"),
        "compression": NUMBER,
    }, ["type", "id", "call_id", "execution", "start_seconds", "end_seconds", "status", "modalities"]),
    "ResponseVideoMetadata": obj({
        "duration_seconds": NUMBER, "has_audio": {"type": "boolean"},
        "width": INTEGER, "height": INTEGER, "source_fps": NUMBER,
    }, ["duration_seconds", "has_audio", "width", "height"]),
    "ResponseVideoMedia": obj({
        "frames": {"type": "array", "items": obj({
            "image_url": STRING, "timestamp_seconds": NUMBER,
        }, ["image_url", "timestamp_seconds"])},
        "audio": obj({"audio_url": STRING, "start_seconds": NUMBER},
                     ["audio_url", "start_seconds"]),
        "prompt_cache_breakpoint": ref("PromptCacheBreakpointConfig"),
    }, []),
    "ResponseVideoMetadataResult": {"oneOf": [ref("ResponseVideoMetadata"), STRING]},
    "ResponseVideoReadResult": {"oneOf": [ref("ResponseVideoMedia"), STRING]},
    "ResponseVideoMetadataCallOutput": obj({
        "type": constant("video_metadata_call_output"), **IDENTITY,
        "output": ref("ResponseVideoMetadataResult"),
    }, ["type", "call_id", "output"]),
    "ResponseVideoReadCallOutput": obj({
        "type": constant("video_read_call_output"), **IDENTITY,
        "output": ref("ResponseVideoReadResult"),
        "status": constant("completed"),
    }, ["type", "call_id", "output", "execution", "status"]),
}
UNIONS = {
    "InputContent": ["ResponseHostedVideoReference"],
    "Tool": ["ResponseVideoReadTool"],
    "OutputItem": ["ResponseVideoMetadataCall", "ResponseVideoReadCall", "ResponseVideoMetadataCallOutput",
                   "ResponseVideoReadCallOutput"],
}


def add_video(source):
    schemas = yaml.load(source, Loader=getattr(yaml, "CSafeLoader", yaml.SafeLoader))["components"]["schemas"]
    if "ResponseMediaInputItem" in schemas or "ResponseInputVideoReference" in schemas:
        raise ValueError("Upstream video media union is available; migrate and remove this compatibility overlay")
    if all(schemas.get(name) == definition for name, definition in SCHEMAS.items()):
        for union, names in UNIONS.items():
            if any(ref(name) not in schemas[union]["oneOf"] for name in names):
                raise ValueError("Existing native video schema is missing a union member")
        return source
    if any(name in schemas for name in SCHEMAS):
        raise ValueError("Upstream video schema differs from the hosted compatibility overlay")
    # Modify only the named unions and insert schemas, preserving the rest of the exported YAML.
    for union, names in UNIONS.items():
        pattern = rf"(?ms)^    {union}:\n.*?(?=^    \S[^\n]*:\s*$)"
        match = re.search(pattern, source)
        if match is None:
            raise ValueError(f"Missing video union {union}")
        block = match.group()
        refs = list(re.finditer(r'^        - \$ref: "[^"\n]+"\n', block, re.MULTILINE))
        if not refs or "oneOf:" not in block:
            raise ValueError(f"Unexpected video union {union}")
        end = refs[-1].end()
        extra = "".join(f'        - $ref: "#/components/schemas/{name}"\n' for name in names)
        updated = block[:end] + extra + block[end:]
        source = source[:match.start()] + updated + source[match.end():]
    # PyYAML may emit YAML aliases for repeated dictionaries; use independent schemas instead.
    class NoAliasesDumper(yaml.SafeDumper):
        def ignore_aliases(self, data):
            return True
    insertion = yaml.dump(SCHEMAS, Dumper=NoAliasesDumper, sort_keys=False, allow_unicode=True)
    insertion = "".join("    " + line + "\n" for line in insertion.splitlines())
    marker = "    InputContent:\n"
    if source.count(marker) != 1:
        raise ValueError("Unexpected input content marker")
    return source.replace(marker, insertion + marker, 1)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("spec", type=Path)
    args = parser.parse_args()
    original = args.spec.read_text(encoding="utf-8")
    updated = add_video(original)
    if add_video(updated) != updated:
        raise ValueError("Video overlay is not idempotent")
    if updated != original:
        args.spec.write_text(updated, encoding="utf-8")
        print("Added native Responses hosted video compatibility schema.")
    else:
        print("Native Responses video schema already present.")


if __name__ == "__main__":
    main()
