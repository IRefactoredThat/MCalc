#!/usr/bin/env bash
set -euo pipefail

REPO_ROOT="$(cd "$(dirname "$0")/.." && pwd)"
DEVICE="${1:-e12092a8}"
CONFIG="${2:-Release}"

DOTNET_SDK=""
if [ -n "${DOTNET_ROOT:-}" ] && [ -d "$DOTNET_ROOT/packs/Microsoft.Android.Sdk.Linux" ]; then
  DOTNET_SDK="$DOTNET_ROOT"
fi
if [ -z "$DOTNET_SDK" ]; then
  for d in /nix/store/*-dotnet-sdk-with-android-workload-*/; do
    [ -d "$d" ] || continue
    d="${d%/}"
    [[ "$d" == *.drv || "$d" == *.lock ]] && continue
    [ -d "$d/packs/Microsoft.Android.Sdk.Linux" ] && [ -d "$d/sdk-manifests" ] && { DOTNET_SDK="$d"; break; }
  done
fi

if [ -z "$DOTNET_SDK" ]; then
  echo "error: the .NET SDK with the Android workload was not found" >&2
  echo "hint: run 'nix develop', or build it with 'nix build .#dotnet-sdk-with-workload'" >&2
  exit 1
fi

# A plain .NET SDK (for example the `dotnet` Rider picks from PATH) resolves
# the Android workload from the user profile, not from this store root. Mirror
# the Android SDK pack and manifest into ~/.dotnet.
dotnet_user="$HOME/.dotnet"
manifest_band=""
for d in "$DOTNET_SDK"/sdk-manifests/*/; do
  [ -d "$d" ] || continue
  manifest_band="$(basename "$d")"
  break
done

link_workload_into_profile() {
  src="$1"
  dest="$2"
  [ -e "$src" ] || return 0
  if [ -e "$dest" ] && [ ! -L "$dest" ]; then
    return 0
  fi
  mkdir -p "$(dirname "$dest")"
  ln -sfn "$src" "$dest"
}

link_workload_into_profile \
  "$DOTNET_SDK/packs/Microsoft.Android.Sdk.Linux" \
  "$dotnet_user/packs/Microsoft.Android.Sdk.Linux"
if [ -n "$manifest_band" ]; then
  link_workload_into_profile \
    "$DOTNET_SDK/sdk-manifests/$manifest_band/microsoft.net.sdk.android" \
    "$dotnet_user/sdk-manifests/$manifest_band/microsoft.net.sdk.android"
fi

export DOTNET_ROOT="$DOTNET_SDK"
export DOTNET_HOST_PATH="$DOTNET_SDK/dotnet"
export PATH="$DOTNET_SDK:$PATH"
export DOTNET_MULTILEVEL_LOOKUP=0
export MSBUILDDISABLENODEREUSE=1
export DOTNET_NOLOGO=1
export DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1
export NUGET_PACKAGES="$REPO_ROOT/.nuget/packages"
export MSBUILDTASKHOST=InProcess
export EnableNETSdkTaskHost=false

cd "$REPO_ROOT"
rm -rf CalculatorApp/obj CalculatorApp/bin

exec dotnet run \
  --project CalculatorApp/CalculatorApp.csproj \
  -c "$CONFIG" \
  --device "$DEVICE" \
  -p:UseSharedCompilation=false \
  -p:RunAOTCompilation=false
