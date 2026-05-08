---
name: farmerger-android-build
description: Build the Farmerger Unity Android APK safely. Use when the user asks to build Farmerger, produce an APK, verify Android build output, or troubleshoot Farmerger Unity batchmode build behavior. APK is the default; build AAB only when explicitly requested.
---

# Farmerger Android Build

Use this skill for `C:\Users\User\Documents\My Games\farmerger`.

## Default rule

- Build APK only by default.
- Build AAB only when the user explicitly asks for AAB.
- Final output belongs in the real project `Builds/`.
- The package id is `com.dragonfarm.merger`.
- Prefer the temporary-copy workflow, especially if Unity Editor may be open.

## Main workflow: build from a temporary copy

This avoids fighting the open Unity Editor over `Library`, `Temp`, lock files, and import state.

Run from the real project root:

```powershell
$source = "C:\Users\User\Documents\My Games\farmerger"
$stamp = Get-Date -Format "yyyyMMdd-HHmmss"
$copy = Join-Path $source "tmp\android-build-$stamp"
$unity = "C:\Program Files\Unity\Hub\Editor\6000.3.8f1\Editor\Unity.exe"

New-Item -ItemType Directory -Force -Path $copy | Out-Null

robocopy $source $copy /MIR /XD ".git" ".utmp" "Library" "Temp" "Logs" "UserSettings" "tmp" /XF "*.csproj" "*.sln" /R:2 /W:2
if ($LASTEXITCODE -ge 8) { throw "Robocopy failed with exit code $LASTEXITCODE" }

$latest = 0
Get-ChildItem -Path (Join-Path $source "Builds") -File -Filter "farmerger*" -ErrorAction SilentlyContinue | ForEach-Object {
    if ($_.Name -match "^farmerger(\d{4})\.(apk|aab)$") {
        $latest = [Math]::Max($latest, [int]$Matches[1])
    }
}

$next = $latest + 1
$expectedName = "farmerger{0:0000}.apk" -f $next
$expectedTempApk = Join-Path $copy "Builds\$expectedName"
$finalApk = Join-Path $source "Builds\$expectedName"
$log = Join-Path $copy "Logs\unity-android-build.log"
New-Item -ItemType Directory -Force -Path (Split-Path $log) | Out-Null

& $unity -batchmode -nographics -projectPath $copy -executeMethod Farmerger.Editor.FarmergerAndroidBuild.BuildAndroidApk -quit -logFile $log

$deadline = (Get-Date).AddMinutes(45)
while (!(Test-Path $expectedTempApk) -and (Get-Date) -lt $deadline) {
    Start-Sleep -Seconds 5
}

if (!(Test-Path $expectedTempApk)) {
    throw "APK did not appear at $expectedTempApk. Check $log"
}

Copy-Item -Path $expectedTempApk -Destination $finalApk -Force
Get-Item -Path $finalApk | Select-Object FullName,Length,LastWriteTime
```

The build method is:

```text
Farmerger.Editor.FarmergerAndroidBuild.BuildAndroidApk
```

It auto-increments the versioned artifact name, for example `Builds/farmerger0018.apk`, `Builds/farmerger0019.apk`, and so on.

## What the temporary copy costs

- It takes extra time to copy `Assets`, `Packages`, `ProjectSettings`, and existing `Builds`.
- It uses extra disk space under `tmp/android-build-*`.
- Because `Library` is intentionally not copied, Unity may spend time reimporting and rebuilding cached data in the temp project.
- The upside is reliability: the real Editor can remain open, and the batch build does not touch the active project's `Library`, `Temp`, or lock files.

## Verification

After the workflow finishes, check the newest APK in the real project:

```powershell
Get-ChildItem -Path "Builds" -File -Filter "*.apk" | Sort-Object LastWriteTime -Descending | Select-Object -First 5 Name,Length,LastWriteTime
```

Success means a fresh `farmerger####.apk` exists in `Builds/` with the newest timestamp.

## Direct build fallback

Use this only when the normal Unity Editor is closed or the user explicitly wants the fast path:

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.8f1\Editor\Unity.exe" -batchmode -nographics -projectPath "C:\Users\User\Documents\My Games\farmerger" -executeMethod Farmerger.Editor.FarmergerAndroidBuild.BuildAndroidApk -quit -logFile "C:\Users\User\Documents\My Games\farmerger\tmp\android-build.log"
```

On this project, PowerShell can receive exit code `0` while `Unity.exe` continues building in the background. If the command returns quickly and no APK is visible yet, check `Get-Process -Name Unity -ErrorAction SilentlyContinue`, then wait and re-check `Builds/` before assuming failure.
