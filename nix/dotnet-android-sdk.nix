# Assembles a .NET SDK store root with the Android workload baked in, from the
# hash-pinned NuGet packages listed in android-workload-packs.nix (generated
# by gen-android-workload.sh).
{
  lib,
  stdenvNoCC,
  fetchurl,
  fetchNupkg,
  makeWrapper,
  runtimeShell,
  patchelf,
  openssl,
  ccLib,
  dynamicLinker,
  dotnet-sdk,
  lock,
}: let
  manifestDirId = p: lib.removeSuffix ".manifest-${lock.manifestBand}" p.id;
  unpacked = p: "${p.pkg}/share/nuget/packages/${lib.toLower p.id}/${lib.toLower p.version}";

  fetchPkg = p:
    p
    // {
      pkg = fetchNupkg {
        pname = p.id;
        inherit (p) version url hash;
      };
    };

  manifests = map fetchPkg lock.manifests;
  packs = map fetchPkg lock.packs;

  rawTemplatePacks = map (p:
    p
    // {
      src = fetchurl {
        name = "nupkg-${p.id}-${p.version}";
        inherit (p) url hash;
      };
    })
  lock.templatePacks;
in
  stdenvNoCC.mkDerivation {
    pname = "dotnet-sdk-with-android-workload";
    version = lock.workloadVersion;

    nativeBuildInputs = [makeWrapper];

    dontUnpack = true;
    dontPatch = true;
    dontConfigure = true;
    dontFixup = true;

    installPhase = ''
      runHook preInstall

      mkdir -p "$out"
      cp -R ${dotnet-sdk}/share/dotnet/. "$out/"
      chmod -R u+w "$out"
      rm -rf "$out/metadata" "$out/bin"

      ${lib.concatMapStringsSep "\n" (m: ''
          dest="$out/sdk-manifests/${lock.manifestBand}/${manifestDirId m}/${m.version}"
          rm -rf "$out/sdk-manifests/${lock.manifestBand}/${manifestDirId m}"
          mkdir -p "$dest"
          cp -r ${unpacked m}/data/. "$dest/"
        '')
        manifests}

      ${lib.concatMapStringsSep "\n" (p: ''
          dest="$out/packs/${p.id}/${p.version}"
          mkdir -p "$dest"
          cp -r ${unpacked p}/. "$dest/"
          chmod -R u+w "$dest"
        '')
        packs}

      sdkTools="$out/packs/Microsoft.Android.Sdk.Linux/${lock.workloadVersion}/tools"
      cat > "$sdkTools/NixStorePermissions.targets" <<'EOF'
      <Project>
        <Target Name="_NixMakeIntermediateWritable" AfterTargets="_LinkAssembliesNoShrink" Condition="'$(_NixMakeIntermediateWritableDone)' != 'true'">
          <PropertyGroup>
            <_NixMakeIntermediateWritableDone>true</_NixMakeIntermediateWritableDone>
          </PropertyGroup>
          <Exec Command="chmod -R u+w &quot;$(IntermediateOutputPath)&quot;" Condition="Exists('$(IntermediateOutputPath)')" />
        </Target>
        <Target Name="_NixMakeIntermediateWritableILLink" AfterTargets="_AfterILLinkAdditionalSteps" Condition="'$(_NixMakeIntermediateWritableDone)' != 'true'">
          <PropertyGroup>
            <_NixMakeIntermediateWritableDone>true</_NixMakeIntermediateWritableDone>
          </PropertyGroup>
          <Exec Command="chmod -R u+w &quot;$(IntermediateOutputPath)&quot;" Condition="Exists('$(IntermediateOutputPath)')" />
        </Target>
      </Project>
      EOF
      afterTargets="$out/packs/Microsoft.Android.Sdk.Linux/${lock.workloadVersion}/targets/Microsoft.Android.Sdk.After.targets"
      sed -i 's|^</Project>\r\?$|  <Import Project="..\\tools\\NixStorePermissions.targets" />\r\n</Project>|' "$afterTargets"

      # crossgen2 (ReadyToRun) is restored from NuGet as a generic Linux binary
      # that NixOS cannot start. Before it runs, point it and its JIT libraries
      # at the Nix loader, C++ runtime and OpenSSL.
      cat > "$sdkTools/nix-patch-crossgen2" <<'EOF'
      #!${runtimeShell}
      set -eu
      loader="${dynamicLinker}"
      toolRpath="${lib.makeLibraryPath [openssl ccLib]}"
      jitRpath="${lib.makeLibraryPath [ccLib]}"
      tool="$1"
      [ -f "$tool" ] || exit 0
      if [ "$(${patchelf}/bin/patchelf --print-interpreter "$tool")" != "$loader" ]; then
        ${patchelf}/bin/patchelf --set-interpreter "$loader" --set-rpath "$toolRpath" "$tool"
      fi
      for jit in "$(dirname "$tool")"/*.so; do
        if [ "$(${patchelf}/bin/patchelf --print-rpath "$jit")" != "$jitRpath" ]; then
          ${patchelf}/bin/patchelf --set-rpath "$jitRpath" "$jit"
        fi
      done
      EOF
      chmod +x "$sdkTools/nix-patch-crossgen2"

      cat > "$sdkTools/NixReadyToRun.targets" <<EOF
      <Project>
        <Target Name="_NixPatchCrossgen2" AfterTargets="ResolveReadyToRunCompilers" Condition="'@(Crossgen2Tool)' != '''">
          <Exec Command="&quot;$sdkTools/nix-patch-crossgen2&quot; &quot;%(Crossgen2Tool.Identity)&quot;" />
        </Target>
      </Project>
      EOF
      sed -i 's|^</Project>\r\?$|  <Import Project="..\\tools\\NixReadyToRun.targets" />\r\n</Project>|' "$afterTargets"

      mkdir -p "$out/template-packs"
      ${lib.concatMapStringsSep "\n" (p: ''
          cp ${p.src} "$out/template-packs/${p.id}.${p.version}.nupkg"
        '')
        rawTemplatePacks}

      recordsRoot="$out/metadata/workloads"
      mkdir -p "$recordsRoot/${lock.sdkBand}/InstalledWorkloads"
      touch "$recordsRoot/${lock.sdkBand}/InstalledWorkloads/android"
      ${lib.concatMapStringsSep "\n" (m: ''
          dir="$recordsRoot/InstalledManifests/v1/${manifestDirId m}/${m.version}/${lock.manifestBand}"
          mkdir -p "$dir"
          touch "$dir/${lock.sdkBand}"
        '')
        manifests}
      ${lib.concatMapStringsSep "\n" (p: ''
          dir="$recordsRoot/InstalledPacks/v1/${p.id}/${p.version}"
          mkdir -p "$dir"
          touch "$dir/${lock.sdkBand}"
        '')
        (packs ++ rawTemplatePacks)}

      mkdir -p "$out/bin"
      makeWrapper "$out/dotnet" "$out/bin/dotnet" \
        --set DOTNET_ROOT "$out"

      runHook postInstall
    '';
  }
