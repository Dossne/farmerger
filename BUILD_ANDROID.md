# Android build instructions

Use the temporary-copy workflow as the default APK build path. It is slower than direct batchmode, but it is much safer when the real Unity Editor is open.

## Default rules

- Build APK only by default. Build AAB only when explicitly requested.
- The Android package id is `com.dragonfarm.merger`.
- Final APK output belongs in the real project `Builds/` folder.

## Main APK workflow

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

## Why use a temporary copy

The open Unity Editor can hold locks and active state in `Library`, `Temp`, and other generated folders. A temp copy lets batchmode build from its own isolated project folder, so the real Editor can stay open and the active project is not touched by the build process.

The cost is practical rather than conceptual: it needs extra disk space under `tmp/android-build-*`, spends time copying project files, and may reimport cached Unity data because `Library` is not copied. In exchange, it avoids the fragile open-Editor batchmode path.

## Verification

Success means a fresh `farmerger####.apk` exists in `Builds/` with the newest timestamp:

```powershell
Get-ChildItem -Path "Builds" -File -Filter "*.apk" | Sort-Object LastWriteTime -Descending | Select-Object -First 5 Name,Length,LastWriteTime
```

## Direct fallback

Use direct batchmode only when the Unity Editor is closed or the user explicitly wants the fast path:

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.8f1\Editor\Unity.exe" -batchmode -nographics -projectPath "C:\Users\User\Documents\My Games\farmerger" -executeMethod Farmerger.Editor.FarmergerAndroidBuild.BuildAndroidApk -quit -logFile "C:\Users\User\Documents\My Games\farmerger\tmp\android-build.log"
```

If direct batchmode returns quickly with code `0`, Unity may still be building in the background. Check `Get-Process -Name Unity -ErrorAction SilentlyContinue` and re-check `Builds/` before assuming failure.
