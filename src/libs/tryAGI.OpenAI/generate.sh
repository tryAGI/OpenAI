#!/usr/bin/env bash
set -euo pipefail

install_autosdk_cli() {
  dotnet tool update --global autosdk.cli --prerelease >/dev/null 2>&1 || \
    dotnet tool install --global autosdk.cli --prerelease
}

# --reject-unknown-enum-values is only safe on a build that narrows it to enums which cannot appear in
# a response; an older one accepts the flag and hardens every enum, so ordinary replies start throwing.
# `autosdk capabilities --require` asks the build itself, which replaces both a version floor (had to be
# looked up after each publish, and moved once already) and a grep over help-text prose. A CLI without
# the subcommand fails the call, so this is fail-closed.
require_autosdk_capability() {
  if ! autosdk capabilities --require "$1" >/dev/null 2>&1; then
    echo "error: this autosdk.cli does not support '$1'." >&2
    echo "       Run: dotnet tool update --global autosdk.cli --prerelease" >&2
    exit 1
  fi
}

fetch_spec() {
  curl "$@" \
    --fail --silent --show-error --location \
    --retry 5 --retry-delay 10 --retry-all-errors \
    --connect-timeout 30 --max-time 300
}

# OpenAPI spec: https://github.com/openai/openai-openapi (+ AsyncAPI)

use_pinned_spec=false
for arg in "$@"; do
  case "$arg" in
    --pinned-spec)
      use_pinned_spec=true
      ;;
    *)
      echo "Unknown argument: $arg" >&2
      exit 1
      ;;
  esac
done
if [[ "${TRYAGI_PINNED_SPEC:-0}" == "1" ]]; then
  use_pinned_spec=true
fi
readonly autosdk_cli="${AUTOSDK_EXECUTABLE:-autosdk}"
if [[ -z "${AUTOSDK_EXECUTABLE:-}" ]]; then
  install_autosdk_cli
  require_autosdk_capability behavior:request-scoped-enum-rejection
fi
if [[ "$use_pinned_spec" == false ]]; then
  fetch_spec --fail --silent --show-error -L -o openapi.yaml https://raw.githubusercontent.com/openai/openai-openapi/main/openapi.yaml
elif [[ ! -f openapi.yaml ]]; then
  echo "error: --pinned-spec requested but openapi.yaml does not exist." >&2
  exit 1
fi

# build-asyncapi.py requires PyYAML; install it on first run (CI or fresh clones).
python3 -c "import yaml" 2>/dev/null || python3 -m pip install --quiet --user --break-system-packages pyyaml
# The upstream Responses OpenAPI export may lag the documented audio API.
python3 patch-responses-audio.py openapi.yaml
python3 patch-responses-video.py openapi.yaml
python3 build-asyncapi.py

# Bound repeated serializer graphs; keep CLR loading, JSON and trim checks for this profile.
rm -rf Generated
"$autosdk_cli" generate openapi.yaml \
  --namespace tryAGI.OpenAI \
  --clientClassName OpenAiClient \
  --targetFramework net10.0 \
  --output Generated \
  --reject-unknown-enum-values \
  --exclude-deprecated-operations \
  --generate-http-exception-hierarchy \
  --generate-retry-handler \
  --generate-pageable-helpers \
  --generate-multipart-upload-helpers \
  --ignore-openapi-errors \
  --direction-aware-json-generation-mode \
  --json-serializer-context-chunk-size 2000 \
  --shared-json-metadata

rm -rf ../tryAGI.OpenAI.CLI/GeneratedApi
"$autosdk_cli" cli-project openapi.yaml \
  --output ../tryAGI.OpenAI.CLI/GeneratedApi \
  --api-only \
  --sdk-project ../tryAGI.OpenAI/tryAGI.OpenAI.csproj \
  --targetFramework net10.0 \
  --namespace tryAGI.OpenAI \
  --clientClassName OpenAiClient \
  --package-id tryAGI.OpenAI.CLI \
  --root-namespace tryAGI.OpenAI.Cli.GeneratedApi \
  --tool-command-name tryagi-openai \
  --user-secrets-id tryAGI.OpenAI.CLI \
  --api-key-env-var OPENAI_API_KEY \
  --base-url-env-var OPENAI_BASE_URL \
  --cli-credential-file \
  --cli-keep-api-group \
  --exclude-deprecated-operations \
  --ignore-openapi-errors

"$autosdk_cli" generate asyncapi.json \
  --namespace tryAGI.OpenAI.Realtime \
  --websocket-class-name OpenAiRealtimeClient \
  --json-serializer-context RealtimeSourceGenerationContext \
  --targetFramework net10.0 \
  --output Generated/Realtime \
  --base-url wss://api.openai.com \
  --shared-json-metadata

# Regenerate the Claude skill bundle (SKILL.md + commands.md + auth.md) from the spec.
"$autosdk_cli" skill openapi.yaml \
  --package-id tryAGI.OpenAI.CLI \
  --output ../../../.claude/skills/tryagi-openai \
  --homepage https://github.com/tryAGI/OpenAI \
  --api-key-env-var OPENAI_API_KEY
