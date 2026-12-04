$envNames = @( & (Join-Path (Join-Path (Split-Path -Parent $PSScriptRoot) "scripts") "env.ps1") -Repo $PSScriptRoot )
$fabTag = & (Join-Path (Join-Path (Split-Path -Parent $PSScriptRoot) "scripts") "tag.ps1") -Repo $PSScriptRoot

echo $fabTag

$buildArgs = @()
foreach ($name in $envNames) {
    if ([string]::IsNullOrWhiteSpace($name)) {
        continue
    }

    $buildArgs += "--build-arg"
    $buildArgs += $name
}

$buildArgs += "--build-arg"
$buildArgs += "BUILD_MODE=local"

$homeDirectory = if ($env:HOME) { $env:HOME } else { $env:USERPROFILE }
$nugetHome = if (-not [string]::IsNullOrWhiteSpace($env:NUGET_HOME)) { $env:NUGET_HOME } else { Join-Path $homeDirectory ".n2x" }
if (-not (Test-Path -LiteralPath $nugetHome -PathType Container)) {
    New-Item -ItemType Directory -Force -Path $nugetHome | Out-Null
}

docker build --load @buildArgs --build-context "n2x=$nugetHome" -t "ghcr.io/farabank/api-local:$fabTag" -f ./app/Dockerfile ./
