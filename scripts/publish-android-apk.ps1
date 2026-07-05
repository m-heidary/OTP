# Build signed-ready Release APK for OTP Vault (Android)
# Usage: .\scripts\publish-android-apk.ps1

$ErrorActionPreference = "Stop"
$project = Join-Path $PSScriptRoot "..\OTP.Maui\OTP.Maui.csproj"

Write-Host "Building Release APK..." -ForegroundColor Cyan

dotnet publish $project `
    -c Release `
    -f net9.0-android `
    -m:1 `
    -p:AndroidPackageFormat=apk `
    -p:RunAOTCompilation=false

$apkDir = Join-Path $PSScriptRoot "..\OTP.Maui\bin\Release\net9.0-android"
$apk = Get-ChildItem -Path $apkDir -Filter "*.apk" -Recurse | Sort-Object LastWriteTime -Descending | Select-Object -First 1

if ($apk) {
    Write-Host "`nAPK ready:" -ForegroundColor Green
    Write-Host $apk.FullName
} else {
    Write-Error "APK file not found under $apkDir"
}
